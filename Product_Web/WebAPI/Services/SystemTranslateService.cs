using Dapper;
using HD_Helpers;
using Libs.Constants;
using Libs.Models.Commons;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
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
    public class SystemTranslateService : BaseServices
    {
        private readonly CommonServices _commonServices;
        private readonly string _tableName = SCREENS.SystemTranslate;
        private readonly string _templateFilePath = FilePath.SystemTranslate_TemplateImport;

        public SystemTranslateService(IHttpContextAccessor accessor, CommonServices commonService, IConfiguration config) : base(accessor, config)
        {
            _commonServices = commonService;
        }

        public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            var listSearch = dictionaryData.ConvertToListSearch();
            var dynamicList = HD_CoreHelper.GetDataSearch(connection, _tableName, listSearch, pageSize: pageSize, pageIndex: pageIndex);

            return dynamicList;
        }

        /// <summary>
        /// Get item detail
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<object> GetDataById(Guid id)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            var model = HD_CoreHelper.GetDataDetail(connection, _tableName, id);

            return model;
        }

        public async Task<int> Upsert(ExpandoObject data)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            HD_CoreHelperOld.ValidateUpsert(connection, transaction, _tableName, data, "Mã nhóm sản phẩm");
            HD_CoreHelperOld.UpsertData(connection, transaction, _tableName, data, _userName, hasDefaultColumn:false);

            await transaction.CommitAsync();
            return 0;
        }

        /// <summary>
        /// delete item
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task Delete(List<Guid> ids)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            connection.Open();
            await using var transaction = connection.BeginTransaction();
            var idList = string.Join(",", ids.Select(id => $"'{id}'"));
            var condition = $"[ID] IN ({idList})";
            var errorList = HD_CoreHelper.DeleteDataOld(connection, _tableName, condition, transaction);

            if (!string.IsNullOrEmpty(errorList))
            {
                transaction.Rollback();
                throw new HdsException(new Message(400, errorList));
            }

            transaction.Commit();
        }

        public async Task<bool> UploadData(string base64String)
        {
            var errorList = "";
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            connection.Open();
            await using var transaction = connection.BeginTransaction();

            errorList = HD_CoreHelper.ValidateUpload(connection, _tableName, base64String, transaction, out var columns, out var listData, out int rowIndex);
            if (!string.IsNullOrEmpty(errorList))
            {
                transaction.Rollback();
                throw new HdsException(new Message(400, errorList));
            }

            var keyStr = string.Empty;
            var valueStr = string.Empty;

            foreach (var data in listData)
            {
                IDictionary<string, object> expandoDict = data;

                //Add
                errorList = HD_CoreHelper.UpsertData_InsertData(connection, _tableName, columns, expandoDict, keyStr, valueStr,
                    _userName, transaction);
                if (string.IsNullOrEmpty(errorList)) continue;
                transaction.Rollback();
                throw new HdsException(new Message(500, errorList));
            }

            transaction.Commit();
            return true;
        }

        public Task<string> DownloadTemplate()
        {
            // Load the template file using ExcelPackage
            var templateFile = new FileInfo(_templateFilePath);
            using var templatePackage = new ExcelPackage(templateFile);
            var worksheet = templatePackage.Workbook.Worksheets[0];

            worksheet.Cells["B1"].Value = _account.FactoryId;
            worksheet.Cells["B2"].Value = _account.DepartmentId;

            var excelBytes = templatePackage.GetAsByteArray();

            var base64String = Convert.ToBase64String(excelBytes);
            return Task.FromResult(base64String);
        }
    }
}