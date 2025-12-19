using Dapper;
using HD_ExcelHelper;
using HD_Helpers;
using HD_Helpers.Models;
using Libs.Constants;
using Libs.Models.Commons;
using Libs.Models.SaleOrder;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.DataAccess;
using WebAPI.Exceptions;
using WebAPI.Helpers;
using static Libs.Constants.WebApi;

namespace WebAPI.Services;

public class SaleOrderService : BaseServices
{
    private readonly ApplicationDbContext _dbContext;

    private readonly CommonServices _commonServices;

    //private SystemAccount _account;
    private readonly string _templateFilePath = FilePath.SaleOrder_TemplateImport;
    private readonly string _screenCode = SCREENS.SaleOrder;

    public SaleOrderService(IHttpContextAccessor accessor, ApplicationDbContext dbContext,
        CommonServices commonServices, IConfiguration config) : base(accessor, config)
    {
        _dbContext = dbContext;
        _commonServices = commonServices;
    }

    /// <summary>
    /// search
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize,
        int pageIndex)
    {
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

        //var conditions = $"{_tableName}.[QuantityRemain] > 0";
        var listSearch = dictionaryData.ConvertToListSearch();
        //listSearch.UpdateSqlColumnNumeric("NumOfPlan", "UnitPrice", "Price");
        //foreach (var searchItem in listSearch)
        //{
        //    switch (searchItem.ItemCode)
        //    {
        //        case "SOWarehouse":
        //            var wcSearch = _dbContext.MasterWorkCenters
        //                .Where(s => _account.UserGroup.GroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //                .FirstOrDefault(a =>
        //                    a.WorkCenterGroup.Equals(WorkCenterGroup.Warehouse) && a.WarehouseType.Equals(WarehouseType.Product) &&
        //                    a.WorkCenterName.Contains(searchItem.ItemValue));
        //            searchItem.ItemValue = wcSearch?.WorkCenterCode ?? searchItem.ItemValue;
        //            break;
        //        //case "Status":
        //        //    searchItem.ItemValue = ConfirmTypeDictionary.FirstOrDefault(a => a.Value.ToLower().Contains(searchItem.ItemValue.ToLower())).Key;
        //        //    break;
        //    }
        //}

        var dynamicList = HD_CoreHelper.GetDataSearch(connection, _screenCode, listSearch, pageSize: pageSize,
            pageIndex: pageIndex);

        return dynamicList;
    }

    public async Task<object> GetDataById(Guid id)
    {
        try
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            dynamic model = HD_CoreHelper.GetDataDetail(connection, _screenCode, id);
            //model.QuantityPerCartonLs = await _commonServices.GetQuantityPerCartonCombobox(model.ProductId);

            return model;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    public async Task<int> Upsert(ExpandoObject data)
    {
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        await connection.OpenAsync();
        await using var transaction = connection.BeginTransaction();

        HD_CoreHelper.ValidateUpsert(connection, transaction, _screenCode, data, out var dictResults, _userName);
        HD_CoreHelper.UpsertData(connection, transaction, _screenCode, dictResults, _userName);
        //if (dictResults != null)
        //{
        //    //Upsert bảng chính
        //    dictResults.TryGetValue(_screenCode, out object valueSO);
        //    var so = HD_CoreHelper_New.ConvertObjectToDictionary(valueSO);
        //    HD_CoreHelper_New.UpsertData(connection, transaction, _screenCode, so, _userName);

        //    //Upsert bảng mapping
        //    dictResults.TryGetValue(DefaultKeyDictionary.MappingTable, out object valueMapping);
        //    var mappingData = HD_CoreHelper_New.ConvertObjectToDictionary(valueMapping);
        //    bool isUpdate = so.TryGetValue("id", out object Id) && !string.IsNullOrEmpty(Id?.ToString()) && int.Parse(Id.ToString()) > 0;
        //    HD_CoreHelper_New.UpsertMappingData(connection, transaction, _screenCode, mappingData, _userName, isUpdate);
        //}

        await transaction.CommitAsync();
        return 0;
    }

    // public async Task Delete1(int id)
    // {
    //     var item = await _dbContext.SaleOrders.FirstOrDefaultAsync(a => a.Id == id);
    //     if (item == null)
    //     {
    //         //return res.OnException(responseCode: 409, message: "Bản ghi không tồn tại");
    //     }
    //
    //     var saleOut = await _dbContext.SaleOuts
    //         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
    //         .FirstOrDefaultAsync(a =>
    //             a.SoNo == item.SoNo && a.BranchCode == item.BranchCode && a.ProductCode == item.ProductCode);
    //     if (item != null && saleOut != null)
    //     {
    //         var listSaleOutDetail =
    //             await _dbContext.SaleOutDetails.Where(a => a.SaleOutId == saleOut.Id).ToListAsync();
    //         if (listSaleOutDetail != null && listSaleOutDetail.Count > 0)
    //         {
    //             //_db.MaterialInputDetails.RemoveRange(inputDetail);
    //             //return res.OnException(responseCode: 409, message: "Chỉ thị đã được nhập kho nên không thể xoá!");
    //         }
    //
    //         _dbContext.SaleOrders.Remove(item);
    //         _dbContext.SaleOuts.Remove(saleOut);
    //         await _dbContext.SaveChangesAsync();
    //     }
    //     else
    //     {
    //         //return res.OnException(responseCode: 409,
    //         //message: "Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại.");
    //     }
    // }

    public async Task Delete(List<string> ids)
    {
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        await connection.OpenAsync();
        await using var transaction = connection.BeginTransaction();
        HD_CoreHelper.ValidateDelete(connection, transaction, _screenCode, ids);
        HD_CoreHelper.DeleteData(connection, _screenCode, ids, transaction);
        await transaction.CommitAsync();
    }

    public async Task<string> GetUnitPrice(SaleOrderUnitPriceModel req)
    {
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        var query = _dbContext.MasterSalePrices
            .Where(x => x.Product.ProductCode == req.ProductCode &&
                        x.Customer.ProductCode == req.CustomerCode);

        if (!string.IsNullOrEmpty(req.PoDate))
        {
            var poDate = DateTime.Parse(req.PoDate);
            var dateInt = DateHelper.ConvertToInt(poDate);

            query = query.Where(x => dateInt >= x.StartDate && dateInt <= x.EndDate);
        }

        var unitPrice = await query.FirstOrDefaultAsync();
        var data = unitPrice?.Aprice?.ToString("#,##0", new CultureInfo("en-US"));

        return data;
    }

    private async Task<MasterSalePrice> GetSalePrice(SaleOrderUnitPriceModel req)
    {
        var sql = $"SELECT * FROM SalePrice WHERE [ProductCode] = '{req.ProductCode}' ";
        sql += $"AND [CustomerProductCode] = '{req.CustomerCode}' ";

        if (!string.IsNullOrEmpty(req.PoDate))
            sql +=
                $"AND CAST('{req.PoDate}' as Date) BETWEEN ISNULL(CAST([StartDate] AS Date), CAST('1900/01/01 00:00:00.000' AS Date)) AND ISNULL(CAST([EndDate] AS Date), CAST('9999/12/31 00:00:00.000' AS Date))";

        sql += _commonServices.SqlWithFactoryAndDepartment(_dbContext);
        var unitPrice = await _dbContext.MasterSalePrices.FromSqlRaw(sql).FirstOrDefaultAsync();

        return unitPrice;
    }

    public async Task<object> ProductByProductCode(string productCode)
    {
        // Declare Modal Data
        var product = _commonServices.GetMasterItemByProductCode(_dbContext, productCode);

        //var listQuantityPerCarton = product?.QuantityPerCarton.Split(";") ?? Array.Empty<string>();
        var listQuantityPerCarton = product?.CartonPerPallet.ToString().Split(";") ?? Array.Empty<string>();

        //var quantityPerCartonLs = listQuantityPerCarton.Length > 0
        //    ? listQuantityPerCarton.Select(x => new ComboboxModel
        //    {
        //        Value = x,
        //        Label = x
        //    }).ToList()
        //    : new List<ComboboxModel>();
        var result = new
        {
            //quantityPerCartonLs,
            product?.CustomerProductCode,
            product?.CartonPerPallet
        };
        return result;
    }

    public async Task<bool> UploadData(string base64String)
    {
        var errorList = "";
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        await connection.OpenAsync();
        await using var transaction = connection.BeginTransaction();

        HD_CoreHelper.ValidateUpload(connection, _screenCode, base64String, transaction, out var columns,
            out var listData, out var rowIndex);
        //Đọc dữ liệu từ file Upload
        //errorList = HD_CoreHelper.CollectDataFromFileUpload(connection, _screenCode, base64String, transaction, out List<SystemOperationUpsert> columns,
        //    out List<ExpandoObject> listData, out int rowIndex);
        //if (!string.IsNullOrEmpty(errorList))
        //{
        //    await transaction.RollbackAsync();
        //    throw new HdsException(new Message(400, errorList));
        //}

        var salePrices = await _dbContext.MasterSalePrices.AsNoTracking().ToListAsync();
        var sql = $"SELECT ID, SoNo, ProductCode FROM {_screenCode} WHERE  (SoNo IN @ListSoNo) ";
        var listSoNo = listData.Select(e => (e as IDictionary<string, object>)["SoNo"]).Distinct().ToList();
        var listSaleOrder = connection.Query<SaleOrder>(sql, new { ListSoNo = listSoNo }, transaction).ToList();

        foreach (var data in listData)
        {
            var dictData = (IDictionary<string, object>)data;
            dictData.TryGetValue("Status", out string statusName);
            dictData.TryGetValue("SoNo", out string soNo);
            dictData.TryGetValue("ProductCode", out string productCode);
            dictData.TryGetValue("Price", out decimal priceData);

            if (priceData == 0)
            {
                var existPrice = salePrices.FirstOrDefault(w => w.Product.ProductCode == productCode);
                if (existPrice != null)
                    dictData["Price"] = existPrice.Price;
                else
                    errorList += $"Đơn giá của sản phẩm {productCode} không được trống \n";
            }

            var saleOrder = listSaleOrder.FirstOrDefault(w => w.SoNo == soNo && w.Product.ProductCode == productCode);

            if (saleOrder == null) continue;

            dictData.Add("Id", saleOrder.Id);
        }

        //2. Validate dữ liệu sau
        if (!string.IsNullOrEmpty(errorList))
        {
            await transaction.RollbackAsync();
            throw new HdsException(new Message(422, errorList));
        }

        //3. Validate dữ liệu sau
        //HD_CoreHelper.ValidateUpload(connection, _screenCode, transaction, columns, listData, rowIndex);
        HD_CoreHelper.UploadData(connection, transaction, _screenCode, columns, listData, _userName);

        //try
        //{
        //    string factoryCode;
        //    string departmentCode;
        //    byte[] buffer = Convert.FromBase64String(base64String);
        //    using (MemoryStream newStream = new MemoryStream(buffer))
        //    {
        //        using ExcelPackage excelPackage = new ExcelPackage(newStream);
        //        ExcelWorksheet excelWorksheet;
        //        excelWorksheet = excelPackage.Workbook.Worksheets[0];

        //        factoryCode = (string)excelWorksheet.Cells["B1"].Value;
        //        if (_account.UserGroupCode.ToUpper() != WebApp.GROUP_ADMIN.ToUpper() && factoryCode != _account.FactoryCode)
        //        {
        //            errorList += $"Tài khoản không thuộc nhà máy {factoryCode}{Environment.NewLine}";
        //        }

        //        departmentCode = (string)excelWorksheet.Cells["B2"].Value;
        //        if (_account.UserGroupCode.ToUpper() != WebApp.GROUP_ADMIN.ToUpper() && departmentCode != _account.DepartmentCode)
        //        {
        //            errorList += $"Tài khoản không thuộc bộ phận {departmentCode}{Environment.NewLine}";
        //        }

        //        if (errorList != "")
        //        {
        //            throw new HdsException(new Message(422, errorList));
        //        }
        //    }

        //    var rowHeaderIndex = 3;
        //    var columnMaps = new ColumnMapDto();
        //    columnMaps.AddColumn(header: "Mã đơn hàng", name: "PoNo", allowNull: false, dataType: EnumList.DataType.String);
        //    columnMaps.AddColumn(header: "Mã nội bộ", name: "ProductCode", allowNull: false, dataType: EnumList.DataType.String);
        //    columnMaps.AddColumn(header: "Mã nhánh SO", name: "BranchCode", allowNull: true, dataType: EnumList.DataType.String);
        //    columnMaps.AddColumn(header: "Mã sản phẩm", name: "CustomerProductCode", allowNull: false, dataType: EnumList.DataType.String);
        //    columnMaps.AddColumn(header: "Khách hàng", name: "CustomerCode", allowNull: false, dataType: EnumList.DataType.String);
        //    // columnMaps.AddColumn(header: "Xuất tại kho", name: "SOWarehouse", allowNull: false);
        //    columnMaps.AddColumn(header: "Số lượng kế hoạch", name: "NumOfPlan",
        //        dataType: EnumList.DataType.Interger, allowNull: false);
        //    columnMaps.AddColumn(header: "Đơn giá", name: "UnitPrice", dataType: EnumList.DataType.Interger,
        //        allowNull: false);
        //    columnMaps.AddColumn(header: "Thành tiền", name: "Price", allowNull: false, dataType: EnumList.DataType.Interger);
        //    columnMaps.AddColumn(header: "Trạng thái đơn hàng", name: "Status", allowNull: false, dataType: EnumList.DataType.String);
        //    columnMaps.AddColumn(header: "Trạng thái dữ liệu", name: "StatusData", allowNull: false, dataType: EnumList.DataType.String);
        //    columnMaps.AddColumn(header: "Ngày đặt hàng", name: "PoDate", allowNull: false,
        //        dataType: EnumList.DataType.Date);
        //    columnMaps.AddColumn(header: "Ngày giao hàng", name: "DeliveryDate", allowNull: false,
        //        dataType: EnumList.DataType.Date);
        //    columnMaps.AddColumn(header: "Số lượng đã giao", name: "QuantityReal", allowNull: false,
        //        dataType: EnumList.DataType.Decimal);
        //    columnMaps.AddColumn(header: "Số lượng chưa giao", name: "QuantityRemain", allowNull: false,
        //        dataType: EnumList.DataType.Decimal);

        //    var excelResponse = ExcelHelper.GetDataFromExcel(base64String, WebApp.SYSTEM_CULTURE_INFO, columnMaps,
        //        headerRowIndex: rowHeaderIndex);
        //    errorList += excelResponse.ErrorContent;
        //    var listData =
        //        JsonConvert.DeserializeObject<List<SaleOrderUpsertModel>>(
        //            JsonConvert.SerializeObject(excelResponse.ListData));
        //    errorList = await SaveData(listData, factoryCode, departmentCode, false, rowHeaderIndex);
        //}
        //catch (Exception ex)
        //{
        //    errorList += $"Message Exception: {ex.Message}, Inner Exception: {ex.InnerException}";
        //}

        //if (errorList != "")
        //{
        //    throw new HdsException(new Message(422, errorList));
        //}

        await transaction.CommitAsync();
        return true;
    }

    public async Task<bool> UploadData1(string base64String)
    {
        var errorList = "";
        try
        {
            string factoryCode;
            string departmentCode;
            var buffer = Convert.FromBase64String(base64String);
            using (var newStream = new MemoryStream(buffer))
            {
                using var excelPackage = new ExcelPackage(newStream);
                ExcelWorksheet excelWorksheet;
                excelWorksheet = excelPackage.Workbook.Worksheets[0];

                factoryCode = (string)excelWorksheet.Cells["B1"].Value;
                if (_account.GroupCode.ToUpper() != WebApp.GROUP_ADMIN.ToUpper() && factoryCode != _account.FactoryCode)
                    errorList += $"Tài khoản không thuộc nhà máy {factoryCode}{Environment.NewLine}";

                departmentCode = (string)excelWorksheet.Cells["B2"].Value;
                if (_account.GroupCode.ToUpper() != WebApp.GROUP_ADMIN.ToUpper() &&
                    departmentCode != _account.DepartmentCode)
                    errorList += $"Tài khoản không thuộc bộ phận {departmentCode}{Environment.NewLine}";

                if (errorList != "") throw new HdsException(new Message(422, errorList));
            }

            var rowHeaderIndex = 3;
            var columnMaps = new ColumnMapDto();
            columnMaps.AddColumn("Mã đơn hàng", "PoNo", allowNull: false, dataType: EnumList.DataType.String);
            columnMaps.AddColumn("Mã nội bộ", "ProductCode", allowNull: false, dataType: EnumList.DataType.String);
            columnMaps.AddColumn("Mã nhánh SO", "BranchCode", allowNull: true, dataType: EnumList.DataType.String);
            columnMaps.AddColumn("Mã sản phẩm", "CustomerProductCode", allowNull: false,
                dataType: EnumList.DataType.String);
            columnMaps.AddColumn("Khách hàng", "CustomerCode", allowNull: false, dataType: EnumList.DataType.String);
            // columnMaps.AddColumn(header: "Xuất tại kho", name: "SOWarehouse", allowNull: false);
            columnMaps.AddColumn("Số lượng kế hoạch", "NumOfPlan",
                EnumList.DataType.Interger, false);
            columnMaps.AddColumn("Đơn giá", "UnitPrice", EnumList.DataType.Interger,
                false);
            columnMaps.AddColumn("Thành tiền", "Price", allowNull: false, dataType: EnumList.DataType.Interger);
            columnMaps.AddColumn("Trạng thái đơn hàng", "Status", allowNull: false, dataType: EnumList.DataType.String);
            columnMaps.AddColumn("Trạng thái dữ liệu", "StatusData", allowNull: false,
                dataType: EnumList.DataType.String);
            columnMaps.AddColumn("Ngày đặt hàng", "PoDate", allowNull: false,
                dataType: EnumList.DataType.Date);
            columnMaps.AddColumn("Ngày giao hàng", "DeliveryDate", allowNull: false,
                dataType: EnumList.DataType.Date);
            columnMaps.AddColumn("Số lượng đã giao", "QuantityReal", allowNull: false,
                dataType: EnumList.DataType.Decimal);
            columnMaps.AddColumn("Số lượng chưa giao", "QuantityRemain", allowNull: false,
                dataType: EnumList.DataType.Decimal);

            var excelResponse = ExcelHelper.GetDataFromExcel(base64String, WebApp.SYSTEM_CULTURE_INFO, columnMaps,
                headerRowIndex: rowHeaderIndex);
            errorList += excelResponse.ErrorContent;
            var listData =
                JsonConvert.DeserializeObject<List<SaleOrderUpsertModel>>(
                    JsonConvert.SerializeObject(excelResponse.ListData));
            // errorList = await SaveData(listData, factoryCode, departmentCode, false, rowHeaderIndex);
        }
        catch (Exception ex)
        {
            errorList += $"Message Exception: {ex.Message}, Inner Exception: {ex.InnerException}";
        }

        if (errorList != "") throw new HdsException(new Message(422, errorList));

        return true;
    }

    // public async Task<bool> UploadDataUpdate(string base64String)
    // {
    //     string errorList = "";
    //     try
    //     {
    //         string factoryCode;
    //         string departmentCode;
    //         byte[] buffer = Convert.FromBase64String(base64String);
    //         using (MemoryStream newStream = new MemoryStream(buffer))
    //         {
    //             using ExcelPackage excelPackage = new ExcelPackage(newStream);
    //             ExcelWorksheet excelWorksheet;
    //             excelWorksheet = excelPackage.Workbook.Worksheets[0];
    //
    //             factoryCode = (string)excelWorksheet.Cells["B1"].Value;
    //             if (_account.UserGroupCode.ToUpper() != WebApp.GROUP_ADMIN.ToUpper() && factoryCode != _account.FactoryCode)
    //             {
    //                 errorList += $"Tài khoản không thuộc nhà máy {factoryCode}{Environment.NewLine}";
    //             }
    //
    //             departmentCode = (string)excelWorksheet.Cells["B2"].Value;
    //             if (_account.UserGroupCode.ToUpper() != WebApp.GROUP_ADMIN.ToUpper() && departmentCode != _account.DepartmentCode)
    //             {
    //                 errorList += $"Tài khoản không thuộc bộ phận {departmentCode}{Environment.NewLine}";
    //             }
    //
    //             if (errorList != "")
    //             {
    //                 //return res.OnException(
    //                 //message: "Phát sinh lỗi khi upload data. Vui lòng kiểm tra lại file log!", data: errorList);
    //             }
    //         }
    //
    //         var rowHeaderIndex = 3;
    //         var columnMaps = new ColumnMapDto();
    //         columnMaps.AddColumn(header: "Mã đơn hàng", name: "PoNo", allowNull: false, dataType: EnumList.DataType.String);
    //         columnMaps.AddColumn(header: "Mã nội bộ", name: "ProductCode", allowNull: false, dataType: EnumList.DataType.String);
    //         columnMaps.AddColumn(header: "Mã nhánh SO", name: "BranchCode", allowNull: true, dataType: EnumList.DataType.String);
    //         columnMaps.AddColumn(header: "Mã sản phẩm", name: "CustomerProductCode", allowNull: true, dataType: EnumList.DataType.String);
    //         columnMaps.AddColumn(header: "Khách hàng", name: "CustomerCode", allowNull: false, dataType: EnumList.DataType.String);
    //         columnMaps.AddColumn(header: "Xuất tại kho", name: "SOWarehouse", allowNull: false, dataType: EnumList.DataType.String);
    //         columnMaps.AddColumn(header: "Số lượng kế hoạch", name: "NumOfPlan",
    //             dataType: EnumList.DataType.Interger, allowNull: false);
    //         columnMaps.AddColumn(header: "Đơn giá", name: "UnitPrice", dataType: EnumList.DataType.Interger,
    //             allowNull: false);
    //         columnMaps.AddColumn(header: "Thành tiền", name: "Price", allowNull: false, dataType: EnumList.DataType.Interger);
    //         columnMaps.AddColumn(header: "Trạng thái đơn hàng", name: "Status", allowNull: false, dataType: EnumList.DataType.String);
    //         columnMaps.AddColumn(header: "Trạng thái dữ liệu", name: "StatusData", allowNull: false, dataType: EnumList.DataType.String);
    //         columnMaps.AddColumn(header: "Ngày đặt hàng", name: "PoDate", allowNull: false,
    //             dataType: EnumList.DataType.Date);
    //         columnMaps.AddColumn(header: "Ngày giao hàng", name: "DeliveryDate", allowNull: false,
    //             dataType: EnumList.DataType.Date);
    //         columnMaps.AddColumn(header: "Số lượng đã giao", name: "QuantityReal", allowNull: false,
    //             dataType: EnumList.DataType.Date);
    //         columnMaps.AddColumn(header: "Số lượng chưa giao", name: "QuantityRemain", allowNull: false,
    //             dataType: EnumList.DataType.Date);
    //
    //         var excelResponse = ExcelHelper.GetDataFromExcel(base64String, WebApp.SYSTEM_CULTURE_INFO, columnMaps,
    //             headerRowIndex: rowHeaderIndex);
    //         errorList += excelResponse.ErrorContent;
    //         var listData =
    //             JsonConvert.DeserializeObject<List<SaleOrderUpsertModel>>(
    //                 JsonConvert.SerializeObject(excelResponse.ListData));
    //         errorList = await SaveData(listData, factoryCode, departmentCode, true, rowHeaderIndex);
    //     }
    //     catch (Exception ex)
    //     {
    //         errorList += $"Message Exception: {ex.Message}, Inner Exception: {ex.InnerException}";
    //     }
    //
    //     if (errorList != "")
    //     {
    //         //return res.OnException(message: "Phát sinh lỗi khi upload data. Vui lòng kiểm tra lại file log!",
    //         //data: errorList);
    //     }
    //
    //     return true;
    // }

    public async Task<string> DownloadTemplate()
    {
        byte[] excelBytes;
        // Load the template file using ExcelPackage
        var templateFile = new FileInfo(_templateFilePath);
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

    // private async Task<string> SaveData(List<SaleOrderUpsertModel> listData, string factoryCode,
    //     string departmentCode, bool edit = false, int rowHeaderIndex = 0)
    // {
    //     ServiceResponseModel res = new();
    //
    //     string errorList = string.Empty;
    //     try
    //     {
    //         List<string> listParentItemCode = new();
    //         List<string> listChildItemCode = new();
    //         List<string> listLocationCode = new();
    //
    //         List<SaleOrder> listDuplicate = new();
    //         List<SaleOrder> listOldSaleOrder = new();
    //         List<SaleOrder> listNewSaleOrder = new();
    //         List<SaleOrder> listUpdateSaleOrder = new();
    //         List<SaleOrder> listSaleOrder = new();
    //         List<SaleOut> listNewSaleOut = new();
    //         List<SaleOut> listUpdateSaleOut = new();
    //         List<MasterItem> listsp = new();
    //         List<MasterCustomerVendor> listCustomer = new();
    //         List<MasterWorkCenter> listWorkCenter = new();
    //         List<SaleOut> listSaleOut = new();
    //
    //         var list = await _dbContext.MasterBoms
    //             .Where(s => s.FactoryCode == factoryCode && s.DepartmentCode == departmentCode).ToListAsync();
    //         listSaleOrder = await _dbContext.SaleOrders.ToListAsync();
    //
    //         listParentItemCode = list.Select(a => a.ProductParentCode).ToList();
    //         listChildItemCode = list.Select(a => a.ProductChildCode).ToList();
    //
    //         listsp = await _dbContext.MasterItems
    //             .Where(s => s.FactoryCode == factoryCode && s.DepartmentCode == departmentCode).ToListAsync();
    //         listCustomer = await _dbContext.MasterCustomerVendors
    //             .Where(s => s.FactoryCode == factoryCode && s.DepartmentCode == departmentCode).ToListAsync();
    //         listWorkCenter = await _dbContext.MasterWorkCenters
    //             .Where(s => s.FactoryCode == factoryCode && s.DepartmentCode == departmentCode)
    //             .Where(a => a.Group == WorkCenterGroup.Warehouse).ToListAsync();
    //         listSaleOut = await _dbContext.SaleOuts
    //             .Where(s => s.FactoryCode == factoryCode && s.DepartmentCode == departmentCode).ToListAsync();
    //         listOldSaleOrder = await _dbContext.SaleOrders
    //             .Where(s => s.FactoryCode == factoryCode && s.DepartmentCode == departmentCode).ToListAsync();
    //
    //         var rowIndex = rowHeaderIndex;
    //         var indexId = 0;
    //         foreach (var data in listData)
    //         {
    //             rowIndex++;
    //             string errorItem = "";
    //
    //             //Kiểm tra trùng trong file upload
    //             var checkDuplicate = listData.Count(a =>
    //                 a.PoNo == data.PoNo && a.BranchCode == data.BranchCode && a.ProductCode == data.ProductCode);
    //             if (checkDuplicate >= 2 && listDuplicate.Any(s =>
    //                     s.SoNo == data.PoNo && s.BranchCode == data.BranchCode &&
    //                     s.ProductCode == data.ProductCode) == false)
    //             {
    //                 errorItem +=
    //                     $"Mã đơn hàng '{data.PoNo}', Mã nhánh SO '{data.BranchCode}' cho sản phẩm '{data.ProductCode}' bị trùng trong file upload! ";
    //
    //                 SaleOrder newDuplicate = new();
    //                 newDuplicate.SoNo = data.PoNo;
    //                 newDuplicate.BranchCode = data.BranchCode;
    //                 newDuplicate.ProductCode = data.ProductCode;
    //                 listDuplicate.Add(newDuplicate);
    //             }
    //
    //
    //             // var wh = listWorkCenter.FirstOrDefault(a => a.WorkCode.Equals(data.SOWarehouse));
    //             // if (wh == null)
    //             // {
    //             //     errorItem += $"Cột 'Xuất tại kho' dữ liệu không hợp lệ!";
    //             // }
    //
    //             var sp = listsp.FirstOrDefault(a => a.ProductCode == data.ProductCode);
    //             if (sp == null)
    //             {
    //                 errorItem += $"Mã nội bộ {data.ProductCode} không tồn tại trên hệ thống!";
    //             }
    //
    //             var customer = listCustomer.FirstOrDefault(a => a.ItemCode == data.CustomerCode);
    //             if (customer == null)
    //             {
    //                 errorItem += $"Mã khách hàng {data.CustomerCode} không tồn tại trên hệ thống!";
    //             }
    //
    //             if (data.Status != string.Empty && data.Status != null)
    //             {
    //                 var statusType = ConfirmTypeDictionary.FirstOrDefault(x => x.Value == data.Status).Key;
    //                 data.Status = statusType != null ? statusType : data.Status;
    //             }
    //
    //             if (data.StatusData != string.Empty && data.StatusData != null)
    //             {
    //                 var statusType = ConfirmTypeDataDictionary.FirstOrDefault(x => x.Value == data.StatusData).Key;
    //                 data.StatusData = statusType != null ? statusType : data.StatusData;
    //             }
    //
    //             if (errorItem != "")
    //             {
    //                 errorList += $"Dòng thứ {rowIndex}: {errorItem}{Environment.NewLine}";
    //             }
    //
    //             if (errorList != "")
    //             {
    //                 continue;
    //             }
    //
    //             if (edit == true && data.StatusData == ConfirmTypeData.UpdateData)
    //             {
    //                 var saleOrder = listSaleOrder.FirstOrDefault(a => a.SoNo == data.PoNo);
    //                 if (saleOrder == null)
    //                 {
    //                     //trans.Rollback();
    //                     errorItem +=
    //                         $"Mã đơn hàng {data.PoNo} không tồn tại trên hệ thống để update. Vui lòng kiểm tra lại dữ liệu trường 'Mã đơn hàng'!";
    //                 }
    //
    //                 if (errorItem != "")
    //                 {
    //                     errorList += $"Dòng thứ {rowIndex}: {errorItem}{Environment.NewLine}";
    //                 }
    //
    //                 if (saleOrder.Status == ConfirmType.Completed || saleOrder.Status == ConfirmType.Shipping)
    //                 {
    //                     //trans.Rollback();
    //                     errorItem +=
    //                         $"Mã đơn hàng {data.PoNo} đang trong quá trình giao hàng hoặc đã hoàn thành không thể chỉnh sửa!";
    //                 }
    //
    //                 if (errorItem != "")
    //                 {
    //                     errorList += $"Dòng thứ {rowIndex}: {errorItem}{Environment.NewLine}";
    //                 }
    //
    //                 if (errorList != "")
    //                 {
    //                     continue;
    //                 }
    //
    //                 saleOrder.SoDate = data.PoDate;
    //                 saleOrder.BranchCode = data.BranchCode;
    //                 saleOrder.ProductCode = sp?.ProductCode;
    //                 saleOrder.CustomerProductCode = sp?.CustomerProductCode;
    //                 saleOrder.NumOfPlan = data.NumOfPlan;
    //                 saleOrder.UnitPrice = data.UnitPrice;
    //                 saleOrder.Price = data.Price;
    //                 //saleOrder.Sowarehouse = data.SOWarehouse;
    //                 saleOrder.DeliveryDate = data.DeliveryDate;
    //                 saleOrder.CustomerCode = customer?.ItemCode;
    //                 saleOrder.Status = data.Status;
    //                 saleOrder.QuantityReal = data.QuantityReal;
    //                 saleOrder.QuantityRemain = data.QuantityRemain;
    //
    //                 saleOrder.ModDateTime = DateTime.Now;
    //                 saleOrder.UpdateBy = _userName;
    //                 saleOrder.UpdVesionNo += 1;
    //
    //                 listUpdateSaleOrder.Add(saleOrder);
    //
    //                 var saleOut = _dbContext.SaleOuts
    //                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
    //                     .Where(a =>
    //                         a.SoNo.Equals(data.PoNo) && a.ProductCode.Equals(data.ProductCode)
    //                                                  && a.CustomerCode.Equals(data.CustomerCode)).ToList();
    //                 if (saleOut != null && saleOut.Count > 0)
    //                 {
    //                     decimal remaining = 0;
    //                     foreach (var itemP in saleOut)
    //                     {
    //                         itemP.NumOfPlan = data.NumOfPlan;
    //                         if (remaining > 0)
    //                         {
    //                             remaining -= itemP.Quantity;
    //                             itemP.Remaining = remaining;
    //                         }
    //                         else
    //                         {
    //                             itemP.Remaining = itemP.NumOfPlan - itemP.Quantity;
    //                             remaining = itemP.Remaining;
    //                         }
    //
    //                         itemP.UnitPrice = data.UnitPrice;
    //                         itemP.Price = itemP.Quantity * itemP.UnitPrice;
    //
    //                         itemP.ModDateTime = DateTime.Now;
    //                         itemP.UpdateBy = _userName;
    //                         itemP.UpdVesionNo += 1;
    //
    //                         listUpdateSaleOut.Add(itemP);
    //                     }
    //                 }
    //                 else
    //                 {
    //                     SaleOut newSaleOut = new();
    //                     newSaleOut.SoNo = data.PoNo;
    //                     newSaleOut.BranchCode = data.BranchCode;
    //                     newSaleOut.ProductCode = sp?.ProductCode;
    //                     newSaleOut.NumOfPlan = data.NumOfPlan;
    //                     newSaleOut.Quantity = 0;
    //                     newSaleOut.Remaining = newSaleOut.NumOfPlan - newSaleOut.Quantity;
    //                     newSaleOut.UnitPrice = data.UnitPrice;
    //                     newSaleOut.Price = newSaleOut.Quantity * newSaleOut.UnitPrice;
    //                     newSaleOut.DeliveryDate = data.DeliveryDate;
    //                     newSaleOut.CustomerCode = customer?.ItemCode;
    //                     newSaleOut.DeliveryPlace = customer?.Office;
    //                     //newSaleOut.WarehouseCode = wh?.WorkCode;
    //                     //newSaleOut.WarehouseName = wh?.WorkName;
    //
    //                     newSaleOut.AddDateTime = DateTime.Now;
    //                     newSaleOut.CreateBy = _userName;
    //                     newSaleOut.UpdVesionNo = 0;
    //                     newSaleOut.FactoryCode = _account.FactoryId;
    //                     newSaleOut.DepartmentCode = _account.DepartmentId;
    //                     listNewSaleOut.Add(newSaleOut);
    //                 }
    //             }
    //             else
    //             {
    //                 //Kiểm tra trùng trên hệ thống
    //                 var checkAlreadyExist = listOldSaleOrder.Any(s =>
    //                     s.SoNo == data.PoNo && s.BranchCode == data.BranchCode &&
    //                     s.ProductCode == data.ProductCode);
    //                 if (checkAlreadyExist)
    //                 {
    //                     errorItem +=
    //                         $"Mã đơn hàng '{data.PoNo}', Mã nhánh SO '{data.BranchCode}' cho sản phẩm '{data.ProductCode}' đã tồn tại trên hệ thống!";
    //                 }
    //
    //                 if (errorItem != "")
    //                 {
    //                     errorList += $"Dòng thứ {rowIndex}: {errorItem}{Environment.NewLine}";
    //                 }
    //
    //                 if (errorList != "")
    //                 {
    //                     continue;
    //                 }
    //
    //                 SaleOrder newSaleOrder = new();
    //                 newSaleOrder.SoNo = data.PoNo;
    //                 newSaleOrder.SoDate = data.PoDate;
    //                 newSaleOrder.BranchCode = data.BranchCode;
    //                 newSaleOrder.ProductCode = sp?.ProductCode;
    //                 newSaleOrder.CustomerProductCode = sp?.CustomerProductCode;
    //                 newSaleOrder.NumOfPlan = data.NumOfPlan;
    //                 newSaleOrder.UnitPrice = data.UnitPrice;
    //                 newSaleOrder.Price = data.Price;
    //                 //newSaleOrder.Sowarehouse = data.SOWarehouse;
    //                 newSaleOrder.DeliveryDate = data.DeliveryDate;
    //                 newSaleOrder.CustomerCode = customer?.ItemCode;
    //                 newSaleOrder.Status = data.Status;
    //                 newSaleOrder.FactoryCode = factoryCode;
    //                 newSaleOrder.DepartmentCode = departmentCode;
    //                 newSaleOrder.QuantityReal = 0;
    //                 newSaleOrder.QuantityRemain = data.NumOfPlan;
    //
    //                 newSaleOrder.AddDateTime = DateTime.Now;
    //                 newSaleOrder.CreateBy = _userName;
    //                 newSaleOrder.UpdVesionNo = 0;
    //                 newSaleOrder.FactoryCode = _account.FactoryId;
    //                 newSaleOrder.DepartmentCode = _account.DepartmentId;
    //                 listNewSaleOrder.Add(newSaleOrder);
    //
    //                 SaleOut newSaleOut = new();
    //                 newSaleOut.SoNo = data.PoNo;
    //                 newSaleOut.BranchCode = data.BranchCode;
    //                 newSaleOut.ProductCode = sp?.ProductCode;
    //                 newSaleOut.NumOfPlan = data.NumOfPlan;
    //                 newSaleOut.Quantity = 0;
    //                 newSaleOut.Remaining = newSaleOut.NumOfPlan - newSaleOut.Quantity;
    //                 newSaleOut.UnitPrice = data.UnitPrice;
    //                 newSaleOut.Price = newSaleOut.Quantity * newSaleOut.UnitPrice;
    //                 newSaleOut.DeliveryDate = data.DeliveryDate;
    //                 newSaleOut.CustomerCode = customer?.ItemCode;
    //                 newSaleOut.DeliveryPlace = customer?.Office;
    //                 //newSaleOut.WarehouseCode = wh?.WorkCode;
    //                 //newSaleOut.WarehouseName = wh?.WorkName;
    //                 newSaleOut.FactoryCode = factoryCode;
    //                 newSaleOut.DepartmentCode = departmentCode;
    //
    //                 var lastSaleOut = listSaleOut.OrderByDescending(o => o.Id).FirstOrDefault();
    //                 int saleOutId = lastSaleOut != null ? lastSaleOut.Id + 1 : 1;
    //                 if (indexId < saleOutId)
    //                 {
    //                     indexId = saleOutId;
    //                     newSaleOut.Id = indexId;
    //                 }
    //                 else
    //                 {
    //                     indexId += 1;
    //                     newSaleOut.Id = indexId;
    //                 }
    //
    //
    //                 newSaleOut.AddDateTime = DateTime.Now;
    //                 newSaleOut.CreateBy = _userName;
    //                 newSaleOut.UpdVesionNo = 0;
    //                 newSaleOut.FactoryCode = _account.FactoryId;
    //                 newSaleOut.DepartmentCode = _account.DepartmentId;
    //                 //await _db.SaleOuts.AddAsync(newSaleOut);
    //
    //                 listNewSaleOut.Add(newSaleOut);
    //             }
    //         }
    //
    //         if (errorList == "")
    //         {
    //             try
    //             {
    //                 if (listUpdateSaleOrder.Count > 0 && listNewSaleOrder.Count <= 0)
    //                 {
    //                     _dbContext.SaleOrders.UpdateRange(listUpdateSaleOrder);
    //                     if (listNewSaleOut.Count > 0 && listUpdateSaleOut.Count > 0)
    //                     {
    //                         await _dbContext.SaleOuts.AddRangeAsync(listNewSaleOut);
    //                         _dbContext.SaleOuts.UpdateRange(listUpdateSaleOut);
    //                     }
    //                     else if (listNewSaleOut.Count > 0 && listUpdateSaleOut.Count <= 0)
    //                     {
    //                         await _dbContext.SaleOuts.AddRangeAsync(listNewSaleOut);
    //                     }
    //                     else if (listNewSaleOut.Count <= 0 && listUpdateSaleOut.Count > 0)
    //                     {
    //                         _dbContext.SaleOuts.UpdateRange(listUpdateSaleOut);
    //                     }
    //                 }
    //                 else if (listNewSaleOrder.Count > 0 && listUpdateSaleOrder.Count > 0)
    //                 {
    //                     await _dbContext.SaleOrders.AddRangeAsync(listNewSaleOrder);
    //                     _dbContext.SaleOrders.UpdateRange(listUpdateSaleOrder);
    //                     if (listNewSaleOut.Count > 0 && listUpdateSaleOut.Count > 0)
    //                     {
    //                         await _dbContext.SaleOuts.AddRangeAsync(listNewSaleOut);
    //                         _dbContext.SaleOuts.UpdateRange(listUpdateSaleOut);
    //                     }
    //                     else if (listNewSaleOut.Count > 0 && listUpdateSaleOut.Count <= 0)
    //                     {
    //                         await _dbContext.SaleOuts.AddRangeAsync(listNewSaleOut);
    //                     }
    //                     else if (listNewSaleOut.Count <= 0 && listUpdateSaleOut.Count > 0)
    //                     {
    //                         _dbContext.SaleOuts.UpdateRange(listUpdateSaleOut);
    //                     }
    //                 }
    //                 else if (listNewSaleOrder.Count > 0 && listUpdateSaleOrder.Count <= 0)
    //                 {
    //                     await _dbContext.SaleOrders.AddRangeAsync(listNewSaleOrder);
    //                     await _dbContext.SaleOuts.AddRangeAsync(listNewSaleOut);
    //                 }
    //
    //                 await _dbContext.SaveChangesAsync();
    //             }
    //             catch (Exception ex)
    //             {
    //                 errorList +=
    //                     $"Phát sinh lỗi khi lưu dữ liệu. Message Exception: {ex.Message}, Inner Exception: {ex.InnerException}{Environment.NewLine}";
    //             }
    //         }
    //     }
    //     catch (Exception ex)
    //     {
    //         errorList +=
    //             $"Phát sinh lỗi khi lưu dữ liệu. Message Exception: {ex.Message}, Inner Exception: {ex.InnerException}{Environment.NewLine}";
    //     }
    //
    //     return errorList;
    // }

    public async Task<string> ExportData(List<SaleOrderSearchDto> data)
    {
        var templateExportFilePath = FilePath.SaleOrder_TemplateExport;

        byte[] excelBytes;
        List<SaleOrder> listSaleOrder;
        if (data.Count == 0)
            listSaleOrder = await _dbContext.SaleOrders.Where(x => x.Status != ConfirmType.Completed)
                .Include(saleOrder => saleOrder.Product)
                .ToListAsync();
        else
            listSaleOrder = await _dbContext.SaleOrders
                .Where(s => data.Select(d => d.SoNo).Contains(s.SoNo)).Include(saleOrder => saleOrder.Product)
                .ToListAsync();

        // Load the template file using ExcelPackage
        var templateFile = new FileInfo(templateExportFilePath);
        using (var templatePackage = new ExcelPackage(templateFile))
        {
            // Get the first worksheet of the template
            var worksheet = templatePackage.Workbook.Worksheets[0];

            var rowIndex = 4;
            foreach (var item in listSaleOrder)
            {
                worksheet.Cells[rowIndex, 1].Value = item.SoNo;
                worksheet.Cells[rowIndex, 2].Value = item.Product.ProductCode;
                worksheet.Cells[rowIndex, 3].Value = item.BranchCode;
                // worksheet.Cells[rowIndex, 4].Value = item.CustomerProductCode;
                // worksheet.Cells[rowIndex, 5].Value = _commonServices.GetMasterCustomerVendorsByCode(_dbContext, item.CustomerCode).ItemName ;
                // worksheet.Cells[rowIndex, 6].Value = item.NumOfPlan;
                // worksheet.Cells[rowIndex, 7].Value = item.UnitPrice;
                worksheet.Cells[rowIndex, 8].Value = item.Price;
                worksheet.Cells[rowIndex, 9].Value =
                    ConfirmTypeDictionary.FirstOrDefault(x => x.Key == item.Status).Value;
                // worksheet.Cells[rowIndex, 10].Value = item.SoDate;
                worksheet.Cells[rowIndex, 11].Value = item.DeliveryDate;
                worksheet.Cells[rowIndex, 12].Value = item.QuantityReal;
                worksheet.Cells[rowIndex, 13].Value = item.QuantityRemain;

                rowIndex++;
            }

            excelBytes = templatePackage.GetAsByteArray();
        }

        var base64String = Convert.ToBase64String(excelBytes);
        return base64String;
    }
}