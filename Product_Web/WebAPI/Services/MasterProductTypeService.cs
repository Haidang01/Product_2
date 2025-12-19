using HD_Helpers;
using HD_WebHelper;
using static Libs.Constants.WebApi;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.DataAccess;
using HD_WebHelper.Models;
using System.Linq;
using Libs.Models.MasterFactory;
using Libs.Constants;
using HD_Helpers.Models;
using HD_ExcelHelper;
using Libs.Models.UserGroup;
using Newtonsoft.Json;
using WebAPI.Exceptions;
using Microsoft.Extensions.Configuration;
using System.IO;
using Microsoft.Data.SqlClient;
using WebAPI.Helpers;
using Dapper;
using System.Dynamic;
using Libs.Models.Commons;
using OfficeOpenXml;

namespace WebAPI.Services;

public class MasterProductTypeService : BaseServices
{
    private readonly CommonServices _commonService;
    private readonly string _screenCode = SCREENS.MasterProductType;
    private readonly string _templateFilePath = FilePath.MasterProductType_TemplateImport;

    public MasterProductTypeService(IHttpContextAccessor accessor, CommonServices commonService, IConfiguration config)
        : base(accessor, config)
    {
        _commonService = commonService;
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

    public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize,
        int pageIndex)
    {
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

        var listSearch = dictionaryData.ConvertToListSearch();
        var dynamicList = HD_CoreHelper.GetDataSearch(connection, _screenCode, listSearch, pageSize: pageSize,
            pageIndex: pageIndex);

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

        HD_CoreHelper.ValidateUpsert(connection, transaction, _screenCode, data, out var results, _userName);
        HD_CoreHelper.UpsertData(connection, transaction, _screenCode, results, _userName);

        await transaction.CommitAsync();
        return 0;
    }

    public Task<string> DownloadTemplate()
    {
        byte[] excelBytes;
        var templateFile = new FileInfo(_templateFilePath);
        using (var templatePackage = new ExcelPackage(templateFile))
        {
            var worksheet = templatePackage.Workbook.Worksheets[0];

            worksheet.Cells["B1"].Value = _account.FactoryId;
            worksheet.Cells["B2"].Value = _account.DepartmentId;

            excelBytes = templatePackage.GetAsByteArray();
        }

        return Task.FromResult(Convert.ToBase64String(excelBytes));
    }

    public async Task<bool> UploadData(string base64String)
    {
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        await connection.OpenAsync();
        await using var transaction = connection.BeginTransaction();

        HD_CoreHelper.ValidateUpload(connection, _screenCode, base64String, transaction, out var columns,
            out var listData, out var rowIndex);
        HD_CoreHelper.UploadData(connection, transaction, _screenCode, columns, listData, _userName);

        await transaction.CommitAsync();
        return true;
    }
}