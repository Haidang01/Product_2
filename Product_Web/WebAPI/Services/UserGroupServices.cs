using HD_Helpers;
using Libs.Models.Commons;
using Libs.Models.SystemPermission;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.DataAccess;
using static Libs.Constants.WebApp;
using Libs.Constants;
using OfficeOpenXml;
using System.IO;
using WebAPI.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using WebAPI.Helpers;
using System.Dynamic;

namespace WebAPI.Services
{
    public class UserGroupServices : BaseServices
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly CommonServices _commonServices;

        private readonly string templateFilePath = FilePaths.UserGroup;
        private readonly string tableName = SCREENS.UserGroup;

        private  readonly CacheService  _cacheService;

        public UserGroupServices(IHttpContextAccessor accesor, ApplicationDbContext dbContext,
            CommonServices commonService, CacheService cacheService, IConfiguration config) : base(accesor, config)
        {
            _dbContext = dbContext;
            _commonServices = commonService;
            _cacheService = cacheService;

        }

        public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
        {
            await using var connection = new SqlConnection(CONNECTION_STRING);

            var condition = $"UserGroupCode != N'{GROUP_ADMIN}'";
            var listSearch = dictionaryData.ConvertToListSearch();
            var dynamicList = HD_CoreHelper.GetDataSearch(connection, tableName, listSearch, condition,
                pageSize: pageSize, pageIndex: pageIndex);

            return dynamicList;
        }

        public async Task<object> GetDataById(Guid id)
        {
            using var connection = new SqlConnection(CONNECTION_STRING);
            var model = HD_CoreHelper.GetDataDetail(connection, tableName, id);
            return model;
        }

        public async Task Delete(List<Guid> ids)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            connection.Open();
            await using var transaction = connection.BeginTransaction();
            var idList = string.Join(",", ids.Select(id => $"'{id}'"));
            var condition = $"[ID] IN ({idList})";
            var errorList = HD_CoreHelper.DeleteDataOld(connection, tableName, condition, transaction);

            if (!string.IsNullOrEmpty(errorList))
            {
                transaction.Rollback();
                throw new HdsException(new Message(400, errorList));
            }

            transaction.Commit();
        }

        public async Task<int> Upsert(ExpandoObject data)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();
            
            HD_CoreHelper.ValidateUpsert(connection, transaction, tableName, data, out var results, _userName);
            HD_CoreHelper.UpsertData(connection, transaction, tableName, results, _userName);

            await transaction.CommitAsync();
            return 0;
        }

        public async Task<string> DownloadTemplate()
        {
            byte[] excelBytes;
            // Load the template file using ExcelPackage
            var templateFile = new FileInfo(templateFilePath);
            using (var templatePackage = new ExcelPackage(templateFile))
            {
                ExcelWorksheet worksheet = templatePackage.Workbook.Worksheets[0];
                excelBytes = templatePackage.GetAsByteArray();
            }

            string base64String = Convert.ToBase64String(excelBytes);
            return base64String;
        }

        public async Task<bool> UploadData(string base64String)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            HD_CoreHelper.ValidateUpload(connection, tableName, base64String, transaction, out List<SystemOperationUpsert> columns, out List<ExpandoObject> listData, out int rowIndex);
            HD_CoreHelper.UploadData(connection, transaction, tableName, columns, listData, _userName);

            await transaction.CommitAsync();
            return true;
        }

        public async Task<SystemPermissionViewModel> GetModalPermission(Guid id)
        {
            var modalData = new SystemPermissionViewModel();

            var groupCode = _dbContext.UserGroups.FirstOrDefaultAsync(a => a.Id == id).Result.GroupCode;
            modalData.GroupCode = groupCode;
            modalData.Groups = await _commonServices.GetUserGroupCombobox(_dbContext);

            if (id != Guid.Empty)
            {
                var permissions = new List<SystemPermissionUpsertModel>();
                var screenCodes = await _dbContext.UserGroupPermissions
                    .Where(s => _account.GroupCode == WebApp.GROUP_ADMIN || (s.FactoryId == _account.FactoryId && s.DepartmentId == _account.DepartmentId))
                    .Where(a => a.UserGroup.GroupCode == groupCode).Select(s => s.ScreenCode).Distinct().ToListAsync();
                foreach (var screenCode in screenCodes)
                {
                    var permission = new SystemPermissionUpsertModel();
                    var actions = await _dbContext.UserGroupPermissions
                        .Where(s => _account.GroupCode == WebApp.GROUP_ADMIN || (s.FactoryId == _account.FactoryId && s.DepartmentId == _account.DepartmentId))
                        .Where(a => a.UserGroup.GroupCode == groupCode && a.ScreenCode == screenCode).Select(s => s.ActionCode)
                        .ToListAsync();

                    permission.GroupCode = groupCode;
                    permission.ScreenCode = screenCode;
                    permission.Actions.AddRange(actions);

                    permissions.Add(permission);
                }

                modalData.Permissions = permissions;
            }

            return modalData;
        }

        public async Task<bool> UpsertPermission(List<SystemPermissionUpsertModel> data)
        {
            StringHelper.TrimAllString(data);
            foreach (var permission in data)
            {
                if (permission.Actions == null || permission.Actions.Count <= 0)
                {
                    throw new HdsException(new Message(400, "Chưa chọn quyền"));
                }

                var permissions = await _dbContext.UserGroupPermissions
                    .Where(s => _account.GroupCode == WebApp.GROUP_ADMIN || (s.FactoryId == _account.FactoryId && s.DepartmentId == _account.DepartmentId))
                    .Where(p => p.UserGroup.GroupCode == permission.GroupCode).ToListAsync();
                if (permissions.Count > 0)
                {
                    //Xoá tất cả quyền thuộc nhóm đó
                    var deletePermission = await _dbContext.UserGroupPermissions
                        .Where(s => _account.GroupCode == WebApp.GROUP_ADMIN || (s.FactoryId == _account.FactoryId && s.DepartmentId == _account.DepartmentId))
                        .Where(a => a.UserGroup.GroupCode == permission.GroupCode).ToListAsync();
                    _dbContext.RemoveRange(deletePermission);
                }

                foreach (var action in permission.Actions)
                {
                    var checkPermission = await _dbContext.UserGroupPermissions
                        .Where(s => _account.GroupCode == WebApp.GROUP_ADMIN || (s.FactoryId == _account.FactoryId && s.DepartmentId == _account.DepartmentId))
                        .Where(a =>
                            a.UserGroup.GroupCode == permission.GroupCode && a.ScreenCode == permission.ScreenCode &&
                            a.ActionCode == action).ToListAsync();

                    //Insert thêm quyền hạn mới
                    if (checkPermission != null)
                    {
                        var newPermissions = new UserGroupPermission();
                        var group = await _commonServices.GetUserGroup(_dbContext, permission.GroupCode);
                        newPermissions.UserGroupId = group.Id;
                        newPermissions.ScreenCode = permission.ScreenCode;
                        newPermissions.ActionCode = action;

                        newPermissions.CreatedDateTime = DateTime.Now;
                        newPermissions.CreatedBy = _userName;
                        newPermissions.UpdatedVersionNo = 0;
                        newPermissions.FactoryId = _account.FactoryId;
                        newPermissions.DepartmentId = _account.DepartmentId;
                        await _dbContext.UserGroupPermissions.AddAsync(newPermissions);
                    }
                }
            }

            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<ServiceResponseModel> Update(SystemPermissionUpsertModel data)
        {
            StringHelper.TrimAllString(data);
            ServiceResponseModel res = new();
            try
            {
                var permissions = await _dbContext.UserGroupPermissions
                    .Where(s => _account.GroupCode == WebApp.GROUP_ADMIN || (s.FactoryId == _account.FactoryId && s.DepartmentId == _account.DepartmentId))
                    .Where(p => p.UserGroup.GroupCode == data.GroupCode).ToListAsync();
                if (permissions.Count > 0)
                {
                    _dbContext.RemoveRange(permissions);
                }

                foreach (var action in data.Actions)
                {
                    var checkPermission = await _dbContext.UserGroupPermissions
                        .Where(s => _account.GroupCode == WebApp.GROUP_ADMIN || (s.FactoryId == _account.FactoryId && s.DepartmentId == _account.DepartmentId))
                        .Where(a =>
                            a.UserGroup.GroupCode == data.GroupCode && a.ScreenCode == data.ScreenCode && a.ActionCode == action)
                        .ToListAsync();

                    //Insert thêm quyền hạn mới
                    if (checkPermission != null)
                    {
                        var newPermissions = new UserGroupPermission();
                        var group = await _commonServices.GetUserGroup(_dbContext, data.GroupCode);
                        newPermissions.UserGroupId = group.Id;
                        newPermissions.ScreenCode = data.ScreenCode;
                        newPermissions.ActionCode = action;
                        newPermissions.FactoryId = _account.FactoryId;
                        newPermissions.DepartmentId = _account.DepartmentId;

                        newPermissions.CreatedDateTime = DateTime.Now;
                        newPermissions.CreatedBy = _userName;
                        newPermissions.UpdatedVersionNo = 0;
                        await _dbContext.UserGroupPermissions.AddAsync(newPermissions);
                    }
                }

                await _dbContext.SaveChangesAsync();

                var groupCode = data.GroupCode;

                var accounts = await _dbContext.VwUserAccounts.Where(x => x.UserGroupCode == groupCode).AsNoTracking()
                    .ToListAsync();
                foreach (var account in accounts)
                {
                    await _cacheService.UpdatePermissions(account);
                }
            }
            catch (Exception ex)
            {
                return res.OnException(message: ex.Message);
            }

            return res.OnSuccess();
        }

    }
}