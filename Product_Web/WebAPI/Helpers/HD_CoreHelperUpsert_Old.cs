using Dapper;
using HD_Helpers;
using Libs.Constants;
using Libs.Models.Login;
using Microsoft.CodeAnalysis;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Text;
using WebAPI.DataAccess;
using WebAPI.Exceptions;
using static Libs.Constants.WebApi;
using static WebAPI.Helpers.HD_CoreHelper;

namespace WebAPI.Helpers
{
    public partial class HD_CoreHelperOld
    {
        #region Upsert

        public static void ValidateUpsert(SqlConnection connection, SqlTransaction transaction, string tableName, ExpandoObject data, string keyColumnHeader)
        {
            var sql = $"SELECT * FROM {SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
            var columns = connection.Query<SystemOperationUpsert>(sql, new { ScreenCode = tableName }, transaction: transaction).ToList();

            var expandoDict = new Dictionary<string, object>((IDictionary<string, object>)data, StringComparer.OrdinalIgnoreCase);
            var keyValuePair = expandoDict.FirstOrDefault();

            if (expandoDict.TryGetValue("id", out object id) && !string.IsNullOrEmpty(id?.ToString()) && Guid.Parse(id.ToString()) != Guid.Empty)
            {
                //Validate Edit
                sql = $"SELECT * FROM {tableName} WHERE [ID] = @ID";
                var item = connection.Query(sql, new { id = id }, transaction: transaction).FirstOrDefault();
                if (item == null)
                {
                    transaction.Rollback();
                    throw new HdsException(new Message(400, $"Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại."));
                }
            }
            else
            {
                //Validate Add
                var errMsg = CheckDataExistDB(connection, columns, tableName, expandoDict, transaction);
                if (!string.IsNullOrEmpty(errMsg))
                {
                    transaction.Rollback();
                    throw new HdsException(new Message(400, $"{errMsg}"));
                }
            }
        }

        public static void UpsertData(SqlConnection connection, SqlTransaction transaction, string tableName, ExpandoObject data, string userName, bool hasDefaultColumn = true, bool saveStockReport = false, string stockInOutType = "")
        {
            string errorList = string.Empty;

            var sql = $"SELECT * FROM {SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
            var columns = connection.Query<SystemOperationUpsert>(sql, new { ScreenCode = tableName }, transaction: transaction).ToList();
            var expandoDict = new Dictionary<string, object>((IDictionary<string, object>)data, StringComparer.OrdinalIgnoreCase);

            bool isUpdate = expandoDict.TryGetValue("id", out object id) && !string.IsNullOrEmpty(id?.ToString()) && Guid.Parse(id.ToString()!) != Guid.Empty;

            List<SystemOperationUpsertMapping> listMappingInsert;
            List<SystemOperationUpsertMapping> listMappingUpdate;

            //Lưu dữ liệu cho bảng chính
            if (isUpdate)
            {
                errorList += UpdateData(connection, tableName, columns, expandoDict, userName, transaction, hasDefaultColumn);
            }
            else
            {
                errorList += InsertData(connection, tableName, columns, expandoDict, string.Empty, string.Empty, userName, transaction, hasDefaultColumn);
            }

            //Update tồn kho
            if (saveStockReport)
            {
                errorList += StockUpsertInventory(connection, "StockReportInventory", expandoDict, stockInOutType, transaction, userName);
            }

            //Lưu dữ liệu cho bảng Mapping
            sql = $"SELECT * FROM {SCREENS.SystemOperationUpsertMapping} WHERE [ScreenCode] = @ScreenCode";
            var maps = connection.Query<SystemOperationUpsertMapping>(sql, new { ScreenCode = tableName }, transaction: transaction).ToList();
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
                errorList += UpsertData_MappingInsert(connection, tableName, listMappingInsert, expandoDict, userName, transaction, hasDefaultColumn);
            }

            if (listMappingUpdate.Count > 0)
            {
                errorList += UpsertData_MappingUpdate(connection, tableName, listMappingUpdate, expandoDict, userName, transaction, hasDefaultColumn);
            }

            if (!string.IsNullOrEmpty(errorList))
            {
                transaction.Rollback();
                throw new HdsException(new Message(400, errorList));
            }
        }

        public static string InsertData(SqlConnection connection, string tableName, List<SystemOperationUpsert> columns,
            IDictionary<string, object> expandoDict, string key, string value, string user, SqlTransaction transaction,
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
                var ignoreCaseExpandoDict = new Dictionary<string, object>(expandoDict, StringComparer.OrdinalIgnoreCase);

                var keyBuilder = new StringBuilder(key);
                var valueBuilder = new StringBuilder(value);

                if (hasDefaultColumn)
                {
                    keyBuilder.Append("[CreatedBy], [CreatedDateTime], [UpdatedVersionNo]");
                    valueBuilder.Append($"N'{user}', N'{DateTime.Now:yyyy-MM-dd HH:mm:ss}', '0'");
                }

                ignoreCaseExpandoDict.TryGetValue("ProductCode", out var productCode);
                string sqlProduct = "SELECT * FROM MasterItem WHERE [ProductCode] = @ProductCode";
                var product = connection.Query<MasterItem>(sqlProduct, new { ProductCode = productCode?.ToString() }, transaction: transaction).FirstOrDefault();

                const string sqlAcc = "SELECT * FROM UserAccount WHERE [UserName] = @UserName";
                var acc = connection.Query<UserAccount>(sqlAcc, new { UserName = user }, transaction: transaction).FirstOrDefault();

                var tableArr = new[] { $"{SCREENS.MasterDepartment}", $"{SCREENS.MasterFactory}", $"{SCREENS.UserGroup}", $"{SCREENS.UserAccount}" };
                if (!tableArr.Contains(tableName))
                {
                    if (acc != null && acc.UserName.ToUpper() != WebApp.USER_ADMIN.ToUpper())
                    {
                        keyBuilder.Append(", [DepartmentId], [FactoryId]");
                        valueBuilder.Append($", N'{acc.DepartmentId}', N'{acc.FactoryId}'");
                    }
                }

                Dictionary<string, object> dictParameters = new();
                var listParamInString = "";

                foreach (var column in columns.Where(a => a.ColumnCode.ToLower() != "id" && a.ColumnCode.ToLower() != "updateddescription"))
                {
                    if (!CheckExistColumnOfTable(connection, tableName, column.ColumnCode, transaction))
                    {
                        continue;
                    }

                    if (keyBuilder.ToString().Contains($"[{column.ColumnCode}]"))
                    {
                        continue;
                    }

                    if (keyBuilder.Length > 0) keyBuilder.Append(", ");
                    keyBuilder.Append($"[{column.ColumnCode}]");

                    if (valueBuilder.Length > 0) valueBuilder.Append(", ");
                    valueBuilder.Append($"@{column.ColumnCode}");

                    if (ignoreCaseExpandoDict.TryGetValue(column.ColumnCode, out var columnValue))
                    {
                        columnValue = string.IsNullOrEmpty(columnValue?.ToString()) ? column.DefaultValue : columnValue;
                        columnValue = FormatValueUpsert(columnValue, column.InputType);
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
                        columnValue = CalculateFormula(column.Formula, ignoreCaseExpandoDict, connection, transaction, tableName, Guid.Empty);
                    }
                    // Tạm
                    if (string.Equals(column.ColumnCode, "FactoryId", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(columnValue?.ToString()))
                    {
                        columnValue = product?.FactoryId;

                        expandoDict.Add("FactoryId", product?.FactoryId);
                        ignoreCaseExpandoDict.Add("FactoryId", product?.FactoryId);
                    }

                    if (string.Equals(column.ColumnCode, "DepartmentId", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(columnValue?.ToString()))
                    {
                        columnValue = product?.DepartmentId;
                        expandoDict.Add("DepartmentId", product?.DepartmentId);
                        ignoreCaseExpandoDict.Add("DepartmentId", product?.DepartmentId);
                    }

                    if (ignoreCaseExpandoDict.ContainsKey(column.ColumnCode) && string.IsNullOrEmpty(columnValue?.ToString()))
                    {
                        columnValue = ignoreCaseExpandoDict.GetValueOrDefault(column.ColumnCode);
                        columnValue = string.IsNullOrEmpty(columnValue?.ToString()) ? column.DefaultValue : columnValue;
                    }

                    parameters.Add($"@{column.ColumnCode}", columnValue);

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
                            valueStr = string.IsNullOrEmpty(columnValue?.ToString()) ? null : columnValue?.ToString();
                            break;
                    }

                    listParamInString += $"DECLARE @{column.ColumnCode} {sqlType} = {valueStr} {Environment.NewLine}";
                    dictParameters.Add($"@{column.ColumnCode}", valueStr);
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

        public static string UpdateData(SqlConnection connection, string tableName, List<SystemOperationUpsert> columns,
            IDictionary<string, object> expandoDict, string user, SqlTransaction transaction,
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
                var ignoreCaseExpandoDict = new Dictionary<string, object>(expandoDict, StringComparer.OrdinalIgnoreCase);

                ignoreCaseExpandoDict.TryGetValue("Id", out var idObject);
                Guid.TryParse(idObject?.ToString(), out var Id);

                sql = $"SELECT * FROM {tableName} WHERE Id = '{Id}'";
                var data = connection
                    .Query<dynamic>(sql, new { ScreenCode = tableName }, transaction: transaction)
                    .ToList();
                var dictData = (IDictionary<string, object>)data[0];

                foreach (var column in columns.Where(a => a.ModalEdit == true && a.ColumnCode.ToLower() != "id"))
                {
                    if (ignoreCaseExpandoDict.ContainsKey(column.ColumnCode)) { continue; }

                    dictData.TryGetValue(column.ColumnCode, out var value);
                    expandoDict.Add(column.ColumnCode, value);
                    ignoreCaseExpandoDict.Add(column.ColumnCode, value);
                }

                var contentUpdateBuilder = new StringBuilder();
                var conditionUpdateBuilder = new StringBuilder();
                if (hasDefaultColumn)
                {
                    contentUpdateBuilder.Append($"[UpdatedBy] = N'{user}', [UpdatedDateTime] = '{DateTime.Now:yyyy-MM-dd HH:mm:ss}'");
                }

                Dictionary<string, object> dictParameters = new();
                var listParamInString = "";

                var updateColumns = columns.Where(a => a.ModalEdit == true || !string.IsNullOrEmpty(a.Formula) || a.ColumnCode.ToLower() == "id");
                foreach (var column in columns.Where(a => a.ModalEdit == true || !string.IsNullOrEmpty(a.Formula) || a.ColumnCode.ToLower() == "id"))
                {
                    ignoreCaseExpandoDict.TryGetValue(column.ColumnCode, out var columnValue);

                    if (column.ColumnCode.ToLower() == "id")
                    {
                        conditionUpdateBuilder.Append($"[{column.ColumnCode}] = @{column.ColumnCode}");
                        parameters.Add($"@{column.ColumnCode}", columnValue);
                    }
                    else if (column.ColumnCode.ToLower() == "updateddescription")
                    {
                        contentUpdateBuilder.Append($", [{column.ColumnCode}]=ISNULL([{column.ColumnCode}], '')+@{column.ColumnCode}");

                        var value = $"{DateTime.Now.FormatDate(DateFormat.Datetime)} - {user}: {columnValue} <br />";
                        parameters.Add($"@{column.ColumnCode}", value);
                    }
                    else if (column.ColumnCode.ToLower() == "passwordnew")
                    {
                        if (ignoreCaseExpandoDict.TryGetValue("PasswordNew", out var passwordValue))
                        {
                            if (string.IsNullOrEmpty(passwordValue?.ToString())) continue;

                            HashPassword hash = HD_CoreHelper.EncryptedPassword(passwordValue.ToString(), string.Empty);
                            contentUpdateBuilder.Append(", [Password] = @Password, [Spice] = @Spice");
                            parameters.Add("@Password", hash.Password);
                            parameters.Add("@Spice", hash.Spice);
                        }
                        continue; // Skip adding PasswordNew to parameters separately
                    }
                    else if (column.ColumnCode.ToLower() == "passwordconfirm")
                    {
                        continue; // Skip PasswordConfirm field
                    }
                    else
                    {
                        //if (contentUpdateBuilder.Length > 0) contentUpdateBuilder.Append(", ");

                        //contentUpdateBuilder.Append($"[{column.ColumnCode}]=@{column.ColumnCode}");
                        //switch (column.UpdateAction)
                        //{
                        //    case WebApi.UpdateActionType.Accumulation:
                        //        contentUpdateBuilder.Append($"[{column.ColumnCode}]=[{column.ColumnCode}]+@{column.ColumnCode}");
                        //        break;
                        //    default:
                        //        contentUpdateBuilder.Append($"[{column.ColumnCode}]=@{column.ColumnCode}");
                        //        break;
                        //}

                        if (columnValue == null && string.IsNullOrEmpty(column.Formula)) continue; // Nếu giá trị là null thì bỏ qua cột này

                        columnValue = string.IsNullOrEmpty(columnValue?.ToString()) ? column.DefaultValue : columnValue;
                        columnValue = FormatValueUpsert(columnValue, column.InputType);
                        if (column.ColumnCode.ToLower() == "updateddescription")
                        {
                            columnValue = $"{DateTime.Now.FormatDate(DateFormat.Datetime)} - {user}: {columnValue} <br />";
                            parameters.Add($"@{column.ColumnCode}", columnValue);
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
                            columnValue = CalculateFormula(column.Formula, ignoreCaseExpandoDict, connection, transaction, tableName, Id);
                        }


                        if (contentUpdateBuilder.Length > 0) contentUpdateBuilder.Append(", ");

                        contentUpdateBuilder.Append($"[{column.ColumnCode}]=@{column.ColumnCode}");
                        //switch (column.UpdateAction)
                        //{
                        //    case UpdateActionType.Accumulation:
                        //        contentUpdateBuilder.Append($"[{column.ColumnCode}]=[{column.ColumnCode}]+@{column.ColumnCode}");
                        //        break;
                        //    default:
                        //        contentUpdateBuilder.Append($"[{column.ColumnCode}]=@{column.ColumnCode}");
                        //        break;
                        //}

                        if (!ignoreCaseExpandoDict.ContainsKey(column.ColumnCode))
                        {
                            expandoDict.Add(column.ColumnCode, columnValue);
                            ignoreCaseExpandoDict.Add(column.ColumnCode, columnValue);
                        }

                        parameters.Add($"@{column.ColumnCode}", columnValue);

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
                                valueStr = columnValue?.ToString() ?? string.Empty;
                                break;

                            case "int":
                                sqlType = "int";
                                valueStr = columnValue?.ToString() ?? string.Empty;
                                break;
                        }

                        listParamInString += $"DECLARE @{column.ColumnCode} {sqlType} = {valueStr} {Environment.NewLine}";
                        dictParameters.Add($"@{column.ColumnCode}", columnValue);
                    }

                }

                sql = $"UPDATE {tableName} SET {contentUpdateBuilder} WHERE {conditionUpdateBuilder}";

                connection.Execute(sql, parameters, transaction: transaction);

                return string.Empty;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static string UpsertData_MappingInsertExecute(SqlConnection connection, string tableName, string tableMapping, List<SystemOperationUpsertMappingItem> columns,
            IDictionary<string, object> expandoDict, string key, string value, string user, SqlTransaction transaction,
            bool hasDefaultColumn = true)
        {
            try
            {
                string sql;
                if (columns == null)
                {
                    sql = $"SELECT * FROM {SCREENS.SystemOperationUpsertMappingItem} WHERE [ScreenCode] = @ScreenCode AND [TableMapping] = @TableMapping";
                    columns = connection
                        .Query<SystemOperationUpsertMappingItem>(sql, new { ScreenCode = tableName, TableMapping = tableMapping }, transaction: transaction)
                        .ToList();
                }

                var parameters = new DynamicParameters();
                var ignoreCaseExpandoDict = new Dictionary<string, object>(expandoDict, StringComparer.OrdinalIgnoreCase);

                var keyBuilder = new StringBuilder(key);
                var valueBuilder = new StringBuilder(value);

                if (hasDefaultColumn)
                {
                    keyBuilder.Append("[CreatedBy], [CreatedDateTime], [UpdatedVersionNo]");
                    valueBuilder.Append($"N'{user}', N'{DateTime.Now:yyyy-MM-dd HH:mm:ss}', '0'");
                }

                expandoDict.TryGetValue("ProductCode", out var productCode);
                string sqlProduct = "SELECT * FROM MasterItem WHERE [ProductCode] = @ProductCode";
                var product = connection.Query<MasterItem>(sqlProduct, new { ProductCode = productCode?.ToString() }, transaction: transaction).FirstOrDefault();

                const string sqlAcc = "SELECT * FROM UserAccount WHERE [UserName] = @UserName";
                var acc = connection.Query<UserAccount>(sqlAcc, new { UserName = user }, transaction: transaction).FirstOrDefault();

                var tableArr = new[] { $"{SCREENS.MasterDepartment}", $"{SCREENS.MasterFactory}", $"{SCREENS.UserGroup}", $"{SCREENS.UserAccount}" };
                if (!tableArr.Contains(tableName))
                {
                    if (acc != null && acc.UserName.ToUpper() != WebApp.USER_ADMIN.ToUpper())
                    {
                        keyBuilder.Append(", [DepartmentId], [FactoryId]");
                        valueBuilder.Append($", N'{acc.DepartmentId}', N'{acc.FactoryId}'");
                    }
                }

                //Dictionary<string, object> dictParameters = new();
                //var listParamInString = "";

                foreach (var column in columns.Where(a => a.ColumnMapping.ToLower() != "id" && a.ColumnMapping.ToLower() != "updateddescription"))
                {
                    if (ignoreCaseExpandoDict.TryGetValue(column.ColumnMapping, out var columnValue))
                    {
                        //columnValue = string.IsNullOrEmpty(columnValue?.ToString()) ? column.DefaultValue : columnValue;
                        columnValue = FormatValueUpsert(columnValue, column.InputType);
                        //if (!string.IsNullOrEmpty(column.ForeignKeyDictionary))
                        //{
                        //    var itemDict = GetDictionaryByConditions(connection, column.ForeignKeyDictionary,
                        //        column.ForeignKeyCode, columnValue, transaction);
                        //    if (itemDict != null)
                        //    {
                        //        columnValue = itemDict.DictionaryItemKey;
                        //    }
                        //}
                    }
                    else
                    {
                        columnValue = FormatValueUpsert(column.DefaultValue, column.InputType);
                    }

                    if (ignoreCaseExpandoDict.ContainsKey(column.ColumnMapping))
                    {
                        columnValue = ignoreCaseExpandoDict.GetValueOrDefault(column.ColumnMapping);
                    }

                    if (!string.IsNullOrEmpty(column.Formula))
                    {
                        columnValue = CalculateFormula(column.Formula, ignoreCaseExpandoDict, connection, transaction, tableName, Guid.Empty);
                    }
                    //Tạm
                    if (string.Equals(column.ColumnMapping, "FactoryId", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(columnValue?.ToString()))
                    {
                        columnValue = product?.FactoryId;
                    }

                    if (string.Equals(column.ColumnMapping, "DepartmentId", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(columnValue?.ToString()))
                    {
                        columnValue = product?.DepartmentId;
                    }

                    if (string.IsNullOrEmpty(columnValue?.ToString())) { continue; }

                    if (!ignoreCaseExpandoDict.ContainsKey(column.ColumnUpsert))
                    {
                        expandoDict.Add(column.ColumnUpsert, columnValue);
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

        public static string UpsertData_MappingUpdateExecute(SqlConnection connection, string tableName, string tableMapping, List<SystemOperationUpsertMappingItem> columnMaps,
            IDictionary<string, object> expandoDict, string user, SqlTransaction transaction,
            bool hasDefaultColumn = true)
        {
            try
            {
                string sql;
                if (columnMaps == null)
                {
                    sql = $"SELECT * FROM {SCREENS.SystemOperationUpsertMappingItem} WHERE [ScreenCode] = @ScreenCode AND [TableMapping] = @TableMapping";
                    columnMaps = connection
                        .Query<SystemOperationUpsertMappingItem>(sql, new { ScreenCode = tableName, TableMapping = tableMapping }, transaction: transaction)
                        .ToList();
                }

                var parameters = new DynamicParameters();
                var ignoreCaseExpandoDict = new Dictionary<string, object>(expandoDict, StringComparer.OrdinalIgnoreCase);
                //ignoreCaseExpandoDict.TryGetValue("Status", out object status);
                //var statusArr = new[] { $"{PurchasingStatus.NhapTruocQA}", $"{ProduceInStatus.NhapTruocQA}" };
                //if (status != null && statusArr.Contains(status))
                //{
                //    return string.Empty;
                //}

                ignoreCaseExpandoDict.TryGetValue("Id", out var idObject);
                Guid.TryParse(idObject?.ToString(), out var Id);


                expandoDict.TryGetValue("ProductCode", out var productCode);
                string sqlProduct = "SELECT * FROM MasterItem WHERE [ProductCode] = @ProductCode";
                var product = connection.Query<MasterItem>(sqlProduct, new { ProductCode = productCode?.ToString() }, transaction: transaction).FirstOrDefault();

                const string sqlAcc = "SELECT * FROM UserAccount WHERE [UserName] = @UserName";
                var acc = connection.Query<UserAccount>(sqlAcc, new { UserName = user }, transaction: transaction).FirstOrDefault();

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

                    paramConditions.TryAdd(column.ColumnMapping, ignoreCaseExpandoDict.GetValueOrDefault(column.ColumnMapping).ToString());
                }

                sql = $"SELECT * FROM {tableMapping} {condition}";
                var data = connection
                    .Query<dynamic>(sql, (object)paramConditions, transaction: transaction)
                    .ToList();
                var dictData = (IDictionary<string, object>)data[0];

                foreach (var column in columnMaps)
                {
                    if (ignoreCaseExpandoDict.ContainsKey(column.ColumnMapping)) { continue; }

                    dictData.TryGetValue(column.ColumnMapping, out var value);
                    expandoDict.Add(column.ColumnMapping, value);
                    ignoreCaseExpandoDict.Add(column.ColumnMapping, value);
                }

                var contentUpdateBuilder = new StringBuilder();
                var conditionUpdateBuilder = new StringBuilder();
                if (hasDefaultColumn)
                {
                    contentUpdateBuilder.Append($"[UpdatedBy] = N'{user}', [UpdatedDateTime] = '{DateTime.Now:yyyy-MM-dd HH:mm:ss}'");
                }

                var tableArr = new[] { $"{SCREENS.MasterDepartment}", $"{SCREENS.MasterFactory}", $"{SCREENS.UserGroup}", $"{SCREENS.UserAccount}" };
                if (!tableArr.Contains(tableName))
                {
                    if (acc != null && acc.UserName.ToUpper() != WebApp.USER_ADMIN.ToUpper())
                    {
                        contentUpdateBuilder.Append($", [DepartmentId] = @DepartmentId");
                        contentUpdateBuilder.Append($", [FactoryId] = @FactoryId");
                        parameters.Add($"@DepartmentId", acc.DepartmentId);
                        parameters.Add($"@FactoryId", acc.FactoryId);
                    }
                }

                Dictionary<string, object> dictParameters = new();
                var listParamInString = "";

                foreach (var column in columnMaps)
                {
                    ignoreCaseExpandoDict.TryGetValue(column.ColumnMapping, out var columnValue);

                    if (!string.IsNullOrEmpty(column.Formula))
                    {
                        columnValue = CalculateFormula(column.Formula, ignoreCaseExpandoDict, connection, transaction, tableName, Id);
                    }

                    columnValue = FormatValueUpsert(columnValue, column.InputType);

                    if (column.ColumnMapping == "Status")
                    {
                        if (column.TableMapping == "PurchaseOrder" && expandoDict.ContainsKey("QuantityRemain"))
                        {
                            expandoDict.TryGetValue("QuantityRemain", out object objData);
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
                        else if (column.TableMapping == "ProduceInstruction" && expandoDict.ContainsKey("QuantityRemaining"))
                        {
                            expandoDict.TryGetValue("QuantityRemaining", out object objData);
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
                        else if (column.TableMapping == "SaleOrder" && expandoDict.ContainsKey("QuantityRemain"))
                        {
                            expandoDict.TryGetValue("QuantityRemain", out object objData);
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

                    if (columnValue == null && string.IsNullOrEmpty(column.Formula)) continue; // Nếu giá trị là null thì bỏ qua cột này

                    if (contentUpdateBuilder.ToString().Contains($"[{column.ColumnMapping}]"))
                    {
                        continue;
                    }

                    if (contentUpdateBuilder.Length > 0) contentUpdateBuilder.Append(", ");

                    //contentUpdateBuilder.Append($"[{column.ColumnMapping}]=@{column.ColumnMapping}");
                    switch (column.MappingTypeException)
                    {
                        case UpdateActionType.Accumulation:
                            contentUpdateBuilder.Append($"[{column.ColumnMapping}]=ISNULL([{column.ColumnMapping}], 0)+@{column.ColumnMapping}");
                            break;
                        default:
                            contentUpdateBuilder.Append($"[{column.ColumnMapping}]=@{column.ColumnMapping}");
                            break;
                    }

                    parameters.Add($"@{column.ColumnMapping}", columnValue);

                    if (column.ColumnUpsert.ToLower() == "updateddescription")
                    {
                        columnValue = $"{DateTime.Now.FormatDate(DateFormat.Datetime)} - {user}: {columnValue} <br />";
                        parameters.Add($"@{column.ColumnUpsert}", columnValue);
                    }

                    //if (!string.IsNullOrEmpty(column.ForeignKeyDictionary))
                    //{
                    //    var itemDict = GetDictionaryByConditions(connection, column.ForeignKeyDictionary,
                    //        column.ForeignKeyCode, columnValue, transaction);
                    //    if (itemDict != null)
                    //    {
                    //        columnValue = itemDict.DictionaryItemKey;
                    //    }
                    //}

                    //switch (column.UpdateAction)
                    //{
                    //    case UpdateActionType.Accumulation:
                    //        contentUpdateBuilder.Append($"[{column.ColumnCode}]=[{column.ColumnCode}]+@{column.ColumnCode}");
                    //        break;
                    //    default:
                    //        contentUpdateBuilder.Append($"[{column.ColumnCode}]=@{column.ColumnCode}");
                    //        break;
                    //}

                    //if (!ignoreCaseExpandoDict.ContainsKey(column.ColumnMapping))
                    //{
                    //    expandoDict.Add(column.ColumnMapping, columnValue);
                    //    ignoreCaseExpandoDict.Add(column.ColumnMapping, columnValue);
                    //}


                    //Xử lý lưu danh sách param thành dictionary & phát sinh dạng DECLARE @paramName sqlType = value
                    //var sqlType = string.Empty;
                    //var valueStr = string.Empty;
                    //switch (column.DataType)
                    //{
                    //    case "nvarchar":
                    //        sqlType = $"NVARCHAR({column.ColumnLimit})";
                    //        valueStr = $"N'{columnValue}'";
                    //        break;
                    //    case "decimal":
                    //        sqlType = $"decimal({column.ColumnLimit})";
                    //        valueStr = columnValue?.ToString() ?? string.Empty;
                    //        break;

                    //    case "int":
                    //        sqlType = "int";
                    //        valueStr = columnValue?.ToString() ?? string.Empty;
                    //        break;
                    //}

                    //listParamInString += $"DECLARE @{column.ColumnCode} {sqlType} = {valueStr} {Environment.NewLine}";
                    //dictParameters.Add($"@{column.ColumnCode}", columnValue);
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

        private static string UpsertData_MappingInsert(SqlConnection connection, string tableName, List<SystemOperationUpsertMapping> maps, Dictionary<string, object> expandoDict, string userName, SqlTransaction transaction, bool hasDefaultColumn = true)
        {
            var errorList = string.Empty;

            var sql = string.Empty;
            if (maps == null)
            {
                sql = $"SELECT * FROM {SCREENS.SystemOperationUpsertMapping} WHERE [ScreenCode] = @ScreenCode AND [MappingType]=N'Insert'";
                maps = connection.Query<SystemOperationUpsertMapping>(sql, new { ScreenCode = tableName }, transaction: transaction).ToList();
            }

            if (maps != null && maps.Count > 0)
            {
                foreach (var map in maps)
                {
                    //sql = $"SELECT * FROM {SCREENS.SystemOperationUpsertMappingItem} WHERE [ScreenCode] = @ScreenCode";
                    //var columns = connection.Query<SystemOperationUpsertMappingItem>(sql, new { ScreenCode = map.TableMapping }, transaction: transaction).ToList();

                    if (!string.IsNullOrEmpty(map.TableData?.ToString()))
                    {
                        List<dynamic> lstdata = GetListDataByConditions(connection, map.TableData, expandoDict, transaction, query: map.QueryData, condition: map.ConditionData, user: userName);
                        if (lstdata == null) { lstdata = new List<dynamic> { }; }
                        if (lstdata.Count == 0) { lstdata.Add(null); }

                        foreach (var item in lstdata)
                        {
                            sql = $"SELECT * FROM {SCREENS.SystemOperationUpsertMappingItem} WHERE [ScreenCode] = @ScreenCode AND [TableMapping] = @TableMapping";
                            var mapItems = connection.Query<SystemOperationUpsertMappingItem>(sql, new { ScreenCode = tableName, map.TableMapping }, transaction: transaction).ToList();
                            if (mapItems != null && mapItems.Count > 0)
                            {
                                dynamic newObj = new ExpandoObject();
                                foreach (var mapItem in mapItems)
                                {
                                    //var mapItem = mapItems.FirstOrDefault(a => a.ColumnMapping == column.ColumnMapping);
                                    if (expandoDict.TryGetValue(mapItem.ColumnUpsert, out object columnValue))
                                    {
                                        columnValue = FormatValueUpsert(columnValue, mapItem.InputType);
                                    }
                                    ((IDictionary<string, object>)newObj)[mapItem.ColumnMapping] = columnValue;
                                }

                                if (map.TableMapping == SCREENS.ProduceIn)
                                {
                                    ((IDictionary<string, object>)newObj)["ProcessCode"] = item?.ProcessCode;
                                }

                                errorList += UpsertData_MappingInsertExecute(connection, tableName, map.TableMapping, null, newObj, string.Empty, string.Empty, userName, transaction);
                            }
                        }
                    }
                    else
                    {
                        sql = $"SELECT * FROM {SCREENS.SystemOperationUpsertMappingItem} WHERE [ScreenCode] = @ScreenCode AND [TableMapping] = @TableMapping";
                        var mapItems = connection.Query<SystemOperationUpsertMappingItem>(sql, new { ScreenCode = tableName, map.TableMapping }, transaction: transaction).ToList();
                        if (mapItems != null && mapItems.Count > 0)
                        {
                            dynamic expandoObjectIgnoreCase = (IDictionary<string, object>)expandoDict;
                            dynamic newObj = new ExpandoObject();
                            foreach (var mapItem in mapItems)
                            {
                                //var column = columns.FirstOrDefault(a => a.ColumnCode.ToUpper() == mapItem.ColumnUpsert);
                                if (expandoObjectIgnoreCase.TryGetValue(mapItem.ColumnUpsert, out object columnValue))
                                {
                                    columnValue = FormatValueUpsert(columnValue, mapItem.InputType);
                                }

                                ((IDictionary<string, object>)newObj)[mapItem.ColumnMapping] = columnValue;
                            }

                            errorList += UpsertData_MappingInsertExecute(connection, tableName, map.TableMapping, null, newObj, string.Empty, string.Empty, userName, transaction, hasDefaultColumn: hasDefaultColumn);
                        }
                    }
                }
            }

            return errorList;
        }

        private static string UpsertData_MappingUpdate(SqlConnection connection, string tableName, List<SystemOperationUpsertMapping> maps, Dictionary<string, object> expandoDict, string userName, SqlTransaction transaction, bool hasDefaultColumn = true)
        {
            var errorList = string.Empty;

            var sql = string.Empty;
            if (maps == null)
            {
                sql = $"SELECT * FROM {SCREENS.SystemOperationUpsertMapping} WHERE [ScreenCode] = @ScreenCode";
                maps = connection.Query<SystemOperationUpsertMapping>(sql, new { ScreenCode = tableName }, transaction: transaction).ToList();
            }

            if (maps != null && maps.Count > 0)
            {
                foreach (var map in maps)
                {
                    sql = $"SELECT * FROM {SCREENS.SystemOperationUpsertMappingItem} WHERE [ScreenCode] = @ScreenCode AND [TableMapping] = @TableMapping";
                    var mapItems = connection.Query<SystemOperationUpsertMappingItem>(sql, new { ScreenCode = tableName, map.TableMapping }, transaction: transaction).ToList();
                    if (mapItems == null || mapItems.Count == 0) { continue; }

                    dynamic objKey = new ExpandoObject();
                    var datas = GetListDataByConditions(connection, map.TableMapping, expandoDict, transaction, condition: map.ConditionMapping, user: userName);
                    if (datas == null || datas.Count == 0) { continue; }

                    foreach (var obj in datas)
                    {
                        foreach (var mapItem in mapItems)
                        {
                            if (expandoDict.TryGetValue(mapItem.ColumnUpsert, out object columnValue))
                            {
                                columnValue = FormatValueUpsert(columnValue, mapItem.InputType);
                            }

                            ((IDictionary<string, object>)obj)[mapItem.ColumnMapping] = columnValue;
                        }
                        errorList += UpsertData_MappingUpdateExecute(connection, tableName, map.TableMapping, null, obj, userName, transaction, hasDefaultColumn: hasDefaultColumn);
                    }

                    //if (datas != null && datas.Count > 0)
                    //{
                    //    foreach (var obj in datas)
                    //    {
                    //        foreach (var mapItem in mapItems)
                    //        {
                    //            if (expandoDict.TryGetValue(mapItem.ColumnUpsert, out object columnValue))
                    //            {
                    //                columnValue = FormatValueUpsert(columnValue);
                    //            }

                    //            ((IDictionary<string, object>)obj)[mapItem.ColumnMapping] = columnValue;
                    //        }
                    //        errorList += UpsertData_MappingUpdateExecute(connection, tableName, map.TableMapping, null, obj, userName, transaction, hasDefaultColumn: hasDefaultColumn);
                    //    }
                    //}
                    //else
                    //{
                    //    dynamic newObj = new ExpandoObject();
                    //    foreach (var mapItem in mapItems)
                    //    {
                    //        if (expandoDict.TryGetValue(mapItem.ColumnUpsert, out object columnValue))
                    //        {
                    //            columnValue = FormatValueUpsert(columnValue);
                    //        }

                    //        ((IDictionary<string, object>)newObj)[mapItem.ColumnMapping] = columnValue;
                    //    }

                    //    errorList += UpsertData_MappingInsertExecute(connection, tableName, map.TableMapping, null, newObj, string.Empty, string.Empty, userName, transaction, hasDefaultColumn: hasDefaultColumn);
                    //}
                }
            }
            return errorList;
        }

        //public static void UpsertDataDetail(SqlConnection connection, SqlTransaction transaction, string tableName, ExpandoObject data, string userName, bool hasDefaultColumn = true, string stockInOutType = "", bool saveStockReport = true)
        //{
        //    string errorList = string.Empty;

        //    var sql = $"SELECT * FROM {SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
        //    var columns = connection.Query<SystemOperationUpsert>(sql, new { ScreenCode = tableName }, transaction: transaction).ToList();

        //    var expandoDict = new Dictionary<string, object>((IDictionary<string, object>)data, StringComparer.OrdinalIgnoreCase);

        //    //Edit
        //    errorList += UpdateData(connection, tableName, columns, expandoDict, userName, transaction, hasDefaultColumn);
        //    if (!string.IsNullOrEmpty(errorList))
        //    {
        //        transaction.Rollback();
        //        throw new HdsException(new Message(400, errorList));
        //    }

        //    //Add detail và update chỉ thị
        //    sql = $"SELECT * FROM {SCREENS.SystemOperationUpsertMapping} WHERE [ScreenCode] = @ScreenCode";
        //    var maps = connection.Query<SystemOperationUpsertMapping>(sql, new { ScreenCode = tableName }, transaction: transaction).ToList();
        //    if (maps != null && maps.Count > 0)
        //    {
        //        for (int i = 0; i < maps.Count; i++)
        //        {
        //            if (maps[i].MappingType == "Insert")
        //            {
        //                List<SystemOperationUpsertMapping> listMapping = new();
        //                listMapping.Add(maps[i]);

        //                errorList += UpsertData_MappingInsert(connection, tableName, listMapping, expandoDict, userName, transaction, hasDefaultColumn);
        //            }
        //            else
        //            {
        //                List<SystemOperationUpsertMapping> listMapping = new();
        //                listMapping.Add(maps[i]);

        //                errorList += UpsertData_MappingUpdate(connection, tableName, listMapping, expandoDict, userName, transaction, hasDefaultColumn);
        //            }
        //        }
        //    }

        //    if (saveStockReport)
        //    {
        //        //Update tồn kho
        //        errorList += StockUpsertInventory(connection, "StockReportInventory", expandoDict, stockInOutType, transaction, userName);
        //    }

        //    if (!string.IsNullOrEmpty(errorList))
        //    {
        //        transaction.Rollback();
        //        throw new HdsException(new Message(400, errorList));
        //    }
        //}

        #endregion
    }
}