using HD_Helpers;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Libs.Constants;
using WebAPI.Exceptions;
using Microsoft.Extensions.Configuration;
using System.IO;
using Microsoft.Data.SqlClient;
using WebAPI.Helpers;
using System.Dynamic;
using Libs.Models.Commons;
using OfficeOpenXml;

namespace WebAPI.Services;

public class MasterErrorService : BaseServices
{
    private readonly CommonServices _commonService;
    private readonly string _templateFilePath = FilePath.MasterError_TemplateImport;
    private readonly string _screenCode = SCREENS.MasterError;

    public MasterErrorService(IHttpContextAccessor accessor, CommonServices commonService, IConfiguration config) :
        base(accessor, config)
    {
        _commonService = commonService;
    }

    // public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
    // {
    //     await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
    //
    //     var listSearch = dictionaryData.ConvertToListSearch();
    //     var dynamicList = HD_CoreHelper.GetDataSearch(connection, _screenCode, listSearch, pageSize: pageSize, pageIndex: pageIndex);
    //
    //     return dynamicList;
    // }
    //
    // public async Task Delete(List<string> ids)
    // {
    //     await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
    //     await connection.OpenAsync();
    //     await using var transaction = connection.BeginTransaction();
    //     HD_CoreHelper.ValidateDelete(connection, transaction, _screenCode, ids);
    //     HD_CoreHelper.DeleteData(connection, _screenCode, ids, transaction);
    //     await transaction.CommitAsync();
    // }
    //
    // public async Task<object> GetDataById(Guid id)
    // {
    //     await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
    //     var model = HD_CoreHelper.GetDataDetail(connection, _screenCode, id);
    //     return model;
    // }
    //
    // public async Task<int> Upsert(ExpandoObject data)
    // {
    //     await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
    //     await connection.OpenAsync();
    //     await using var transaction = connection.BeginTransaction();
    //
    //     HD_CoreHelper.ValidateUpsert(connection, transaction, _screenCode, data, out var results, _userName);
    //     HD_CoreHelper.UpsertData(connection, transaction, _screenCode, results, _userName);
    //
    //     await transaction.CommitAsync();
    //     return 0;
    // }
    //
    // public async Task<bool> UploadData(string base64String)
    // {
    //     await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
    //     await connection.OpenAsync();
    //     await using var transaction = connection.BeginTransaction();
    //
    //     HD_CoreHelper.ValidateUpload(connection, _screenCode, base64String, transaction, out var columns, out var listData, out var rowIndex);
    //     HD_CoreHelper.UploadData(connection, transaction, _screenCode, columns, listData, _userName);
    //
    //     await transaction.CommitAsync();
    //     return true;
    // }
    //
    // public Task<string> DownloadTemplate()
    // {
    //     byte[] excelBytes;
    //     var templateFile = new FileInfo(_templateFilePath);
    //     using (var templatePackage = new ExcelPackage(templateFile))
    //     {
    //         excelBytes = templatePackage.GetAsByteArray();
    //     }
    //
    //     return Task.FromResult(Convert.ToBase64String(excelBytes));
    // }
}