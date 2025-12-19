using Dapper;
using HD_Helpers;
using Libs.Constants;
using Libs.Models.Login;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WebAPI.DataAccess;

namespace WebAPI.Helpers
{
    public partial class HD_CoreHelper
    {
        #region Share

        public static ApplicationDbContext CreateDbContext(string connectionName)
        {
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
                .Build();
            string connectionString = configuration.GetConnectionString(connectionName);

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new ApplicationDbContext(optionsBuilder.Options);

            //var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            //optionsBuilder.UseSqlServer(GetConnectionString(dbName));
            //return new ApplicationDbContext(optionsBuilder.Options);
        }

        public static object FormatValueView(object value, string columnInputType = "")
        {
            if (string.IsNullOrEmpty(value?.ToString())) return null;

            int num = 6;
            if (!string.IsNullOrEmpty(columnInputType))
            {
                switch (columnInputType)
                {
                    case "Text":
                        return value.ToString().Trim();
                    case "Select":
                        return value;
                    case "Number":
                        //return Convert.ToDecimal(value, new CultureInfo("en-US"));
                        decimal dec = Convert.ToDecimal(value, new CultureInfo("en-US"));
                        if (dec == Math.Truncate(dec))
                        {
                            return dec.ToString("N0", new CultureInfo("en-US"));
                        }
                        else
                        {
                            return dec.ToString($"N{num}", new CultureInfo("en-US"));
                        }

                    case "Date":
                        
                        break;
                }
            }
            else
            {
                string[] formatDates =
                {
                    "dd-MM-yyyy", "dd-MM-yyyy HH:mm:ss",
                    "MM-dd-yyyy", "MM-dd-yyyy HH:mm:ss",
                    "dd/MM/yyyy", "dd/MM/yyyy HH:mm:ss",
                    "MM/dd/yyyy", "MM/dd/yyyy HH:mm:ss",
                };
                var d = value.GetType();

                if (value is DateTime valueDateTime || (value is string sdt && DateTime.TryParseExact(sdt, formatDates, CultureInfo.InvariantCulture, DateTimeStyles.None, out valueDateTime)))
                {
                    return valueDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                }
                else if (value is decimal or float or double)
                {
                    //return Convert.ToDecimal(value).ToString("#,##0.####", new CultureInfo("en-US"));
                    decimal dec = Convert.ToDecimal(value, new CultureInfo("en-US"));
                    if (dec == Math.Truncate(dec))
                    {
                        return dec.ToString("N0", new CultureInfo("en-US"));
                    }
                    else
                    {
                        return dec.ToString($"N{num}", new CultureInfo("en-US"));
                    }
                }
            }

            return value;
        }

        public static object FormatValueUpsert(object value, string columnInputType = "")
        {
            if (string.IsNullOrEmpty(value?.ToString())) return null;

            if (!string.IsNullOrEmpty(columnInputType))
            {
                switch (columnInputType)
                {
                    case "text":
                        return value.ToString().Trim();
                    case "autocomplete":
                        return value;
                    case "number":
                        return Convert.ToDecimal(value, new CultureInfo("en-US"));

                    case "date":
                        string[] formatDates =
                        {
                            "dd-MM-yyyy", "dd-MM-yyyy HH:mm:ss",
                            "MM-dd-yyyy", "MM-dd-yyyy HH:mm:ss",
                            "dd/MM/yyyy", "dd/MM/yyyy HH:mm:ss",
                            "MM/dd/yyyy", "MM/dd/yyyy HH:mm:ss",
                        };
                        var d = value.GetType();
                        if (value is DateTime valueDateTime || (value is string sdt && DateTime.TryParseExact(sdt, formatDates, CultureInfo.InvariantCulture, DateTimeStyles.None, out valueDateTime)))
                        {
                            return valueDateTime.ToString("yyyy-MM-dd");
                        }

                        break;

                    default:
                        return value;

                }
            }
            else
            {
                string[] formatDates =
                {
                    "dd-MM-yyyy", "dd-MM-yyyy HH:mm:ss",
                    "MM-dd-yyyy", "MM-dd-yyyy HH:mm:ss",
                    "dd/MM/yyyy", "dd/MM/yyyy HH:mm:ss",
                    "MM/dd/yyyy", "MM/dd/yyyy HH:mm:ss",
                };
                var d = value.GetType();
                if (value is DateTime valueDateTime || (value is string sdt && DateTime.TryParseExact(sdt, formatDates, CultureInfo.InvariantCulture, DateTimeStyles.None, out valueDateTime)))
                {
                    return valueDateTime.ToString("yyyy-MM-dd");
                }
                else if (value is decimal or float or double)
                {
                    return Convert.ToDecimal(value, new CultureInfo("en-US"));
                }
                else if (value is string sd && decimal.TryParse(sd, NumberStyles.Any, new CultureInfo("en-US"), out decimal valueDecimal))
                {
                    return valueDecimal;
                }
            }

            return value;
        }

        public static object FormatValueUpsert(object value, out decimal result)
        {
            value = FormatValueUpsert(string.IsNullOrEmpty(value?.ToString()) ? "0" : value);
            result = Convert.ToDecimal(value);

            return result;
        }

        public static object FormatValueUpsert(object value, out int result)
        {
            value = FormatValueUpsert(string.IsNullOrEmpty(value?.ToString()) ? "0" : value);
            result = Convert.ToInt32(value);

            return result;
        }

        public static string SqlWithFactoryAndDepartment(SqlConnection connection, string user, SqlTransaction transaction, string tableName)
        {
            if (user.ToUpper() != WebApp.USER_ADMIN.ToUpper())
            {
                var sqlAcc = "SELECT * FROM UserAccount WHERE [UserName] = @UserName";

                var acc = connection.Query<UserAccount>(sqlAcc, new { UserName = user }, transaction: transaction).FirstOrDefault();
                if (acc != null)
                {
                    return $@"AND ({tableName}.[DepartmentId] IS NULL OR {tableName}.[DepartmentId] = N'{acc.DepartmentId}')
                               AND ({tableName}.[FactoryId] IS NULL OR {tableName}.[FactoryId] = N'{acc.FactoryId}')";
                }
            }

            return string.Empty;
        }

        public static object CalculateFormula(string formula, Dictionary<string, object> expandoDict, SqlConnection connection, SqlTransaction transaction, string tableName, Guid id)
        {
            var columns = ExtractParameters(formula, "[]");
            foreach (var column in columns)
            {
                decimal data = 0;
                object qtyChange = 0;
                if (!string.IsNullOrEmpty(tableName) && id != Guid.Empty && (column.Replace("[", "").Replace("]", "").ToLower() == "quantity" || column.Replace("[", "").Replace("]", "").ToLower() == "quantityreal"))
                {
                    var sql = $"SELECT * FROM {tableName} WHERE Id = '{id}'";
                    var res = connection.Query(sql, transaction: transaction).FirstOrDefault();
                    if (res != null)
                    {
                        var i = new Dictionary<string, object>(res, StringComparer.OrdinalIgnoreCase);
                        i.TryGetValue(column.Replace("[", "").Replace("]", ""), out var columnValue);
                        columnValue = FormatValueUpsert(columnValue);
                        data = Convert.ToDecimal(columnValue, new CultureInfo("en-US"));
                    }

                    expandoDict.TryGetValue("quantityChange", out qtyChange);
                    qtyChange = FormatValueUpsert(string.IsNullOrEmpty(qtyChange?.ToString()) ? "0" : qtyChange);
                }

                expandoDict.TryGetValue(column.Replace("[", "").Replace("]", ""), out var value);
                value = qtyChange.ToString() == "0" ? value : qtyChange;
                if (string.IsNullOrEmpty(value?.ToString()))
                {
                    value = 0;
                }

                if (value is decimal or float or double or int or long)
                {
                    var valueDecimal = Convert.ToDecimal(value, new CultureInfo("en-US")) + data;
                    var valueStr = valueDecimal.ToString(new CultureInfo("en-US"));
                    if (!valueStr.Contains("."))
                    {
                        valueStr = valueStr + ".0";
                    }
                    formula = formula.Replace(column, valueStr);
                }
                else if (value is string sd && decimal.TryParse(sd, NumberStyles.Any, new CultureInfo("en-US"), out decimal valueDecimal))
                {
                    valueDecimal += data;
                    var valueStr = valueDecimal.ToString(new CultureInfo("en-US"));
                    if (!valueStr.Contains("."))
                    {
                        valueStr = valueStr + ".0";
                    }
                    formula = formula.Replace(column, valueStr);
                }
            }
            var result = Convert.ToDecimal(new System.Data.DataTable().Compute(formula, ""));
            result = result <= 0 ? 0 : result;

            return result;
        }

        private static List<string> ExtractParameters(string input, string type)
        {
            List<string> parameters = new List<string>();
            string pattern = string.Empty;
            switch (type)
            {
                case "@":
                    pattern = @"@\w+"; // Biểu thức chính quy để tìm các từ bắt đầu bằng @
                    break;
                case "[]":
                    pattern = @"\[(.*?)\]"; // Biểu thức chính quy để tìm các phần tử trong []
                    break;
            }

            MatchCollection matches = Regex.Matches(input, pattern);

            foreach (System.Text.RegularExpressions.Match match in matches)
            {
                parameters.Add(match.Value.Trim());
            }

            return parameters;
        }

        public static bool CheckExistColumnOfTable(SqlConnection connection, string tableName, string column, SqlTransaction transaction)
        {
            var sql = $"SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE [TABLE_NAME] = @TableName AND [COLUMN_NAME] = @ColumnName";
            var query = connection.Query(sql, new { TableName = tableName, ColumnName = column }, transaction: transaction).FirstOrDefault();
            if (query != null)
            {
                return true;
            }
            return false;
        }

        public static string GetNumberRandom(SqlConnection connection, string tableName, SqlTransaction transaction)
        {
            string numNew = "";

            var lstItem = GetListDataByConditions(connection, tableName, null, transaction);
            if (lstItem != null && lstItem.Count > 0)
            {
                while (string.IsNullOrEmpty(numNew) || lstItem.FirstOrDefault(a => a.Irfid != null && a.Irfid.Equals(numNew)) != null)
                {
                    numNew = FileHelper.NumberRandom(4);
                }
            }

            return numNew;
        }

        public static decimal PalletNumber(dynamic num1, dynamic num2)
        {
            if (num1 == null || num2 == null) return 0;
            decimal d1 = Convert.ToDecimal(num1, new CultureInfo("en-US"));
            decimal d2 = Convert.ToDecimal(num2, new CultureInfo("en-US"));
            if (d1 == 0 || d2 == 0) return 0;
            decimal result = d1 / d2;
            
            return Math.Ceiling(result);
        }
        #endregion

        public static HashPassword EncryptedPassword(string password, string spice)
        {
            using var rng = RandomNumberGenerator.Create();
            HashPassword hash = new();

            byte[] salt = string.IsNullOrEmpty(spice) ? new byte[16] : Convert.FromBase64String(spice);

            if (string.IsNullOrEmpty(spice))
            {
                rng.GetBytes(salt);
                hash.Spice = Convert.ToBase64String(salt);
            }

            hash.Password = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 100000,
                numBytesRequested: 32));

            return hash;
        }

        public static async Task<UserAccountDto?> FindUserAccountByUserName(string userName)
        {
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
                .Build();
            var connectionString = configuration.GetConnectionString("HD_Cores");
            try
            {
                await using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();
                const string sql = "SELECT TOP 1 * FROM UserAccount WHERE UPPER(UserName) = @UserName";
                var hdCoreUser = await connection.QueryFirstOrDefaultAsync<HdCoreUserAccount>(sql, new { UserName = userName.ToUpper() });
                if (hdCoreUser != null)
                {
                    return new UserAccountDto
                    {
                        IsHdCore = true,
                        UserName = hdCoreUser.UserName,
                        FullName = hdCoreUser.FullName,
                        Email = hdCoreUser.Email,
                        Spice = hdCoreUser.Spice,
                        Password = hdCoreUser.Password,
                        GroupCode = hdCoreUser.UserGroupCode,
                        FactoryCode = hdCoreUser.FactoryCode,
                        DepartmentCode = hdCoreUser.DepartmentCode,
                    };
                }
                // Nếu không có ở HD_Cores thì lấy từ DefaultConnection
                var dbContextProduct = CreateDbContext("DefaultConnection");
                var efUser = await dbContextProduct.UserAccounts.Include(u => u.UserGroup)
                    .Include(userAccount => userAccount.Factory).Include(userAccount => userAccount.Department)
                    .FirstOrDefaultAsync(a => a.UserName.ToUpper() == userName.ToUpper());
                if (efUser != null)
                {
                    return new UserAccountDto
                    {
                        IsHdCore = false,
                        UserName = efUser.UserName,
                        FullName = efUser.FullName,
                        Email = efUser.Email,
                        Spice = efUser.Spice,
                        Password = efUser.Password,
                        UserGroupId = efUser.UserGroupId,
                        GroupCode = efUser.UserGroup?.GroupCode ?? "",
                        FactoryId = efUser.FactoryId,
                        DepartmentId = efUser.DepartmentId,
                        
                    };
                }
                return null;
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
                return null;
            }
        }

    }
}
