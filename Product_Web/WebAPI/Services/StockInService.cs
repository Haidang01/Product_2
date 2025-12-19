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

public class StockInService : BaseServices
{
    private readonly CommonServices _commonService;
    private readonly string _templateFilePath = FilePath.StockIn_TemplateImport;
    private readonly string _screenCode = SCREENS.StockIn;
    private readonly ApplicationDbContext _dbContext;

    public StockInService(IHttpContextAccessor accessor, CommonServices commonService, IConfiguration config, ApplicationDbContext dbContext) :
        base(accessor, config)
    {
        _commonService = commonService;
        _dbContext = dbContext;
    }

    public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize,
        int pageIndex)
    {
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

        var listSearch = dictionaryData.ConvertToListSearch();
        foreach (var search in listSearch)
        {
            switch (search.ItemCode)
            {
                case "fromDate":
                    search.ItemCode = "StockInDate";
                    search.Comparison = "GreaterOrEqual";
                    search.ItemValue = search.ItemValue.Replace("-", "");
                    break;
                case "toDate":
                    search.ItemCode = "StockInDate";
                    search.Comparison = "LessOrEqual";
                    search.ItemValue = search.ItemValue.Replace("-", "");
                    break;
            }
        }
        var dynamicList = HD_CoreHelper.GetDataSearch(connection, _screenCode, listSearch, pageSize: pageSize,
            pageIndex: pageIndex);

        return dynamicList;
    }
    
    public async Task<object> GetInitControlAsync()
    {
        var stockInType = await _commonService.GetSystemDictionaryCombobox("StockInType", false);
        var warehouses = await _commonService.GetMasterWorkCenterCombobox(_dbContext);
        var products = await _commonService.GetMasterItemCombobox(_dbContext);
        var stockInNos = await _dbContext.StockIns.AsNoTracking()
            .Select(si => new ComboboxModel
            {
                Value = si.StockInNo,
                Label = si.StockInNo
            })
            .Distinct()
            .ToListAsync();
        stockInNos.Insert(0, new ComboboxModel
        {
            Value = "",
            Label = "Tất cả"
        });
        return new
        {
            StockInType = stockInType != null ? stockInType.FirstOrDefault()?.Value : "",
            StockInTypeOptions = stockInType,
            StockInNoOptions = stockInNos,
            WarehouseOptions = warehouses,
            ProductOptions = products
        };
    }


    public async Task Delete(List<Guid> ids)
    {
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        connection.Open();
        await using var transaction = connection.BeginTransaction();
        var idList = string.Join(",", ids.Select(id => $"'{id}'"));
        var condition = $"[ID] IN ({idList})";
        var errorList = HD_CoreHelper.DeleteDataOld(connection, _screenCode, condition, transaction);

        if (!string.IsNullOrEmpty(errorList))
        {
            transaction.Rollback();
            throw new HdsException(new Message(400, errorList));
        }

        transaction.Commit();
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

        HD_CoreHelperOld.ValidateUpsert(connection, transaction, _screenCode, data, "Mã lỗi");
        HD_CoreHelperOld.UpsertData(connection, transaction, _screenCode, data, _userName);

        await transaction.CommitAsync();
        return 0;
    }

    public async Task<bool> UploadData(string base64String)
    {
        var errorList = "";
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        await connection.OpenAsync();
        await using var transaction = connection.BeginTransaction();

        errorList = HD_CoreHelper.ValidateUpload(connection, _screenCode, base64String, transaction, out var columns,
            out var listData, out var rowIndex);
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