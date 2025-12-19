using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using WebAPI.DataAccess;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Libs.Models.Commons;
using Libs.Constants;
using HD_Helpers;
using System.IO;
using OfficeOpenXml;
using Microsoft.Data.SqlClient;
using WebAPI.Helpers;
using Microsoft.Extensions.Configuration;
using System.Dynamic;
using WebAPI.Exceptions;

namespace WebAPI.Services
{
    public class MasterWorkCenterService : BaseServices
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly CommonServices _commonServices;
        private readonly string templateFilePath = FilePath.MasterWorkcenter_TemplateImport;
        private readonly string _screenCode = SCREENS.MasterWorkCenter;

        public MasterWorkCenterService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
        {
            _dbContext = dbContext;
            _commonServices = commonServices;
        }

        public async Task< PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            var listSearch = dictionaryData.ConvertToListSearch();
            var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, _screenCode, listSearch, pageSize: pageSize, pageIndex: pageIndex);

            return dynamicList;
        }
        
        public async Task<object> GetDataById(Guid id)
        {
            using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            var model = HD_CoreHelper.GetDataDetail(connection, _screenCode, id);
            return model;
        }

        public async Task<int> Upsert(ExpandoObject data)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            HD_CoreHelper.ValidateUpsert(connection, transaction, _screenCode, data, out var results, _userName);
            HD_CoreHelper.UpsertData(connection, transaction, _screenCode, results, _userName);

            await transaction.CommitAsync();
            return 0;
        }

        public async Task Delete(List<string> ids)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();
            HD_CoreHelper.ValidateDelete(connection, transaction, _screenCode, ids);
            HD_CoreHelper.DeleteData(connection, _screenCode, ids, transaction);
            await transaction.CommitAsync();
        }
        public async Task<bool> UploadData(string base64String)
        {
            string errorList = "";
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            HD_CoreHelper.ValidateUpload(connection, _screenCode, base64String, transaction, out List<SystemOperationUpsert> columns, out List<ExpandoObject> listData, out int rowIndex);
            HD_CoreHelper.UploadData(connection, transaction, _screenCode, columns, listData, _userName);

            await transaction.CommitAsync();
            return true;
        }

        public async Task<List<ComboboxModel>> GetWarehouseCombobox(string groupCode = "", string warehouseType = "")
        {
            var warehouses = new List<ComboboxModel>();
            warehouses = await _commonServices.GetMasterWorkCenterCombobox(_dbContext, groupCode, warehouseType);            
            return warehouses;
        }

        public async Task<string> DownloadTemplate()
        {
            byte[] excelBytes;
            var templateFile = new FileInfo(templateFilePath);
            using (var templatePackage = new ExcelPackage(templateFile))
            {
                ExcelWorksheet worksheet = templatePackage.Workbook.Worksheets[0];

                worksheet.Cells["B1"].Value = _account.FactoryId;
                worksheet.Cells["B2"].Value = _account.DepartmentId;

                excelBytes = templatePackage.GetAsByteArray();
            }

            string base64String = Convert.ToBase64String(excelBytes);
            return base64String;
        }
    }
}
