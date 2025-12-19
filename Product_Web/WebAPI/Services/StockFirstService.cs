using Dapper;
using HD_ExcelHelper;
using HD_Helpers;
using HD_Helpers.Models;
using HD_WebHelper;
using HD_WebHelper.Models;
using Libs.Constants;
using Libs.Models.Commons;
using Libs.Models.MasterFactory;
using Libs.Models.UserGroup;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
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
using static Libs.Constants.WebApi;

namespace WebAPI.Services
{
    public class StockFirstService : BaseServices
    {
        private readonly CommonServices _commonService;
        private readonly string _templateFilePath = FilePath.StockFirst_TemplateImport;
        private readonly string _screenCode = SCREENS.StockFirst;

        public StockFirstService(IHttpContextAccessor accessor, CommonServices commonService, IConfiguration config) : base(accessor, config)
        {
            _commonService = commonService;
        }

        public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            var listSearch = dictionaryData.ConvertToListSearch();
            var dynamicList = HD_CoreHelper.GetDataSearch(connection, _screenCode, listSearch, pageSize: pageSize, pageIndex: pageIndex);

            return dynamicList;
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

        public async Task<object> GetDataById(Guid id)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            var model = HD_CoreHelper.GetDataDetail(connection, _screenCode, id);

            return model;
        }

        public async Task<int> Upsert(ExpandoObject data)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            HD_CoreHelper.ValidateUpsert(connection, transaction, _screenCode, data, out var dictResults, _userName);
            HD_CoreHelper.UpsertData(connection, transaction, _screenCode, dictResults, _userName);

            await transaction.CommitAsync();
            return 0;
        }

        public async Task<bool> UploadData(string base64String)
        {
            var errorList = "";
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            errorList = HD_CoreHelper.ValidateUpload(connection, _screenCode, base64String, transaction, out List<SystemOperationUpsert> columns, out List<ExpandoObject> listData, out int rowIndex);
            if (!string.IsNullOrEmpty(errorList))
            {
                await transaction.RollbackAsync();
                throw new HdsException(new Message(400, errorList));
            }

            HD_CoreHelper.UploadData(connection, transaction, _screenCode, columns, listData, _userName);

            await transaction.CommitAsync();
            return true;
        }

        public Task<string> DownloadTemplate()
        {
            byte[] excelBytes;
            var templateFile = new FileInfo(_templateFilePath);
            using (var templatePackage = new ExcelPackage(templateFile))
            {
                excelBytes = templatePackage.GetAsByteArray();
            }

            return Task.FromResult(Convert.ToBase64String(excelBytes));
        }
    }
}
