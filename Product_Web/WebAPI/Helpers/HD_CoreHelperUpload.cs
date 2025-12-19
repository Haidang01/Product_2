using Dapper;
using HD_ExcelHelper;
using HD_Helpers;
using HD_Helpers.Models;
using Libs.Constants;
using Libs.Models.Login;
using Libs.Models.SystemUploadConfig;
using Microsoft.CodeAnalysis;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using WebAPI.DataAccess;
using WebAPI.Exceptions;
using static Libs.Constants.WebApi;

namespace WebAPI.Helpers
{
    public partial class HD_CoreHelper
    {
        #region Upload

        public static string CollectDataFromFileUpload(SqlConnection connection, string tableName, string base64String,
            SqlTransaction transaction, out List<SystemOperationUpsert> columns, out List<ExpandoObject> listData,
            out int rowIndex)
        {
            var errorList = string.Empty;
            SystemUploadConfigDto uploadConfig = new SystemUploadConfigDto()
            {
                ScreenCode = tableName,
                Base64String = base64String,
            };

            var sql = $"SELECT * FROM {SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
            columns = connection.Query<SystemOperationUpsert>(sql, new { ScreenCode = tableName }, transaction: transaction).ToList();

            var excelResponse = GetDataUploadFromExcel(connection, columns, uploadConfig, transaction, out int rowHeaderIndex);
            errorList += excelResponse.ErrorContent;
            listData = JsonConvert.DeserializeObject<List<ExpandoObject>>(JsonConvert.SerializeObject(excelResponse.ListData));


            //byte[] buffer = Convert.FromBase64String(base64String);
            //using (MemoryStream newStream = new MemoryStream(buffer))
            //{
            //    using ExcelPackage excelPackage = new ExcelPackage(newStream);
            //    ExcelWorksheet excelWorksheet = excelPackage.Workbook.Worksheets[0];


            //    foreach (dynamic data in listData)
            //    {
            //        string headerFactory = excelWorksheet.GetValue<string>(1, 1);
            //        string headerDeparmnent = excelWorksheet.GetValue<string>(2, 1);
            //        if (headerFactory == "Nhà máy:")
            //        {
            //            data.FactoryCode = excelWorksheet.GetValue<string>(1, 2);
            //        }

            //        if (headerDeparmnent == "Bộ phận:")
            //        {
            //            data.DepartmentCode = excelWorksheet.GetValue<string>(2, 2);
            //        }
            //    }
            //}

            rowIndex = rowHeaderIndex;

            return errorList;
        }

        public static string ValidateUpload(SqlConnection connection, string tableName, SqlTransaction transaction, List<SystemOperationUpsert> columns, List<ExpandoObject> listData,
            int rowIndex)
        {
            var errorList = CheckValidateData(connection, columns, tableName, listData, rowIndex, transaction);
            if (!string.IsNullOrEmpty(errorList))
            {
                transaction.Rollback();
                throw new HdsException(new Message(422, errorList));
            }

            return errorList;
        }

        public static string ValidateUpload(SqlConnection connection, string tableName, string base64String,
            SqlTransaction transaction, out List<SystemOperationUpsert> columns, out List<ExpandoObject> listData,
            out int rowIndex)
        {
            var errorList = string.Empty;
            
            errorList = CollectDataFromFileUpload(connection, tableName, base64String, transaction, out columns, out listData, out rowIndex);

            var errorValidate = CheckValidateData(connection, columns, tableName, listData, rowIndex, transaction);
            if (!string.IsNullOrEmpty(errorValidate))
            {
                errorList += errorValidate;
            }

            if (!string.IsNullOrEmpty(errorList))
            {
                transaction.Rollback();
                throw new HdsException(new Message(400, errorList));
            }

            return errorList;
        }

        private static DataResponseDto GetDataUploadFromExcel(SqlConnection connection,
            List<SystemOperationUpsert> columns, SystemUploadConfigDto model, SqlTransaction transaction,
            out int rowHeaderIndex)
        {
            var sql = $"SELECT * FROM {SCREENS.SystemScreen} WHERE [ScreenCode] = @ScreenCode";
            var systemScreen = connection
                .Query<SystemScreen>(sql, new { ScreenCode = model.ScreenCode }, transaction: transaction)
                .FirstOrDefault();
            rowHeaderIndex = systemScreen?.UploadRowHeaderIndex ?? 1;

            var columnMaps = new ColumnMapDto();
            sql = $"SELECT * FROM {SCREENS.SystemOperationUpload} WHERE [ScreenCode] = @ScreenCode";
            var systemOperationUploadExternColumn = connection
                .Query<SystemOperationUpload>(sql, new { ScreenCode = model.ScreenCode }, transaction: transaction).ToList();
            foreach (var externColumn in systemOperationUploadExternColumn)
            {
                var column = columns.FirstOrDefault(c => c.ScreenCode == externColumn.ScreenCode && c.ColumnCode == externColumn.ColumnCode);
                switch (column.InputType)
                {
                    case "number":
                        columnMaps.AddColumn(header: externColumn.ColumnHeader, name: externColumn.ColumnCode, dataType: EnumList.DataType.Decimal, allowNull: column?.AllowNull ?? false);
                        break;
                    case "date":
                        columnMaps.AddColumn(header: externColumn.ColumnHeader, name: externColumn.ColumnCode, dataType: EnumList.DataType.DateTime, allowNull: column?.AllowNull ?? false);
                        break;
                    default:
                        columnMaps.AddColumn(header: externColumn.ColumnHeader, name: externColumn.ColumnCode, dataType: EnumList.DataType.String, allowNull: column?.AllowNull ?? false);
                        break;
                }
            }

            var excelResponse = ExcelHelper.GetDataFromExcel(base64String: model.Base64String,
                cultureInfo: WebApp.SYSTEM_CULTURE_INFO, columnMaps: columnMaps, worksheetName: "",
                headerRowIndex: rowHeaderIndex);

            return excelResponse;
        }

        private static string CheckValidateData(SqlConnection connection, List<SystemOperationUpsert> columns,
            string tableName, List<ExpandoObject> listData, int rowIndex, SqlTransaction transaction)
        {
            string errorList = string.Empty;

            List<string> listGroupCodeDuplicate = new();

            foreach (ExpandoObject data in listData)
            {
                rowIndex++;
                string errorItem = string.Empty;
                var expandoDict = new Dictionary<string, object>((IDictionary<string, object>)data, StringComparer.OrdinalIgnoreCase);
                var colUniqueKeys = columns.Where(a => a.UniqueKey == true).ToList();

                //Kiểm tra trùng trong file upload
                if (colUniqueKeys.Count > 0)
                {
                    var checkDuplicate = listData.Count(item =>
                    {
                        return colUniqueKeys.All(key =>
                        {
                            if (((IDictionary<string, object>)item).TryGetValue(key.ColumnCode, out object value))
                            {
                                return value.Equals(expandoDict[key.ColumnCode]);
                            }
                            return false;
                        });
                    });
                    if (checkDuplicate >= 2)
                    {
                        var dataExists = string.Empty;
                        var msgExist = string.Empty;
                        foreach (var key in colUniqueKeys)
                        {
                            dataExists += string.IsNullOrEmpty(dataExists) ? expandoDict[key.ColumnCode].ToString() : $";{expandoDict[key.ColumnCode].ToString()}";
                            msgExist += string.IsNullOrEmpty(msgExist) ? $"{key.ColumnName} '{expandoDict[key.ColumnCode]}'" : $", {key.ColumnName} '{expandoDict[key.ColumnCode]}'";
                        }

                        if (!listGroupCodeDuplicate.Contains(dataExists))
                        {
                            errorItem += $"Có {checkDuplicate} dòng dữ liệu bị trùng {msgExist} trong file upload! ";
                            listGroupCodeDuplicate.Add(dataExists);
                        }
                    }
                }

                //Kiểm tra khóa ngoại
                var xc = columns.Where(a => !string.IsNullOrEmpty(a.ForeignKeyTable)).ToList();
                foreach (var forekey in columns.Where(a => !string.IsNullOrEmpty(a.ForeignKeyTable)).ToList())
                {
                    if (!string.IsNullOrEmpty(forekey.ForeignKeyDictionary))
                    {
                        expandoDict.TryGetValue(forekey.ColumnCode, out var valueForeKey);
                        if (valueForeKey != null)
                        {
                            errorItem += CheckExistDictionary(connection, forekey.ForeignKeyDictionary,
                                "DictionaryItemValue", valueForeKey, transaction);
                        }
                    }
                    else
                    {
                        expandoDict.TryGetValue(forekey.ForeignKeyCode, out var valueForeKey);
                        if (string.IsNullOrEmpty(valueForeKey?.ToString()))
                        {
                            expandoDict.TryGetValue(forekey.ColumnCode, out valueForeKey);
                        }
                        if (valueForeKey != null)
                        {
                            errorItem += CheckExistData(connection, forekey.ForeignKeyTable, forekey.ForeignKeyCode,
                            valueForeKey, "F", transaction);
                        }
                    }
                }

                //Kiểm tra trùng trên hệ thống
                var errMsg = CheckDataExistDB(connection, columns, tableName, expandoDict, transaction);
                if (!string.IsNullOrEmpty(errMsg))
                {
                    errorItem += $"{errMsg}";
                }

                //Kiểm tra định dạng dữ liệu
                if (expandoDict.TryGetValue("Email", out var email))
                {
                    var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
                    if (!string.IsNullOrEmpty(email.ToString()) && regex.IsMatch(email.ToString()) == false)
                        errorItem += $"Địa chỉ email '{email}' không hợp lệ! ";
                }

                if (errorItem != "")
                {
                    errorList += $"Dòng thứ {rowIndex}: {errorItem}{Environment.NewLine}";
                }

                if (errorList != "")
                {
                    continue;
                }
            }

            return errorList;
        }

        public static string CheckExistData(SqlConnection connection, string tableName, string dataCodeField,
            object dataCodeValue, string type, SqlTransaction transaction)
        {
            string errorItem = string.Empty;
            var parameterSearch = new DynamicParameters();
            dynamic result;

            string sql = $"SELECT * FROM {tableName} WHERE 1 = 1 ";

            if (!string.IsNullOrEmpty(dataCodeField) && !string.IsNullOrEmpty(dataCodeValue?.ToString()))
            {
                sql += $"AND [{dataCodeField}] = @{dataCodeField}";
                parameterSearch.Add(dataCodeField, dataCodeValue);

                result = connection.Query(sql, parameterSearch, transaction: transaction).FirstOrDefault();
            }
            else
            {
                result = connection.Query(sql, transaction: transaction).FirstOrDefault();
            }

            switch (type)
            {
                case "C":
                    if (result != null)
                    {
                        errorItem += $"{dataCodeField} '{dataCodeValue}' đã tồn tại trên hệ thống!";
                    }

                    break;
                case "F":
                    if (result == null)
                    {
                        errorItem += $"{dataCodeField} '{dataCodeValue}' không tồn tại trên hệ thống!";
                    }

                    break;
            }

            return errorItem;
        }

        private static string CheckExistDictionary(SqlConnection connection, string dictionaryCode, string typeSearch,
            object value, SqlTransaction transaction)
        {
            string errorItem = string.Empty;

            var result = GetDictionaryByConditions(connection, dictionaryCode, typeSearch, value, transaction);
            if (result == null && !string.IsNullOrEmpty(value?.ToString()))
            {
                errorItem +=
                    $"{typeSearch} '{value}' của DictionaryCode '{dictionaryCode}' không tồn tại trên hệ thống!";
            }

            return errorItem;
        }

        public static string CheckDataExistDB(SqlConnection connection, List<SystemOperationUpsert> columns,
            string tableName, IDictionary<string, object> expandoDict, SqlTransaction transaction = null)
        {
            string errorItem = string.Empty;
            var param = string.Empty;
            var conditionSearchStr = "1 = 1";
            var parameterSearch = new DynamicParameters();
            var ignoreCaseExpandoDict = new Dictionary<string, object>(expandoDict, StringComparer.OrdinalIgnoreCase);
            var msgExist = string.Empty;

            var hasValidate = columns.Any(a => a.UniqueKey == true);
            if (!hasValidate)
            {
                return string.Empty; // Không cần kiểm tra trùng lặp
            }

            foreach (var column in columns.Where(a => a.UniqueKey == true).ToList())
            {
                param = string.Format("@{0}", column.ColumnCode);                
                
                if (column.ColumnCode.ToLower() == "enddate")
                {
                    conditionSearchStr += string.IsNullOrEmpty(conditionSearchStr)
                        ? string.Format("([{0}] IS NULL OR ([{0}] <> '' AND [{0}]>=@StartDate)) ", column.ColumnCode)
                        : string.Format(" AND ([{0}] IS NULL OR ([{0}] <> '' AND [{0}]>=@StartDate)) ", column.ColumnCode);
                }
                else
                {
                    conditionSearchStr += string.IsNullOrEmpty(conditionSearchStr)
                        ? string.Format("[{0}]={1} ", column.ColumnCode, param)
                        : string.Format(" AND [{0}]={1} ", column.ColumnCode, param);
                }

                ignoreCaseExpandoDict.TryGetValue(column.ColumnCode, out var value);

                msgExist += string.IsNullOrEmpty(msgExist) ? $"{column.ColumnName} '{value}'" : $", {column.ColumnName} '{value}'";
            
                if (!string.IsNullOrEmpty(column.ForeignKeyTable))
                {
                    string selectCommandGetId = $"SELECT Id FROM {column.ForeignKeyTable} WHERE {column.ForeignKeyCode} = @{column.ForeignKeyCode}";
                    var parameter = new DynamicParameters();
                    parameter.Add(column.ForeignKeyCode, value);

                    value = connection.Query<Guid>(selectCommandGetId, parameter, transaction: transaction).FirstOrDefault();
                }

                parameterSearch.Add(column.ColumnCode, value);

            }

            string sql = $"SELECT * FROM {tableName} WHERE {conditionSearchStr} ";

            var result = connection.Query(sql, parameterSearch, transaction: transaction).FirstOrDefault();
            if (result != null)
            {
                errorItem += $"{msgExist} đã tồn tại trên hệ thống. Vui lòng kiểm tra lại.";
            }

            return errorItem;
        }

        public static void UploadData(SqlConnection connection, SqlTransaction transaction, string tableName, List<SystemOperationUpsert> columns, List<ExpandoObject> listData, string userName)
        {
            string errorList = string.Empty;
            bool hasDefaultColumn = true;

            //var sql = $"SELECT * FROM {SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
            //var columns = connection.Query<SystemOperationUpsert>(sql, new { ScreenCode = tableName }, transaction: transaction).ToList();

            foreach (ExpandoObject data in listData)
            {
                var expandoDict = new Dictionary<string, object>((IDictionary<string, object>)data, StringComparer.OrdinalIgnoreCase);

                if (expandoDict.TryGetValue("id", out object Id) && !string.IsNullOrEmpty(Id?.ToString()) && int.Parse(Id.ToString()) > 0)
                {
                    //Edit
                    errorList += UploadOneRow_UpdateExecute(connection, tableName, columns, expandoDict, userName, transaction, hasDefaultColumn);
                    if (!string.IsNullOrEmpty(errorList))
                    {
                        transaction.Rollback();
                        throw new HdsException(new Message(400, errorList));
                    }

                    //Edit bảng phụ
                    errorList += UploadOneRow_MappingUpload(connection, tableName, null, expandoDict, userName, transaction, hasDefaultColumn);
                }
                else
                {
                    //Add
                    errorList += UploadOneRow_InsertExecute(connection, tableName, columns, expandoDict, string.Empty, string.Empty, userName, transaction, hasDefaultColumn);
                    if (!string.IsNullOrEmpty(errorList))
                    {
                        transaction.Rollback();
                        throw new HdsException(new Message(400, errorList));
                    }

                    //Add bảng phụ
                    errorList += UploadOneRow_MappingInsert(connection, tableName, null, expandoDict, userName, transaction, hasDefaultColumn);

                }

                if (!string.IsNullOrEmpty(errorList))
                {
                    transaction.Rollback();
                    throw new HdsException(new Message(400, errorList));
                }
            }
        }

        public static string UploadOneRow_InsertExecute(SqlConnection connection, string tableName, List<SystemOperationUpsert> columns,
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
                    if (column.ColumnCode.Equals("PasswordNew", StringComparison.OrdinalIgnoreCase))
                    {
                        keyBuilder.Append(", [Password], [Spice]");
                        valueBuilder.Append(", @Password, @Spice");

                        if (ignoreCaseExpandoDict.TryGetValue("PasswordNew", out var passwordValue))
                        {
                            HashPassword hash = EncryptedPassword(passwordValue.ToString(), string.Empty);
                            parameters.Add("@Password", hash.Password);
                            parameters.Add("@Spice", hash.Spice);
                        }
                    }
                    if (column.ColumnCode.ToLower() == "passwordnew" || column.ColumnCode.ToLower() == "passwordconfirm")
                    {
                        continue;
                    }
                    if (column.ColumnCode.ToLower() == "irfid")
                    {
                        ignoreCaseExpandoDict[column.ColumnCode] = GetNumberRandom(connection, SCREENS.MasterItem, transaction);
                    }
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
                        if (column.ColumnCode == "NumberInput" && (decimal)columnValue == -1)
                        {
                            ignoreCaseExpandoDict[column.ColumnCode] = columnValue;
                        }

                        if (!string.IsNullOrEmpty(column.ForeignKeyDictionary))
                        {
                            var itemDict = GetDictionaryByConditions(connection, column.ForeignKeyDictionary,
                                column.ForeignKeyName, columnValue, transaction);
                            if (itemDict != null)
                            {
                                columnValue = itemDict.DictionaryItemKey;

                                expandoDict.Remove(column.ColumnCode);
                                ignoreCaseExpandoDict.Remove(column.ColumnCode);
                                expandoDict.Add(column.ColumnCode, columnValue);
                                ignoreCaseExpandoDict.Add(column.ColumnCode, columnValue);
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
                        if (column.ColumnCode == "QuantityPallet")
                        {
                            columnValue = Math.Ceiling((decimal)columnValue);
                        }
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
                        case "numeric":
                            sqlType = $"decimal({column.ColumnLimit}, 3)";
                            valueStr = columnValue?.ToString() ?? "0";
                            break;

                        case "int":
                            sqlType = "int";
                            valueStr = columnValue?.ToString() ?? "0";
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

        public static string UploadOneRow_UpdateExecute(SqlConnection connection, string tableName, List<SystemOperationUpsert> columns,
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
                var id = Guid.Empty;

                var contentUpdateBuilder = new StringBuilder();
                var conditionUpdateBuilder = new StringBuilder();
                if (hasDefaultColumn)
                {
                    contentUpdateBuilder.Append($"[UpdatedBy] = N'{user}', [UpdatedDateTime] = '{DateTime.Now:yyyy-MM-dd HH:mm:ss}'");
                }

                Dictionary<string, object> dictParameters = new();
                var listParamInString = "";

                foreach (var column in columns.Where(a => a.ModalEdit == false || a.ColumnCode.ToLower() == "id"))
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

                            HashPassword hash = EncryptedPassword(passwordValue.ToString(), string.Empty);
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

                        //switch (column.UpdateAction)
                        //{
                        //    case WebApi.UpdateActionType.Accumulation:
                        //        contentUpdateBuilder.Append($"[{column.ColumnCode}]=[{column.ColumnCode}]+@{column.ColumnCode}");
                        //        break;
                        //    default:
                        //        contentUpdateBuilder.Append($"[{column.ColumnCode}]=@{column.ColumnCode}");
                        //        break;
                        //}

                        if (columnValue == null) continue; // Nếu giá trị là null thì bỏ qua cột này

                        columnValue = string.IsNullOrEmpty(columnValue?.ToString()) ? column.DefaultValue : columnValue;
                        columnValue = FormatValueUpsert(columnValue, column.InputType);
                        if (column.ColumnCode.ToLower() == "id")
                        {
                            id = Guid.Parse(columnValue.ToString());
                        }
                        if (column.ColumnCode.ToLower() == "updateddescription")
                        {
                            columnValue = $"{DateTime.Now.FormatDate(DateFormat.Datetime)} - {user}: {columnValue} <br />";
                            parameters.Add($"@{column.ColumnCode}", columnValue);
                        }

                        if (!string.IsNullOrEmpty(column.ForeignKeyDictionary))
                        {
                            var itemDict = GetDictionaryByConditions(connection, column.ForeignKeyDictionary,
                                column.ForeignKeyName, columnValue, transaction);
                            if (itemDict != null)
                            {
                                columnValue = itemDict.DictionaryItemKey;

                                expandoDict.Remove(column.ColumnCode);
                                ignoreCaseExpandoDict.Remove(column.ColumnCode);
                                expandoDict.Add(column.ColumnCode, columnValue);
                                ignoreCaseExpandoDict.Add(column.ColumnCode, columnValue);
                            }
                        }

                        if (!string.IsNullOrEmpty(column.Formula))
                        {
                            columnValue = CalculateFormula(column.Formula, ignoreCaseExpandoDict, connection, transaction, tableName, id);
                        }


                        if (contentUpdateBuilder.Length > 0) contentUpdateBuilder.Append(", ");

                        switch (column.UpdateAction)
                        {
                            case UpdateActionType.Accumulation:
                                contentUpdateBuilder.Append($"[{column.ColumnCode}]=[{column.ColumnCode}]+@{column.ColumnCode}");
                                break;
                            default:
                                contentUpdateBuilder.Append($"[{column.ColumnCode}]=@{column.ColumnCode}");
                                break;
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
                                valueStr = columnValue?.ToString() ?? "0";
                                break;

                            case "int":
                                sqlType = "int";
                                valueStr = columnValue?.ToString() ?? "0";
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

        private static string UploadOneRow_MappingInsert(SqlConnection connection, string tableName, List<SystemOperationUpsertMapping> maps, Dictionary<string, object> expandoDict, string userName, SqlTransaction transaction, bool hasDefaultColumn = true)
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
                    sql = $"SELECT * FROM {SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
                    var columns = connection.Query<SystemOperationUpsert>(sql, new { ScreenCode = map.TableMapping }, transaction: transaction).ToList();

                    if (!string.IsNullOrEmpty(map.TableData?.ToString()))
                    {
                        List<dynamic> lstdata = GetListDataByConditions(connection, map.TableData, expandoDict, transaction, query: map.QueryData, condition: map.ConditionData, user: userName);
                        if (lstdata == null) { lstdata = new List<dynamic> { }; }
                        if (lstdata.Count == 0) { lstdata.Add(null); }

                        foreach (var item in lstdata)
                        {
                            sql = $"SELECT * FROM {SCREENS.SystemOperationUpsertMappingItem} WHERE [ScreenCode] = @ScreenCode AND [TableMapping] = @TableMapping";
                            var mapItems = connection.Query<SystemOperationUpsertMappingItem>(sql, new { ScreenCode = tableName, TableMapping = map.TableMapping }, transaction: transaction).ToList();
                            if (mapItems != null && mapItems.Count > 0)
                            {
                                dynamic newObj = new ExpandoObject();
                                foreach (var column in columns.Where(a => a.ColumnCode.ToLower() != "id" && a.ColumnCode.ToLower() != "updateddescription"))
                                {
                                    var mapItem = mapItems.FirstOrDefault(a => a.ColumnMapping == column.ColumnCode);
                                    if (mapItem != null)
                                    {
                                        if (expandoDict.TryGetValue(mapItem.ColumnUpsert, out object columnValue))
                                        {
                                            columnValue = FormatValueUpsert(columnValue, column.InputType);
                                        }
                                        else
                                        {
                                            columnValue = FormatValueUpsert(mapItem.DefaultValue, column.InputType);
                                        }

                                        ((IDictionary<string, object>)newObj)[mapItem.ColumnMapping] = columnValue;
                                    }
                                    else
                                    {
                                        if (expandoDict.TryGetValue(column.ColumnCode, out object columnValue))
                                        {
                                            columnValue = FormatValueUpsert(columnValue, column.InputType);
                                        }
                                        else
                                        {
                                            columnValue = FormatValueUpsert(column.DefaultValue, column.InputType);
                                        }

                                        ((IDictionary<string, object>)newObj)[column.ColumnCode] = columnValue;
                                    }
                                }

                                if (map.TableMapping == SCREENS.ProduceIn)
                                {
                                    ((IDictionary<string, object>)newObj)["ProcessCode"] = item?.ProcessCode;
                                }

                                errorList += UploadOneRow_MappingInsertExecute(connection, map.ScreenCode, map.TableMapping, null, newObj, string.Empty, string.Empty, userName, transaction);
                            }
                        }
                    }
                    else
                    {
                        sql = $"SELECT * FROM {SCREENS.SystemOperationUpsertMappingItem} WHERE [ScreenCode] = @ScreenCode AND [TableMapping] = @TableMapping";
                        var mapItems = connection.Query<SystemOperationUpsertMappingItem>(sql, new { ScreenCode = tableName, map.TableMapping }, transaction: transaction).ToList();
                        if (mapItems != null && mapItems.Count > 0)
                        {
                            dynamic newObj = new ExpandoObject();
                            foreach (var column in columns.Where(a => a.ColumnCode.ToLower() != "id" && a.ColumnCode.ToLower() != "updateddescription"))
                            {
                                var mapItem = mapItems.FirstOrDefault(a => a.ColumnMapping == column.ColumnCode);
                                if (mapItem != null)
                                {
                                    if (expandoDict.TryGetValue(mapItem.ColumnUpsert, out object columnValue))
                                    {
                                        columnValue = FormatValueUpsert(columnValue, column.InputType);
                                    }
                                    else
                                    {
                                        columnValue = FormatValueUpsert(mapItem.DefaultValue, column.InputType);
                                    }

                                    ((IDictionary<string, object>)newObj)[mapItem.ColumnMapping] = columnValue;
                                }
                                else
                                {
                                    if (expandoDict.TryGetValue(column.ColumnCode, out object columnValue))
                                    {
                                        columnValue = FormatValueUpsert(columnValue, column.InputType);
                                    }
                                    else
                                    {
                                        columnValue = FormatValueUpsert(column.DefaultValue, column.InputType);
                                    }

                                    ((IDictionary<string, object>)newObj)[column.ColumnCode] = columnValue;
                                }
                            }

                            errorList += UploadOneRow_MappingInsertExecute(connection, map.ScreenCode, map.TableMapping, null, newObj, string.Empty, string.Empty, userName, transaction, hasDefaultColumn: hasDefaultColumn);
                        }
                    }
                }
            }

            return errorList;
        }

        public static string UploadOneRow_MappingInsertExecute(SqlConnection connection, string tableName, string tableMapping, List<SystemOperationUpsertMappingItem> columns,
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
                    if (!CheckExistColumnOfTable(connection, tableMapping, column.ColumnMapping, transaction))
                    {
                        continue;
                    }

                    if (keyBuilder.ToString().Contains($"[{column.ColumnMapping}]"))
                    {
                        continue;
                    }

                    if (ignoreCaseExpandoDict.TryGetValue(column.ColumnMapping, out var columnValue))
                    {
                        columnValue = string.IsNullOrEmpty(columnValue?.ToString()) ? column.DefaultValue : columnValue;
                        columnValue = FormatValueUpsert(columnValue, column.InputType);
                        //if (column.ColumnMapping == "NumberInput" && (decimal)columnValue == -1)
                        //{
                        //    ignoreCaseExpandoDict[column.ColumnMapping] = columnValue;
                        //}

                        //if (!string.IsNullOrEmpty(column.ForeignKeyDictionary))
                        //{
                        //    var itemDict = GetDictionaryByConditions(connection, column.ForeignKeyDictionary,
                        //        column.ForeignKeyName, columnValue, transaction);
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

                    if (!string.IsNullOrEmpty(column.Formula))
                    {
                        columnValue = CalculateFormula(column.Formula, ignoreCaseExpandoDict, connection, transaction, tableMapping, Guid.Empty);
                    }

                    if (string.IsNullOrEmpty(columnValue?.ToString() ?? string.Empty))
                    {
                        continue;
                    }

                    if (keyBuilder.Length > 0) keyBuilder.Append(", ");
                    keyBuilder.Append($"[{column.ColumnMapping}]");

                    if (valueBuilder.Length > 0) valueBuilder.Append(", ");
                    valueBuilder.Append($"@{column.ColumnMapping}");
                    parameters.Add($"@{column.ColumnMapping}", columnValue);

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

        private static string UploadOneRow_MappingUpload(SqlConnection connection, string tableName, List<SystemOperationUpsertMapping> maps, Dictionary<string, object> expandoDict, string userName, SqlTransaction transaction, bool hasDefaultColumn = true)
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
                    sql = $"SELECT * FROM {SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
                    var columns = connection.Query<SystemOperationUpsert>(sql, new { ScreenCode = map.TableMapping }, transaction: transaction).ToList();

                    sql = $"SELECT * FROM {SCREENS.SystemOperationUpsertMappingItem} WHERE [ScreenCode] = @ScreenCode AND [TableMapping] = @TableMapping";
                    var mapItems = connection.Query<SystemOperationUpsertMappingItem>(sql, new { ScreenCode = tableName, TableMapping = map.TableMapping }, transaction: transaction).ToList();
                    if (mapItems != null && mapItems.Count > 0)
                    {
                        dynamic objKey = new ExpandoObject();

                        var datas = GetListDataByConditions(connection, map.TableMapping, expandoDict, transaction, condition: map.ConditionMapping, user: userName);
                        if (datas != null && datas.Count > 0)
                        {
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

                                //expandoDict.TryGetValue("quantityChange", out object qtyChange);
                                //qtyChange = FormatValueUpsert(string.IsNullOrEmpty(qtyChange?.ToString()) ? "0" : qtyChange);
                                //((IDictionary<string, object>)obj)["quantityChange"] = qtyChange;

                                errorList += UploadOneRow_MappingUpdateExecute(connection, tableName, map.TableMapping, null, obj, userName, transaction, hasDefaultColumn: hasDefaultColumn);
                            }
                        }
                        else
                        {
                            dynamic newObj = new ExpandoObject();
                            foreach (var column in columns.Where(a => a.ColumnCode.ToLower() != "id" && a.ColumnCode.ToLower() != "updateddescription"))
                            {
                                var mapItem = mapItems.FirstOrDefault(a => a.ColumnMapping == column.ColumnCode);
                                if (mapItem != null)
                                {
                                    if (expandoDict.TryGetValue(mapItem.ColumnUpsert, out object columnValue))
                                    {
                                        columnValue = FormatValueUpsert(columnValue, column.InputType);
                                    }

                                    ((IDictionary<string, object>)newObj)[mapItem.ColumnMapping] = columnValue;
                                }
                                else
                                {
                                    if (expandoDict.TryGetValue(column.ColumnCode, out object columnValue))
                                    {
                                        columnValue = FormatValueUpsert(columnValue, column.InputType);
                                    }

                                    ((IDictionary<string, object>)newObj)[column.ColumnCode] = columnValue;
                                }
                            }

                            errorList += UploadOneRow_MappingInsertExecute(connection, map.ScreenCode, map.TableMapping, null, newObj, string.Empty, string.Empty, userName, transaction, hasDefaultColumn: hasDefaultColumn);
                        }
                    }
                }
            }

            return errorList;
        }

        public static string UploadOneRow_MappingUpdateExecute(SqlConnection connection, string tableName, string tableMapping, List<SystemOperationUpsertMappingItem> columns,
            IDictionary<string, object> expandoDict, string user, SqlTransaction transaction,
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
                var id = Guid.Empty;

                var contentUpdateBuilder = new StringBuilder();
                var conditionUpdateBuilder = new StringBuilder();
                if (hasDefaultColumn)
                {
                    contentUpdateBuilder.Append($"[UpdatedBy] = N'{user}', [UpdatedDateTime] = '{DateTime.Now:yyyy-MM-dd HH:mm:ss}'");
                }

                foreach (var column in columns.Where(a => a.ColumnMapping.ToLower() == "id"))
                {
                    ignoreCaseExpandoDict.TryGetValue(column.ColumnMapping, out var columnValue);

                    if (column.ColumnMapping.ToLower() == "id")
                    {
                        conditionUpdateBuilder.Append($"[{column.ColumnMapping}] = @{column.ColumnMapping}");
                        parameters.Add($"@{column.ColumnMapping}", columnValue);
                    }
                    else
                    {
                        //if (contentUpdateBuilder.Length > 0) contentUpdateBuilder.Append(", ");

                        //switch (column.UpdateAction)
                        //{
                        //    case WebApi.UpdateActionType.Accumulation:
                        //        contentUpdateBuilder.Append($"[{column.ColumnCode}]=[{column.ColumnCode}]+@{column.ColumnCode}");
                        //        break;
                        //    default:
                        //        contentUpdateBuilder.Append($"[{column.ColumnCode}]=@{column.ColumnCode}");
                        //        break;
                        //}


                        columnValue = string.IsNullOrEmpty(columnValue?.ToString()) ? column.DefaultValue : columnValue;
                        columnValue = FormatValueUpsert(columnValue, column.InputType);

                        if (!string.IsNullOrEmpty(column.Formula))
                        {
                            columnValue = CalculateFormula(column.Formula, ignoreCaseExpandoDict, connection, transaction, tableMapping, id);
                        }

                        if (columnValue == null) continue; // Nếu giá trị là null thì bỏ qua cột này

                        //if (!string.IsNullOrEmpty(column.ForeignKeyDictionary))
                        //{
                        //    var itemDict = GetDictionaryByConditions(connection, column.ForeignKeyDictionary,
                        //        column.ForeignKeyName, columnValue, transaction);
                        //    if (itemDict != null)
                        //    {
                        //        columnValue = itemDict.DictionaryItemKey;
                        //    }
                        //}

                        if (contentUpdateBuilder.Length > 0) contentUpdateBuilder.Append(", ");

                        switch (column.MappingTypeException)
                        {
                            case WebApi.UpdateActionType.Accumulation:
                                contentUpdateBuilder.Append($"[{column.ColumnMapping}]=[{column.ColumnMapping}]+@{column.ColumnMapping}");
                                break;
                            default:
                                contentUpdateBuilder.Append($"[{column.ColumnMapping}]=@{column.ColumnMapping}");
                                break;
                        }

                        parameters.Add($"@{column.ColumnMapping}", columnValue);
                    }

                }

                sql = $"UPDATE {tableMapping} SET {contentUpdateBuilder} WHERE {conditionUpdateBuilder}";

                connection.Execute(sql, parameters, transaction: transaction);

                return string.Empty;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //public static void UploadDataDetail(SqlConnection connection, SqlTransaction transaction, string tableName, List<SystemOperationUpsert> columns, List<ExpandoObject> listData, string userName)
        //{
        //    foreach (ExpandoObject data in listData)
        //    {
        //        UpsertDataDetail(connection, transaction, tableName, data, userName);
        //    }
        //}

        #endregion
    }
}