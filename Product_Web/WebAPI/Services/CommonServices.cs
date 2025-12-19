using Dapper;
using HD_ExcelHelper;
using HD_Helpers.Models;
using Libs.Constants;
using Libs.Helpers;
using Libs.Models.Commons;
using Libs.Models.SystemUploadConfig;
using Microsoft.AspNetCore.Http;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using HD_Helpers;
using OfficeOpenXml;
using WebAPI.DataAccess;
using WebAPI.Helpers;
using static Libs.Constants.WebApi;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using DateFormat = Libs.Constants.DateFormat;

namespace WebAPI.Services
{
    public class CommonServices : BaseServices
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IConfiguration _configuration;

        public CommonServices(IHttpContextAccessor accesor, ApplicationDbContext dbContext, IConfiguration config) :
            base(accesor, config)
        {
            _dbContext = dbContext;
            _configuration = config;
        }

        public async Task<PaginatedResult<dynamic>> GetData(string screenCode,
            Dictionary<string, string> dictionaryData, int pageSize,
            int pageIndex)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            var listSearch = dictionaryData.ConvertToListSearch();
            var dynamicList = HD_CoreHelper.GetDataSearch(connection, screenCode, listSearch, pageSize: pageSize,
                pageIndex: pageIndex);

            return dynamicList;
        }

        public async Task<object> GetDataById(string screenCode, Guid id)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            var model = HD_CoreHelper.GetDataDetail(connection, screenCode, id);
            return model;
        }

        public async Task<int> Upsert(string screenCode, ExpandoObject data)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            HD_CoreHelper.ValidateUpsert(connection, transaction, screenCode, data, out var results, _userName);
            HD_CoreHelper.UpsertData(connection, transaction, screenCode, results, _userName);

            await transaction.CommitAsync();
            return 0;
        }

        public async Task<bool> UploadData(string screenCode, string base64String)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            HD_CoreHelper.ValidateUpload(connection, screenCode, base64String, transaction, out var columns,
                out var listData, out var rowIndex);
            HD_CoreHelper.UploadData(connection, transaction, screenCode, columns, listData, _userName);

            await transaction.CommitAsync();
            return true;
        }

        public Task<string> DownloadTemplate(string screenCode)
        {
            string fieldName = screenCode + "_TemplateImport";
            var field = typeof(FilePath).GetField(fieldName, BindingFlags.Public | BindingFlags.Static);
            var templateFilePath = field.GetValue(null)?.ToString();

            byte[] excelBytes;
            var templateFile = new FileInfo(templateFilePath);
            using (var templatePackage = new ExcelPackage(templateFile))
            {
                var worksheet = templatePackage.Workbook.Worksheets[0];

                worksheet.Cells["B1"].Value = _account.FactoryId;
                worksheet.Cells["B2"].Value = _account.DepartmentId;

                excelBytes = templatePackage.GetAsByteArray();
            }

            return Task.FromResult(Convert.ToBase64String(excelBytes));
        }

        public async Task Delete(string screenCode, List<string> ids)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();
            HD_CoreHelper.ValidateDelete(connection, transaction, screenCode, ids);
            HD_CoreHelper.DeleteData(connection, screenCode, ids, transaction);
            await transaction.CommitAsync();
        }

        #region Master Item

        public async Task<List<ComboboxModel>> GetMasterItemCombobox(ApplicationDbContext db,
            string? classification = null,
            List<string>? listFilterProductCode = null)
        {
            List<ComboboxModel> ls = new();
            string sqlProduct = "SELECT * FROM MasterItem WHERE 1 = 1 ";

            if (classification == MasterItemType.Raw || classification == MasterItemType.SemiFg ||
                classification == MasterItemType.Fg)
            {
                sqlProduct += $" AND [Classification] = @Classification ";
            }
            else if (classification == MasterItemType.SemiFg)
            {
                sqlProduct += $" AND [Classification] IN (@Material, @SemiProduct) ";
            }
            else if (classification == MasterItemType.SemiFg)
            {
                sqlProduct += $" AND [Classification] IN (@SemiProduct, @Product) ";
            }

            if (listFilterProductCode != null && listFilterProductCode.Any())
            {
                var listJoinString = string.Join(", ", listFilterProductCode.Select(p => $"'{p}'"));
                sqlProduct += $" AND ProductCode IN ({listJoinString})";
            }

            sqlProduct += SqlWithFactoryAndDepartment(db);

            var parameters = new[]
            {
                // new SqlParameter("@Classification", classification),
                new SqlParameter("@Material", MasterItemType.Raw),
                new SqlParameter("@SemiProduct", MasterItemType.SemiFg),
                new SqlParameter("@Product", MasterItemType.Fg)
            };

            var listItem = db.MasterItems.FromSqlRaw(sqlProduct, parameters).AsNoTracking().ToList();

            if (listItem != null && listItem.Count > 0)
            {
                ls.Add(new ComboboxModel()
                {
                    Value = string.Empty,
                    Label = string.Empty,
                    Description = string.Empty
                });
                foreach (var item in listItem)
                {
                    ComboboxModel combobox = new ComboboxModel();
                    combobox.Value = item.ProductCode;
                    combobox.Label = $"{item.ProductCode} ({item.ProductName})";
                    combobox.Description = item.CustomerProductCode;
                    ls.Add(combobox);
                }
            }

            return ls;
        }

        public async Task<List<ComboboxModel>> GetProductComboboxAsync(
            List<string> types = null,
            string placeholderLabel = "Chọn")
        {
            var query = _dbContext.MasterItems.AsQueryable();

            query = query.Where(a =>
                a.Factory.FactoryCode == _account.FactoryCode &&
                a.Department.WorkCenterCode == _account.DepartmentCode);

            var items = await query
                .Select(a => new ComboboxModel
                {
                    Value = a.ProductCode,
                    Label = $"{a.ProductCode} ({a.ProductName})"
                })
                .ToListAsync();

            items.Insert(0, new ComboboxModel { Value = "", Label = placeholderLabel });
            return items;
        }

        public MasterItem GetMasterItemByProductCode(ApplicationDbContext db, string code)
        {
            string sql = $"SELECT * FROM MasterItem WHERE [ProductCode] = '{code}' ";
            sql += SqlWithFactoryAndDepartment(db);
            var item = db.MasterItems.FromSqlRaw(sql).FirstOrDefault();
            return item;
        }

        #endregion

        #region Master WorkCenter

        public async Task<List<ComboboxModel>> GetMasterWorkCenterCombobox(ApplicationDbContext db, string group = "",
            string warehouseType = "")
        {
            List<ComboboxModel> ls = new();
            string sql = $"SELECT * FROM MasterWorkCenter WHERE 1 = 1 ";
            if (group.Equals(WorkCenterGroup.WarehouseAndCenter))
            {
                sql += string.IsNullOrEmpty(group)
                    ? ""
                    : $" AND [WorkCenterGroup] IN ('{WorkCenterGroup.Warehouse}', '{WorkCenterGroup.Center}') ";
            }
            else if (group.Equals(WorkCenterGroup.Warehouse))
            {
                sql += string.IsNullOrEmpty(group) ? "" : $" AND [WorkCenterGroup] IN ('{WorkCenterGroup.Warehouse}') ";
            }
            else
            {
                sql += string.IsNullOrEmpty(group) ? "" : $"AND [WorkCenterGroup] = '{group}' ";
            }

            if ((group.Equals(WorkCenterGroup.Warehouse) || group.Equals(WorkCenterGroup.WarehouseAndCenter)) &&
                !string.IsNullOrEmpty(warehouseType))
            {
                if (warehouseType.Equals(WarehouseType.Material) || warehouseType.Equals(WarehouseType.Line) ||
                    warehouseType.Equals(WarehouseType.Product))
                {
                    sql += $" AND [Type] = '{warehouseType}' ";
                }
                else if (warehouseType.Equals(WarehouseType.MaterialAndLine))
                {
                    sql += $" AND [Type] IN ('{WarehouseType.Material}', '{WarehouseType.Line}') ";
                }
                else if (warehouseType.Equals(WarehouseType.MaterialAndProduct))
                {
                    sql += $" AND [Type] IN ('{WarehouseType.Material}', '{WarehouseType.Product}') ";
                }
            }

            sql += SqlWithFactoryAndDepartment(db);

            var listItem = await db.MasterWorkCenters.FromSqlRaw(sql).AsNoTracking().ToListAsync();
            if (listItem != null && listItem.Count > 0)
            {
                ls.Add(new ComboboxModel()
                {
                    Value = string.Empty,
                    Label = string.Empty,
                    Description = string.Empty
                });
                foreach (var item in listItem)
                {
                    ComboboxModel combobox = new ComboboxModel();
                    combobox.Value = item.WorkCenterCode;
                    combobox.Label = $"{item.WorkCenterCode} ({item.WorkCenterName})";
                    combobox.Type = item.WarehouseType;
                    combobox.Description =
                        (group == WorkCenterGroup.Warehouse ||
                         group == WorkCenterGroup.WarehouseAndCenter)
                            ? item.WarehouseType == WarehouseType.Material ? "M" :
                            item.WarehouseType == WarehouseType.Product ? "P" : "S"
                            : "";
                    ls.Add(combobox);
                }
            }

            return ls;
        }

        #endregion

        public async Task<List<ComboboxModel>> GetUserGroupCombobox(ApplicationDbContext db)
        {
            List<ComboboxModel> listCombobox = new();
            var listItem = await db.VwUserGroups
                .Where(s => _account.GroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode &&
                                                                         s.DepartmentCode == _account.DepartmentCode))
                .ToListAsync();

            if (listItem != null && listItem.Count > 0)
            {
                listCombobox.Add(new ComboboxModel(string.Empty, "Xin chọn"));
                foreach (var item in listItem)
                {
                    ComboboxModel combobox = new(item.GroupCode, item.GroupName);
                    listCombobox.Add(combobox);
                }
            }

            return listCombobox;
        }

        public async Task<UserGroup> GetUserGroup(ApplicationDbContext db, string groupCode)
        {
            var group = await db.UserGroups.FirstOrDefaultAsync(a => a.GroupCode == groupCode);
            return group;
        }

        public string SqlWithFactoryAndDepartment(ApplicationDbContext db, string tableName = "")
        {
            var groupAdmin = db.UserGroups.FirstOrDefault(f => f.GroupCode == WebApp.GROUP_ADMIN);

            if (_account.UserGroupId == groupAdmin.Id || string.IsNullOrEmpty(_account.FactoryCode) &&
                string.IsNullOrEmpty(_account.DepartmentCode))
            {
                return string.Empty;
            }

            string sql = string.IsNullOrEmpty(tableName)
                ? $" and [FactoryCode] = N'{_account.FactoryCode}' and [DepartmentCode] = N'{_account.DepartmentCode}' "
                : $" and {tableName}.[FactoryCode] = N'{_account.FactoryCode}' and {tableName}.[DepartmentCode] = N'{_account.DepartmentCode}' ";
            return sql;
        }

        public string GetDictionaryValue(Dictionary<string, string> dictionary, string key)
        {
            key = key ?? string.Empty;
            if (dictionary?.ContainsKey(key) ?? false)
            {
                return dictionary[key];
            }

            return string.Empty;
        }

        public async Task<List<ComboboxModel>> GetSystemDictionaryCombobox(string code, bool includeEmpty = true)
        {
            List<ComboboxModel> listCombobox = new();
            var listItem = await _dbContext.SystemDictionaries
                .Where(s => s.DictionaryCode == code)
                .ToListAsync();

            if (listItem.Count > 0)
            {
                if (includeEmpty)
                    listCombobox.Add(new ComboboxModel(string.Empty, "Xin chọn"));

                listCombobox.AddRange(
                    listItem.Select(item => new ComboboxModel(item.DictionaryItemKey, item.DictionaryItemValue))
                );
            }

            return listCombobox;
        }
    }
}