using Microsoft.EntityFrameworkCore;
using WebAPI.DataAccess;
using System.Threading.Tasks;
using System;
using Libs.Models.MasterPurchasePrice;
using System.Linq;
using System.Globalization;
using Libs.Constants;
using Microsoft.AspNetCore.Http;
using Libs.Models.Commons;
using HD_WebHelper;
using HD_Helpers;
using System.Collections.Generic;
using HD_Helpers.Models;
using HD_ExcelHelper;
using Libs.Models.PurchasePrice;
using Newtonsoft.Json;
using OfficeOpenXml;
using System.IO;
using static Libs.Constants.WebApi;
using WebAPI.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using WebAPI.Helpers;
using Dapper;
using System.Dynamic;

namespace WebAPI.Services;

public class MasterPurchasePriceService : BaseServices
{
    private readonly CommonServices _commonServices;

    //private SystemAccount _account;
    private readonly string templateFilePath = FilePath.MasterPurchasePrice_TemplateImport;
    private readonly string _screenCode = SCREENS.MasterPurchasePrice;
    private string connectionString { get; set; }

    public MasterPurchasePriceService(IHttpContextAccessor accesor, CommonServices commonServices, IConfiguration config) : base(accesor, config)
    {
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
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        await connection.OpenAsync();
        await using var transaction = connection.BeginTransaction();

        HD_CoreHelper.ValidateUpsert(connection, transaction, _screenCode, data, out var dictResults, _userName);
        HD_CoreHelper.UpsertData(connection, transaction, _screenCode, dictResults, _userName);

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
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        await connection.OpenAsync();
        await using var transaction = connection.BeginTransaction();

        HD_CoreHelper.ValidateUpload(connection, _screenCode, base64String, transaction, out var columns, out var listData, out var rowIndex);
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
            var worksheet = templatePackage.Workbook.Worksheets[0];

            worksheet.Cells["B1"].Value = _account.FactoryId;
            worksheet.Cells["B2"].Value = _account.DepartmentId;

            excelBytes = templatePackage.GetAsByteArray();
        }

        var base64String = Convert.ToBase64String(excelBytes);
        return base64String;
    }
}