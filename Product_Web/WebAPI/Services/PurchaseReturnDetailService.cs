// using Dapper;
// using HD_Helpers;
// using HD_WebHelper;
// using Libs.Constants;
// using Libs.Models.Commons;
// using Libs.Models.PurchaseReturnDetail;
// using Microsoft.AspNetCore.Http;
// using Microsoft.Data.SqlClient;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Configuration;
// using System;
// using System.Collections.Generic;
// using System.Dynamic;
// using System.Globalization;
// using System.IO;
// using System.Linq;
// using System.Threading.Tasks;
// using WebAPI.DataAccess;
// using WebAPI.Helpers;
// using static Libs.Constants.WebApi;
//
// namespace WebAPI.Services
// {
//     public class PurchaseReturnDetailService : BaseServices
//     {
//         private readonly ApplicationDbContext _dbContext;
//         private CommonServices _commonServices;
//
//         private readonly string tableName = SCREENS.PurchaseReturnDetail;
//
//         public PurchaseReturnDetailService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
//         {
//             _dbContext = dbContext;
//             _commonServices = commonServices;
//         }
//
//         /// <summary>
//         /// Search
//         /// </summary>
//         /// <param name="data"></param>
//         /// <returns></returns>
//         public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
//         {
//             using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             var listSearch = dictionaryData.ConvertToListSearch();
//
//             foreach (var searchItem in listSearch)
//             {
//                 switch (searchItem.ItemCode)
//                 {
//                     case "Warehouse":
//                         searchItem.ItemValue = "WarehouseCode";
//                         var wcSearch = _dbContext.MasterWorkCenters
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .FirstOrDefault(a => a.Group.Equals(WorkCenterGroup.Warehouse) && a.Type.Equals(WarehouseType.Material) && a.WorkName.Contains(searchItem.ItemValue));
//                         searchItem.ItemValue = wcSearch?.WorkCode ?? searchItem.ItemValue;
//                         break;
//                     case "Supplier":
//                         searchItem.ItemValue = "SupplierCode";
//                         var cvSearch = _dbContext.MasterCustomerVendors
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .FirstOrDefault(a => (a.Type == CustomVendorGroup.Vendor || a.Type == CustomVendorGroup.Other) && a.ItemName.Contains(searchItem.ItemValue));
//                         searchItem.ItemValue = cvSearch?.ItemCode ?? searchItem.ItemValue;
//                         break;
//                     case "Status":
//                         searchItem.ItemValue = DictionaryPurchasingStatus.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue)).Key;
//                         break;
//                     case "Classification":
//                         searchItem.ItemValue = DictionaryPurchasingStatus.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue)).Key;
//                         break;
//                 }
//             }
//
//             var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, tableName, listSearch, null,pageSize: pageSize, pageIndex: pageIndex);
//             dynamicList.Data.ForEach(x =>
//             {
//                 var dictionary = (IDictionary<string, object>)x;
//
//                 if (dictionary.ContainsKey("returnDate") && dictionary["returnDate"] is string returnDateString)
//                 {
//                     if (!string.IsNullOrEmpty(returnDateString) &&
//                         DateTime.TryParseExact(returnDateString, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
//                     {
//                         dictionary["stockInTime"] = parsedDate.ToString("HH:mm:ss");
//                         dictionary["returnDate"] = parsedDate.ToString("yyyy-MM-dd");
//                     }
//                 }
//             });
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
//         public async Task<PurchaseReturnDetailViewModel> GetDataById1(int id)
//         {
//             ServiceResponseModel res = new();
//             PurchaseReturnDetailViewModel viewRes = new PurchaseReturnDetailViewModel();
//
//             PurchaseReturnDetail nvl = await _dbContext.PurchaseReturnDetails.FirstOrDefaultAsync(a => a.Id == id);
//             if (nvl != null)
//             {
//                 viewRes.Id = nvl.Id;
//                 viewRes.PoNo = nvl.PoNo;
//                 viewRes.ProductCode = nvl.ProductCode;
//                 viewRes.LotNo = nvl.LotNo;
//                 viewRes.Status = nvl.Status;
//                 viewRes.NumOfPlan = nvl.NumOfPlan.ToString("#,##0", new CultureInfo("en-US"));
//                 viewRes.Quantity = nvl.Quantity.ToString("#,##0", new CultureInfo("en-US"));
//                 viewRes.Remaining = nvl.Remaining.ToString("#,##0", new CultureInfo("en-US"));
//                 viewRes.ReturnDate = nvl.ReturnDate == null ? null : nvl.ReturnDate.Value.ToString("yyyy-MM-dd");
//                 viewRes.Classification = nvl.Classification.Equals("I") ? "Trong kế hoạch" : "Ngoài kế hoạch";
//                 viewRes.Supplier = nvl.SupplierCode;
//                 viewRes.UnitPrice = nvl.UnitPrice.ToString("#,##0", new CultureInfo("en-US"));
//                 viewRes.Price = nvl.Price.ToString("#,##0", new CultureInfo("en-US"));
//                 viewRes.Warehouse = nvl.WarehouseCode;
//             }
//             else
//             {
//                 viewRes.ReturnDate = DateTime.Now.ToString("yyyy-MM-dd");
//             }
//
//             viewRes.Products = _commonServices.GetMasterItemCombobox(_dbContext, MasterItemType.SemiFg);
//             viewRes.Suppliers = _commonServices.GetMasterCustomerVendorsCombobox(_dbContext, CustomVendorGroup.Vendor);
//             viewRes.Warehouses = _commonServices.GetMasterWorkCenterCombobox(_dbContext, group: WorkCenterGroup.Warehouse, warehouseType: WarehouseType.MaterialAndLine);
//
//             var MaterialStatus = new List<ComboboxModel>
//             {
//                 new ComboboxModel(PurchasingStatus.NhapKho, DictionaryPurchasingStatus[PurchasingStatus.NhapKho]),
//                 new ComboboxModel(PurchasingStatus.NhapTruocQA, DictionaryPurchasingStatus[PurchasingStatus.NhapTruocQA]),
//                 new ComboboxModel(PurchasingStatus.NhapSauQA, DictionaryPurchasingStatus[PurchasingStatus.NhapSauQA]),
//             };
//             viewRes.StatusLs = MaterialStatus;
//
//             DateTime returnDate = DateTime.Parse(viewRes.ReturnDate);
//             var firstDayOfMonth = new DateTime(returnDate.Year, returnDate.Month, 1);
//             viewRes.MinDate = firstDayOfMonth.ToString("yyyy-MM-dd");
//             if (DateTime.Now.Month > returnDate.Month)
//             {
//                 viewRes.MaxDate = firstDayOfMonth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd");
//             }
//             else
//             {
//                 viewRes.MaxDate = DateTime.Now.ToString("yyyy-MM-dd");
//             }
//
//             return viewRes;
//         }
//
//         /// <summary>
//         /// Update or Insert
//         /// </summary>
//         /// <param name="data"></param>
//         /// <returns></returns>
//         public async Task<int> Upsert1(PurchaseReturnDetailUpsertModel data)
//         {
//             ServiceResponseModel res = new();
//
//             var item = await _dbContext.PurchaseReturnDetails.FirstOrDefaultAsync(a => a.Id == data.Id);
//             string status = string.Empty;
//
//             if (item != null)
//             {
//                 decimal remaining = 0;
//                 decimal changeQty = 0;
//                 int numInput = 0;
//                 var listDetail = await _dbContext.PurchaseReturnDetails.Where(a => a.InputId == item.InputId && !a.StatusRecord.Equals('D')).OrderBy(a => a.NumberInput).ToListAsync();
//                 remaining = listDetail[0].NumOfPlan;
//                 foreach (var detail in listDetail)
//                 {
//                     if (remaining <= 0) //Xóa bản ghi dư thừa sau khi sửa số lượng
//                     {
//                         _dbContext.PurchaseReturnDetails.Remove(detail);
//                     }
//                     else
//                     {
//                         numInput++;
//                         detail.NumberInput = numInput;
//                         if (detail.Id == item.Id) //Update số lượng nhập theo id
//                         {
//                             changeQty = detail.Quantity - data.Quantity;
//                             status = detail.Status;
//                             detail.Status = data.Status;
//                             detail.Quantity = data.Quantity;
//                             remaining -= detail.Quantity;
//                             detail.Remaining = remaining;
//                             detail.Price = detail.Quantity * detail.UnitPrice;
//                             detail.ModDateTime = DateTime.Now;
//                             detail.UpdateBy = _userName;
//                             detail.UpdVesionNo += 1;
//
//                             _dbContext.Entry(detail).State = EntityState.Modified;
//                         }
//                         else //Update số lượng còn lại của các lần nhập so với chỉ thị nhập
//                         {
//                             remaining -= detail.Quantity;
//                             detail.Remaining = remaining;
//                             detail.ModDateTime = DateTime.Now;
//                             detail.UpdateBy = _userName;
//                             detail.UpdVesionNo += 1;
//
//                             _dbContext.Entry(detail).State = EntityState.Modified;
//                         }
//                     }
//                 }
//
//                 var warehouse = await _dbContext.MasterWorkCenters
//                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                     .FirstOrDefaultAsync(a => a.WorkCode == data.WarehouseCode);
//
//                 //Trạng thái đổi từ "Nhập trước kiểm tra" sang "Nhập sau kiểm tra" ==> Tăng tồn kho
//                 if (status == PurchasingStatus.NhapTruocQA && data.Status != PurchasingStatus.NhapTruocQA)
//                 {
//                     var product = await _dbContext.MasterItems
//                         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                         .FirstOrDefaultAsync(a => a.CustomerProductCode == data.ProductCode);
//                     //await _commonServices.StockUpsertInventoryIn(_dbContext, data.ProductCode, product?.ProductName, data.WarehouseCode, warehouse?.WorkName, data.Quantity);
//
//                     //var reportStock = await _dbContext.StockReportInventories.FirstOrDefaultAsync(a => a.ProductCode.Equals(item.ProductCode) && a.WarehouseCode.Equals(item.WarehouseCode));
//                     //if (reportStock != null)
//                     //{
//                     //	reportStock.Quantity -= changeQty;
//                     //	var endQty = reportStock.StartQty + reportStock.Quantity - reportStock.QuantityNg - reportStock.QuantityShip;
//                     //	reportStock.EndQty = endQty <= 0 ? 0 : endQty;
//                     //	reportStock.TotalIn -= changeQty;
//                     //	reportStock.ModDateTime = DateTime.Now;
//                     //	reportStock.UpdateBy = _userName;
//                     //	reportStock.UpdVesionNo += 1;
//
//                     //	_dbContext.Entry(reportStock).State = EntityState.Modified;
//                     //}
//                 }
//
//                 //Trạng thái đổi từ "Nhập sau kiểm tra" sang "Nhập trước kiểm tra" ==> Giảm lại tồn kho
//                 if (status != PurchasingStatus.NhapTruocQA && data.Status == PurchasingStatus.NhapTruocQA)
//                 {
//                     var product = await _dbContext.MasterItems
//                         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                         .FirstOrDefaultAsync(a => a.CustomerProductCode == data.ProductCode);
//                     //await _commonServices.StockUpsertInventoryIn(_dbContext, data.ProductCode, product?.ProductName, data.WarehouseCode, warehouse?.WorkName, -data.Quantity);
//                 }
//
//                 var inputItem = await _dbContext.PurchaseReturns.FirstOrDefaultAsync(a => a.Id == item.InputId);
//                 if (inputItem != null)
//                 {
//                     inputItem.Quantity -= changeQty;
//                     inputItem.Remaining = inputItem.NumOfPlan - inputItem.Quantity;
//                     inputItem.NumberInput = numInput <= 1 ? 1 : numInput;
//                     inputItem.ModDateTime = DateTime.Now;
//                     inputItem.UpdateBy = _userName;
//                     inputItem.UpdVesionNo += 1;
//
//                     _dbContext.Entry(inputItem).State = EntityState.Modified;
//                 }
//             }
//
//             await _dbContext.SaveChangesAsync();
//
//             return item.Id;
//         }
//
//         public async Task<int> Upsert(ExpandoObject data)
//         {
//             try
//             {
//                 await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//                 await connection.OpenAsync();
//                 await using var transaction = connection.BeginTransaction();
//                 var errorList = string.Empty;
//
//                 var expandoDict = new Dictionary<string, object>(data, StringComparer.OrdinalIgnoreCase);
//
//                 var sql = $"SELECT * FROM {tableName} WHERE [Id]=@Id";
//                 var detailData = connection.Query(sql, new { Id = expandoDict["Id"] }, transaction: transaction).FirstOrDefault();
//                 if (detailData != null)
//                 {
//                     var detailDataDict = new Dictionary<string, object>(detailData, StringComparer.OrdinalIgnoreCase);
//
//                     detailDataDict.TryGetValue("Quantity", out object qtyDetail);
//                     qtyDetail = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(qtyDetail?.ToString()) ? 0 : qtyDetail);
//
//                     expandoDict.TryGetValue("Quantity", out object qty);
//                     qty = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(qty?.ToString()) ? 0 : qty);
//
//                     var qtyChange = decimal.Parse(qty.ToString()) - decimal.Parse(qtyDetail.ToString());
//                     var dataDict = data as IDictionary<string, object>;
//                     dataDict["quantityChange"] = qtyChange;
//
//                     switch (expandoDict["Classification"])
//                     {
//                         case InputTypeCode.InPlan:
//                             HD_CoreHelper.UpsertDataDetail(connection, transaction, tableName, data, _userName, stockInOutType: "In");
//                             break;
//                         //case InputTypeCode.OutPlan:
//                         //    HD_CoreHelper.UpsertData(connection, transaction, tableName, data, _userName);
//                         //    HD_CoreHelper.StockUpsertInventory(connection, "StockReportInventory", expandoDict, "In", transaction, _userName);
//                         //    break;
//                     }
//                 }
//
//                 await transaction.CommitAsync();
//                 return 1;
//             }
//             catch (Exception ex)
//             {
//                 throw;
//             }
//         }
//         
//
//         /// <summary>
//         /// delete item
//         /// </summary>
//         /// <param name="id"></param>
//         /// <returns></returns>
//         public async Task Delete(int id)
//         {
//             var item = await _dbContext.PurchaseReturnDetails.FirstOrDefaultAsync(a => a.Id == id);
//             if (item != null)
//             {
//                 decimal remaining = 0;
//                 decimal changeQty = 0;
//                 int numInput = 0;
//                 var lstItem = await _dbContext.PurchaseReturnDetails.Where(a => a.InputId == item.InputId && !a.StatusRecord.Equals('D')).OrderBy(a => a.NumberInput).ToListAsync();
//                 remaining = lstItem[0].NumOfPlan;
//                 foreach (var i in lstItem)
//                 {
//                     if (remaining <= 0) //Xóa bản ghi dư thừa sau khi sửa số lượng
//                     {
//                         _dbContext.PurchaseReturnDetails.Remove(i);
//                     }
//                     else
//                     {
//                         if (i.Id == item.Id) //Update số lượng nhập theo id
//                         {
//                             changeQty = i.Quantity;
//                             i.StatusRecord = "D";
//                             i.ModDateTime = DateTime.Now;
//                             i.UpdateBy = _userName;
//                             i.UpdVesionNo += 1;
//
//                             _dbContext.Entry(i).State = EntityState.Modified;
//                         }
//                         else //Update số lượng còn lại của các lần nhập so với chỉ thị nhập
//                         {
//                             numInput++;
//                             i.NumberInput = numInput;
//                             remaining -= i.Quantity;
//                             i.Remaining = remaining;
//                             i.ModDateTime = DateTime.Now;
//                             i.UpdateBy = _userName;
//                             i.UpdVesionNo += 1;
//
//                             _dbContext.Entry(i).State = EntityState.Modified;
//                         }
//                     }
//                 }
//
//                 var itemInventory = await _dbContext.StockReportInventories
//                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                     .FirstOrDefaultAsync(a => a.ProductCode.Equals(item.ProductCode) && a.WarehouseCode.Equals(item.WarehouseCode));
//                 if (itemInventory != null)
//                 {
//                     itemInventory.Quantity -= changeQty;
//                     var endQty = itemInventory.StartQty + itemInventory.Quantity - itemInventory.QuantityNg - itemInventory.QuantityShip;
//                     itemInventory.EndQty = endQty <= 0 ? 0 : endQty;
//                     itemInventory.TotalIn -= changeQty;
//                     itemInventory.ModDateTime = DateTime.Now;
//                     itemInventory.UpdateBy = _userName;
//                     itemInventory.UpdVesionNo += 1;
//
//                     _dbContext.Entry(itemInventory).State = EntityState.Modified;
//                 }
//
//                 var inputItem = await _dbContext.PurchaseReturns.FirstOrDefaultAsync(a => a.Id == item.InputId);
//                 if (inputItem != null)
//                 {
//                     inputItem.Quantity -= changeQty;
//                     inputItem.Remaining = inputItem.NumOfPlan - inputItem.Quantity;
//                     inputItem.NumberInput = numInput <= 1 ? 1 : numInput;
//                     inputItem.ModDateTime = DateTime.Now;
//                     inputItem.UpdateBy = _userName;
//                     inputItem.UpdVesionNo += 1;
//
//                     _dbContext.Entry(inputItem).State = EntityState.Modified;
//
//                     if (inputItem.Quantity < inputItem.NumOfPlan)
//                     {
//                         var po = await _dbContext.PurchaseOrders
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .FirstOrDefaultAsync(a =>
//                                 a.PoNo.Equals(inputItem.PoNo) && a.ProductCode.Equals(inputItem.ProductCode) && a.SupplierCode.Equals(inputItem.SupplierCode));
//                         if (po != null)
//                         {
//                             po.Completed = "N";
//
//                             _dbContext.Entry(po).State = EntityState.Modified;
//                         }
//                     }
//                 }
//             }
//
//             await _dbContext.SaveChangesAsync();
//         }
//     }
// }