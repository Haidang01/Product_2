// using Microsoft.AspNetCore.Http;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Configuration;
// using WebAPI.DataAccess;
// using System;
// using System.Collections.Generic;
// using System.Globalization;
// using System.Linq;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.PurchaseInDetail;
// using Libs.Constants;
// using HD_WebHelper;
// using HD_Helpers;
// using static Libs.Constants.WebApi;
// using Microsoft.Data.SqlClient;
// using System.IO;
// using WebAPI.Helpers;
// using System.Dynamic;
// using Dapper;
//
// namespace WebAPI.Services
// {
//     public class PurchaseInDetailService : BaseServices
//     {
//         private readonly ApplicationDbContext _dbContext;
//         private CommonServices _commonServices;
//
//         private readonly string tableName = SCREENS.PurchaseInDetail;
//
//         public PurchaseInDetailService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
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
//             var conditions = $"{tableName}.[Status] NOT IN ('{PurchasingStatus.NhapTruocQA}', '{PurchasingStatus.Waiting}') ";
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
//             var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, tableName, listSearch, conditions, pageSize: pageSize, pageIndex: pageIndex);
//             dynamicList.Data.ForEach(x =>
//             {
//                 var dictionary = (IDictionary<string, object>)x;
//
//                 if (dictionary.ContainsKey("scanDate") && dictionary["scanDate"] is string scanDateString)
//                 {
//                     if (!string.IsNullOrEmpty(scanDateString) &&
//                         DateTime.TryParseExact(scanDateString, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
//                     {
//                         dictionary["stockInTime"] = parsedDate.ToString("HH:mm:ss");
//                         dictionary["scanDate"] = parsedDate.ToString("yyyy-MM-dd");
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
//             dynamic model = HD_CoreHelper.GetDataDetail(connection, tableName, id);
//             var product = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", null, condition: $"[ProductCode] = N'{model.ProductCode?.ToString()}'");
//             model.CartonPerPallet = product?.CartonPerPallet ?? 0;
//             if (model.CartonPerPallet > 0)
//             {
//                 model.QuantityPallet = HD_CoreHelper.PalletNumber(model.Quantity, model.CartonPerPallet);
//             }
//             else
//             {
//                 model.QuantityPallet = 0;
//             }
//
//             return model;
//         }
//
//         public async Task<PurchaseInDetailViewModel> GetDataById1(int id)
//         {
//             ServiceResponseModel res = new();
//             PurchaseInDetailViewModel viewRes = new PurchaseInDetailViewModel();
//
//             PurchaseInDetail nvl = await _dbContext.PurchaseInDetails.FirstOrDefaultAsync(a => a.Id == id);
//             if (nvl != null)
//             {
//                 viewRes.Id = nvl.Id;
//                 viewRes.PoNo = nvl.PoNo;
//                 viewRes.ProductCode = nvl.ProductCode;
//                 viewRes.LotNo = nvl.LotNo;
//                 viewRes.Status = nvl.Status;
//                 viewRes.NumOfPlan = nvl.NumOfPlan.ToString("#,##0", new CultureInfo("en-US"));
//                 viewRes.Quantity = nvl.Quantity.ToString("#,##0", new CultureInfo("en-US"));
//                 viewRes.QuantityNG = nvl.QuantityNg.ToString("#,##0", new CultureInfo("en-US"));
//                 viewRes.Remaining = nvl.Remaining.ToString("#,##0", new CultureInfo("en-US"));
//                 viewRes.ScanDate = nvl.ScanDate == null ? null : nvl.ScanDate.Value.ToString("yyyy-MM-dd");
//                 viewRes.Classification = nvl.Classification.Equals("I") ? "Trong kế hoạch" : "Ngoài kế hoạch";
//                 viewRes.Supplier = nvl.SupplierCode;
//                 viewRes.UnitPrice = nvl.UnitPrice.ToString("#,##0", new CultureInfo("en-US"));
//                 viewRes.Price = nvl.Price.ToString("#,##0", new CultureInfo("en-US"));
//                 viewRes.Warehouse = nvl.WarehouseCode;
//             }
//             else
//             {
//                 viewRes.ScanDate = DateTime.Now.ToString("yyyy-MM-dd");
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
//             DateTime scanDate = DateTime.Parse(viewRes.ScanDate);
//             var firstDayOfMonth = new DateTime(scanDate.Year, scanDate.Month, 1);
//             viewRes.MinDate = firstDayOfMonth.ToString("yyyy-MM-dd");
//             if (DateTime.Now.Month > scanDate.Month)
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
//         public async Task<int> Upsert1(PurchaseInDetailUpsertModel data)
//         {
//             ServiceResponseModel res = new();
//
//             var item = await _dbContext.PurchaseInDetails.FirstOrDefaultAsync(a => a.Id == data.Id);
//             string status = string.Empty;
//
//             if (item != null)
//             {
//                 decimal remaining = 0;
//                 decimal changeQty = 0;
//                 int numInput = 0;
//                 var listDetail = await _dbContext.PurchaseInDetails.Where(a => a.InputId == item.InputId && !a.StatusRecord.Equals('D')).OrderBy(a => a.NumberInput).ToListAsync();
//                 remaining = listDetail[0].NumOfPlan;
//                 foreach (var detail in listDetail)
//                 {
//                     if (remaining <= 0) //Xóa bản ghi dư thừa sau khi sửa số lượng
//                     {
//                         _dbContext.PurchaseInDetails.Remove(detail);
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
//                 var inputItem = await _dbContext.PurchaseIns.FirstOrDefaultAsync(a => a.Id == item.InputId);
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
//             var item = await _dbContext.PurchaseInDetails.FirstOrDefaultAsync(a => a.Id == id);
//             if (item != null)
//             {
//                 decimal remaining = 0;
//                 decimal changeQty = 0;
//                 int numInput = 0;
//                 var lstItem = await _dbContext.PurchaseInDetails.Where(a => a.InputId == item.InputId && !a.StatusRecord.Equals('D')).OrderBy(a => a.NumberInput).ToListAsync();
//                 remaining = lstItem[0].NumOfPlan;
//                 foreach (var i in lstItem)
//                 {
//                     if (remaining <= 0) //Xóa bản ghi dư thừa sau khi sửa số lượng
//                     {
//                         _dbContext.PurchaseInDetails.Remove(i);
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
//                 var inputItem = await _dbContext.PurchaseIns.FirstOrDefaultAsync(a => a.Id == item.InputId);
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