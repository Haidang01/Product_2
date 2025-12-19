using Dapper;
using HD_Helpers;
using Libs.Constants;
using Libs.Models.Login;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using OfficeOpenXml.FormulaParsing.Excel.Functions.RefAndLookup;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Text;
using WebAPI.DataAccess;
using WebAPI.Exceptions;
using static Libs.Constants.WebApi;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WebAPI.Helpers
{
    public partial class HD_CoreHelper
    {
        #region Validate

        public static void ValidateUpsert(SqlConnection connection, SqlTransaction transaction, string tableName,
            ExpandoObject data, out Dictionary<string, object> dictResults, string userName = "")
        {
            dictResults = new Dictionary<string, object>();

            var sql = $"SELECT * FROM {SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
            var columns = connection
                .Query<SystemOperationUpsert>(sql, new { ScreenCode = tableName }, transaction: transaction).ToList();

            var ignoreCaseExpandoDict = ConvertObjectToDictionary(data);
            var keyValuePair = ignoreCaseExpandoDict.FirstOrDefault();

            var isUpdate = false;

            ignoreCaseExpandoDict.TryGetValue("id", out object Id);

            if (Id?.ToString() != Guid.Empty.ToString())
            {
                //Validate Edit
                isUpdate = true;
                sql = $"SELECT * FROM {tableName} WHERE [ID] = @ID";
                var item = connection.Query(sql, new { id = Id }, transaction: transaction).FirstOrDefault();
                if (item == null)
                {
                    transaction.Rollback();
                    throw new HdsException(new Message(400,
                        $"Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại."));
                }
            }
            else
            {
                //Validate Add
                isUpdate = false;
                var errMsg = CheckDataExistDB(connection, columns, tableName, ignoreCaseExpandoDict, transaction);
                if (!string.IsNullOrEmpty(errMsg))
                {
                    transaction.Rollback();
                    throw new HdsException(new Message(400, $"{errMsg}"));
                }
            }

            var dataDict = new Dictionary<string, object>();
            if (isUpdate)
            {
                dataDict = ValidateUpsert_UpdateData(connection, transaction, tableName, ignoreCaseExpandoDict);
            }
            else
            {
                dataDict = ValidateUpsert_InsertData(connection, transaction, tableName, ignoreCaseExpandoDict);
            }

            dictResults[tableName] = dataDict;

            sql = $"SELECT * FROM {SCREENS.SystemOperationUpsertMapping} WHERE [ScreenCode] = @ScreenCode";
            var maps = connection
                .Query<SystemOperationUpsertMapping>(sql, new { ScreenCode = tableName }, transaction: transaction)
                .ToList();
            if (maps == null || maps.Count == 0)
            {
                return;
            }

            var datas = ValidateUpsert_Mapping(connection, transaction, tableName, maps, dataDict, isUpdate, userName);
            dictResults[DefaultKeyDictionary.MappingTable] = datas;
        }

        public static Dictionary<string, object> ValidateUpsert_InsertData(SqlConnection connection,
            SqlTransaction transaction, string tableName, IDictionary<string, object> data)
        {
            var ignoreCaseExpandoDict = ConvertObjectToDictionary(data);

            ignoreCaseExpandoDict.TryGetValue("ProductCode", out var productCode);
            string sqlProduct = "SELECT * FROM MasterItem WHERE [ProductCode] = @ProductCode";
            var product = connection
                .Query<MasterItem>(sqlProduct, new { ProductCode = productCode?.ToString() }, transaction: transaction)
                .FirstOrDefault();

            string sql = $"SELECT * FROM {SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
            var columns = connection
                .Query<SystemOperationUpsert>(sql, new { ScreenCode = tableName }, transaction: transaction)
                .ToList();
            foreach (var column in columns.Where(a =>
                         a.ColumnCode.ToLower() != "id" &&
                         a.ColumnCode.ToLower() != DefaultColumnName.UpdateDescription.ToLower()))
            {
                if (!CheckExistColumnOfTable(connection, tableName, column.ColumnCode, transaction))
                {
                    continue;
                }

                if (ignoreCaseExpandoDict.TryGetValue(column.ColumnCode, out var columnValue))
                {
                    columnValue = string.IsNullOrEmpty(columnValue?.ToString()) ? column.DefaultValue : columnValue;
                    columnValue = FormatValueUpsert(columnValue, column.InputType);

                    if (column.ColumnCode.Contains("Id"))
                    {
                        ignoreCaseExpandoDict.Add(column.ColumnCode.Replace("Id", "Code"), columnValue);

                        string sqlForeign =
                            $"SELECT Id FROM {column.ForeignKeyTable} WHERE {column.ForeignKeyCode} = @{column.ForeignKeyCode} ";
                        var parameterSearch = new DynamicParameters();
                        parameterSearch.Add(column.ForeignKeyCode, columnValue);

                        dynamic resultId = connection.Query(sqlForeign, parameterSearch, transaction: transaction)
                            .FirstOrDefault();
                        columnValue = resultId.Id;
                    }

                    if (column.ColumnCode.Contains("Date") && columnValue != null)
                    {
                        columnValue = columnValue.ToString().Replace("-", "");
                    }

                    if (!string.IsNullOrEmpty(column.ForeignKeyDictionary))
                    {
                        var itemDict = GetDictionaryByConditions(connection, column.ForeignKeyDictionary,
                            column.ForeignKeyCode, columnValue, transaction);
                        if (itemDict != null)
                        {
                            columnValue = itemDict.DictionaryItemKey;
                        }
                    }
                }
                else
                {
                    columnValue = FormatValueUpsert(column.DefaultValue, column.InputType);
                }

                if (!string.IsNullOrEmpty(column.Formula))
                {
                    columnValue = CalculateFormula(column.Formula, ignoreCaseExpandoDict, connection, transaction,
                        tableName, Guid.Empty);
                }

                if (string.Equals(column.ColumnCode, "FactoryId", StringComparison.OrdinalIgnoreCase) &&
                    string.IsNullOrEmpty(columnValue?.ToString()))
                {
                    columnValue = product?.FactoryId;
                    ignoreCaseExpandoDict["factoryId"] = product?.FactoryId;
                }

                if (string.Equals(column.ColumnCode, "DepartmentId", StringComparison.OrdinalIgnoreCase) &&
                    string.IsNullOrEmpty(columnValue?.ToString()))
                {
                    columnValue = product?.DepartmentId;
                    ignoreCaseExpandoDict["departmentId"] = product?.DepartmentId;
                }

                //if (ignoreCaseExpandoDict.ContainsKey(column.ColumnCode) && string.IsNullOrEmpty(columnValue?.ToString()))
                //{
                //    columnValue = ignoreCaseExpandoDict.GetValueOrDefault(column.ColumnCode);

                //    if (column.ColumnCode == "NumberInput")
                //    {
                //        int numberInput = int.Parse(columnValue?.ToString() ?? "0");
                //        columnValue = (numberInput + 1);
                //    }
                //}

                ignoreCaseExpandoDict[column.ColumnCode] = columnValue;
            }

            return ignoreCaseExpandoDict;
        }

        public static Dictionary<string, object> ValidateUpsert_UpdateData(SqlConnection connection,
            SqlTransaction transaction, string tableName, IDictionary<string, object> data, string userName = "")
        {
            var ignoreCaseExpandoDict = ConvertObjectToDictionary(data);

            string sql = $"SELECT * FROM {SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
            var columns = connection
                .Query<SystemOperationUpsert>(sql, new { ScreenCode = tableName }, transaction: transaction)
                .ToList();

            ignoreCaseExpandoDict.TryGetValue("Id", out var idObject);
            Guid.TryParse(idObject?.ToString(), out var Id);

            sql = $"SELECT * FROM {tableName} WHERE Id = '{Id}'";
            var dataItem = connection.Query<dynamic>(sql, new { ScreenCode = tableName }, transaction: transaction)
                .ToList();
            var dictData = (IDictionary<string, object>)dataItem[0];

            //foreach (var column in columns.Where(a => a.ModalEdit == true && a.ColumnCode.ToLower() != "id"))
            //{
            //    if (ignoreCaseExpandoDict.ContainsKey(column.ColumnCode)) { continue; }

            //    dictData.TryGetValue(column.ColumnCode, out var value);
            //    ignoreCaseExpandoDict.Add(column.ColumnCode, value);
            //}

            foreach (var column in columns.Where(a => a.ModalEdit == true))
            {
                ignoreCaseExpandoDict.TryGetValue(column.ColumnCode, out var columnValue);

                if (columnValue == null && string.IsNullOrEmpty(column.Formula)) continue;

                if (column.ColumnCode == "Id") continue;

                columnValue = string.IsNullOrEmpty(columnValue?.ToString()) ? column.DefaultValue : columnValue;
                columnValue = FormatValueUpsert(columnValue, column.InputType);

                if (column.ColumnCode.ToLower() == DefaultColumnName.UpdateDescription.ToLower())
                {
                    columnValue = $"{DateTime.Now.FormatDate(DateFormat.Datetime)} - {userName}: {columnValue} <br />";
                }

                if (column.ColumnCode.Contains("Id"))
                {
                    ignoreCaseExpandoDict.Add(column.ColumnCode.Replace("Id", "Code"), columnValue);

                    string sqlForeign =
                        $"SELECT Id FROM {column.ForeignKeyTable} WHERE {column.ForeignKeyCode} = @{column.ForeignKeyCode} ";
                    var parameterSearch = new DynamicParameters();
                    parameterSearch.Add(column.ForeignKeyCode, columnValue);
                    dynamic resultId = connection.Query(sqlForeign, parameterSearch, transaction: transaction)
                        .FirstOrDefault();
                    columnValue = resultId.Id;
                }

                if (column.ColumnCode.Contains("Date") && columnValue != null)
                {
                    columnValue = columnValue.ToString().Replace("-", "");
                }

                if (!string.IsNullOrEmpty(column.ForeignKeyDictionary))
                {
                    var itemDict = GetDictionaryByConditions(connection, column.ForeignKeyDictionary,
                        column.ForeignKeyCode, columnValue, transaction);
                    if (itemDict != null)
                    {
                        columnValue = itemDict.DictionaryItemKey;
                    }
                }

                if (!string.IsNullOrEmpty(column.Formula))
                {
                    columnValue = CalculateFormula(column.Formula, ignoreCaseExpandoDict, connection, transaction,
                        tableName, Id);
                }

                ignoreCaseExpandoDict[column.ColumnCode] = columnValue;
            }

            return ignoreCaseExpandoDict;
        }

        public static Dictionary<string, object> ValidateUpsert_Mapping(SqlConnection connection,
            SqlTransaction transaction, string tableName, List<SystemOperationUpsertMapping> maps,
            IDictionary<string, object> data, bool isUpdate, string userName = "")
        {
            var mappingResults = new Dictionary<string, object>();
            var ignoreCaseExpandoDict = ConvertObjectToDictionary(data);

            string sql;
            List<SystemOperationUpsertMapping> listMappingInsert = new();
            List<SystemOperationUpsertMapping> listMappingUpdate = new();

            if (isUpdate)
            {
                listMappingInsert = maps.Where(m => m.UpdateAction == "Insert").ToList();
                listMappingUpdate = maps.Where(m => m.UpdateAction == "Update").ToList();
            }
            else
            {
                listMappingInsert = maps.Where(m => m.InsertAction == "Insert").ToList();
                listMappingUpdate = maps.Where(m => m.InsertAction == "Update").ToList();
            }

            if (listMappingInsert != null && listMappingInsert.Count > 0)
            {
                var dataMapping = ValidateUpsert_MappingInsert(connection, transaction, tableName, listMappingInsert,
                    ignoreCaseExpandoDict, userName);
                foreach (var kvp in dataMapping)
                {
                    mappingResults[kvp.Key] = kvp.Value;
                }
            }

            if (listMappingUpdate != null && listMappingUpdate.Count > 0)
            {
                var dataMapping = ValidateUpsert_MappingUpdate(connection, transaction, tableName, listMappingUpdate,
                    ignoreCaseExpandoDict, userName);
                foreach (var kvp in dataMapping)
                {
                    mappingResults[kvp.Key] = kvp.Value;
                }
            }

            return mappingResults;
        }

        public static Dictionary<string, object> ValidateUpsert_MappingInsert(SqlConnection connection,
            SqlTransaction transaction, string tableName, List<SystemOperationUpsertMapping> maps,
            IDictionary<string, object> data, string userName = "")
        {
            var mappingResults = new Dictionary<string, object>();
            var ignoreCaseExpandoDict = ConvertObjectToDictionary(data);

            string sql;
            foreach (var map in maps)
            {
                if (!string.IsNullOrEmpty(map.TableData?.ToString()))
                {
                    List<dynamic> lstdata = GetListDataByConditions(connection, map.TableData, ignoreCaseExpandoDict,
                        transaction, query: map.QueryData, condition: map.ConditionData, user: userName);
                    if (lstdata == null)
                    {
                        lstdata = new List<dynamic> { };
                    }

                    if (lstdata.Count == 0)
                    {
                        lstdata.Add(null);
                    }

                    foreach (var item in lstdata)
                    {
                        sql =
                            $"SELECT * FROM {SCREENS.SystemOperationUpsertMappingItem} WHERE [ScreenCode] = @ScreenCode AND [TableMapping] = @TableMapping";
                        var mapItems = connection.Query<SystemOperationUpsertMappingItem>(sql,
                                new { ScreenCode = tableName, TableMapping = map.TableMapping },
                                transaction: transaction)
                            .ToList();
                        if (mapItems != null && mapItems.Count > 0)
                        {
                            dynamic newObj = new ExpandoObject();
                            foreach (var mapItem in mapItems)
                            {
                                //var mapItem = mapItems.FirstOrDefault(a => a.ColumnMapping == column.ColumnMapping);
                                if (ignoreCaseExpandoDict.TryGetValue(mapItem.ColumnUpsert, out object columnValue))
                                {
                                    columnValue = FormatValueUpsert(columnValue);
                                }

                                ((IDictionary<string, object>)newObj)[mapItem.ColumnMapping] = columnValue;
                            }

                            if (map.TableMapping == SCREENS.ProduceIn)
                            {
                                ((IDictionary<string, object>)newObj)["ProcessCode"] = item?.ProcessCode;
                            }

                            mappingResults[map.TableMapping] = newObj;
                        }
                    }
                }
                else
                {
                    sql =
                        $"SELECT * FROM {SCREENS.SystemOperationUpsertMappingItem} WHERE [ScreenCode] = @ScreenCode AND [TableMapping] = @TableMapping";
                    var mapItems = connection.Query<SystemOperationUpsertMappingItem>(sql,
                        new { ScreenCode = tableName, map.TableMapping }, transaction: transaction).ToList();
                    if (mapItems != null && mapItems.Count > 0)
                    {
                        dynamic newObj = new ExpandoObject();
                        foreach (var mapItem in mapItems)
                        {
                            if (ignoreCaseExpandoDict.TryGetValue(mapItem.ColumnUpsert, out object columnValue))
                            {
                                columnValue = FormatValueUpsert(columnValue);
                            }

                            ((IDictionary<string, object>)newObj)[mapItem.ColumnMapping] = columnValue;
                        }

                        mappingResults[map.TableMapping] = newObj;
                    }
                }
            }

            return mappingResults;
        }

        public static Dictionary<string, object> ValidateUpsert_MappingUpdate(SqlConnection connection,
            SqlTransaction transaction, string tableName, List<SystemOperationUpsertMapping> maps,
            IDictionary<string, object> data, string userName = "")
        {
            var mappingResults = new Dictionary<string, object>();
            var ignoreCaseExpandoDict = ConvertObjectToDictionary(data);

            foreach (var map in maps)
            {
                string sql =
                    $"SELECT * FROM {SCREENS.SystemOperationUpsertMappingItem} WHERE [ScreenCode] = @ScreenCode AND [TableMapping] = @TableMapping";
                var mapItems = connection.Query<SystemOperationUpsertMappingItem>(sql,
                    new { ScreenCode = tableName, map.TableMapping }, transaction: transaction).ToList();
                if (mapItems != null && mapItems.Count > 0)
                {
                    dynamic objKey = new ExpandoObject();

                    var datas = GetListDataByConditions(connection, map.TableMapping, ignoreCaseExpandoDict,
                        transaction, condition: map.ConditionMapping, user: userName);

                    if (datas != null && datas.Count > 0)
                    {
                        var listDict = new List<object>();
                        foreach (var obj in datas)
                        {
                            foreach (var mapItem in mapItems)
                            {
                                if (ignoreCaseExpandoDict.TryGetValue(mapItem.ColumnUpsert, out object columnValue))
                                {
                                    columnValue = FormatValueUpsert(columnValue);
                                }

                                ((IDictionary<string, object>)obj)[mapItem.ColumnMapping] = columnValue;
                            }

                            listDict.Add(obj);
                        }

                        mappingResults[map.TableMapping] = listDict;
                    }
                }
            }

            return mappingResults;
        }

        #endregion

        #region Upsert Data

        public static void UpsertData(SqlConnection connection, SqlTransaction transaction, string screenCode,
            Dictionary<string, object> data, string userName, bool hasDefaultColumn = true,
            bool saveStockReport = false, string stockInOutType = "")
        {
            string errorList = string.Empty;

            var sql = $"SELECT * FROM {SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
            var columns = connection
                .Query<SystemOperationUpsert>(sql, new { ScreenCode = screenCode }, transaction: transaction).ToList();

            //data.TryGetValue(screenCode, out var dict);
            var ignoreCaseExpandoDict = ConvertObjectToDictionary(data);
            ignoreCaseExpandoDict.TryGetValue("id", out object id);
            bool isUpdate = id != null;

            //Lưu dữ liệu cho bảng chính
            if (isUpdate)
            {
                errorList += UpsertData_UpdateData(connection, screenCode, columns, ignoreCaseExpandoDict, userName,
                    transaction, hasDefaultColumn);
            }
            else
            {
                errorList += UpsertData_InsertData(connection, screenCode, columns, ignoreCaseExpandoDict, string.Empty,
                    string.Empty, userName, transaction, hasDefaultColumn);
            }

            if (saveStockReport)
            {
                //Update tồn kho
                errorList += StockUpsertInventory(connection, "StockReportInventory", ignoreCaseExpandoDict,
                    stockInOutType, transaction, userName);
            }

            //Lưu dữ liệu cho bảng mapping
            HD_CoreHelper.UpsertMappingData(connection, transaction, screenCode, data, userName, isUpdate);

            if (!string.IsNullOrEmpty(errorList))
            {
                transaction.Rollback();
                throw new HdsException(new Message(400, errorList));
            }
        }

        public static string UpsertData_InsertData(SqlConnection connection, string tableName,
            List<SystemOperationUpsert> columns,
            IDictionary<string, object> data, string key, string value, string user, SqlTransaction transaction,
            bool hasDefaultColumn = true)
        {
            try
            {
                string sql;
                if (columns == null)
                {
                    sql = $"SELECT * FROM {SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
                    columns = connection
                        .Query<SystemOperationUpsert>(sql, new { ScreenCode = tableName }, transaction: transaction)
                        .ToList();
                }

                var parameters = new DynamicParameters();
                var ignoreCaseExpandoDict = ConvertObjectToDictionary(data[tableName]);

                var keyBuilder = new StringBuilder(key);
                var valueBuilder = new StringBuilder(value);

                // if (hasDefaultColumn)
                // {
                //     keyBuilder.Append($"[{DefaultColumnName.CreatedBy}], [{DefaultColumnName.CreateDateTime}], [{DefaultColumnName.UpdateVersion}]");
                //     valueBuilder.Append($"N'{user}', N'{DateTime.Now:yyyy-MM-dd HH:mm:ss}', '0'");
                // }

                const string sqlAcc = "SELECT * FROM UserAccount WHERE [UserName] = @UserName";
                var acc = connection.Query<VwUserAccount>(sqlAcc, new { UserName = user }, transaction: transaction)
                    .FirstOrDefault();
                foreach (var column in columns.Where(a =>
                             a.ColumnCode.ToLower() != "id" && a.ColumnCode.ToLower() !=
                             DefaultColumnName.UpdateDescription.ToLower()))
                {
                    if (keyBuilder.ToString().Contains($"[{column.ColumnCode}]"))
                    {
                        continue;
                    }

                    if (!ignoreCaseExpandoDict.ContainsKey(column.ColumnCode)) continue;


                    if (keyBuilder.Length > 0) keyBuilder.Append(", ");
                    keyBuilder.Append($"[{column.ColumnCode}]");

                    if (valueBuilder.Length > 0) valueBuilder.Append(", ");
                    valueBuilder.Append($"@{column.ColumnCode}");

                    ignoreCaseExpandoDict.TryGetValue(column.ColumnCode, out var columnValue);
                    if (columnValue == null)
                    {
                        columnValue = FormatValueUpsert(columnValue, column.InputType);
                    }

                    parameters.Add($"@{column.ColumnCode}", columnValue);

                    var tableArr = new[]
                    {
                        $"{SCREENS.MasterDepartment}", $"{SCREENS.MasterFactory}", $"{SCREENS.UserGroup}",
                        $"{SCREENS.UserAccount}"
                    };
                    if (!tableArr.Contains(tableName))
                    {
                        if (acc != null && acc.UserName.ToUpper() != WebApp.USER_ADMIN.ToUpper())
                        {
                            keyBuilder.Append(", [DepartmentCode], [FactoryCode]");
                            valueBuilder.Append($", N'{acc.DepartmentCode}', N'{acc.FactoryCode}'");
                        }
                    }

                    Dictionary<string, object> dictParameters = new();
                    var listParamInString = "";


                    //Xử lý lưu danh sách param thành dictionary & phát sinh dạng DECLARE @paramName sqlType = value
                    var sqlType = string.Empty;
                    var valueStr = string.Empty;
                    switch (column.DataType)
                    {
                        case "nvarchar":
                            sqlType = $"NVARCHAR({column.ColumnLimit})";
                            valueStr = $"N'{columnValue}'";
                            break;
                        case "numberic":
                        case "number":
                            sqlType = $"decimal({column.ColumnLimit}, 3)";
                            valueStr = columnValue?.ToString() ?? string.Empty;
                            break;

                        case "int":
                            sqlType = "int";
                            valueStr = columnValue?.ToString() ?? string.Empty;
                            break;

                        case "date":
                            sqlType = "DateTime";
                            valueStr = columnValue?.ToString() ?? string.Empty;
                            break;
                    }

                    listParamInString += $"DECLARE @{column.ColumnCode} {sqlType} = {valueStr} {Environment.NewLine}";
                    dictParameters.Add($"@{column.ColumnCode}", columnValue);
                }

                if (keyBuilder.Length == 0) return "No valid columns found for insert.";

                sql = $"INSERT INTO {tableName} ({keyBuilder}) VALUES ({valueBuilder})";

                connection.Execute(sql, parameters, transaction: transaction);

                return string.Empty;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static string UpsertData_UpdateData(SqlConnection connection, string tableName,
            List<SystemOperationUpsert> columns,
            IDictionary<string, object> data, string user, SqlTransaction transaction, bool hasDefaultColumn = true)
        {
            try
            {
                string sql;
                if (columns == null)
                {
                    sql = $"SELECT * FROM {SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
                    columns = connection
                        .Query<SystemOperationUpsert>(sql, new { ScreenCode = tableName }, transaction: transaction)
                        .ToList();
                }

                var parameters = new DynamicParameters();
                var ignoreCaseExpandoDict = ConvertObjectToDictionary(data[tableName]);

                var contentUpdateBuilder = new StringBuilder();
                var conditionUpdateBuilder = new StringBuilder();
                if (hasDefaultColumn)
                {
                    contentUpdateBuilder.Append(
                        $"[{DefaultColumnName.UpdatedBy}] = N'{user}', [{DefaultColumnName.UpdateDateTime}] = '{DateTime.Now:yyyy-MM-dd HH:mm:ss}'");
                }

                Dictionary<string, object> dictParameters = new();
                var listParamInString = "";

                foreach (var column in columns.Where(a => a.ModalEdit == true))
                {
                    if (!ignoreCaseExpandoDict.ContainsKey(column.ColumnCode)) continue;

                    ignoreCaseExpandoDict.TryGetValue(column.ColumnCode, out var columnValue);

                    if (column.ColumnCode.ToLower() == "id")
                    {
                        conditionUpdateBuilder.Append($"[{column.ColumnCode}] = @{column.ColumnCode}");
                    }
                    else if (column.ColumnCode.ToLower() == DefaultColumnName.UpdateDescription.ToLower())
                    {
                        contentUpdateBuilder.Append(
                            $", [{column.ColumnCode}]=ISNULL([{column.ColumnCode}], '')+@{column.ColumnCode}");
                    }
                    else
                    {
                        if (columnValue != null && column.InputType != "autocomplete")
                        {
                            columnValue = FormatValueUpsert(columnValue, column.InputType);
                        }

                        if (contentUpdateBuilder.Length > 0) contentUpdateBuilder.Append($", {Environment.NewLine}");

                        switch (column.UpdateAction)
                        {
                            case UpdateActionType.Accumulation:
                                contentUpdateBuilder.Append(
                                    $"[{column.ColumnCode}]=[{column.ColumnCode}]+@{column.ColumnCode}");
                                break;
                            default:
                                contentUpdateBuilder.Append($"[{column.ColumnCode}]=@{column.ColumnCode}");
                                break;
                        }
                    }

                    //Xử lý lưu danh sách param thành dictionary & phát sinh dạng DECLARE @paramName sqlType = value
                    var sqlType = string.Empty;
                    var valueStr = string.Empty;
                    switch (column.DataType)
                    {
                        case "nvarchar":
                            sqlType = $"NVARCHAR({column.ColumnLimit})";
                            valueStr = $"N'{columnValue}'";
                            break;
                        case "decimal":
                            sqlType = $"decimal({column.ColumnLimit})";
                            valueStr = $"{Convert.ToDecimal(columnValue, new CultureInfo("en-US"))}".Replace(",", "");
                            break;

                        case "int":
                            sqlType = "int";
                            valueStr = $"{Convert.ToDecimal(columnValue, new CultureInfo("en-US"))}".Replace(",", "");
                            break;
                    }

                    listParamInString += $"DECLARE @{column.ColumnCode} {sqlType} = {valueStr} {Environment.NewLine}";
                    dictParameters.Add($"@{column.ColumnCode}", columnValue);

                    parameters.Add($"@{column.ColumnCode}", columnValue);
                }

                sql =
                    $"UPDATE {tableName} {Environment.NewLine}SET {contentUpdateBuilder} {Environment.NewLine}WHERE {conditionUpdateBuilder}";

                connection.Execute(sql, parameters, transaction: transaction);

                return string.Empty;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static void UpsertMappingData(SqlConnection connection, SqlTransaction transaction, string screenCode,
            Dictionary<string, object> data, string userName, bool isUpdate, bool hasDefaultColumn = true)
        {
            string errorList = string.Empty;
            var ignoreCaseExpandoDict = ConvertObjectToDictionary(data);

            List<SystemOperationUpsertMapping> listMappingInsert = new();
            List<SystemOperationUpsertMapping> listMappingUpdate = new();

            //Lưu dữ liệu cho bảng Mapping
            string sql = $"SELECT * FROM {SCREENS.SystemOperationUpsertMapping} WHERE [ScreenCode] = @ScreenCode";
            var maps = connection
                .Query<SystemOperationUpsertMapping>(sql, new { ScreenCode = screenCode }, transaction: transaction)
                .ToList();
            if (maps == null || maps.Count == 0)
            {
                return;
            }

            if (isUpdate)
            {
                listMappingInsert = maps.Where(m => m.UpdateAction == "Insert").ToList();
                listMappingUpdate = maps.Where(m => m.UpdateAction == "Update").ToList();
            }
            else
            {
                listMappingInsert = maps.Where(m => m.InsertAction == "Insert").ToList();
                listMappingUpdate = maps.Where(m => m.InsertAction == "Update").ToList();
            }

            if (listMappingInsert.Count > 0)
            {
                foreach (var map in listMappingInsert)
                {
                    ignoreCaseExpandoDict.TryGetValue(map.TableMapping, out object value);
                    var dataMapping = ConvertObjectToDictionary(value);
                    errorList += UpsertMappingData_InsertData(connection, screenCode, map.TableMapping, dataMapping,
                        string.Empty, string.Empty, userName, transaction, hasDefaultColumn);
                }
            }

            if (listMappingUpdate.Count > 0)
            {
                foreach (var map in listMappingUpdate)
                {
                    ignoreCaseExpandoDict.TryGetValue(map.TableMapping, out object value);
                    if (value != null)
                    {
                        foreach (var item in (IEnumerable<object>)value)
                        {
                            var dataMapping = ConvertObjectToDictionary((IDictionary<string, object>)item);
                            errorList += UpsertMappingData_UpdateData(connection, screenCode, map.TableMapping,
                                dataMapping, userName, transaction, hasDefaultColumn);
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(errorList))
            {
                transaction.Rollback();
                throw new HdsException(new Message(400, errorList));
            }
        }

        public static string UpsertMappingData_InsertData(SqlConnection connection, string tableName,
            string tableMapping, IDictionary<string, object> data, string key, string value, string user,
            SqlTransaction transaction, bool hasDefaultColumn = true)
        {
            try
            {
                string sql =
                    $"SELECT * FROM {SCREENS.SystemOperationUpsertMappingItem} WHERE [ScreenCode] = @ScreenCode AND [TableMapping] = @TableMapping";
                var columns = connection
                    .Query<SystemOperationUpsertMappingItem>(sql,
                        new { ScreenCode = tableName, TableMapping = tableMapping }, transaction: transaction)
                    .ToList();

                var parameters = new DynamicParameters();
                var ignoreCaseExpandoDict = ConvertObjectToDictionary(data);

                var keyBuilder = new StringBuilder(key);
                var valueBuilder = new StringBuilder(value);

                // if (hasDefaultColumn)
                // {
                //     keyBuilder.Append($"[{DefaultColumnName.CreatedBy}], [{DefaultColumnName.CreateDateTime}], [{DefaultColumnName.UpdateVersion}]");
                //     valueBuilder.Append($"N'{user}', N'{DateTime.Now:yyyy-MM-dd HH:mm:ss}', '0'");
                // }

                data.TryGetValue("ProductCode", out var productCode);
                string sqlProduct = "SELECT * FROM MasterItem WHERE [ProductCode] = @ProductCode";
                var product = connection.Query<MasterItem>(sqlProduct, new { ProductCode = productCode?.ToString() },
                    transaction: transaction).FirstOrDefault();

                const string sqlAcc = "SELECT * FROM UserAccount WHERE [UserName] = @UserName";
                var acc = connection.Query<VwUserAccount>(sqlAcc, new { UserName = user }, transaction: transaction)
                    .FirstOrDefault();

                var tableArr = new[]
                {
                    $"{SCREENS.MasterDepartment}", $"{SCREENS.MasterFactory}", $"{SCREENS.UserGroup}",
                    $"{SCREENS.UserAccount}"
                };
                if (!tableArr.Contains(tableName))
                {
                    if (acc != null && acc.UserName.ToUpper() != WebApp.USER_ADMIN.ToUpper())
                    {
                        keyBuilder.Append(", [DepartmentCode], [FactoryCode]");
                        valueBuilder.Append($", N'{acc.DepartmentCode}', N'{acc.FactoryCode}'");
                    }
                }

                foreach (var column in columns.Where(a =>
                             a.ColumnMapping.ToLower() != "id" && a.ColumnMapping.ToLower() !=
                             DefaultColumnName.UpdateDescription.ToLower()))
                {
                    if (ignoreCaseExpandoDict.TryGetValue(column.ColumnMapping, out var columnValue))
                    {
                        columnValue = FormatValueUpsert(columnValue);
                    }
                    else
                    {
                        columnValue = FormatValueUpsert(column.DefaultValue);
                    }

                    if (ignoreCaseExpandoDict.ContainsKey(column.ColumnMapping))
                    {
                        columnValue = ignoreCaseExpandoDict.GetValueOrDefault(column.ColumnMapping);
                    }

                    if (!string.IsNullOrEmpty(column.Formula))
                    {
                        columnValue = CalculateFormula(column.Formula, ignoreCaseExpandoDict, connection, transaction,
                            tableName, Guid.Empty);
                    }

                    // if (string.Equals(column.ColumnMapping, "FactoryCode", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(columnValue?.ToString()))
                    // {
                    //     columnValue = product?.FactoryCode;
                    // }
                    //
                    // if (string.Equals(column.ColumnMapping, "DepartmentCode", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(columnValue?.ToString()))
                    // {
                    //     columnValue = product.DepartmentCode;
                    // }

                    // if (string.Equals(column.ColumnMapping, "LocationCode", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(columnValue?.ToString()))
                    // {
                    //     columnValue = product.LocationCode;
                    // }

                    if (string.IsNullOrEmpty(columnValue?.ToString()))
                    {
                        continue;
                    }

                    if (!ignoreCaseExpandoDict.ContainsKey(column.ColumnUpsert))
                    {
                        data.Add(column.ColumnUpsert, columnValue);
                        ignoreCaseExpandoDict.Add(column.ColumnUpsert, columnValue);
                    }

                    if (keyBuilder.ToString().Contains($"[{column.ColumnMapping}]"))
                    {
                        continue;
                    }

                    if (keyBuilder.Length > 0) keyBuilder.Append(", ");
                    keyBuilder.Append($"[{column.ColumnMapping}]");

                    if (valueBuilder.Length > 0) valueBuilder.Append(", ");
                    valueBuilder.Append($"@{column.ColumnMapping}");

                    parameters.Add($"@{column.ColumnMapping}", columnValue);

                    //Xử lý lưu danh sách param thành dictionary & phát sinh dạng DECLARE @paramName sqlType = value
                    var sqlType = string.Empty;
                    var valueStr = string.Empty;
                }

                if (keyBuilder.Length == 0) return "No valid columns found for insert.";

                sql = $"INSERT INTO {tableMapping} ({keyBuilder}) VALUES ({valueBuilder})";

                connection.Execute(sql, parameters, transaction: transaction);

                return string.Empty;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static string UpsertMappingData_UpdateData(SqlConnection connection, string tableName,
            string tableMapping, IDictionary<string, object> data, string user, SqlTransaction transaction,
            bool hasDefaultColumn = true)
        {
            try
            {
                string sql =
                    $"SELECT * FROM {SCREENS.SystemOperationUpsertMappingItem} WHERE [ScreenCode] = @ScreenCode AND [TableMapping] = @TableMapping";
                var columnMaps = connection
                    .Query<SystemOperationUpsertMappingItem>(sql,
                        new { ScreenCode = tableName, TableMapping = tableMapping }, transaction: transaction)
                    .ToList();

                var parameters = new DynamicParameters();
                var ignoreCaseExpandoDict = ConvertObjectToDictionary(data);
                //ignoreCaseExpandoDict.TryGetValue("Status", out object status);
                //var statusArr = new[] { $"{PurchasingStatus.NhapTruocQA}", $"{ProduceInStatus.NhapTruocQA}" };
                //if (statusArr.Contains(status.ToString()))
                //{
                //    return string.Empty;
                //}

                ignoreCaseExpandoDict.TryGetValue("Id", out var idObject);
                Guid.TryParse(idObject?.ToString(), out var Id);

                const string sqlAcc = "SELECT * FROM UserAccount WHERE [UserName] = @UserName";
                var acc = connection.Query<VwUserAccount>(sqlAcc, new { UserName = user }, transaction: transaction)
                    .FirstOrDefault();

                string condition = string.Empty;
                var paramConditions = new ExpandoObject();
                foreach (var column in columnMaps.Where(w => w.KeyMapping == true))
                {
                    if (string.IsNullOrEmpty(condition))
                    {
                        condition += $"WHERE {column.ColumnMapping} = @{column.ColumnMapping} ";
                    }
                    else
                    {
                        condition += $"AND {column.ColumnMapping} = @{column.ColumnMapping} ";
                    }

                    paramConditions.TryAdd(column.ColumnMapping,
                        ignoreCaseExpandoDict.GetValueOrDefault(column.ColumnMapping).ToString());
                }

                sql = $"SELECT * FROM {tableMapping} {condition}";
                var dataQuery = connection
                    .Query<dynamic>(sql, (object)paramConditions, transaction: transaction)
                    .ToList();
                var dictData = (IDictionary<string, object>)dataQuery[0];

                foreach (var column in columnMaps)
                {
                    if (ignoreCaseExpandoDict.ContainsKey(column.ColumnMapping))
                    {
                        continue;
                    }

                    dictData.TryGetValue(column.ColumnMapping, out var value);
                    data.Add(column.ColumnMapping, value);
                    ignoreCaseExpandoDict.Add(column.ColumnMapping, value);
                }

                var contentUpdateBuilder = new StringBuilder();
                var conditionUpdateBuilder = new StringBuilder();
                if (hasDefaultColumn)
                {
                    contentUpdateBuilder.Append(
                        $"[{DefaultColumnName.UpdatedBy}] = N'{user}', [{DefaultColumnName.UpdateDateTime}] = '{DateTime.Now:yyyy-MM-dd HH:mm:ss}'");
                }

                var tableArr = new[]
                {
                    $"{SCREENS.MasterDepartment}", $"{SCREENS.MasterFactory}", $"{SCREENS.UserGroup}",
                    $"{SCREENS.UserAccount}"
                };
                if (!tableArr.Contains(tableName))
                {
                    if (acc != null && acc.UserName.ToUpper() != WebApp.USER_ADMIN.ToUpper())
                    {
                        contentUpdateBuilder.Append($", [DepartmentCode] = @DepartmentCode");
                        contentUpdateBuilder.Append($", [FactoryCode] = @FactoryCode");
                        parameters.Add($"@DepartmentCode", acc.DepartmentCode);
                        parameters.Add($"@FactoryCode", acc.FactoryCode);
                    }
                }

                Dictionary<string, object> dictParameters = new();
                var listParamInString = "";

                foreach (var column in columnMaps)
                {
                    ignoreCaseExpandoDict.TryGetValue(column.ColumnMapping, out var columnValue);

                    if (!string.IsNullOrEmpty(column.Formula))
                    {
                        columnValue = CalculateFormula(column.Formula, ignoreCaseExpandoDict, connection, transaction,
                            tableName, Id);
                    }

                    columnValue = FormatValueUpsert(columnValue);

                    if (column.ColumnMapping == "Status")
                    {
                        if (column.TableMapping == "PurchaseOrder" &&
                            ignoreCaseExpandoDict.ContainsKey("QuantityRemain"))
                        {
                            ignoreCaseExpandoDict.TryGetValue("QuantityRemain", out object objData);
                            decimal.TryParse(objData?.ToString(), out decimal remaining);
                            if (remaining <= 0)
                            {
                                columnValue = ConfirmOrderStatus.Completed;
                            }
                            else
                            {
                                columnValue = ConfirmOrderStatus.Importing;
                            }
                        }
                        else if (column.TableMapping == "ProduceInstruction" &&
                                 ignoreCaseExpandoDict.ContainsKey("Remaining"))
                        {
                            ignoreCaseExpandoDict.TryGetValue("Remaining", out object objData);
                            decimal.TryParse(objData?.ToString(), out decimal remaining);
                            if (remaining <= 0)
                            {
                                columnValue = ConfirmOrderStatus.Completed;
                            }
                            else
                            {
                                columnValue = ConfirmOrderStatus.Importing;
                            }
                        }
                        else if (column.TableMapping == "SaleOrder" &&
                                 ignoreCaseExpandoDict.ContainsKey("QuantityRemain"))
                        {
                            ignoreCaseExpandoDict.TryGetValue("QuantityRemain", out object objData);
                            decimal.TryParse(objData?.ToString(), out decimal remaining);
                            if (remaining <= 0)
                            {
                                columnValue = ConfirmOrderStatus.Completed;
                            }
                            else
                            {
                                columnValue = ConfirmOrderStatus.Shipping;
                            }
                        }
                    }

                    if (columnValue == null && string.IsNullOrEmpty(column.Formula))
                        continue; // Nếu giá trị là null thì bỏ qua cột này

                    if (contentUpdateBuilder.ToString().Contains($"[{column.ColumnMapping}]"))
                    {
                        continue;
                    }

                    if (contentUpdateBuilder.Length > 0) contentUpdateBuilder.Append(", ");

                    //contentUpdateBuilder.Append($"[{column.ColumnMapping}]=@{column.ColumnMapping}");
                    // switch (column.MappingType)
                    // {
                    //     case UpdateActionType.Accumulation:
                    //         contentUpdateBuilder.Append($"[{column.ColumnMapping}]=ISNULL([{column.ColumnMapping}], 0)+@{column.ColumnMapping}");
                    //         break;
                    //     default:
                    //         contentUpdateBuilder.Append($"[{column.ColumnMapping}]=@{column.ColumnMapping}");
                    //         break;
                    // }

                    parameters.Add($"@{column.ColumnMapping}", columnValue);
                }

                parameters.AddDynamicParams(paramConditions);

                sql = $"UPDATE {tableMapping} SET {contentUpdateBuilder} {condition}";

                connection.Execute(sql, parameters, transaction: transaction);

                return string.Empty;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        #endregion

        public static Dictionary<string, object> ConvertObjectToDictionary(object value)
        {
            var type = value?.GetType();
            Dictionary<string, object> dataDict = null;
            if (value is Dictionary<string, object> or IDictionary<string, object> or ExpandoObject)
            {
                dataDict = new Dictionary<string, object>((IDictionary<string, object>)value,
                    StringComparer.OrdinalIgnoreCase);
            }
            else if (value != null)
            {
                throw new InvalidCastException(
                    $"Không thể chuyển kiểu dữ liệu {value.GetType().Name} sang Dictionary<string, object>.");
            }

            return dataDict;
        }
    }
}