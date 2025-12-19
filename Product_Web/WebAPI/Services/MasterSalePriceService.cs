using HD_ExcelHelper;
using HD_Helpers;
using HD_Helpers.Models;
using Libs.Constants;
using Libs.Models.Commons;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.DataAccess;
using WebAPI.Exceptions;
using WebAPI.Helpers;

namespace WebAPI.Services
{
    public class MasterSalePriceService : BaseServices
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly CommonServices _commonServices;
        //private SystemAccount _account;
        private readonly string templateFilePath = FilePath.MasterSalePrice_TemplateImport;
        private readonly string _screenCode = SCREENS.MasterSalePrice;
        public MasterSalePriceService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
        {
            _dbContext = dbContext;
            _commonServices = commonServices;
        }

        public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            var listSearch = dictionaryData.ConvertToListSearch();
            var dynamicList = HD_CoreHelper.GetDataSearch(connection, _screenCode, listSearch, pageSize: pageSize, pageIndex: pageIndex);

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
            using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            HD_CoreHelper.ValidateUpsert(connection, transaction, _screenCode, data, out Dictionary<string, object> dictResults);
            HD_CoreHelper.UpsertData(connection, transaction, _screenCode, dictResults, _userName);

            transaction.Commit();
            return 0;
        }

        public async Task<bool> UploadData(string base64String)
        {
            var errorList = "";
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            HD_CoreHelper.ValidateUpload(connection, _screenCode, base64String, transaction, out List<SystemOperationUpsert> columns, out List<ExpandoObject> listData, out int rowIndex);
            HD_CoreHelper.UploadData(connection, transaction, _screenCode, columns, listData, _userName);

            await transaction.CommitAsync();
            return true;
        }

        public async Task<string> DownloadTemplate()
        {
            byte[] excelBytes;
            // Load the template file using ExcelPackage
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

        public async Task<string> ProductByProductCode(string productCode)
        {
            // Declare Modal Data
            string customerProductCode = _commonServices.GetMasterItemByProductCode(_dbContext, productCode)?.CustomerProductCode;

            return customerProductCode;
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

    }
}

