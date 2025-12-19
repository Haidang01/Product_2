using WebAPI.DataAccess;
using System.Threading.Tasks;
using System;
using System.Linq;
using Libs.Constants;
using Microsoft.AspNetCore.Http;
using HD_Helpers;
using System.Collections.Generic;
using System.IO;
using OfficeOpenXml;
using WebAPI.Exceptions;
using Microsoft.Extensions.Configuration;
using WebAPI.Helpers;
using Microsoft.Data.SqlClient;
using System.Dynamic;
using Libs.Models.Commons;

namespace WebAPI.Services;

public class MasterCustomerVendorService : BaseServices
{
    private readonly string templateFilePath = FilePath.CustomerVendor_TemplateImport;
    private readonly string _screenCode = SCREENS.MasterCustomerVendor;

    public MasterCustomerVendorService(IHttpContextAccessor accessor, IConfiguration config) : base(accessor, config)
    {
    }

    // public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionarySearch, int pageSize,
    //     int pageIndex)
    // {
    //     await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
    //     var listSearch = dictionarySearch.ConvertToListSearch();
    //     var dynamicList = HD_CoreHelper.GetDataSearch(connection, _screenCode, listSearch, pageSize: pageSize,
    //         pageIndex: pageIndex);
    //
    //     return dynamicList;
    // }
    //
    // public async Task<object> GetDataById(Guid id)
    // {
    //     await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
    //     return HD_CoreHelper.GetDataDetail(connection, _screenCode, id);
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
    // public async Task<bool> UploadData(string base64String)
    // {
    //     var errorList = "";
    //     await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
    //     await connection.OpenAsync();
    //     await using var transaction = connection.BeginTransaction();
    //
    //     errorList = HD_CoreHelper.ValidateUpload(connection, _screenCode, base64String, transaction, out var columns,out var listData, out var rowIndex);
    //     HD_CoreHelper.UploadData(connection, transaction, _screenCode, columns, listData, _userName);
    //
    //     await transaction.CommitAsync();
    //     return true;
    // }
    //
    // public Task<string> DownloadTemplate()
    // {
    //     byte[] excelBytes;
    //     var templateFile = new FileInfo(templateFilePath);
    //     using (var templatePackage = new ExcelPackage(templateFile))
    //     {
    //         var worksheet = templatePackage.Workbook.Worksheets[0];
    //
    //         worksheet.Cells["B1"].Value = _account.FactoryId;
    //         worksheet.Cells["B2"].Value = _account.DepartmentId;
    //
    //         excelBytes = templatePackage.GetAsByteArray();
    //     }
    //
    //     var base64String = Convert.ToBase64String(excelBytes);
    //     return Task.FromResult(base64String);
    // }

    public async Task<List<ComboboxModel>> GetCustomerVendorCombobox(string groupCode)
    {
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

        var condition = $"[Type]=N'{groupCode}'";
        var customerVendor =
            HD_CoreHelper.GetDataCombobox(connection, _screenCode, "ItemCode", "ItemName", condition, _userName);

        return customerVendor;
    }

    private string GetNumberRandom(ApplicationDbContext db)
    {
        var numNew = "";
        var lstItem = db.MasterCustomerVendors.ToList();

        return numNew;
    }
}