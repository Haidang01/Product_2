// using Dapper;
// using HD_ExcelHelper;
// using HD_Helpers;
// using HD_Helpers.Models;
// using Libs.Constants;
// using Libs.Models.Commons;
// using Libs.Models.PurchaseOrder;
// using Microsoft.AspNetCore.Http;
// using Microsoft.Data.SqlClient;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Configuration;
// using Newtonsoft.Json;
// using OfficeOpenXml;
// using System;
// using System.Collections.Concurrent;
// using System.Collections.Generic;
// using System.Dynamic;
// using System.Globalization;
// using System.IO;
// using System.Linq;
// using System.Threading.Tasks;
// using HD_QRCodeHelper;
// using Libs.Models.ProduceIn;
// using PdfSharp.Pdf;
// using PdfSharp.Pdf.IO;
// using QuestPDF.Fluent;
// using QuestPDF.Infrastructure;
// using WebAPI.DataAccess;
// using WebAPI.Exceptions;
// using WebAPI.Helpers;
// using WebAPI.Templates.Documents;
// using static Libs.Constants.WebApi;
//
// namespace WebAPI.Services
// {
//     public class PurchaseOrderService : BaseServices
//     {
//         private readonly ApplicationDbContext _dbContext;
//         private CommonServices _commonServices;
//         private readonly string templateFilePath = FilePath.PurchaseOrder_TemplateImport;
//         private readonly string tableName = SCREENS.PurchaseOrder;
//
//         public PurchaseOrderService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
//         {
//             _dbContext = dbContext;
//             _commonServices = commonServices;
//         }
//
//         /// <summary>
//         /// search
//         /// </summary>
//         /// <param name="data"></param>
//         /// <returns></returns>
//         public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
//         {
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             var conditions = $"{tableName}.[QuantityRemain] > 0";
//             var listSearch = dictionaryData.ConvertToListSearch();
//             foreach (var searchItem in listSearch)
//             {
//                 switch (searchItem.ItemCode)
//                 {
//                     case "SupplierCode":
//                         var cvSearch = _dbContext.MasterCustomerVendors
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .FirstOrDefault(a =>
//                                 (a.Type == CustomVendorGroup.Vendor ||
//                                  a.Type == CustomVendorGroup.Other) &&
//                                 a.ItemName.Contains(searchItem.ItemValue));
//                         searchItem.ItemValue = cvSearch?.ItemCode ?? searchItem.ItemValue;
//                         break;
//                 }
//             }
//
//             var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, tableName, listSearch, conditions, pageSize: pageSize, pageIndex: pageIndex);
//
//             return dynamicList;
//         }
//
//         public async Task<object> GetDataById(int id)
//         {
//             using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             var model = HD_CoreHelper.GetDataDetail(connection, tableName, id);
//
//             return model;
//         }
//
//         public async Task<int> Upsert(ExpandoObject data)
//         {
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//             await connection.OpenAsync();
//             await using var transaction = connection.BeginTransaction();
//
//             HD_CoreHelper_New.ValidateUpsert(connection, transaction, tableName, data, "Mã đơn mua NVL", out Dictionary<string, object> dictResults, _userName);
//             if (dictResults != null)
//             {
//                 //Upsert bảng chính
//                 dictResults.TryGetValue(tableName, out object valuePO);
//                 var po = HD_CoreHelper_New.ConvertObjectToDictionary(valuePO);
//                 HD_CoreHelper_New.UpsertData(connection, transaction, tableName, po, _userName);
//
//                 //Upsert bảng mapping
//                 dictResults.TryGetValue(DefaultKeyDictionary.MappingTable, out object valueMapping);
//                 var mappingData = HD_CoreHelper_New.ConvertObjectToDictionary(valueMapping);
//                 bool isUpdate = po.TryGetValue("id", out object Id) && !string.IsNullOrEmpty(Id?.ToString()) && int.Parse(Id.ToString()) > 0;
//                 HD_CoreHelper_New.UpsertMappingData(connection, transaction, tableName, mappingData, _userName, isUpdate);
//             }
//
//             await transaction.CommitAsync();
//             return 0;
//         }
//
//         public async Task Delete1(int id)
//         {
//             var item = await _dbContext.SaleOrders.FirstOrDefaultAsync(a => a.Id == id);
//             if (item == null)
//             {
//                 //return res.OnException(responseCode: 409, message: "Bản ghi không tồn tại");
//             }
//
//             var saleOut = await _dbContext.SaleOuts
//                 .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                 .FirstOrDefaultAsync(a =>
//                     a.SoNo == item.SoNo && a.BranchCode == item.BranchCode && a.ProductCode == item.ProductCode);
//             if (item != null && saleOut != null)
//             {
//                 var listSaleOutDetail =
//                     await _dbContext.SaleOutDetails.Where(a => a.SaleOutId == saleOut.Id).ToListAsync();
//                 if (listSaleOutDetail != null && listSaleOutDetail.Count > 0)
//                 {
//                     //_db.MaterialInputDetails.RemoveRange(inputDetail);
//                     //return res.OnException(responseCode: 409, message: "Chỉ thị đã được nhập kho nên không thể xoá!");
//                 }
//
//                 _dbContext.SaleOrders.Remove(item);
//                 _dbContext.SaleOuts.Remove(saleOut);
//                 await _dbContext.SaveChangesAsync();
//             }
//             else
//             {
//                 //return res.OnException(responseCode: 409,
//                 //message: "Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại.");
//             }
//         }
//
//         public async Task Delete(int id)
//         {
//             using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//             connection.Open();
//             using var transaction = connection.BeginTransaction();
//
//             var condition = $"[ID] = '{id}'";
//             var errorList = HD_CoreHelper.DeleteData1(connection, tableName, condition, transaction, _userName);
//             if (!string.IsNullOrEmpty(errorList))
//             {
//                 transaction.Rollback();
//                 throw new HdsException(new Message(400, errorList));
//             }
//
//             transaction.Commit();
//         }
//
//         /// <summary>
//         /// Search
//         /// </summary>
//         /// <param name="data"></param>
//         /// <returns></returns>
//         //public async Task<List<PurchaseOrderSearchDto>> GetData(Dictionary<string, string> dictionarySearch)
//         //{
//         //    try
//         //    {
//         //        string sql = $@"SELECT * FROM PurchaseOrder WHERE 1 = 1 AND Status != '{StatusType.Completed}'";
//
//         //        var listSearch = dictionarySearch.ConvertToListSearch();
//         //        listSearch.UpdateSqlColumnNumeric("NumOfPlan", "UnitPrice", "Price");
//         //        foreach (var searchItem in listSearch)
//         //        {
//         //            if (searchItem.ItemCode == "SupplierCode")
//         //            {
//         //                var cvSearch = _dbContext.MasterCustomerVendors
//         //                    .Where(s => s.FactoryCode == _account.FactoryCode &&
//         //                                s.DepartmentCode == _account.DepartmentCode).FirstOrDefault(a =>
//         //                        (a.Type == int.Parse(CustomVendorGroup.Vendor) ||
//         //                         a.Type == int.Parse(CustomVendorGroup.Other)) &&
//         //                        a.ItemName.Contains(searchItem.ItemValue));
//         //                searchItem.ItemValue = cvSearch?.ItemCode ?? searchItem.ItemValue;
//         //            }
//         //        }
//
//         //        sql += listSearch.BuildSqlCondition();
//         //        sql += _commonServices.SqlWithFactoryAndDepartment(_dbContext);
//         //        var lstAccount = await _dbContext.SystemAccounts.ToListAsync();
//
//         //        var factories =
//         //            await _dbContext.MasterFactories.ToDictionaryAsync(wc => wc.FactoryCode, wc => wc.FactoryName);
//         //        var departments =
//         //            await _dbContext.MasterDepartments.ToDictionaryAsync(wc => wc.DepartmentCode,
//         //                wc => wc.DepartmentName);
//
//         //        var lstItem = await _dbContext.PurchaseOrders.FromSqlRaw(sql).Select(a => new PurchaseOrderSearchDto
//         //        {
//         //            Id = a.Id,
//         //            PoNo = a.PoNo,
//         //            SoNo = a.SoNo,
//         //            BranchCode = a.BranchCode,
//         //            ProductCode = a.ProductCode,
//         //            ProductName = a.ProductName,
//         //            UnitPrice = a.UnitPrice.ToString("#,##0", new CultureInfo("en-US")),
//         //            Price = a.Price.ToString("#,##0", new CultureInfo("en-US")),
//         //            NumOfPlan = a.NumOfOrders.ToString("#,##0", new CultureInfo("en-US")),
//         //            SupplierCode =
//         //                $"{a.SupplierCode} ({_commonServices.GetMasterCustomerVendorsByCode(_dbContext, a.SupplierCode).ItemName})",
//         //            OrderDate = a.OrderDate.ToString("MM/dd/yyyy"),
//         //            DeliveryDate = a.DeliveryDate.ToString("MM/dd/yyyy"),
//         //            //Status = _commonServices.GetDictionaryValue(StatusTypeDictionary, a.Status),
//         //            //QuantityReal = a.QuantityReal.Value.ToString("#,##0", new CultureInfo("en-US")),
//         //            //QuantityRemain = a.QuantityRemain.Value.ToString("#,##0", new CultureInfo("en-US")),
//         //            //Factory = Libs.Helpers.Helpers.GetDataName(factories, a.FactoryCode),
//         //            //Department = Libs.Helpers.Helpers.GetDataName(departments, a.DepartmentCode)
//         //            Factory = Libs.Helpers.Helpers.GetDataName(factories, a.FactoryCode),
//         //            Department = Libs.Helpers.Helpers.GetDataName(departments, a.DepartmentCode),
//         //            LogCreate = CommonServices.FormatCreateDateUser(a.AddDateTime, a.CreateBy, _userName, lstAccount),
//         //            LogUpdate = CommonServices.FormatCreateDateUser(a.ModDateTime, a.UpdateBy, _userName, lstAccount),
//         //            //UpdateDescription = a.UpdateDescription
//         //        }).ToListAsync();
//
//         //        return lstItem;
//         //    }
//         //    catch (Exception ex)
//         //    {
//         //        throw;
//         //    }
//         //}
//         public async Task<PaginatedResult<dynamic>> GetOrderHistory(Dictionary<string, string> dictionarySearch, int pageSize, int pageIndex)
//         {
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//             var conditions = $"{tableName}.[Status] = '{StatusType.Completed}'";
//             var listSearch = dictionarySearch.ConvertToListSearch();
//             listSearch.UpdateSqlColumnNumeric("NumOfPlan", "UnitPrice", "Price");
//             foreach (var searchItem in listSearch)
//             {
//                 if (searchItem.ItemCode == "SupplierCode")
//                 {
//                     var cvSearch = _dbContext.MasterCustomerVendors
//                         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                         .FirstOrDefault(a =>
//                             (a.Type == CustomVendorGroup.Vendor ||
//                              a.Type == CustomVendorGroup.Other) &&
//                             a.ItemName.Contains(searchItem.ItemValue));
//                     searchItem.ItemValue = cvSearch?.ItemCode ?? searchItem.ItemValue;
//                 }
//             }
//
//             var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, tableName, listSearch, conditions, pageSize: pageSize, pageIndex: pageIndex);
//             return dynamicList;
//         }
//         /// <summary>
//         /// Get item detail
//         /// </summary>
//         /// <param name="id"></param>
//         /// <returns></returns>
//         //public async Task<PurchaseOrderViewModel> GetDataById(int id)
//         //{
//
//         //    PurchaseOrderViewModel viewRes = new();
//
//         //    //Lấy master data
//         //    List<ComboboxModel> ls = new();
//         //    var SaleOrders = _commonServices.GetListSaleOrder(_dbContext);
//         //    foreach (var item in SaleOrders.Select(a => a.PoNo).Distinct())
//         //    {
//         //        ComboboxModel cbb = new();
//         //        cbb.Label = item;
//         //        cbb.Value = (string)item;
//         //        ls.Add(cbb);
//         //    }
//
//         //    viewRes.SoNoLs = ls;
//         //    viewRes.Products =
//         //        _commonServices.GetMasterItemCombobox(_dbContext, MasterItemType.MaterialAndSemiProduct);
//         //    viewRes.Suppliers =
//         //        _commonServices.GetMasterCustomerVendorsCombobox(_dbContext, CustomVendorGroup.Vendor);
//         //    viewRes.StatusLs = _commonServices.GetDictionaryCombobx(StatusTypeDictionary);
//         //    viewRes.Types = _commonServices.GetTypeCodeCombobox(_dbContext);
//         //    viewRes.PoNos = await _commonServices.GetPurchaseOrdersCombobox(_dbContext);
//         //    //END
//
//         //    PurchaseOrder po = await _dbContext.PurchaseOrders.FirstOrDefaultAsync(a => a.Id == id);
//         //    if (po != null)
//         //    {
//         //        viewRes.Id = po.Id;
//         //        viewRes.SoNo = po.SoNo;
//         //        viewRes.PoNo = po.PoNo;
//         //        viewRes.BranchCode = po.BranchCode;
//         //        //viewRes.Status = po.Status;
//         //        viewRes.ProductCode = po.ProductCode;
//         //        viewRes.Product = $"{po.ProductCode} ({po.ProductName})";
//         //        viewRes.NumOfPlan = po.NumOfOrders.ToString("#,##0", new CultureInfo("en-US"));
//         //        viewRes.SupplierCode = po.SupplierCode;
//         //        string supplierName = _commonServices.GetMasterCustomerVendorsByCode(_dbContext, po.SupplierCode)
//         //            ?.ItemName;
//         //        viewRes.Supplier = $"{po.SupplierCode} ({supplierName})";
//         //        viewRes.OrderDate = po.OrderDate.ToString("yyyy-MM-dd");
//         //        viewRes.DeliveryDate = po.DeliveryDate.ToString("yyyy-MM-dd");
//         //        viewRes.Type = po.Type;
//         //        viewRes.UnitPrice = po.UnitPrice.ToString("#,##0", new CultureInfo("en-US"));
//         //        viewRes.Price = po.Price.ToString("#,##0", new CultureInfo("en-US"));
//
//         //        var branchLs = SaleOrders.Where(a => a.PoNo.Equals(po.SoNo));
//         //        foreach (var item in branchLs)
//         //        {
//         //            ComboboxModel cbb = new();
//         //            cbb.Label = item.BranchCode;
//         //            cbb.Value = item.BranchCode;
//         //            ls.Add(cbb);
//         //        }
//
//         //        viewRes.BranchCodeLs = ls;
//
//         //        //Lấy master giá
//         //        PurchaseOrderUnitPriceModel req = new();
//         //        req.ProductCode = string.IsNullOrEmpty(viewRes.ProductCode)
//         //            ? viewRes.Products?.FirstOrDefault().Label.ToString()
//         //            : viewRes.ProductCode;
//         //        req.SupplierCode = string.IsNullOrEmpty(viewRes.SupplierCode)
//         //            ? viewRes.Suppliers?.FirstOrDefault().Label.ToString()
//         //            : viewRes.SupplierCode;
//         //        req.OrderDate = viewRes.OrderDate;
//
//         //        var unitPrice = await GetPurchasePrice(req);
//         //        if (unitPrice != null)
//         //        {
//         //            viewRes.UnitPrice = !string.IsNullOrEmpty(viewRes.UnitPrice) ? viewRes.UnitPrice :
//         //                unitPrice.Price.HasValue ? unitPrice.Price.Value.ToString("#,##0", new CultureInfo("en-US")) :
//         //                string.Empty;
//         //        }
//         //    }
//         //    else
//         //    {
//         //        viewRes.OrderDate = DateTime.Now.ToString("yyyy-MM-dd");
//         //        viewRes.DeliveryDate = DateTime.Now.ToString("yyyy-MM-dd");
//         //    }
//         //    return viewRes;
//
//         //}
//
//         /// <summary>
//         /// Insert or Update item
//         /// </summary>
//         /// <param name="data"></param>
//         /// <returns></returns>
//         //public async Task<int> Upsert(PurchaseOrderUpsertModel data)
//         //{
//         //    try
//         //    {
//         //        //Edit
//         //        if (data.Id > 0)
//         //        {
//         //            var purchaseOrder = await _dbContext.PurchaseOrders.FirstOrDefaultAsync(a => a.Id == data.Id);
//         //            if (purchaseOrder == null)
//         //            {
//         //                //trans.Rollback();
//         //                //return res.OnException(responseCode: 409,
//         //                //message: "Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại.");
//         //            }
//
//         //            MasterItem product =
//         //                _commonServices.GetMasterItemByProductCode(_dbContext, purchaseOrder.ProductCode);
//
//         //            purchaseOrder.NumOfOrders = data.NumOfPlan;
//         //            purchaseOrder.UnitPrice = data.UnitPrice;
//         //            purchaseOrder.Price = data.Price;
//         //            purchaseOrder.OrderDate = data.OrderDate;
//         //            purchaseOrder.DeliveryDate = data.DeliveryDate;
//
//         //            purchaseOrder.ModDateTime = DateTime.Now;
//         //            purchaseOrder.UpdateBy = _userName;
//         //            purchaseOrder.UpdVesionNo += 1;
//
//         //            _dbContext.PurchaseOrders.Update(purchaseOrder);
//
//         //            var listPurchaseIn = await _dbContext.PurchaseIns
//         //                .Where(s => s.FactoryCode == _account.FactoryCode &&
//         //                            s.DepartmentCode == _account.DepartmentCode).Where(a =>
//         //                    a.Pono.Equals(purchaseOrder.PoNo) && a.ProductCode.Equals(purchaseOrder.ProductCode)
//         //                                                      && a.SupplierCode.Equals(purchaseOrder.SupplierCode))
//         //                .ToListAsync();
//
//         //            if (listPurchaseIn != null && listPurchaseIn.Count > 0)
//         //            {
//         //                decimal remaining = 0;
//         //                foreach (var purchaseIn in listPurchaseIn)
//         //                {
//         //                    purchaseIn.NumOfPlan = data.NumOfPlan;
//         //                    if (remaining > 0)
//         //                    {
//         //                        remaining -= purchaseIn.Quantity;
//         //                        purchaseIn.Remaining = remaining;
//         //                    }
//         //                    else
//         //                    {
//         //                        purchaseIn.Remaining = purchaseIn.NumOfPlan - purchaseIn.Quantity;
//         //                        remaining = purchaseIn.Remaining;
//         //                    }
//
//         //                    purchaseIn.UnitPrice = data.UnitPrice;
//         //                    purchaseIn.Price = purchaseIn.Quantity * purchaseIn.UnitPrice;
//
//         //                    purchaseIn.ModDateTime = DateTime.Now;
//         //                    purchaseIn.UpdateBy = data.User;
//         //                    purchaseIn.UpdVesionNo += 1;
//
//         //                    _dbContext.PurchaseIns.Update(purchaseIn);
//         //                }
//         //            }
//         //            else
//         //            {
//         //                PurchaseIn newPurchaseIn = new();
//         //                newPurchaseIn.Pono = data.PoNo;
//         //                newPurchaseIn.So = data.SoNo;
//         //                newPurchaseIn.BranchCode = data.BranchCode;
//         //                newPurchaseIn.ProductCode = product.ProductCode;
//         //                newPurchaseIn.ProductName = product.ProductName;
//         //                newPurchaseIn.NumOfPlan = data.NumOfPlan;
//         //                newPurchaseIn.Quantity = 0;
//         //                newPurchaseIn.Remaining = newPurchaseIn.NumOfPlan - newPurchaseIn.Quantity;
//         //                newPurchaseIn.UnitPrice = data.UnitPrice;
//         //                newPurchaseIn.Price = newPurchaseIn.Quantity * newPurchaseIn.UnitPrice;
//         //                newPurchaseIn.SupplierCode = purchaseOrder.SupplierCode;
//         //                newPurchaseIn.Classification = data.Type.Substring(0, 1);
//         //                newPurchaseIn.FactoryCode = _account.FactoryId;
//         //                newPurchaseIn.DepartmentCode = _account.DepartmentId;
//         //                newPurchaseIn.AddDateTime = DateTime.Now;
//         //                newPurchaseIn.CreateBy = _userName;
//         //                newPurchaseIn.UpdVesionNo = 0;
//         //                await _dbContext.PurchaseIns.AddAsync(newPurchaseIn);
//         //            }
//         //        }
//         //        //Add new
//         //        else
//         //        {
//         //            MasterItem product = _commonServices.GetMasterItemByProductCode(_dbContext, data.ProductCode);
//         //            PurchaseOrder newPurchaseOrder = new();
//
//         //            if (data.Type.Equals(InputTypeCode.InPlan))
//         //            {
//         //                var checkDuplicate = await _dbContext.PurchaseOrders
//         //                    .Where(s => s.FactoryCode == _account.FactoryCode &&
//         //                                s.DepartmentCode == _account.DepartmentCode).FirstOrDefaultAsync(a =>
//         //                        a.PoNo.Equals(data.PoNo) && !a.SoNo.Equals(data.SoNo));
//         //                if (checkDuplicate != null)
//         //                {
//         //                    //trans.Rollback();
//         //                    //return res.OnException(
//         //                    //message: $"Chỉ thị mua hàng {data.PoNo} đã tồn tại. Vui lòng kiểm tra lại.");
//         //                }
//
//         //                var checkDuplicate2 = await _dbContext.PurchaseOrders
//         //                    .Where(s => s.FactoryCode == _account.FactoryCode &&
//         //                                s.DepartmentCode == _account.DepartmentCode).FirstOrDefaultAsync(a =>
//         //                        a.PoNo.Equals(data.PoNo) && a.SoNo.Equals(data.SoNo) &&
//         //                        a.ProductCode.Equals(data.ProductCode));
//         //                if (checkDuplicate2 != null)
//         //                {
//         //                    //trans.Rollback();
//         //                    //return res.OnException(
//         //                    //message:
//         //                    //$"Chỉ thị mua hàng {data.PoNo} cho sản phẩm {data.ProductCode} đã tồn tại. Vui lòng kiểm tra lại.");
//         //                }
//
//         //                newPurchaseOrder.PoNo = data.PoNo;
//         //                newPurchaseOrder.SoNo = data.SoNo;
//         //                newPurchaseOrder.Type = data.Type;
//         //                newPurchaseOrder.BranchCode = data.BranchCode;
//         //                newPurchaseOrder.ProductCode = product?.ProductCode;
//         //                newPurchaseOrder.ProductName = product?.ProductName;
//         //                newPurchaseOrder.NumOfOrders = data.NumOfPlan;
//         //                newPurchaseOrder.QuantityReal = 0;
//         //                newPurchaseOrder.QuantityRemain = newPurchaseOrder.NumOfOrders - newPurchaseOrder.QuantityReal;
//         //                newPurchaseOrder.UnitPrice = data.UnitPrice;
//         //                newPurchaseOrder.Price = data.Price;
//         //                newPurchaseOrder.SupplierCode = data.SupplierCode;
//         //                newPurchaseOrder.OrderDate = data.OrderDate;
//         //                newPurchaseOrder.DeliveryDate = data.DeliveryDate;
//         //                newPurchaseOrder.Completed = "N";
//         //                //newPurchaseOrder.Status = StatusType.New;
//         //                newPurchaseOrder.FactoryCode = _account.FactoryId;
//         //                newPurchaseOrder.DepartmentCode = _account.DepartmentId;
//
//         //                newPurchaseOrder.AddDateTime = DateTime.Now;
//         //                newPurchaseOrder.CreateBy = _userName;
//         //                newPurchaseOrder.UpdVesionNo = 0;
//
//         //                await _dbContext.PurchaseOrders.AddAsync(newPurchaseOrder);
//
//         //                PurchaseIn newPurchaseIn = new();
//         //                newPurchaseIn.Pono = data.PoNo;
//         //                newPurchaseIn.So = data.SoNo;
//         //                newPurchaseIn.BranchCode = data.BranchCode;
//         //                newPurchaseIn.ProductCode = product?.ProductCode;
//         //                newPurchaseIn.ProductName = product?.ProductName;
//         //                newPurchaseIn.NumOfPlan = data.NumOfPlan;
//         //                newPurchaseIn.Quantity = 0;
//         //                newPurchaseIn.Remaining = newPurchaseIn.NumOfPlan - newPurchaseIn.Quantity;
//         //                newPurchaseIn.UnitPrice = data.UnitPrice;
//         //                newPurchaseIn.Price = newPurchaseIn.Quantity * newPurchaseIn.UnitPrice;
//         //                newPurchaseIn.SupplierCode = data.SupplierCode;
//         //                newPurchaseIn.Classification = "I";
//         //                newPurchaseIn.FactoryCode = _account.FactoryId;
//         //                newPurchaseIn.DepartmentCode = _account.DepartmentId;
//
//         //                newPurchaseIn.AddDateTime = DateTime.Now;
//         //                newPurchaseIn.CreateBy = _userName;
//         //                newPurchaseIn.UpdVesionNo = 0;
//         //                await _dbContext.PurchaseIns.AddAsync(newPurchaseIn);
//         //            }
//         //            else
//         //            {
//         //                var item = await _dbContext.PurchaseOrders
//         //                    .Where(s => s.FactoryCode == _account.FactoryCode &&
//         //                                s.DepartmentCode == _account.DepartmentCode).FirstOrDefaultAsync(a =>
//         //                        a.PoNo.Equals(data.PoNo) && a.ProductCode.Equals(data.ProductCode));
//         //                if (item != null)
//         //                {
//         //                    //trans.Rollback();
//         //                    //return res.OnException(
//         //                    //    message:
//         //                    //    $"Chỉ thị mua hàng {data.PoNo} cho sản phẩm {data.ProductCode} đã tồn tại. Vui lòng kiểm tra lại.");
//         //                }
//
//         //                newPurchaseOrder.PoNo = data.PoNo;
//         //                newPurchaseOrder.SoNo = data.SoNo;
//         //                newPurchaseOrder.Type = data.Type;
//         //                newPurchaseOrder.BranchCode = "aa"; //data.BranchCode;
//         //                newPurchaseOrder.ProductCode = product.ProductCode;
//         //                newPurchaseOrder.ProductName = product.ProductName;
//         //                newPurchaseOrder.NumOfOrders = data.NumOfPlan;
//         //                newPurchaseOrder.UnitPrice = data.UnitPrice;
//         //                newPurchaseOrder.Price = data.Price;
//         //                //newPurchaseOrder.Status = StatusType.New;
//         //                newPurchaseOrder.SupplierCode = data.SupplierCode;
//         //                newPurchaseOrder.OrderDate = data.OrderDate;
//         //                newPurchaseOrder.DeliveryDate = data.DeliveryDate;
//         //                newPurchaseOrder.Completed = "N";
//         //                newPurchaseOrder.FactoryCode = _account.FactoryId;
//         //                newPurchaseOrder.DepartmentCode = _account.DepartmentId;
//
//         //                newPurchaseOrder.AddDateTime = DateTime.Now;
//         //                newPurchaseOrder.CreateBy = _userName;
//         //                newPurchaseOrder.UpdVesionNo = 0;
//         //                newPurchaseOrder.FactoryCode = _account.FactoryId;
//         //                newPurchaseOrder.DepartmentCode = _account.DepartmentId;
//         //                await _dbContext.PurchaseOrders.AddAsync(newPurchaseOrder);
//
//         //                PurchaseIn newPurchaseIn = new();
//         //                newPurchaseIn.Pono = data.PoNo;
//         //                newPurchaseIn.So = data.SoNo;
//         //                newPurchaseIn.BranchCode = "aa" /*data.BranchCode*/;
//         //                newPurchaseIn.ProductCode = product.ProductCode;
//         //                newPurchaseIn.ProductName = product.ProductName;
//         //                newPurchaseIn.NumOfPlan = data.NumOfPlan;
//         //                newPurchaseIn.Quantity = 0;
//         //                newPurchaseIn.Remaining = newPurchaseIn.NumOfPlan - newPurchaseIn.Quantity;
//         //                newPurchaseIn.UnitPrice = data.UnitPrice;
//         //                newPurchaseIn.Price = newPurchaseIn.Quantity * newPurchaseIn.UnitPrice;
//         //                newPurchaseIn.SupplierCode = data.SupplierCode;
//         //                newPurchaseIn.Classification = "E";
//         //                newPurchaseIn.FactoryCode = _account.FactoryId;
//
//         //                newPurchaseIn.DepartmentCode = _account.DepartmentId;
//
//         //                newPurchaseIn.AddDateTime = DateTime.Now;
//         //                newPurchaseIn.CreateBy = _userName;
//         //                newPurchaseIn.UpdVesionNo = 0;
//         //                newPurchaseIn.FactoryCode = _account.FactoryId;
//         //                newPurchaseIn.DepartmentCode = _account.DepartmentId;
//         //                await _dbContext.PurchaseIns.AddAsync(newPurchaseIn);
//         //            }
//         //        }
//
//         //        await _dbContext.SaveChangesAsync();
//
//         //        //trans.Commit();
//         //        return data.Id;
//         //    }
//         //    catch (Exception ex)
//         //    {
//         //        throw;
//         //    }
//         //}
//
//         /// <summary>
//         /// delete item
//         /// </summary>
//         /// <param name="id"></param>
//         /// <returns></returns>
//         //public async Task Delete(int id)
//         //{
//         //    var item = await _dbContext.PurchaseOrders.FirstOrDefaultAsync(a => a.Id == id);
//         //    if (item != null)
//         //    {
//         //        var input = await _dbContext.PurchaseIns
//         //            .Where(s => s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode)
//         //            .Where(a => a.Pono.Equals(item.PoNo)).ToListAsync();
//         //        if (input != null && input.Count > 0)
//         //        {
//         //            if (input.Sum(a => a.Quantity) > 0)
//         //            {
//         //                //return res.OnException(responseCode: 409, message: "Chỉ thị đã được nhập.");
//         //            }
//         //            else
//         //            {
//         //                _dbContext.PurchaseIns.RemoveRange(input);
//         //            }
//         //        }
//
//         //        _dbContext.PurchaseOrders.Remove(item);
//         //        await _dbContext.SaveChangesAsync();
//         //    }
//         //    else
//         //    {
//         //        //return res.OnException(responseCode: 409,
//         //        //message: "Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại.");
//         //    }
//         //}
//
//         /// <summary>
//         /// Lấy mã chi nhánh SO
//         /// </summary>
//         /// <param name="sono"></param>
//         /// <returns></returns>
//         public async Task<List<ComboboxModel>> GetListBranch(string sono)
//         {
//             using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             List<ComboboxModel> lsBranch = new();
//
//             var sql = $"SELECT DISTINCT(BranchCode) FROM {SCREENS.SaleOrder} WHERE [SoNo] = N'{sono}' AND ([BranchCode] != '' AND [BranchCode] IS NOT NULL)";
//             sql += HD_CoreHelper.SqlWithFactoryAndDepartment(connection, _userName, null, SCREENS.SaleOrder);
//             var branchs = connection.Query<string>(sql).ToList();
//
//             foreach (var item in branchs)
//             {
//                 ComboboxModel cbb = new();
//                 cbb.Value = item;
//                 cbb.Label = item;
//                 lsBranch.Add(cbb);
//             }
//
//             return lsBranch;
//         }
//
//         /// <summary>
//         /// Lấy master đơn giá
//         /// </summary>
//         /// <param name="req"></param>
//         /// <returns></returns>
//         public async Task<string> GetUnitPrice(PurchaseOrderUnitPriceModel req)
//         {
//             using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             string sql = string.Format($"SELECT * FROM {SCREENS.PurchasePrice} WHERE [ProductCode] = '{0}' AND [SupplierCode] = '{1}' ", req.ProductCode, req.SupplierCode);
//             if (!string.IsNullOrEmpty(req.OrderDate))
//             {
//                 sql +=
//                     $"AND CAST('{req.OrderDate}' as Date) BETWEEN ISNULL(CAST([StartDate] AS Date), CAST('1900/01/01 00:00:00.000' AS Date)) AND ISNULL(CAST([EndDate] AS Date), CAST('9999/12/31 00:00:00.000' AS Date))";
//             }
//
//             sql += HD_CoreHelper.SqlWithFactoryAndDepartment(connection, _userName, null, SCREENS.PurchasePrice);
//
//             var unitPrice = connection.Query<PurchasePrice>(sql).FirstOrDefault();
//             var data = unitPrice?.Price?.ToString("#,##0", new CultureInfo("en-US"));
//
//             return data;
//         }
//
//         private async Task<PurchasePrice> GetPurchasePrice(PurchaseOrderUnitPriceModel req)
//         {
//             string sql = string.Format("SELECT * FROM PurchasePrice WHERE [ProductCode] = '{0}' AND [SupplierCode] = '{1}' ", req.ProductCode, req.SupplierCode);
//
//             if (!string.IsNullOrEmpty(req.OrderDate))
//             {
//                 sql +=
//                     $"AND CAST('{req.OrderDate}' as Date) BETWEEN ISNULL(CAST([StartDate] AS Date), CAST('1900/01/01 00:00:00.000' AS Date)) AND ISNULL(CAST([EndDate] AS Date), CAST('9999/12/31 00:00:00.000' AS Date))";
//             }
//
//             sql += _commonServices.SqlWithFactoryAndDepartment(_dbContext);
//             return await _dbContext.PurchasePrices.FromSqlRaw(sql).FirstOrDefaultAsync();
//         }
//
//         public async Task<bool> UploadData(string base64String)
//         {
//             string errorList = "";
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//             await connection.OpenAsync();
//             await using var transaction = connection.BeginTransaction();
//
//             errorList = HD_CoreHelper.ValidateUpload(connection, tableName, base64String, transaction, out List<SystemOperationUpsert> columns, out List<ExpandoObject> listData,
//                 out int rowIndex);
//             if (!string.IsNullOrEmpty(errorList))
//             {
//                 await transaction.RollbackAsync();
//                 throw new HdsException(new Message(400, errorList));
//             }
//
//             HD_CoreHelper.UploadData(connection, transaction, tableName, columns, listData, _userName);
//
//             await transaction.CommitAsync();
//             return true;
//         }
//
//         //public async Task<bool> UploadData(string base64String)
//         //{
//         //    string errorList = "";
//         //    try
//         //    {
//         //        string factoryCode;
//         //        string departmentCode;
//         //        byte[] buffer = Convert.FromBase64String(base64String);
//         //        using (MemoryStream newStream = new MemoryStream(buffer))
//         //        {
//         //            using ExcelPackage excelPackage = new ExcelPackage(newStream);
//         //            ExcelWorksheet excelWorksheet;
//         //            excelWorksheet = excelPackage.Workbook.Worksheets[0];
//
//         //            factoryCode = (string)excelWorksheet.Cells["B1"].Value;
//         //            if (_account.UserGroupCode.ToUpper() != WebApp.GROUP_ADMIN.ToUpper() && factoryCode != _account.FactoryCode)
//         //            {
//         //                errorList += $"Tài khoản không thuộc nhà máy {factoryCode}{Environment.NewLine}";
//         //            }
//
//         //            departmentCode = (string)excelWorksheet.Cells["B2"].Value;
//         //            if (_account.UserGroupCode.ToUpper() != WebApp.GROUP_ADMIN.ToUpper() && departmentCode != _account.DepartmentCode)
//         //            {
//         //                errorList += $"Tài khoản không thuộc bộ phận {departmentCode}{Environment.NewLine}";
//         //            }
//
//         //            if (errorList != "")
//         //            {
//         //                throw new HdsException(new Message(422, errorList));
//         //            }
//         //        }
//
//         //        var rowHeaderIndex = 3;
//         //        var columnMaps = new ColumnMapDto();
//         //        columnMaps.AddColumn(header: "Mã đơn hàng", name: "SoNo", allowNull: false, dataType: EnumList.DataType.String);
//         //        columnMaps.AddColumn(header: "Mã nhánh SO", name: "BranchCode", allowNull: false, dataType: EnumList.DataType.String);
//         //        columnMaps.AddColumn(header: "Mã đơn mua nguyên vật liệu", name: "PoNo", allowNull: false, dataType: EnumList.DataType.String);
//         //        columnMaps.AddColumn(header: "Mã sản phẩm", name: "ProductCode", allowNull: false, dataType: EnumList.DataType.String);
//         //        columnMaps.AddColumn(header: "Nhà cung cấp", name: "SupplierCode", allowNull: false, dataType: EnumList.DataType.String);
//         //        columnMaps.AddColumn(header: "Số lượng kế hoạch", name: "NumOfPlan", allowNull: false, dataType: EnumList.DataType.Decimal);
//         //        columnMaps.AddColumn(header: "Đơn giá", name: "UnitPrice", allowNull: false, dataType: EnumList.DataType.Decimal);
//         //        columnMaps.AddColumn(header: "Thành tiền", name: "Price", allowNull: false, dataType: EnumList.DataType.Decimal);
//         //        columnMaps.AddColumn(header: "Ngày đặt hàng", name: "OrderDate", allowNull: false, dataType: EnumList.DataType.Date);
//         //        columnMaps.AddColumn(header: "Ngày giao hàng", name: "DeliveryDate", allowNull: false, dataType: EnumList.DataType.Date);
//         //        //columnMaps.Add(columnHeader: "Loại", columnName: "Type");
//
//         //        var excelResponse = ExcelHelper.GetDataFromExcel(base64String, WebApp.SYSTEM_CULTURE_INFO, columnMaps,
//         //            headerRowIndex: rowHeaderIndex);
//         //        errorList += excelResponse.ErrorContent;
//         //        var listData =
//         //            JsonConvert.DeserializeObject<List<PurchaseOrderUpsertModel>>(
//         //                JsonConvert.SerializeObject(excelResponse.ListData));
//
//         //        List<PurchaseOrder> listPurchaseOrder = new();
//         //        List<string> listPonoItemCode = new();
//         //        List<string> listSonoCode = new();
//
//         //        List<string> listPoNoDuplicate = new();
//         //        List<string> listSoNoDuplicate = new();
//         //        List<string> listProductBomNoDuplicate = new();
//         //        List<string> listProductNot = new();
//         //        List<string> listParentBom = new();
//         //        List<string> listParentbyChilBom = new();
//
//         //        List<PurchaseOrder> listOrder = new();
//         //        List<PurchaseIn> listPurchaseIn = new();
//         //        List<MasterItem> listProduct = new();
//         //        List<MasterBom> listBom = new();
//         //        List<SaleOrder> listSaleOrder = new();
//
//         //        listPurchaseOrder = await _dbContext.PurchaseOrders
//         //            .Where(s => s.FactoryCode == factoryCode && s.DepartmentCode == departmentCode).ToListAsync();
//         //        listSaleOrder = await _dbContext.SaleOrders
//         //            .Where(s => s.FactoryCode == factoryCode && s.DepartmentCode == departmentCode).ToListAsync();
//         //        listBom = await _dbContext.MasterBoms
//         //            .Where(s => s.FactoryCode == factoryCode && s.DepartmentCode == departmentCode).ToListAsync();
//
//         //        listPonoItemCode = listPurchaseOrder.Select(a => a.PoNo).ToList();
//         //        listSonoCode = listPurchaseOrder.Select(a => a.SoNo).ToList();
//         //        listProduct = await _dbContext.MasterItems
//         //            .Where(s => s.FactoryCode == factoryCode && s.DepartmentCode == departmentCode).ToListAsync();
//
//         //        var rowIndex = rowHeaderIndex;
//         //        foreach (var data in listData)
//         //        {
//         //            rowIndex++;
//         //            string errorItem = "";
//         //            SaleOrder checkBom = new();
//
//         //            //Kiểm tra trùng trong file upload
//         //            var checkDuplicate =
//         //                listData.Count(item => item.PoNo.Equals(data.PoNo) && !item.SoNo.Equals(data.SoNo));
//         //            if (checkDuplicate >= 2 && !listPoNoDuplicate.Contains(data.PoNo) &&
//         //                !listPoNoDuplicate.Contains(data.SoNo))
//         //            {
//         //                errorItem += $"Có {checkDuplicate} Chỉ thị mua hàng '{data.PoNo}' bị trùng trong file upload! ";
//         //                listPoNoDuplicate.Add(data.PoNo);
//         //            }
//
//         //            // Kiểm tra lại logic
//         //            var listProductCode = listProduct.Where(a => a.ProductCode.ToUpper() == data.ProductCode.ToUpper())
//         //                .FirstOrDefault();
//         //            if (listProductCode == null)
//         //            {
//         //                errorItem +=
//         //                    $"Mã sản phẩm '{data.ProductCode}' không tồn tại. Vui lòng kiểm tra lại file upload! ";
//         //                listProductNot.Add(data.ProductCode);
//         //            }
//         //            else
//         //            {
//         //                listParentBom = listBom.Where(a => a.ProductChildCode == listProductCode.ProductCode)
//         //                    .Select(b => b.ProductParentCode).ToList();
//         //                //P0001,P0003
//         //                listParentbyChilBom = listBom.Where(a => listParentBom.Contains(a.ProductChildCode))
//         //                    .Select(a => a.ProductParentCode).ToList();
//
//         //                checkBom = listSaleOrder.Where(a =>
//         //                    (listParentBom.Contains(a.ProductCode) || listParentbyChilBom.Contains(a.ProductCode)) &&
//         //                    a.PoNo == data.SoNo).FirstOrDefault();
//         //            }
//
//         //            if (checkBom == null)
//         //            {
//         //                errorItem +=
//         //                    $"Mã sản phẩm '{data.ProductCode}' không thuộc BOM của mã đơn hàng '{data.SoNo}'. Vui lòng kiểm tra lại file upload! ";
//         //                listProductBomNoDuplicate.Add(data.ProductCode);
//         //            }
//
//         //            //Kiểm tra trùng trên hệ thống
//         //            if (listPonoItemCode.Contains(data.PoNo) && listSonoCode.Contains(data.SoNo))
//         //            {
//         //                errorItem += $"Chỉ thị mua hàng {data.PoNo} đã tồn tại trên hệ thống!";
//         //            }
//
//         //            //if (data.Type != "")
//         //            //{
//         //            //    string[] type = data.Type.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);
//         //            //    data.Type = type[0];
//         //            //}
//         //            //else
//         //            //{
//         //            //    errorItem += $"Loại không được để trống!";
//         //            //}
//         //            //Kiểm tra lại logic (Sửa CustomerProductCode -> ProductCode)
//         //            var prod = listProduct.FirstOrDefault(a => a.ProductCode == data.ProductCode);
//         //            if (prod == null)
//         //            {
//         //                errorItem += $"Mã sản phẩm {data.ProductCode} không tồn tại trên hệ thống!";
//         //            }
//
//         //            if (errorItem != "")
//         //            {
//         //                errorList += $"Dòng thứ {rowIndex}: {errorItem}{Environment.NewLine}";
//         //            }
//
//         //            if (errorList != "")
//         //            {
//         //                continue;
//         //            }
//
//         //            //if (data.Type.Equals(WebApi.InputTypeCode.InPlan))
//         //            //{
//         //            var p = listPurchaseOrder.FirstOrDefault(a =>
//         //                a.PoNo.Equals(data.PoNo) && !a.SoNo.Equals(data.SoNo));
//         //            if (p != null)
//         //            {
//         //                //trans.Rollback();
//         //                //return res.OnException(
//         //                //message: $"Chỉ thị mua hàng 02 {data.PoNo} đã tồn tại. Vui lòng kiểm tra lại.");
//         //            }
//
//         //            var item = listPurchaseOrder.FirstOrDefault(a =>
//         //                a.PoNo.Equals(data.PoNo) && a.SoNo.Equals(data.SoNo) && a.ProductCode.Equals(data.ProductCode));
//         //            if (item != null)
//         //            {
//         //                //trans.Rollback();
//         //                //return res.OnException(
//         //                //message:
//         //                //$"Chỉ thị mua hàng {data.PoNo} cho sản phẩm {data.ProductCode} đã tồn tại. Vui lòng kiểm tra lại.");
//         //            }
//
//         //            var newPurchaseOrder = new PurchaseOrder();
//         //            newPurchaseOrder.PoNo = data.PoNo;
//         //            newPurchaseOrder.SoNo = data.SoNo;
//         //            newPurchaseOrder.Type = data.Type;
//         //            newPurchaseOrder.BranchCode = data.BranchCode;
//         //            newPurchaseOrder.ProductCode = prod.ProductCode;
//         //            newPurchaseOrder.ProductName = prod.ProductName;
//         //            newPurchaseOrder.NumOfOrders = data.NumOfPlan;
//         //            newPurchaseOrder.UnitPrice = data.UnitPrice;
//         //            newPurchaseOrder.Price = data.Price;
//         //            newPurchaseOrder.SupplierCode = data.SupplierCode;
//         //            newPurchaseOrder.OrderDate = data.OrderDate;
//         //            newPurchaseOrder.DeliveryDate = data.DeliveryDate;
//         //            newPurchaseOrder.QuantityReal = 0;
//         //            newPurchaseOrder.QuantityRemain = data.NumOfPlan;
//         //            newPurchaseOrder.FactoryCode = factoryCode;
//         //            newPurchaseOrder.DepartmentCode = departmentCode;
//         //            //newPurchaseOrder.Status = StatusType.New;
//         //            newPurchaseOrder.Type = "I";
//         //            newPurchaseOrder.Completed = "N";
//         //            newPurchaseOrder.AddDateTime = DateTime.Now;
//         //            newPurchaseOrder.CreateBy = _userName;
//         //            newPurchaseOrder.UpdVesionNo = 0;
//         //            newPurchaseOrder.FactoryCode = _account.FactoryId;
//         //            newPurchaseOrder.DepartmentCode = _account.DepartmentId;
//         //            listOrder.Add(newPurchaseOrder);
//
//         //            PurchaseIn newPurchaseIn = new();
//         //            newPurchaseIn.Pono = data.PoNo;
//         //            newPurchaseIn.So = data.SoNo;
//         //            newPurchaseIn.BranchCode = data.BranchCode;
//         //            newPurchaseIn.ProductCode = prod.ProductCode;
//         //            newPurchaseIn.ProductName = prod.ProductName;
//         //            newPurchaseIn.NumOfPlan = data.NumOfPlan;
//         //            newPurchaseIn.Quantity = 0;
//         //            newPurchaseIn.Remaining = newPurchaseIn.NumOfPlan - newPurchaseIn.Quantity;
//         //            newPurchaseIn.UnitPrice = data.UnitPrice;
//         //            newPurchaseIn.Price = newPurchaseIn.Quantity * newPurchaseIn.UnitPrice;
//         //            newPurchaseIn.SupplierCode = data.SupplierCode;
//         //            newPurchaseIn.Classification = "I";
//         //            newPurchaseIn.FactoryCode = factoryCode;
//         //            newPurchaseIn.DepartmentCode = departmentCode;
//         //            newPurchaseIn.AddDateTime = DateTime.Now;
//         //            newPurchaseIn.CreateBy = _userName;
//         //            newPurchaseIn.UpdVesionNo = 0;
//         //            newPurchaseIn.FactoryCode = _account.FactoryId;
//         //            newPurchaseIn.DepartmentCode = _account.DepartmentId;
//         //            listPurchaseIn.Add(newPurchaseIn);
//         //            //}
//         //            //else
//         //            //{
//         //            //    var item = listPurchaseOrder.FirstOrDefault(a => a.Pono.Equals(data.PoNo) && a.ProductCode.Equals(data.ProductCode));
//         //            //    if (item != null)
//         //            //    {
//         //            //        //trans.Rollback();
//         //            //        return res.OnException(message: $"Chỉ thị mua hàng {data.PoNo} cho sản phẩm {data.ProductCode} đã tồn tại. Vui lòng kiểm tra lại.");
//         //            //    }
//
//         //            //    PurchaseOrder newPurchaseOrder = new();
//         //            //    newPurchaseOrder.Pono = data.PoNo;
//         //            //    newPurchaseOrder.Sono = data.SoNo;
//         //            //    newPurchaseOrder.Type = data.Type;
//         //            //    newPurchaseOrder.BranchCode = data.BranchCode;
//         //            //    newPurchaseOrder.ProductCode = prod.ProductCode;
//         //            //    newPurchaseOrder.ProductName = prod.ProductName;
//         //            //    newPurchaseOrder.NumOfOrders = data.NumOfPlan;
//         //            //    newPurchaseOrder.UnitPrice = data.UnitPrice;
//         //            //    newPurchaseOrder.Price = data.Price;
//         //            //    newPurchaseOrder.SupplierCode = data.SupplierCode;
//         //            //    newPurchaseOrder.OrderDate = data.OrderDate;
//         //            //    newPurchaseOrder.DeliveryDate = data.DeliveryDate;
//         //            //    newPurchaseOrder.QuantityReal = 0;
//         //            //    newPurchaseOrder.QuantityRemain = data.NumOfPlan;
//         //            //    newPurchaseOrder.Status = StatusType.New;
//         //            //    newPurchaseOrder.FactoryCode = factoryCode;
//         //            //    newPurchaseOrder.DepartmentCode = departmentCode;
//         //            //    newPurchaseOrder.Completed = "N";
//         //            //    newPurchaseOrder.AddDateTime = DateTime.Now;
//         //            //    newPurchaseOrder.CreateBy = _userName;
//         //            //    newPurchaseOrder.UpdVesionNo = 0;
//         //            //    newPurchaseOrder.FactoryCode = _account.FactoryId;
//         //            //    newPurchaseOrder.DepartmentCode = _account.DepartmentId;
//         //            //    listOrder.Add(newPurchaseOrder);
//
//         //            //    PurchaseIn newPurchaseIn = new();
//         //            //    newPurchaseIn.Pono = data.PoNo;
//         //            //    newPurchaseIn.So = data.SoNo;
//         //            //    newPurchaseIn.BranchCode = data.BranchCode;
//         //            //    newPurchaseIn.ProductCode = prod.ProductCode;
//         //            //    newPurchaseIn.ProductName = prod.ProductName;
//         //            //    newPurchaseIn.NumOfPlan = data.NumOfPlan;
//         //            //    newPurchaseIn.Quantity = 0;
//         //            //    newPurchaseIn.Remaining = newPurchaseIn.NumOfPlan - newPurchaseIn.Quantity;
//         //            //    newPurchaseIn.UnitPrice = data.UnitPrice;
//         //            //    newPurchaseIn.Price = newPurchaseIn.Quantity * newPurchaseIn.UnitPrice;
//         //            //    newPurchaseIn.SupplierCode = data.SupplierCode;
//         //            //    newPurchaseIn.Classification = "E";
//         //            //    newPurchaseIn.FactoryCode = factoryCode;
//         //            //    newPurchaseIn.DepartmentCode = departmentCode;
//         //            //    newPurchaseIn.AddDateTime = DateTime.Now;
//         //            //    newPurchaseIn.CreateBy = _userName;
//         //            //    newPurchaseIn.UpdVesionNo = 0;
//         //            //    newPurchaseIn.FactoryCode = _account.FactoryId;
//         //            //    newPurchaseIn.DepartmentCode = _account.DepartmentId;
//         //            //    listPurchaseIn.Add(newPurchaseIn);
//         //            //}
//         //        }
//
//         //        if (errorList == "")
//         //        {
//         //            try
//         //            {
//         //                await _dbContext.PurchaseOrders.AddRangeAsync(listOrder);
//         //                await _dbContext.PurchaseIns.AddRangeAsync(listPurchaseIn);
//         //                await _dbContext.SaveChangesAsync();
//         //            }
//         //            catch (Exception ex)
//         //            {
//         //                errorList +=
//         //                    $"Phát sinh lỗi khi lưu dữ liệu. Message Exception: {ex.Message}, Inner Exception: {ex.InnerException}{Environment.NewLine}";
//         //            }
//         //        }
//         //    }
//         //    catch (Exception ex)
//         //    {
//         //        errorList += $"Message Exception: {ex.Message}, Inner Exception: {ex.InnerException}";
//         //    }
//
//         //    if (errorList != "")
//         //    {
//         //        throw new HdsException(new Message(422, errorList));
//         //    }
//
//         //    return true;
//         //}
//
//         public async Task<string> DownloadTemplate()
//         {
//             byte[] excelBytes;
//             // Load the template file using ExcelPackage
//             var templateFile = new FileInfo(templateFilePath);
//             using (var templatePackage = new ExcelPackage(templateFile))
//             {
//                 ExcelWorksheet worksheet = templatePackage.Workbook.Worksheets[0];
//
//                 worksheet.Cells["B1"].Value = _account.FactoryId;
//                 worksheet.Cells["B2"].Value = _account.DepartmentId;
//
//                 excelBytes = templatePackage.GetAsByteArray();
//             }
//
//             string base64String = Convert.ToBase64String(excelBytes);
//             return base64String;
//         }
//
//         public async Task<string> ExportData(List<PurchaseOrderSearchDto> data)
//         {
//             string templateExportData = FilePath.PurchaseOrder_TemplateExport;
//             byte[] excelBytes;
//
//             List<PurchaseOrder> listPurchaseOrder;
//             if (data.Count == 0)
//             {
//                 listPurchaseOrder = await _dbContext.PurchaseOrders.Where(x =>
//                         x.Status != StatusType.Completed && x.FactoryCode == _account.FactoryCode && x.DepartmentCode == _account.DepartmentCode)
//                     .ToListAsync();
//             }
//             else
//             {
//                 listPurchaseOrder = await _dbContext.PurchaseOrders
//                     .Where(s => data.Select(d => d.SoNo).Contains(s.SoNo))
//                     .ToListAsync();
//             }
//
//             // Load the template file using ExcelPackage
//             var templateFile = new FileInfo(templateExportData);
//             using (var templatePackage = new ExcelPackage(templateFile))
//             {
//                 // Get the first worksheet of the template
//                 ExcelWorksheet worksheet = templatePackage.Workbook.Worksheets[0];
//
//                 int rowIndex = 4;
//                 foreach (var item in listPurchaseOrder)
//                 {
//                     worksheet.Cells[rowIndex, 1].Value = item.SoNo;
//                     worksheet.Cells[rowIndex, 2].Value = item.BranchCode;
//                     worksheet.Cells[rowIndex, 3].Value = item.PoNo;
//                     worksheet.Cells[rowIndex, 4].Value = item.ProductCode;
//                     worksheet.Cells[rowIndex, 5].Value = item.SupplierCode;
//                     worksheet.Cells[rowIndex, 6].Value = item.NumOfOrders;
//                     worksheet.Cells[rowIndex, 7].Value = item.UnitPrice;
//                     worksheet.Cells[rowIndex, 8].Value = item.Price;
//                     worksheet.Cells[rowIndex, 9].Value = item.OrderDate;
//                     worksheet.Cells[rowIndex, 10].Value = item.DeliveryDate;
//                     worksheet.Cells[rowIndex, 11].Value =
//                         _commonServices.GetDictionaryValue(StatusTypeDictionary, item.Status);
//                     worksheet.Cells[rowIndex, 12].Value = item.QuantityReal;
//                     worksheet.Cells[rowIndex, 13].Value = item.QuantityRemain;
//
//                     rowIndex++;
//                 }
//
//                 excelBytes = templatePackage.GetAsByteArray();
//             }
//
//             string base64String = Convert.ToBase64String(excelBytes);
//             return base64String;
//         }
//
//         public async Task<List<ComboboxModel>> GetListPO()
//         {
//             using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             List<ComboboxModel> lsPO = new();
//
//             var sql = $"SELECT DISTINCT(PoNo) FROM {SCREENS.PurchaseOrder} WHERE 1 = 1";
//             sql += HD_CoreHelper.SqlWithFactoryAndDepartment(connection, _userName, null, SCREENS.PurchaseOrder);
//             var pos = connection.Query<string>(sql).ToList();
//
//             foreach (var item in pos)
//             {
//                 ComboboxModel cbb = new();
//                 cbb.Value = item;
//                 cbb.Label = item;
//                 lsPO.Add(cbb);
//             }
//
//             return lsPO;
//         }
//
//         public async Task<string> PrintData(string poNo)
//         {
//             string templatePrintData = FilePath.PurchaseOrder_TemplatePrint;
//             byte[] excelBytes;
//             var listUpdate = new List<PurchaseOrder>();
//             var data = await _dbContext.PurchaseOrders.Where(a => a.PoNo == poNo).ToListAsync();
//             var purchase = data.FirstOrDefault();
//             var productDic = await _dbContext.MasterItems
//                 .Where(a => data.Select(d => d.ProductCode).Contains(a.ProductCode))
//                 .ToDictionaryAsync(a => a.ProductCode, a => a.ProductName);
//             var factory = await _dbContext.MasterFactories.FirstOrDefaultAsync(a => a.FactoryCode == _account.FactoryCode);
//             // Load the template file using ExcelPackage
//             var templateFile = new FileInfo(templatePrintData);
//             using (var templatePackage = new ExcelPackage(templateFile))
//             {
//                 // Get the first worksheet of the template
//                 ExcelWorksheet worksheet = templatePackage.Workbook.Worksheets[0];
//                 worksheet.Cells["A1"].Value = factory.FactoryName;
//                 worksheet.Cells["B2"].Value = factory.Address;
//                 worksheet.Cells["B3"].Value = factory.Telephone;
//                 worksheet.Cells["C3"].Value = $"Fax: {factory.Fax}";
//                 worksheet.Cells["B5"].Value = _commonServices.GetMasterCustomerVendorsByCode(_dbContext, purchase.SupplierCode).ItemName;
//                 worksheet.Cells["G5"].Value = poNo;
//                 worksheet.Cells["G6"].Value = purchase.OrderDate;
//                 worksheet.Cells["G7"].Value = purchase.DeliveryDate;
//
//                 int StartRowIndex = 10; // Dòng đầu tiên của bảng giá trị
//                 int EndRowIndex = 20; // Dòng cuối dùng của bảng giá trị
//                 int numNewRows = data.Count - (EndRowIndex - StartRowIndex);
//
//                 //Insert các dòng còn thiếu
//                 ExcelRange sourceRange = worksheet.Cells[$"A{StartRowIndex}:G{StartRowIndex}"];
//                 for (int i = 0; i < numNewRows; i++)
//                 {
//                     worksheet.InsertRow(EndRowIndex, 1);
//                     worksheet.Row(EndRowIndex).Height = worksheet.Row(EndRowIndex - 1).Height;
//                 }
//
//                 int rowIndex = 10;
//                 int index = 1;
//                 foreach (var item in data)
//                 {
//                     item.Status = StatusType.Issued;
//                     listUpdate.Add(item);
//                     worksheet.Cells[rowIndex, 1].Value = index;
//                     worksheet.Cells[rowIndex, 2].Value = item.ProductCode;
//                     worksheet.Cells[rowIndex, 3].Value = productDic.GetValueOrDefault(item.ProductCode, "");
//                     worksheet.Cells[rowIndex, 4].Value = _commonServices.GetMasterItemByProductCode(_dbContext, item.ProductCode).Unit;
//                     worksheet.Cells[rowIndex, 5].Value = item.NumOfOrders;
//                     worksheet.Cells[rowIndex, 6].Value = item.UnitPrice;
//                     worksheet.Cells[rowIndex, 7].Formula = $"E{rowIndex}*F{rowIndex}";
//
//
//                     rowIndex++;
//                     index++;
//                 }
//
//                 excelBytes = templatePackage.GetAsByteArray();
//             }
//
//             _dbContext.PurchaseOrders.UpdateRange(listUpdate);
//             await _dbContext.SaveChangesAsync();
//             string base64String = Convert.ToBase64String(excelBytes);
//             return base64String;
//         }
//
//         public async Task<List<ComboboxModel>> GetListProductMaterialCombobox(string soNo, string branchCode)
//         {
//             var listProductParentCode = await _dbContext.SaleOrders
//                 .Where(a => a.SoNo == soNo && a.BranchCode == branchCode)
//                 .Select(a => a.ProductCode)
//                 .ToListAsync();
//             // lấy danh sách các con con của listProductParent 
//             var listProductChild = await _dbContext.MasterBoms
//                 .Where(a => listProductParentCode.Contains(a.ProductParentCode))
//                 .Select(a => a.ProductChildCode)
//                 .Distinct()
//                 .ToListAsync();
//             var listProductCombobox = await _dbContext.MasterItems
//                 .Where(a => listProductChild.Contains(a.ProductCode))
//                 .Select(a => new ComboboxModel
//                 {
//                     Value = a.ProductCode,
//                     Label = $"{a.ProductCode} ({a.ProductName})"
//                 })
//                 .ToListAsync();
//             return listProductCombobox;
//         }
//         
//         // get poNo combobox by order date
//         public async Task<List<ComboboxModel>> GetListPoByOrderDate(DateTime orderDate)
//         {
//             var result = await _dbContext.PurchaseOrders.Where(x => x.OrderDate.Date == orderDate.Date)
//                 .Select(x => new ComboboxModel
//                 {
//                     Value = x.PoNo,
//                     Label = x.PoNo
//                 })
//                 .Distinct()
//                 .ToListAsync();
//             return result;
//         }
//         
//
//         public async Task<object> GetDataPrintPallet(DateTime orderDate, string poNo)
//         {
//             var dataPrint = new PalletLabelPrintData();
//             var masterItems = _dbContext.MasterItems
//                 .ToDictionary(x => x.ProductCode, x => x);
//             var rawData = await _dbContext.PurchaseOrders
//                 .Where(x => x.OrderDate.Date == orderDate.Date && (string.IsNullOrEmpty(poNo) ||x.PoNo.Equals(poNo)))
//                 .ToListAsync();
//             if (rawData == null || rawData.Count <= 0)
//             {
//                 throw new HdsException(new Message(400, "Không có dữ liệu để in tem!!!"));
//             }
//
//             dataPrint.DataTable = rawData
//                 .Select((y, index) =>
//                 {
//                     var product = masterItems[y.ProductCode];
//
//                     if (y.CartonPerPallet is null || y.CartonPerPallet == 0)
//                     {
//                         throw new HdsException(new Message(400, $"Sản phẩm {y.ProductCode} chưa khai báo quy cách đóng thùng!!!"));
//                     }
//
//                     return new PalletLabelPrintItem
//                     {
//                         Id = y.Id,
//                         Stt = index,
//                         QuantityPerCarton = y.CartonPerPallet,
//                         Checked = y.NumOfOrders != 0,
//                         ProductCode = y.ProductCode,
//                         ProductName = product.ProductName,
//                         ProduceDate = y.OrderDate.ToString("dd/MM/yyyy"),
//                         LotNo = DateTime.Now.ToString("yyyyMMdd"),
//                         Quantity = y.NumOfOrders,
//                         PoNo = y.PoNo,
//                         So = y.SoNo,
//                         BranchCode = y.BranchCode,
//                     };
//                 })
//                 .ToList();
//             // var poNos = new List<Combobox>
//             if (string.IsNullOrEmpty(poNo))
//             {
//                 
//             }
//             return dataPrint;
//         }
//
//         public async Task<string> GeneratePdf(List<PalletLabelPrintItem> dataPrint)
//         {
//             await using var transaction = await _dbContext.Database.BeginTransactionAsync();
//             try
//             {
//                 var result = new List<PalletLabelDto>();
//
//                 // 1. Lấy PalletNo lớn nhất trong tháng
//                 var now = DateTime.Now;
//                 string prefix = $"PLM{now:yyyyMM}";
//
//                 var maxSeq = await _dbContext.ProduceIns
//                     .Where(x => x.PalletNo.StartsWith(prefix))
//                     .Select(x => x.PalletNo)
//                     .OrderByDescending(x => x)
//                     .FirstOrDefaultAsync();
//
//                 int nextSeq = 1;
//                 if (!string.IsNullOrEmpty(maxSeq) && maxSeq.Length > prefix.Length)
//                 {
//                     var seqStr = maxSeq.Substring(prefix.Length);
//                     if (int.TryParse(seqStr, out int seq))
//                     {
//                         nextSeq = seq + 1;
//                     }
//                 }
//
//                 foreach (var item in dataPrint)
//                 {
//                     if (!item.QuantityPerCarton.HasValue || item.QuantityPerCarton.Value <= 0)
//                         throw new Exception($"Sản phẩm {item.ProductCode} chưa có định mức số thùng/pallet hợp lệ!");
//
//                     var totalPallet = (int)Math.Ceiling(item.Quantity / item.QuantityPerCarton.Value);
//                     var palletNumbers = new List<string>();
//
//                     for (int i = 0; i < totalPallet; i++)
//                     {
//                         decimal qtyForCurrentPallet;
//
//                         if (i == totalPallet - 1)
//                         {
//                             qtyForCurrentPallet = item.Quantity - item.QuantityPerCarton.Value * (totalPallet - 1);
//                         }
//                         else
//                         {
//                             qtyForCurrentPallet = item.QuantityPerCarton.Value;
//                         }
//                         item.QuantityPerCarton = qtyForCurrentPallet;
//                         var palletNo = $"{prefix}{nextSeq:D7}";
//                         nextSeq++;
//                         palletNumbers.Add(palletNo);
//                         item.PalletNo = palletNo;
//                         var labelItem = PalletLabelExtensions.CreateWarehouseLabel(
//                             palletNo,
//                             item.PoNo,
//                             item.ProductCode,
//                             item.ProductName,
//                             qtyForCurrentPallet.ToString(CultureInfo.CurrentCulture),
//                             item.LotNo,
//                             item.ProduceDate,
//                             GenerateQrCodeByteArray(item)
//                         );
//
//                         result.Add(labelItem);
//
//                         var history = new PalletPrintHistory
//                         {
//                             PalletNo = palletNo,
//                             PalletOldNo = null,
//                             So = item.So,
//                             BranchCode = item.BranchCode,
//                             WoNo = item.Wo,
//                             ProductCode = item.ProductCode,
//                             LotNo = item.LotNo,
//                             QuantityBox = item.QuantityPerCarton ?? 0,
//                             PrintDate = now,
//                             FactoryCode = _account.FactoryCode,
//                             DepartmentCode = _account.DepartmentCode,
//                             AddDateTime = now,
//                             CreateBy = _userName,
//                             PalletType = "PurchaseOrder"
//                         };
//
//                         await _dbContext.PalletPrintHistories.AddAsync(history);
//                     }
//
//                     var palletNoJoined = string.Join(";", palletNumbers);
//
//                     var purchaseOrder = await _dbContext.PurchaseOrders
//                         .FirstOrDefaultAsync(x => x.Id == item.Id);
//
//                     if (purchaseOrder != null)
//                     {
//                         purchaseOrder.PalletNo = palletNoJoined;
//                         purchaseOrder.ModDateTime = DateTime.Now;
//                         purchaseOrder.UpdateBy = _userName;
//                         _dbContext.PurchaseOrders.Update(purchaseOrder);
//                     }
//                 }
//
//                 await _dbContext.SaveChangesAsync();
//                 await transaction.CommitAsync();
//
//                 var pdfBytes = GenerateFilePdf(result);
//                 return Convert.ToBase64String(pdfBytes);
//             }
//             catch (Exception ex)
//             {
//                 await transaction.RollbackAsync();
//                 throw;
//             }
//         }
//
//         private static byte[] GenerateFilePdf(List<PalletLabelDto> labelModels)
//         {
//             var pageCount = (int)Math.Ceiling((double)labelModels.Count / 3);
//             var pdfFiles = new ConcurrentDictionary<int, byte[]>();
//
//             Parallel.For(0, pageCount, i =>
//             {
//                 var pageLabelModels = labelModels.Skip(i * 3).Take(3).ToList();
//                 var pdfFile = GenerateSinglePagePdf(pageLabelModels);
//
//                 pdfFiles.TryAdd(i, pdfFile);
//             });
//
//             var orderedPdfFiles = pdfFiles.OrderBy(kv => kv.Key).Select(kv => kv.Value).ToList();
//             return MergePdfFiles(orderedPdfFiles);
//         }
//
//         private static byte[] MergePdfFiles(IEnumerable<byte[]> pdfFiles)
//         {
//             using var outputDocument = new PdfDocument();
//             foreach (var pdfFile in pdfFiles)
//             {
//                 using var inputDocument = PdfReader.Open(new MemoryStream(pdfFile), PdfDocumentOpenMode.Import);
//                 var count = inputDocument.PageCount;
//                 for (var idx = 0; idx < count; idx++)
//                 {
//                     var page = inputDocument.Pages[idx];
//                     outputDocument.AddPage(page);
//                 }
//             }
//
//             using var outputStream = new MemoryStream();
//             outputDocument.Save(outputStream, false);
//             return outputStream.ToArray();
//         }
//
//         private static byte[] GenerateQrCodeByteArray(PalletLabelPrintItem item)
//         {
//             var qrCodeString = $"{item.PalletNo};{item.PoNo};{item.ProductCode};{item.LotNo};{item.QuantityPerCarton};{item.ProduceDate}";
//
//             var qrCodeImage = QRCodeHelper.EncoderToImage(qrCodeString);
//
//             using var stream = new MemoryStream();
//             qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
//             return stream.ToArray();
//         }
//
//         private static byte[] GenerateSinglePagePdf(List<PalletLabelDto> dataPrint)
//         {
//             QuestPDF.Settings.License = LicenseType.Community;
//             var document = new PalletLabelDocument(dataPrint);
//             return document.GeneratePdf();
//         }
//     }
// }