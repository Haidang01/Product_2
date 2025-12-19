using Dapper;
using Libs.Constants;
using Libs.Models.Commons;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using WebAPI.DataAccess;
using WebAPI.Exceptions;

namespace WebAPI.Helpers;

public partial class HD_CoreHelper
{
    #region Detail

    public static object GetDataDetail(SqlConnection connection, string screenCode, Guid id, string user = "")
    {
        var sql = $"SELECT * FROM {SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
        var columns = connection.Query<SystemOperationUpsert>(sql, new { ScreenCode = screenCode }).ToList();

        var tableName = columns[0].TableName;

        var lstColumn = new List<SystemOperationUpsert>();
        foreach (var column in columns)
        {
            lstColumn.Add(column);

            if (!string.IsNullOrEmpty(column.InputType))
            {
                var inputType = column.InputType.Trim().ToLower();

                if (inputType is "autocomplete" or "selectmultiple")
                {
                    var obj = new SystemOperationUpsert();
                    obj.Id = column.Id;
                    obj.ScreenCode = column.ScreenCode;
                    obj.ColumnCode = $"{column.ColumnCode}Ls";
                    obj.ColumnName = column.ColumnName;
                    obj.InputType = column.InputType;
                    obj.DataType = column.DataType;
                    obj.ColumnLimit = column.ColumnLimit;
                    obj.AllowNull = column.AllowNull;
                    obj.DefaultValue = column.DefaultValue;
                    obj.ReadOnly = column.ReadOnly;
                    obj.RowOrder = column.RowOrder;
                    obj.ColumnOrder = column.ColumnOrder;
                    obj.ForeignKeyTable = column.ForeignKeyTable;
                    obj.ForeignKeyCode = column.ForeignKeyCode;
                    obj.ForeignKeyName = column.ForeignKeyName;
                    obj.UniqueKey = column.UniqueKey;
                    obj.OnInput = column.OnInput;
                    obj.OnChange = column.OnChange;
                    obj.Formula = column.Formula;

                    lstColumn.Add(obj);
                    continue;
                }
            }
        }

        var attributes = lstColumn
            .Select(prop =>
            {
                var type = "object";

                return (Name: prop.ColumnCode, Type: type);
            })
            .ToList();

        var className = "MyModel";
        var generatedModel = GenerateModel(className, attributes);
        var model = CompileAndCreateInstance(generatedModel, className);

        if (id == Guid.Empty)
        {
            MapItemToModel(connection, lstColumn, model, null, user);
        }
        else
        {
            sql = $"SELECT * FROM {tableName} WHERE [Id] = @Id";
            var item = connection.Query(sql, new { Id = id }).FirstOrDefault();
            if (item is null) throw new HdsException(ErrorMessages.EntityNotFound(tableName, id));
            MapItemToModel(connection, lstColumn, model, item, user);
        }

        return model;
    }

    private static string GenerateModel(string className, List<(string Name, string Type)> attributes)
    {
        var sb = new StringBuilder();

        // Bắt đầu định nghĩa class
        sb.AppendLine($"using System;");
        sb.AppendLine($"public class {className}");
        sb.AppendLine("{");

        // Tạo các thuộc tính
        foreach (var (name, type) in attributes) sb.AppendLine($"    public {type} {name} {{ get; set; }}");

        // Kết thúc class
        sb.AppendLine("}");

        return sb.ToString();
    }

    private static object CompileAndCreateInstance(string sourceCode, string className)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(sourceCode);

        var references = AppDomain.CurrentDomain.GetAssemblies()
            .Where(asm => !asm.IsDynamic && !string.IsNullOrEmpty(asm.Location))
            .Select(asm => MetadataReference.CreateFromFile(asm.Location))
            .ToList();

        var compilation = CSharpCompilation.Create(
            "DynamicAssembly",
            new[] { syntaxTree },
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        );

        using var ms = new MemoryStream();
        var result = compilation.Emit(ms);

        if (!result.Success)
        {
            var errors = string.Join("\n",
                result.Diagnostics.Where(diag => diag.Severity == DiagnosticSeverity.Error));
            throw new Exception("Compilation failed: \n" + errors);
        }

        ms.Seek(0, SeekOrigin.Begin);
        var assembly = Assembly.Load(ms.ToArray());
        var type = assembly.GetType(className);

        return Activator.CreateInstance(type);
    }

    private static void MapItemToModel(SqlConnection connection, List<SystemOperationUpsert> columns, object model,
        object item, string user)
    {
        try
        {
            var modelType = model.GetType();

            foreach (var prop in modelType.GetProperties())
            {
                object value = null;
                var column = columns.FirstOrDefault(a => a.ColumnCode == prop.Name);

                if (prop.Name.ToLower().EndsWith("ls"))
                {
                    column = columns.FirstOrDefault(a => a.ColumnCode == prop.Name.Substring(0, prop.Name.Length - 2));
                    if (column == null) continue;

                    value = !string.IsNullOrEmpty(column?.SelectCommand)
                        ? GetDataCombobox(connection, column.SelectCommand, column?.ForeignKeyTable, user)
                        : new List<ComboboxModel>();

                    prop.SetValue(model, value);
                }
                else
                {
                    if (column == null)
                    {
                        continue;
                    }

                    if (item == null) continue;

                    var expandoDict = new Dictionary<string, object>((IDictionary<string, object>)item,
                        StringComparer.OrdinalIgnoreCase);
                    expandoDict.TryGetValue(prop.Name, out value);

                    if (!string.IsNullOrEmpty(column.ForeignKeyTable))
                    {
                        string foreignKeyId = string.IsNullOrEmpty(column.ForeignKeyId)
                            ? column.ColumnCode
                            : column.ForeignKeyId;
                        expandoDict.TryGetValue(foreignKeyId, out var paramId);

                        if (paramId == null)
                        {
                            continue;
                        }

                        var selectCommand =
                            $"SELECT {column.ForeignKeyCode} FROM {column.ForeignKeyTable} WHERE Id = @Id";
                        var valueObject = connection.Query<dynamic>(selectCommand, new { Id = paramId })
                            .FirstOrDefault();

                        var dict = (IDictionary<string, object>)valueObject;
                        dict.TryGetValue(column.ForeignKeyCode, out var objectValue);
                        value = objectValue;
                    }
                    else if (column.ColumnCode.Contains("Date") && value != null)
                    {
                        value = DateTime.ParseExact(value.ToString(), "yyyyMMdd", null).ToString("yyyy-MM-dd");
                    }
                    else if (prop.Name.ToLower() == "updateddescription")
                    {
                        value = string.Empty;
                    }

                    prop.SetValue(model, value);
                }
            }
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public static List<ComboboxModel> GetDictionaryCombobox(SqlConnection connection, string tableName,
        string columnCode, string columnName, string condition, string itemKey)
    {
        List<ComboboxModel> ls = new();

        var sql = $"SELECT * FROM {tableName} WHERE [DictionaryCode] = '{itemKey}'";
        if (!string.IsNullOrEmpty(condition)) sql += $" AND {condition}";
        var datas = connection.Query(sql).ToList();
        if (datas != null && datas.Count > 0)
            foreach (var item in datas)
            {
                var expandoDict = new Dictionary<string, object>((IDictionary<string, object>)item,
                    StringComparer.OrdinalIgnoreCase);
                var combobox = new ComboboxModel();
                combobox.Value = expandoDict[columnCode].ToString();
                combobox.Label = expandoDict[columnName].ToString();
                ls.Add(combobox);
            }

        return ls;
    }

    public static List<ComboboxModel> GetDataCombobox(SqlConnection connection, string selectCommand, string tableName,
        string user)
    {
        var sql = selectCommand;
        sql += SqlWithFactoryAndDepartment(connection, user, null, tableName);

        var ls = connection.Query<ComboboxModel>(sql).ToList();
        return ls;
    }

    public static List<ComboboxModel> GetDataCombobox(SqlConnection connection, string tableName,
        string columnCode, string columnName, string condition, string user)
    {
        List<ComboboxModel> ls = new();
        if (tableName is null) return ls;

        var sql = "";
        if (string.IsNullOrEmpty(columnName))
            sql = $"SELECT DISTINCT({columnCode}) FROM {tableName} WHERE 1 = 1 ";
        else
            sql = $"SELECT DISTINCT({columnCode}), {columnName} FROM {tableName} WHERE 1 = 1 ";

        if (!string.IsNullOrEmpty(condition)) sql += $" AND {condition}";

        sql += SqlWithFactoryAndDepartment(connection, user, null, tableName);

        var datas = connection.Query(sql).ToList();
        if (datas != null && datas.Count > 0)
        {
            ls.Add(new ComboboxModel
            {
                Label = string.Empty,
                Value = string.Empty,
                Description = string.Empty
            });
            foreach (var item in datas)
            {
                var expandoDict = new Dictionary<string, object>((IDictionary<string, object>)item,
                    StringComparer.OrdinalIgnoreCase);
                var combobox = new ComboboxModel();
                combobox.Value = expandoDict[columnCode];
                combobox.Label = string.IsNullOrEmpty(columnName)
                    ? $"{expandoDict[columnCode]}"
                    : $"{expandoDict[columnCode]} ({expandoDict[columnName]})";
                ls.Add(combobox);
            }
        }

        return ls;
    }

    #endregion
}