using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using WebAPI.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Libs.Models.Commons;
using Libs.Constants;
using HD_Helpers;
using System.IO;
using OfficeOpenXml;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Dynamic;
using Dapper;
using WebAPI.Exceptions;
using WebAPI.Helpers;

namespace WebAPI.Services
{
    public class MasterProduceTimeServices : BaseServices
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly CommonServices _commonServices;
        //private SystemAccount _account;
        private readonly string templateFilePath = FilePath.MasterProduceTime_TemplateImport;
        private readonly string _screenCode = SCREENS.MasterProduceTime;
        public MasterProduceTimeServices(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonService, IConfiguration config) : base(accesor, config)
        {
            _dbContext = dbContext;
            _commonServices = commonService;
        }
        public async Task< PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            var listSearch = dictionaryData.ConvertToListSearch();
            var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, _screenCode, listSearch, pageSize: pageSize, pageIndex: pageIndex);

            return dynamicList;
        }

        public async Task<object> GetModalData(Guid id)
        {
            using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            var model = HD_CoreHelper.GetDataDetail(connection, _screenCode, id);
            return model;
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

        public async Task<int> Upsert(ExpandoObject data)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            HD_CoreHelperOld.ValidateUpsert(connection, transaction, _screenCode, data, "Thời gian sản xuất");
            HD_CoreHelperOld.UpsertData(connection, transaction, _screenCode, data, _userName);

            await transaction.CommitAsync();
            return 0;
        }

        public async Task<bool> UploadData(string base64String)
        {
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
