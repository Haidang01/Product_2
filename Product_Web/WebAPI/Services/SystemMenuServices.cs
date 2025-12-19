using System;
using HD_Helpers;
using Libs.Constants;
using Libs.Models.Commons;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Threading.Tasks;
using WebAPI.DataAccess;
using WebAPI.Helpers;
using OfficeOpenXml;

namespace WebAPI.Services;

public class SystemMenuServices : BaseServices
{
    private readonly ApplicationDbContext _dbContext;
    private readonly CommonServices _commonServices;

    private readonly string _screenCode = SCREENS.SystemMenu;
    private readonly string _templateFilePath = FilePath.SystemMenu_TemplateImport;

    private readonly CacheService _cacheService;

    public SystemMenuServices(IHttpContextAccessor accesor, ApplicationDbContext dbContext,
        CommonServices commonService, CacheService cacheService, IConfiguration config) : base(accesor, config)
    {
        _dbContext = dbContext;
        _commonServices = commonService;
        _cacheService = cacheService;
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
        var dynamicList =
            HD_CoreHelper.GetDataSearch(connection, _screenCode, listSearch, pageSize: pageSize, pageIndex: pageIndex);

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
}