using Dapper;
using Libs.Constants;
using Microsoft.CodeAnalysis;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using WebAPI.DataAccess;
using WebAPI.Exceptions;

namespace WebAPI.Helpers;

public partial class HD_CoreHelper
{
    #region Delete

    public static string ValidateDeleteDataOld(SqlConnection connection, IDictionary<string, object> expandoDict,
        List<SystemOperationDelete> systemOperationDeletes, SqlTransaction transaction, string user = "")
    {
        try
        {
            var errorList = "";
            var sql = string.Empty;
            foreach (var data in systemOperationDeletes)
            {
                if (!string.IsNullOrEmpty(data.TableName))
                {
                    var tableCheck = data.TableName;
                    var conditionCheck = string.Empty;
                    var conditionKey = data.Condition.Split(',');
                    var conditionValue = data.Condition.Split(',');
                    for (var i = 0; i < conditionKey.Length; i++)
                        conditionCheck += string.IsNullOrEmpty(conditionCheck)
                            ? $"[{conditionKey[i].Trim()}] = N'{expandoDict[conditionValue[i].Trim()]}' "
                            : $"AND [{conditionKey[i].Trim()}] = N'{expandoDict[conditionValue[i].Trim()]}' ";

                    conditionCheck += string.IsNullOrEmpty(data.Condition) ? "" : data.Condition;
                    conditionCheck += SqlWithFactoryAndDepartment(connection, user, transaction, tableCheck);

                    sql = $"SELECT * FROM {tableCheck} WHERE {conditionCheck}";
                    var itemCheck = connection.Query(sql, transaction: transaction).FirstOrDefault();
                    if (itemCheck != null)
                    {
                        errorList += "Không thể xóa";
                        return errorList;
                    }
                }

                if (!string.IsNullOrEmpty(data.TableName))
                {
                    var tableDelete = data.TableName;
                    var conditionDelete = string.Empty;
                    var conditionKey = data.Condition.Split(',');
                    var conditionValue = data.Condition.Split(',');
                    for (var i = 0; i < conditionKey.Length; i++)
                        conditionDelete += string.IsNullOrEmpty(conditionDelete)
                            ? $"[{conditionKey[i].Trim()}] = N'{expandoDict[conditionValue[i].Trim()]}' "
                            : $"AND [{conditionKey[i].Trim()}] = N'{expandoDict[conditionValue[i].Trim()]}' ";

                    conditionDelete += string.IsNullOrEmpty(data.Condition) ? "" : data.Condition;
                    conditionDelete += SqlWithFactoryAndDepartment(connection, user, transaction, tableDelete);

                    sql = $"SELECT * FROM {tableDelete} WHERE {conditionDelete}";
                    var itemDelete = connection.Query(sql, transaction: transaction).FirstOrDefault();
                    if (itemDelete == null)
                    {
                        errorList += "Không thể xóa";
                        return errorList;
                    }

                    var itemDict = new Dictionary<string, object>((IDictionary<string, object>)itemDelete,
                        StringComparer.OrdinalIgnoreCase);
                    sql = $"DELETE FROM {tableDelete} WHERE [Id] = @Id";
                    var resDelete = connection.Execute(sql, new { Id = itemDict["ID"] }, transaction);
                    if (resDelete <= 0)
                    {
                        errorList += $"Không thể xóa";
                        return errorList;
                    }
                }
            }

            return errorList;
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    public static string DeleteDataOld(SqlConnection connection, string tableName, string condition,
        SqlTransaction transaction, string user = "")
    {
        var sql = $"DELETE FROM {tableName} WHERE {condition}";
        connection.Execute(sql, transaction: transaction);

        return string.Empty;
    }

    public static void ValidateDelete(SqlConnection connection, SqlTransaction transaction, string tableName,
        List<string> ids)
    {
        var sql = $"SELECT * FROM {SCREENS.SystemOperationDelete} WHERE [ScreenCode] = @ScreenCode";
        var configs = connection.Query<SystemOperationDelete>(sql, new { ScreenCode = tableName }, transaction)
            .ToList();

        var errorMessages = new List<string>();

        foreach (var config in configs)
        {
            if (string.IsNullOrEmpty(config.TableName) || string.IsNullOrEmpty(config.TableType))
                continue;

            if (config.TableType.Equals("Validate", StringComparison.OrdinalIgnoreCase))
            {
                var sqlCheck =
                    $"SELECT COUNT(*) FROM {config.TableName} {config.Condition.Replace("= @Id", "IN @Ids")}";
                var count = connection.ExecuteScalar<int>(sqlCheck, new { Ids = ids }, transaction);

                if (count > 0)
                {
                    string paramValue = "";
                    if (!string.IsNullOrEmpty(config.MessageParams))
                    {
                        var sqlGetValue = $"SELECT DISTINCT {config.MessageParams} FROM {tableName} WHERE Id IN @Ids";
                        var values = connection.Query<string>(sqlGetValue, new { Ids = ids }, transaction).ToList();
                        paramValue = string.Join(", ", values);
                    }

                    var msg = string.IsNullOrEmpty(config.MessageException)
                        ? $"Không thể xóa vì dữ liệu tồn tại trong {config.TableName}"
                        : config.MessageException.Replace("{0}", paramValue);

                    errorMessages.Add(msg);
                }
            }
        }

        if (errorMessages.Count > 0)
        {
            transaction.Rollback();
            throw new HdsException(new Message(400, string.Join("; ", errorMessages)));
        }
    }


    public static void DeleteData(SqlConnection connection, string tableName, List<string> ids,
        SqlTransaction transaction)
    {
        var sqlDelete = $"DELETE FROM {tableName} WHERE [Id] IN @Ids";
        connection.Execute(sqlDelete, new { Ids = ids }, transaction);
    }

    #endregion
}