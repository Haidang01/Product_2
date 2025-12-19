using Libs.Constants;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace WebAPI.Services;

public class MasterFactoryService : BaseServices
{
    private readonly CommonServices _commonService;
    private readonly string _templateFilePath = FilePath.MasterFactory_TemplateImport;

    private readonly string _screenCode = SCREENS.MasterFactory;

    public MasterFactoryService(IHttpContextAccessor accesor, CommonServices commonService, IConfiguration config) :
        base(accesor, config)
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
    // public async Task<object> GetDataById(Guid id)
    // {
    //     using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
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
    //
    //     using var templatePackage = new ExcelPackage(templateFile);
    //     excelBytes = templatePackage.GetAsByteArray();
    //
    //     return Task.FromResult(Convert.ToBase64String(excelBytes));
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
}