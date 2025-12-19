using Microsoft.AspNetCore.Http;
using WebAPI.DataAccess;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using HD_Helpers;
using System.IO;
using OfficeOpenXml;
using WebAPI.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using WebAPI.Helpers;
using System.Dynamic;
using Libs.Constants;
using Libs.Models.Commons;
using Dapper;

namespace WebAPI.Services;

public class MasterMoldService : BaseServices
{
    //private readonly SystemAccount _account;
    private readonly string _screenCode = SCREENS.MasterMold;
    private readonly string templateFilePath = FilePath.MasterMold_TemplateImport;

    public MasterMoldService(IHttpContextAccessor accessor, IConfiguration config) : base(accessor, config)
    {
    }

    public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize,
        int pageIndex)
    {
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

        var listSearch = dictionaryData.ConvertToListSearch();
        var dynamicList = HD_CoreHelper.GetDataSearch(connection, _screenCode, listSearch, pageSize: pageSize, pageIndex: pageIndex);

        return dynamicList;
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

    public Task<string> DownloadTemplate()
    {
        var templateFile = new FileInfo(templateFilePath);
        using var templatePackage = new ExcelPackage(templateFile);
        var worksheet = templatePackage.Workbook.Worksheets[0];

        worksheet.Cells["B1"].Value = _account.FactoryId;
        worksheet.Cells["B2"].Value = _account.DepartmentId;

        var excelBytes = templatePackage.GetAsByteArray();

        var base64String = Convert.ToBase64String(excelBytes);
        return Task.FromResult(base64String);
    }
}