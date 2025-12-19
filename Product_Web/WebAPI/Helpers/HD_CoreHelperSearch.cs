using Dapper;
using HD_Helpers;
using HD_WebHelper.Models;
using Libs.Constants;
using Libs.Models.Commons;
using Microsoft.CodeAnalysis;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Text.RegularExpressions;
using WebAPI.DataAccess;
using WebAPI.Exceptions;

namespace WebAPI.Helpers
{
    public partial class HD_CoreHelper
    {
        #region Search

        public static PaginatedResult<dynamic> GetDataSearch(SqlConnection connection, string screenCode,
            List<SearchRequestDto> listSearch, string user = "", int pageIndex = 0,
            int pageSize = 10, string conditions = "")
        {
            try
            {
                string sqlScreen = $"SELECT * FROM dbo.SystemScreen WHERE (ScreenCode = @ScreenCode)";
                var screen = connection.QuerySingle<SystemScreen>(sqlScreen, new { ScreenCode = screenCode });
                string sqlView = $"SELECT * FROM ({screen.ViewSelectCommand}) AS TableView";

                if (listSearch != null && listSearch.Count > 0)
                {
                    sqlView += $"{Environment.NewLine}WHERE 1 = 1";
                    sqlView += listSearch.BuildSqlCondition();
                }

                if (!string.IsNullOrEmpty(conditions))
                {
                    // Nếu chưa có WHERE sau AS TableView thì thêm
                    if (!Regex.IsMatch(sqlView, @"AS\s+TableView\s*(WHERE|ORDER\s+BY)", RegexOptions.IgnoreCase))
                    {
                        sqlView += $"{Environment.NewLine}WHERE 1=1";
                    }

                    sqlView += conditions.Trim().StartsWith("AND", StringComparison.OrdinalIgnoreCase)
                        ? $" {conditions}"
                        : $" AND {conditions}";
                }

                //sqlView += SqlWithFactoryAndDepartment(connection, user, null, screen.TableName);
                if (pageSize <= 0 || pageIndex < 0)
                {
                    throw new HdsException(new Message(400, "Invalid page size or page index."));
                }

                var offset = pageIndex * pageSize; // Nếu pageIndex bắt đầu từ 0
                var orderBy = string.IsNullOrEmpty(screen.ViewOrderBy) ? "(SELECT 1)" : screen.ViewOrderBy;
                sqlView +=
                    $"{Environment.NewLine} ORDER BY {orderBy} OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

                var listData = connection.Query<dynamic>(sqlView, new { Offset = offset, PageSize = pageSize })
                    .ToList();

                var settings = new JsonSerializerSettings
                {
                    ContractResolver = new CamelCasePropertyNamesContractResolver()
                };
                string json = JsonConvert.SerializeObject(listData, settings);
                listData = JsonConvert.DeserializeObject<List<dynamic>>(json);

                var sqlCount = $"SELECT COUNT(*) FROM ({screen.ViewSelectCommand}) AS Count ";
                if (listSearch != null && listSearch.Count > 0)
                {
                    sqlCount += $"{Environment.NewLine} WHERE 1 = 1";
                    sqlCount += listSearch.BuildSqlCondition();
                }

                var totalRecords = connection.ExecuteScalar<int>(sqlCount);

                return new PaginatedResult<dynamic>(listData, totalRecords, pageIndex, pageSize);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

// s
        public static List<dynamic> GetDataByModal(
            SqlConnection connection,
            string modalId,
            object parameters = null,
            string user = "")
        {
            try
            {
                var modal = connection.QueryFirstOrDefault<SystemOperationModal>(
                    "SELECT * FROM SystemOperationModal WHERE ModalId = @ModalId",
                    new { ModalId = modalId });

                if (modal == null)
                    throw new Exception($"Không tìm thấy ModalId = {modalId}");
                if (string.IsNullOrEmpty(modal.SelectCommand))
                    throw new Exception($"ModalId = {modalId} không có SelectCommand.");
                string sql = modal.SelectCommand;
                var lstItem = connection.Query(sql, parameters).ToList();
                return lstItem;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi load dữ liệu ModalId = {modalId}: {ex.Message}", ex);
            }
        }

        public static List<dynamic> GetDataSearch_Old(SqlConnection connection, string tableName,
            List<SearchRequestDto> listSearch, string supplementaryConditions = "", string user = "")
        {
            try
            {
                string sql = $"SELECT * FROM {tableName} WHERE 1 = 1";
                if (listSearch != null && listSearch.Count > 0)
                {
                    sql += listSearch.BuildSqlCondition();
                }

                if (!string.IsNullOrEmpty(supplementaryConditions))
                {
                    sql += supplementaryConditions.Trim().ToLower().StartsWith("and")
                        ? $"{supplementaryConditions}"
                        : $" AND {supplementaryConditions}";
                }

                sql += SqlWithFactoryAndDepartment(connection, user, null, tableName);

                var lstItem = connection.Query(sql).ToList();

                sql = $"SELECT * FROM {SCREENS.SystemOperationView} WHERE [ScreenCode] = @ScreenCode";
                var columns = connection.Query<SystemOperationView>(sql, new { ScreenCode = tableName }).ToList();
                var dynamicList = lstItem.Select(a =>
                {
                    dynamic expando = new ExpandoObject();
                    var expandoDict = (IDictionary<string, object>)expando;
                    ((IDictionary<string, object>)a).TryGetValue("CreatedDateTime", out var valueCreatedDateTime);
                    ((IDictionary<string, object>)a).TryGetValue("CreatedBy", out var valueCreatedBy);
                    ((IDictionary<string, object>)a).TryGetValue("UpdatedDateTime", out var valueUpdatedDateTime);
                    ((IDictionary<string, object>)a).TryGetValue("UpdatedBy", out var valueUpdatedBy);
                    foreach (var prop in columns)
                    {
                        var keyExpando = string.Format("{0}{1}", char.ToLower(prop.ColumnCode[0]),
                            prop.ColumnCode.Substring(1));
                        ((IDictionary<string, object>)a).TryGetValue(prop.ColumnCode, out var value);
                        value = FormatValueView(value);

                        switch (keyExpando.ToLower())
                        {
                            case "id":
                                var idValue = ((IDictionary<string, object>)a).FirstOrDefault().Value;
                                expandoDict["id"] = idValue;
                                break;
                            case "taxrate":
                                expandoDict[keyExpando] = value != null ? $"{value}%" : string.Empty;
                                break;
                            case "logcreate":
                                expandoDict[keyExpando] = $"{valueCreatedDateTime}/{valueCreatedBy}";
                                break;
                            case "logupdate":
                                expandoDict[keyExpando] = $"{valueUpdatedDateTime}/{valueUpdatedBy}";
                                break;
                            default:
                                if (!string.IsNullOrEmpty(prop.ForeignKeyTable) &&
                                    !string.IsNullOrEmpty(value?.ToString()) &&
                                    !string.IsNullOrEmpty(prop.ForeignKeyDictionary))
                                {
                                    value = GetNameDictionary(connection, prop.ForeignKeyTable, prop.ForeignKeyCode,
                                        prop.ForeignKeyName, prop.ForeignKeyDictionary,
                                        value.ToString());
                                }

                                expandoDict[keyExpando] = value;

                                break;
                        }
                    }

                    return expando;
                }).ToList();

                return dynamicList;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static PaginatedResult<dynamic> GetDataSearchPagination(SqlConnection connection, string tableName,
            List<SearchRequestDto> listSearch, string supplementaryConditions = "", string user = "", int pageIndex = 0,
            int pageSize = 10, string tableView = "")
        {
            try
            {
                string sqlFk =
                    $"SELECT [ColumnCode], [ForeignKeyTable], [ForeignKeyCode], [ForeignKeyDictionary] FROM SystemOperationView WHERE ScreenCode = '{tableName}' and [ForeignKeyTable] IS NOT NULL and [Hidden] = 0 ORDER BY [ColumnOrder]";
                var lstFk = connection.Query<SystemOperationView>(sqlFk).ToList();
                string sqlJoin = "";
                string sqlJoinWhere = "";
                var tableFk = new HashSet<string>();
                tableView = string.IsNullOrEmpty(tableView) ? tableName : tableView;
                foreach (var fk in lstFk)
                {
                    if (!tableFk.Contains(fk.ForeignKeyTable))
                    {
                        sqlJoin +=
                            $"\nLEFT JOIN {fk.ForeignKeyTable} \n\tON {tableView}.[{fk.ColumnCode}] = {fk.ForeignKeyTable}.[{fk.ForeignKeyCode}]";

                        if (!string.IsNullOrEmpty(fk.ForeignKeyDictionary))
                        {
                            sqlJoin += $"\n\tAND {fk.ForeignKeyTable}.[DictionaryCode] = '{fk.ForeignKeyDictionary}'";
                        }

                        tableFk.Add(fk.ForeignKeyTable);
                    }
                }

                string sql = string.Empty;

                if (string.IsNullOrEmpty(sqlJoin))
                {
                    sql = $"SELECT * FROM {tableView} WHERE 1 = 1";
                }
                else
                {
                    sql = $"SELECT * FROM {tableView} {sqlJoin} \nWHERE 1 = 1";
                }

                if (listSearch != null && listSearch.Count > 0)
                {
                    listSearch.ForEach(x => x.TableName = tableView);
                    sql += listSearch.BuildSqlCondition();
                }

                if (!string.IsNullOrEmpty(supplementaryConditions))
                {
                    sql += supplementaryConditions.Trim().ToLower().StartsWith("and")
                        ? $"{supplementaryConditions}"
                        : $" AND {supplementaryConditions}";
                }

                sql += SqlWithFactoryAndDepartment(connection, user, null, tableName);
                if (pageSize <= 0 || pageIndex < 0)
                {
                    throw new HdsException(new Message(400, "Invalid page size or page index."));
                }

                var offset = pageIndex * pageSize; // Nếu pageIndex bắt đầu từ 0
                sql += $" ORDER BY (SELECT 1) OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

                var lstItem = connection.Query(sql, new { Offset = offset, PageSize = pageSize }).ToList();

                var countSql = $"SELECT COUNT(*) FROM {tableView} WHERE 1 = 1";
                if (listSearch != null && listSearch.Count > 0)
                {
                    countSql += listSearch.BuildSqlCondition();
                }

                if (!string.IsNullOrEmpty(supplementaryConditions))
                {
                    countSql += supplementaryConditions.Trim().ToLower().StartsWith("and")
                        ? $"{supplementaryConditions}"
                        : $" AND {supplementaryConditions}";
                }

                var totalRecords = connection.ExecuteScalar<int>(countSql);

                sql = $"SELECT * FROM {SCREENS.SystemOperationView} WHERE [ScreenCode] = @ScreenCode";
                var columns = connection.Query<SystemOperationView>(sql, new { ScreenCode = tableName }).ToList();

                var dynamicList = lstItem.Select(a =>
                {
                    dynamic expando = new ExpandoObject();
                    var expandoDict = (IDictionary<string, object>)expando;
                    ((IDictionary<string, object>)a).TryGetValue("CreatedDateTime", out var valueCreatedDateTime);
                    ((IDictionary<string, object>)a).TryGetValue("CreatedBy", out var valueCreatedBy);
                    ((IDictionary<string, object>)a).TryGetValue("UpdatedDateTime", out var valueUpdatedDateTime);
                    ((IDictionary<string, object>)a).TryGetValue("UpdatedBy", out var valueUpdatedBy);
                    foreach (var prop in columns)
                    {
                        var keyExpando = $"{char.ToLower(prop.ColumnCode[0])}{prop.ColumnCode.Substring(1)}";
                        ((IDictionary<string, object>)a).TryGetValue(prop.ColumnCode, out var value);
                        value = FormatValueView(value);

                        switch (keyExpando.ToLower())
                        {
                            case "id":
                                var idValue = ((IDictionary<string, object>)a).FirstOrDefault().Value;
                                expandoDict["id"] = idValue;
                                break;
                            case "taxrate":
                                expandoDict[keyExpando] = value != null ? $"{value}%" : string.Empty;
                                break;
                            case "logcreate":
                                if (!string.IsNullOrEmpty(valueCreatedDateTime?.ToString()) &&
                                    !string.IsNullOrEmpty(valueCreatedBy?.ToString()))
                                {
                                    expandoDict[keyExpando] = $"{valueCreatedDateTime} - {valueCreatedBy}";
                                }

                                break;
                            case "logupdate":
                                if (!string.IsNullOrEmpty(valueUpdatedDateTime?.ToString()) &&
                                    !string.IsNullOrEmpty(valueUpdatedBy?.ToString()))
                                {
                                    expandoDict[keyExpando] = $"{valueUpdatedDateTime} - {valueUpdatedBy}";
                                }

                                break;
                            case "status":
                                expandoDict["statusCode"] = value?.ToString();

                                value = GetNameDictionary(connection, prop.ForeignKeyTable, prop.ForeignKeyCode,
                                    prop.ForeignKeyName, prop.ForeignKeyDictionary,
                                    value?.ToString() ?? string.Empty);
                                expandoDict[keyExpando] = value;
                                break;
                            default:
                                if (!string.IsNullOrEmpty(prop.ForeignKeyTable) &&
                                    !string.IsNullOrEmpty(value?.ToString()) &&
                                    !string.IsNullOrEmpty(prop.ForeignKeyDictionary))
                                {
                                    value = GetNameDictionary(connection, prop.ForeignKeyTable, prop.ForeignKeyCode,
                                        prop.ForeignKeyName, prop.ForeignKeyDictionary,
                                        value.ToString());
                                }
                                else if (!string.IsNullOrEmpty(prop.ForeignKeyTable) &&
                                         string.IsNullOrEmpty(value?.ToString()))
                                {
                                    ((IDictionary<string, object>)a).TryGetValue(prop.ForeignKeyName, out value);
                                    value = FormatValueView(value);
                                }

                                expandoDict[keyExpando] = value;

                                break;
                        }
                    }

                    return expando;
                }).ToList();

                return new PaginatedResult<dynamic>(dynamicList, totalRecords, pageIndex, pageSize);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static PaginatedResult<dynamic> GetDataProduceInstructionProgress(SqlConnection connection,
            string tableName,
            List<SearchRequestDto> listSearch, string supplementaryConditions = "", string user = "", int pageIndex = 0,
            int pageSize = 10, string tableFrom = "")
        {
            try
            {
                if (listSearch == null || listSearch.Count == 0)
                {
                    listSearch = new List<SearchRequestDto>
                    {
                        new SearchRequestDto
                            { ItemCode = "startDate", ItemValue = DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd") },
                        new SearchRequestDto { ItemCode = "endDate", ItemValue = DateTime.Now.ToString("yyyy-MM-dd") }
                    };
                }

                string startDate = "";
                string endDate = "";
                string productCode = "";

                foreach (var searchItem in listSearch)
                {
                    switch (searchItem.ItemCode)
                    {
                        case "startDate":
                            startDate = searchItem.ItemValue;
                            break;
                        case "endDate":
                            endDate = searchItem.ItemValue;
                            break;
                        case "productCode":
                            productCode = searchItem.ItemValue;
                            break;
                    }
                }

                int offset = pageIndex * pageSize;

                // 2️⃣ Lấy cấu hình từ SystemScreen
                string sqlScreen = "SELECT * FROM dbo.SystemScreen WHERE ScreenCode = @ScreenCode";
                var screen = connection.QuerySingleOrDefault<SystemScreen>(sqlScreen, new { ScreenCode = tableName });
                if (screen == null || string.IsNullOrEmpty(screen.ViewSelectCommand))
                    throw new HdsException(new Message(404,
                        $"Không tìm thấy cấu hình ViewSelectCommand cho {tableName}."));

                string sqlView = $"SELECT * FROM ({screen.ViewSelectCommand}) AS TableView WHERE 1=1";

                //        string sql = @"
                //                    SELECT So as SoNo, PlanDate, ReleasedDate, Wo, BranchCode, ProductCode, 
                //                           SUM(QuantityPlan) AS TotalQuantityPlan, 
                //                           SUM(Quantity) AS TotalQuantity, 
                //                           SUM(CASE WHEN Remaining > 0 THEN Remaining ELSE 0 END) AS Remaining, 
                //                           CASE WHEN SUM(QuantityPlan) > 0 
                // 		 AND SUM(Remaining) = 0 
                // 		THEN 100
                // 	WHEN SUM(QuantityPlan) > 0 
                // 		THEN CAST(SUM(QuantityPlan - ISNULL(Remaining, 0)) AS DECIMAL(18,2)) / SUM(QuantityPlan)
                // 	ELSE 0 
                // END AS FinishRate
                //                    FROM dbo.ProduceInstruction
                //                    WHERE (PlanDate BETWEEN @StartDate AND @EndDate)
                //                    GROUP BY Wo, PlanDate, ReleasedDate, So, BranchCode, ProductCode
                //                    ORDER BY (SELECT 1)
                //                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
                //                ";

                if (pageSize <= 0 || pageIndex < 0)
                {
                    throw new HdsException(new Message(400, "Invalid page size or page index."));
                }

                // 🔹 Query data
                var lstItem = connection.Query(sqlView, new
                {
                    StartDate = int.Parse(startDate.Replace("-", "").Replace("/", "")),
                    EndDate = int.Parse(endDate.Replace("-", "").Replace("/", "")),
                    Offset = offset,
                    PageSize = pageSize
                }).ToList();
                // 🔹 Count total records
                if (string.IsNullOrEmpty(tableFrom))
                    tableFrom = "dbo.ProduceInstruction";

                var countSql = $"SELECT COUNT(*) FROM {tableFrom} WHERE 1 = 1";
                //countSql += listSearch.BuildSqlCondition();
                //if (!string.IsNullOrEmpty(supplementaryConditions))
                //{
                //    countSql += supplementaryConditions.Trim().ToLower().StartsWith("and")
                //        ? $"{supplementaryConditions}"
                //        : $" AND {supplementaryConditions}";
                //}

                var totalRecords = connection.ExecuteScalar<int>(countSql);

                String sql = $"SELECT * FROM {SCREENS.SystemOperationView} WHERE [ScreenCode] = @ScreenCode";
                var columns = connection.Query<SystemOperationView>(sql, new { ScreenCode = tableName }).ToList();
                var dynamicList = lstItem.Select(a =>
                {
                    dynamic expando = new ExpandoObject();
                    var expandoDict = (IDictionary<string, object>)expando;
                    ((IDictionary<string, object>)a).TryGetValue("CreatedDateTime", out var valueCreatedDateTime);
                    ((IDictionary<string, object>)a).TryGetValue("CreatedBy", out var valueCreatedBy);
                    ((IDictionary<string, object>)a).TryGetValue("UpdatedDateTime", out var valueUpdatedDateTime);
                    ((IDictionary<string, object>)a).TryGetValue("UpdatedBy", out var valueUpdatedBy);
                    ((IDictionary<string, object>)a).TryGetValue("FinishRate", out var valueFinishRate);
                    foreach (var prop in columns)
                    {
                        var keyExpando = string.Format("{0}{1}", char.ToLower(prop.ColumnCode[0]),
                            prop.ColumnCode.Substring(1));
                        ((IDictionary<string, object>)a).TryGetValue(prop.ColumnCode, out var value);
                        value = FormatValueView(value);

                        switch (keyExpando.ToLower())
                        {
                            case "id":
                                var idValue = ((IDictionary<string, object>)a).FirstOrDefault().Value;
                                expandoDict["id"] = idValue;
                                break;
                            case "finishrate":
                                expandoDict[keyExpando] = value + "%";
                                break;
                            case "logcreate":
                                expandoDict[keyExpando] = $"{valueCreatedDateTime}/{valueCreatedBy}";
                                break;
                            case "logupdate":
                                expandoDict[keyExpando] = $"{valueUpdatedDateTime}/{valueUpdatedBy}";
                                break;
                            default:
                                if (!string.IsNullOrEmpty(prop.ForeignKeyTable) &&
                                    !string.IsNullOrEmpty(value?.ToString()) &&
                                    !string.IsNullOrEmpty(prop.ForeignKeyDictionary))
                                {
                                    value = GetNameDictionary(connection, prop.ForeignKeyTable, prop.ForeignKeyCode,
                                        prop.ForeignKeyName, prop.ForeignKeyDictionary,
                                        value.ToString());
                                }

                                expandoDict[keyExpando] = value;

                                break;
                        }
                    }

                    return expando;
                }).ToList();

                return new PaginatedResult<dynamic>(dynamicList, totalRecords, pageIndex, pageSize);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static string GetNameDictionary(SqlConnection connection, string tableName, string code, string name,
            string itemKey, string value)
        {
            var parameterSearch = new DynamicParameters();
            string sql = $"SELECT * FROM {tableName} WHERE DictionaryCode = '{itemKey}' AND [{code}] = @{code}";
            parameterSearch.Add(code, value);

            var item = connection.Query(sql, parameterSearch).FirstOrDefault();
            if (item == null)
            {
                return "";
            }

            var itemDir =
                new Dictionary<string, object>((IDictionary<string, object>)item, StringComparer.OrdinalIgnoreCase);
            var result = string.Format("{0}", itemDir.GetValueOrDefault(name));

            return result;
        }

        public static List<dynamic> GetListDataByConditions(SqlConnection connection, string tableName,
            Dictionary<string, object> expandoDict,
            SqlTransaction transaction, string query = "", string condition = "", string conditionOrderBy = "",
            string user = "")
        {
            var parameterSearch = new DynamicParameters();

            query = string.IsNullOrEmpty(query) ? "*" : query;

            string sql = $"SELECT {query} FROM {tableName} WHERE 1 = 1";
            if (!string.IsNullOrEmpty(condition))
            {
                sql += $" AND {condition} ";

                var parameters = ExtractParameters(condition, "@");
                foreach (var parameter in parameters)
                {
                    var key = parameter.Trim('@');
                    parameterSearch.Add(key, expandoDict[key]);
                }
            }

            sql += SqlWithFactoryAndDepartment(connection, user, transaction, tableName);
            if (!string.IsNullOrEmpty(conditionOrderBy))
            {
                sql += $" Order by {conditionOrderBy}";
            }

            var lstItem = connection.Query(sql, parameterSearch, transaction: transaction).ToList();

            return lstItem;
        }

        public static dynamic GetDataByConditions(SqlConnection connection, string tableName,
            SqlTransaction transaction, string query = "", string condition = "", string conditionOrderBy = "",
            string user = "")
        {
            query = string.IsNullOrEmpty(query) ? "*" : query;

            string sql = $"SELECT {query} FROM {tableName} WHERE 1 = 1";
            if (!string.IsNullOrEmpty(condition))
            {
                sql += $" AND {condition} ";
            }

            // sql += SqlWithFactoryAndDepartment(connection, user, transaction);
            if (!string.IsNullOrEmpty(conditionOrderBy))
            {
                sql += $" Order by {conditionOrderBy}";
            }

            var result = connection.Query(sql, transaction: transaction).FirstOrDefault();

            return result;
        }

        public static dynamic GetDataByConditionsDetail(SqlConnection connection, string tableName,
            SqlTransaction transaction, string query = "", string condition = "", string conditionOrderBy = "",
            string user = "")
        {
            try
            {
                query = string.IsNullOrEmpty(query) ? "*" : query;

                string sql = $"SELECT {query} FROM {tableName} WHERE 1 = 1";
                if (!string.IsNullOrEmpty(condition))
                {
                    sql += $" AND {condition} ";
                }

                // sql += SqlWithFactoryAndDepartment(connection, user, transaction);
                if (!string.IsNullOrEmpty(conditionOrderBy))
                {
                    sql += $" Order by {conditionOrderBy}";
                }

                var result = connection.Query(sql, transaction: transaction).FirstOrDefault();

                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static dynamic GetDictionaryByConditions(SqlConnection connection, string dictionaryCode,
            string typeSearch, object value, SqlTransaction transaction)
        {
            var parameterSearch = new DynamicParameters();

            string sql =
                $"SELECT * FROM {SCREENS.SystemDictionary} WHERE [DictionaryCode] = @DictionaryCode AND [{typeSearch}] = @{typeSearch} ";
            parameterSearch.Add("DictionaryCode", dictionaryCode);
            parameterSearch.Add(typeSearch, value);

            var result = connection.Query(sql, parameterSearch, transaction: transaction).FirstOrDefault();

            return result;
        }

        public static string GetDataCodeName(SqlConnection connection, string tableName, string code, string name,
            string value)
        {
            var parameterSearch = new DynamicParameters();
            string sql = $"SELECT {name} FROM {tableName} WHERE [{code}] = @{code}";
            parameterSearch.Add(code, value);

            var item = connection.Query(sql, parameterSearch).FirstOrDefault();
            if (item == null)
            {
                return "";
            }

            var itemDir =
                new Dictionary<string, object>((IDictionary<string, object>)item, StringComparer.OrdinalIgnoreCase);
            var result = string.Format("{0} ({1})", itemDir[code], itemDir[name]);

            return result;
        }

        public static List<dynamic> GetDataSearch_Old(SqlConnection connection, string tableName, string condition = "",
            string user = "", string tableView = "")
        {
            try
            {
                string sqlFk =
                    $"SELECT [ColumnCode], [ForeignKeyTable], [ForeignKeyCode], [ForeignKeyDictionary] FROM SystemOperationView WHERE ScreenCode = '{tableName}' and [ForeignKeyTable] IS NOT NULL and [Hidden] = 0 ORDER BY [ColumnOrder]";
                var lstFk = connection.Query<SystemOperationView>(sqlFk).ToList();
                string sqlJoin = "";
                string sqlJoinWhere = "";
                var tableFk = new HashSet<string>();
                tableView = string.IsNullOrEmpty(tableView) ? tableName : tableView;
                foreach (var fk in lstFk)
                {
                    if (!tableFk.Contains(fk.ForeignKeyTable))
                    {
                        sqlJoin +=
                            $"\nLEFT JOIN {fk.ForeignKeyTable} ON {tableView}.[{fk.ColumnCode}] = {fk.ForeignKeyTable}.[{fk.ForeignKeyCode}]";
                        tableFk.Add(fk.ForeignKeyTable);
                    }
                }

                string sql = string.Empty;

                if (!string.IsNullOrEmpty(sqlJoin))
                {
                    sql = $"SELECT * FROM {tableView} {sqlJoin}";
                }
                else
                {
                    sql = $"SELECT * FROM {tableView} ";
                }

                if (!string.IsNullOrEmpty(condition))
                {
                    sql += $" WHERE {condition} ";
                }

                sql += SqlWithFactoryAndDepartment(connection, user, null, tableName);

                var lstItem = connection.Query(sql).ToList();

                sql = $"SELECT * FROM {SCREENS.SystemOperationView} WHERE [ScreenCode] = @ScreenCode";
                var columns = connection.Query<SystemOperationView>(sql, new { ScreenCode = tableName }).ToList();

                var dynamicList = lstItem.Select(a =>
                {
                    dynamic expando = new ExpandoObject();
                    var expandoDict = (IDictionary<string, object>)expando;
                    ((IDictionary<string, object>)a).TryGetValue("CreatedDateTime", out var valueCreatedDateTime);
                    ((IDictionary<string, object>)a).TryGetValue("CreatedBy", out var valueCreatedBy);
                    ((IDictionary<string, object>)a).TryGetValue("UpdatedDateTime", out var valueUpdatedDateTime);
                    ((IDictionary<string, object>)a).TryGetValue("UpdatedBy", out var valueUpdatedBy);
                    foreach (var prop in columns)
                    {
                        var keyExpando = string.Format("{0}{1}", char.ToLower(prop.ColumnCode[0]),
                            prop.ColumnCode.Substring(1));
                        ((IDictionary<string, object>)a).TryGetValue(prop.ColumnCode, out var value);
                        value = FormatValueView(value);

                        switch (keyExpando.ToLower())
                        {
                            case "id":
                                var idValue = ((IDictionary<string, object>)a).FirstOrDefault().Value;
                                expandoDict["id"] = idValue;
                                break;
                            case "taxrate":
                                expandoDict[keyExpando] = value != null ? $"{value}%" : string.Empty;
                                break;
                            case "logcreate":
                                if (!string.IsNullOrEmpty(valueCreatedDateTime?.ToString()) &&
                                    !string.IsNullOrEmpty(valueCreatedBy?.ToString()))
                                {
                                    expandoDict[keyExpando] = $"{valueCreatedDateTime} - {valueCreatedBy}";
                                }

                                break;
                            case "logupdate":
                                if (!string.IsNullOrEmpty(valueUpdatedDateTime?.ToString()) &&
                                    !string.IsNullOrEmpty(valueUpdatedBy?.ToString()))
                                {
                                    expandoDict[keyExpando] = $"{valueUpdatedDateTime} - {valueUpdatedBy}";
                                }

                                break;
                            case "status":
                                expandoDict["statusCode"] = value?.ToString();

                                value = GetNameDictionary(connection, prop.ForeignKeyTable, prop.ForeignKeyCode,
                                    prop.ForeignKeyName, prop.ForeignKeyDictionary,
                                    value?.ToString() ?? string.Empty);
                                expandoDict[keyExpando] = value;
                                break;
                            default:
                                if (!string.IsNullOrEmpty(prop.ForeignKeyTable) &&
                                    !string.IsNullOrEmpty(value?.ToString()) &&
                                    !string.IsNullOrEmpty(prop.ForeignKeyDictionary))
                                {
                                    value = GetNameDictionary(connection, prop.ForeignKeyTable, prop.ForeignKeyCode,
                                        prop.ForeignKeyName, prop.ForeignKeyDictionary,
                                        value.ToString());
                                }
                                else if (!string.IsNullOrEmpty(prop.ForeignKeyTable) &&
                                         string.IsNullOrEmpty(value?.ToString()))
                                {
                                    ((IDictionary<string, object>)a).TryGetValue(prop.ForeignKeyName, out value);
                                    value = FormatValueView(value);
                                }

                                expandoDict[keyExpando] = value;

                                break;
                        }
                    }

                    return expando;
                }).ToList();

                return dynamicList;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static PaginatedResult<dynamic> GetDataStockReport(SqlConnection connection, string tableName,
            List<SearchRequestDto> listSearch, string supplementaryConditions = "", string user = "", int pageIndex = 0,
            int pageSize = 10)
        {
            try
            {
                string sqlFk =
                    $"SELECT [ColumnCode], [ForeignKeyTable], [ForeignKeyCode] FROM SystemOperationView WHERE ScreenCode = '{tableName}' AND [ForeignKeyTable] IS NOT NULL";

                var lstFk = connection.Query<SystemOperationView>(sqlFk).ToList();
                string sqlJoin = "";
                var tableFk = new HashSet<string>();

                foreach (var fk in lstFk)
                {
                    if (!tableFk.Contains(fk.ForeignKeyTable))
                    {
                        sqlJoin +=
                            $"\nLEFT JOIN {fk.ForeignKeyTable} ON {tableName}.[{fk.ColumnCode}] = {fk.ForeignKeyTable}.[{fk.ForeignKeyCode}]";
                        tableFk.Add(fk.ForeignKeyTable);
                    }
                }

                string sql = $@"SELECT MAX({tableName}.ID) AS Id,
                    {tableName}.ProductCode,
                    MasterItem.ProductName,
                    MasterItem.Unit,
                    MasterWorkCenter.WorkCenterName,
                    MasterLocation.LocationName,
                    {tableName}.WarehouseCode,
                    {tableName}.LocationCode,
                    SUM({tableName}.StartQty) AS StartQty,
                    SUM({tableName}.Quantity) AS Quantity,
                    SUM({tableName}.QuantityNG) AS QuantityNG,
                    SUM({tableName}.QuantityShip) AS QuantityShip,
                    SUM({tableName}.EndQty) AS EndQty,
                    SUM({tableName}.QuantityCarton) AS QuantityCarton,
                    SUM({tableName}.QuantityPallet) AS QuantityPallet,
                    {tableName}.FactoryCode,
                    {tableName}.DepartmentCode,
                    MAX({tableName}.StockInDate) AS StockInDate,
                    MAX(MasterItem.QuantityStockMin) AS QuantityStockMin,
                    MAX(MasterItem.QuantityStockMax) AS QuantityStockMax
                FROM {tableName}";

                List<SearchRequestDto> searchs = new List<SearchRequestDto>();

                listSearch.ForEach(x => x.TableName = tableName);
                foreach (var searchItem in listSearch)
                {
                    searchs.Add(new SearchRequestDto
                    {
                        Negation = searchItem.Negation,
                        ItemCode = searchItem.ItemCode,
                        ItemValue = searchItem.ItemValue,
                        Comparison = searchItem.Comparison,
                        TableName = searchItem.TableName
                    });
                }

                if (string.IsNullOrEmpty(sqlJoin))
                {
                    sql += $" \nWHERE 1 = 1 ";
                }
                else
                {
                    sql += $" {sqlJoin} \nWHERE 1 = 1 ";
                }

                sql += searchs.BuildSqlCondition();

                sql += $@"
                    GROUP BY 
                    {tableName}.WarehouseCode, 
                    {tableName}.LocationCode, 
                    {tableName}.ProductCode, 
                    {tableName}.FactoryCode, 
                    {tableName}.DepartmentCode,
                    MasterItem.ProductName,
                    MasterItem.Unit,
                    MasterWorkCenter.WorkCenterName,
                    MasterLocation.LocationName";

                if (pageSize <= 0 || pageIndex < 0)
                {
                    throw new HdsException(new Message(400, "Invalid page size or page index."));
                }

                var offset = pageIndex * pageSize; // Nếu pageIndex bắt đầu từ 0
                sql += $" ORDER BY (SELECT 1) OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

                var lstItem = connection.Query(sql, new { Offset = offset, PageSize = pageSize }).ToList();

                var countSql = $"SELECT COUNT(*) FROM {tableName} WHERE 1 = 1";
                countSql += listSearch.BuildSqlCondition();
                if (!string.IsNullOrEmpty(supplementaryConditions))
                {
                    countSql += supplementaryConditions.Trim().ToLower().StartsWith("and")
                        ? $"{supplementaryConditions}"
                        : $" AND {supplementaryConditions}";
                }

                var totalRecords = connection.ExecuteScalar<int>(countSql);

                sql = $"SELECT * FROM {SCREENS.SystemOperationView} WHERE [ScreenCode] = @ScreenCode";
                var columns = connection.Query<SystemOperationView>(sql, new { ScreenCode = tableName }).ToList();
                var dynamicList = lstItem.Select(a =>
                {
                    dynamic expando = new ExpandoObject();
                    var expandoDict = (IDictionary<string, object>)expando;
                    ((IDictionary<string, object>)a).TryGetValue("CreatedDateTime", out var valueCreatedDateTime);
                    ((IDictionary<string, object>)a).TryGetValue("CreatedBy", out var valueCreatedBy);
                    ((IDictionary<string, object>)a).TryGetValue("UpdatedDateTime", out var valueUpdatedDateTime);
                    ((IDictionary<string, object>)a).TryGetValue("UpdatedBy", out var valueUpdatedBy);
                    foreach (var prop in columns)
                    {
                        var keyExpando = string.Format("{0}{1}", char.ToLower(prop.ColumnCode[0]),
                            prop.ColumnCode.Substring(1));
                        ((IDictionary<string, object>)a).TryGetValue(prop.ColumnCode, out var value);
                        value = FormatValueView(value);

                        switch (keyExpando.ToLower())
                        {
                            case "id":
                                var idValue = ((IDictionary<string, object>)a).FirstOrDefault().Value;
                                expandoDict["id"] = idValue;
                                break;
                            case "logcreate":
                                expandoDict[keyExpando] = $"{valueCreatedDateTime}/{valueCreatedBy}";
                                break;
                            case "logupdate":
                                expandoDict[keyExpando] = $"{valueUpdatedDateTime}/{valueUpdatedBy}";
                                break;
                            default:
                                if (!string.IsNullOrEmpty(prop.ForeignKeyTable) &&
                                    !string.IsNullOrEmpty(value?.ToString()) &&
                                    !string.IsNullOrEmpty(prop.ForeignKeyDictionary))
                                {
                                    value = GetNameDictionary(connection, prop.ForeignKeyTable, prop.ForeignKeyCode,
                                        prop.ForeignKeyName, prop.ForeignKeyDictionary,
                                        value.ToString());
                                }

                                expandoDict[keyExpando] = value;

                                break;
                        }
                    }

                    return expando;
                }).ToList();

                return new PaginatedResult<dynamic>(dynamicList, totalRecords, pageIndex, pageSize);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion
    }
}