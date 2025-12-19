using Dapper;
using HD_Helpers;
using Libs.Constants;
using Libs.Models.Commons;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
using WebAPI.Controllers;
using WebAPI.DataAccess;
using WebAPI.Exceptions;
using WebAPI.Helpers;

namespace WebAPI.Services
{

    public class MasterLocationService : BaseServices
    {
        private readonly string _screenCode = SCREENS.MasterLocation;
        private readonly string templateFilePath = FilePath.MasterLocation_TemplateImport;

        public MasterLocationService(IHttpContextAccessor accesor, IConfiguration config) : base(accesor, config)
        {
        }
        public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            var listSearch = dictionaryData.ConvertToListSearch();
            var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, _screenCode, listSearch, pageSize: pageSize, pageIndex: pageIndex);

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

            HD_CoreHelper.ValidateUpsert(connection, transaction, _screenCode, data, out Dictionary<string, object> tResults, _userName);
            HD_CoreHelper.UpsertData(connection, transaction, _screenCode, tResults, _userName);

            await transaction.CommitAsync();
            return 0;
        }
        public Task<string> DownloadTemplate()
        {
            byte[] excelBytes;
            var templateFile = new FileInfo(templateFilePath);
            using (var templatePackage = new ExcelPackage(templateFile))
            {
                excelBytes = templatePackage.GetAsByteArray();
            }

            return Task.FromResult(Convert.ToBase64String(excelBytes));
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

        public async Task<List<ComboboxModel>> GetLocationCombobox(string warehouseCode = "")
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            var sql = "SELECT * FROM [dbo].MasterLocation WHERE 1 = 1 ";
            if (!string.IsNullOrEmpty(warehouseCode))
            {
                sql += " AND [WarehouseCode] = @WarehouseCode ";
            }
            var warehouses = connection.Query<MasterLocation>(sql, new { WarehouseCode = warehouseCode }, transaction: transaction).ToList();

            List<ComboboxModel> lstWH = new();
            foreach (var wh in warehouses)
            {
                lstWH.Add(new ComboboxModel
                {
                    Value = wh.LocationCode,
                    Label = $"{wh.LocationCode} ({wh.LocationName})",
                });
            }

            return lstWH;
        }
    }
}
