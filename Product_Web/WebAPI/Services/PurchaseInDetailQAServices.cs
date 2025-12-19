// using HD_Helpers;
// using HD_WebHelper;
// using Libs.Constants;
// using Libs.Models.Commons;
// using Libs.Models.PurchaseInDetail;
// using Microsoft.AspNetCore.Http;
// using Microsoft.Data.SqlClient;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.EntityFrameworkCore.Metadata.Internal;
// using Microsoft.Extensions.Configuration;
// using System;
// using System.Collections.Generic;
// using System.Dynamic;
// using System.Globalization;
// using System.IO;
// using System.Linq;
// using System.Security.Principal;
// using System.Threading.Tasks;
// using WebAPI.DataAccess;
// using WebAPI.Exceptions;
// using WebAPI.Helpers;
// using static Libs.Constants.WebApi;
//
// namespace WebAPI.Services
// {
//     public class PurchaseInDetailQaService : BaseServices
//     {
//         private readonly ApplicationDbContext _dbContext;
//         private CommonServices _commonServices;
//         private readonly string screenCode = SCREENS.PurchaseInDetailQA;
//
//         public PurchaseInDetailQaService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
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
//             var conditions = $" AND {SCREENS.PurchaseInDetail}.[Status] IN ('{PurchasingStatus.NhapTruocQA}', '{PurchasingStatus.Waiting}') ";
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
//             var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, SCREENS.PurchaseInDetail, listSearch, conditions, pageSize: pageSize, pageIndex: pageIndex);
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
//             dynamic model = HD_CoreHelper.GetDataDetail(connection, screenCode, id);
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
//             viewRes.Products = await _commonServices.GetProductComboboxAsync(new List<string> { MasterItemType.SemiFg, MasterItemType.Raw });
//             viewRes.Suppliers = _commonServices.GetMasterCustomerVendorsCombobox(_dbContext, CustomVendorGroup.Vendor);
//             viewRes.Warehouses = _commonServices.GetMasterWorkCenterCombobox(_dbContext, group: WorkCenterGroup.Warehouse, warehouseType: WarehouseType.MaterialAndLine);
//
//             var MaterialStatus = new List<ComboboxModel>
//             {
//                 //new ComboboxModel(PurchasingInStatus.Nhapkho, DictionaryPurchasingInStatus[PurchasingInStatus.Nhapkho]),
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
//         public async Task<int> Upsert(PurchaseInDetailUpsertModel data)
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
//                 var warehouse = await _dbContext.MasterWorkCenters.FirstOrDefaultAsync(a => a.WorkCode == data.WarehouseCode);
//
//                 //Trạng thái đổi từ "Nhập trước kiểm tra" sang "Nhập sau kiểm tra" ==> Tăng tồn kho
//                 if (status == PurchasingStatus.NhapTruocQA && data.Status != PurchasingStatus.NhapTruocQA)
//                 {
//                     var product = await _dbContext.MasterItems.FirstOrDefaultAsync(a => a.CustomerProductCode == data.ProductCode);
//                     await _commonServices.StockUpsertInventoryIn(_dbContext, data.ProductCode, data.WarehouseCode, null, data.Quantity, lotNo: data.LotNo,
//                         stockInDate: data.ScanDate, stockType: StockType.PurchaseIn);
//                 }
//
//                 //Trạng thái đổi từ "Nhập sau kiểm tra" sang "Nhập trước kiểm tra" ==> Giảm lại tồn kho
//                 if (status != PurchasingStatus.NhapTruocQA && data.Status == PurchasingStatus.NhapTruocQA)
//                 {
//                     var product = await _dbContext.MasterItems.FirstOrDefaultAsync(a => a.CustomerProductCode == data.ProductCode);
//                     await _commonServices.StockUpsertInventoryIn(_dbContext, data.ProductCode, data.WarehouseCode, null, -data.Quantity, lotNo: data.LotNo,
//                         stockInDate: data.ScanDate, stockType: StockType.PurchaseIn);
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
//                 var tableName = SCREENS.PurchaseInDetail;
//                 await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//                 await connection.OpenAsync();
//                 await using var transaction = connection.BeginTransaction();
//                 var errorList = string.Empty;
//
//                 HD_CoreHelperUpsert_New.ValidateUpsert(connection, transaction, tableName, data, "Mã nhập kho", out Dictionary<string, object> dictResults, _userName);
//                 if (dictResults != null)
//                 {
//                     var dict = (IDictionary<string, object>)data;
//                     dict.TryGetValue("quantity", out var objectQuantity);
//                     dict.TryGetValue("quantityNG", out var objectQuantityNg);
//
//                     decimal quantity = objectQuantity != null ? Convert.ToDecimal(objectQuantity.ToString(), new CultureInfo("en-US")) : 0;
//                     decimal quantityNg = objectQuantityNg != null ? Convert.ToDecimal(objectQuantityNg.ToString(), new CultureInfo("en-US")) : 0;
//
//                     //Upsert bảng chính
//                     dictResults.TryGetValue(tableName, out object value);
//                     var purchaseIn = HD_CoreHelperUpsert_New.ConvertObjectToDictionary(value);
//                     purchaseIn.TryGetValue("Status", out var objectPurchaseInStatus);
//
//                     string purchaseInStatus = objectPurchaseInStatus != null ? objectPurchaseInStatus.ToString() : string.Empty;
//
//                     if (purchaseInStatus == PurchasingStatus.Block)
//                     {
//                         purchaseIn.Remove("quantity");
//                         purchaseIn.Remove("quantityNG");
//
//                         purchaseIn.Add("quantity", 0);
//                         purchaseIn.Add("quantityNG", quantity + quantityNg);
//                     }
//
//                     bool saveStockReport = purchaseInStatus != PurchasingStatus.NhapTruocQA && purchaseInStatus != PurchasingStatus.Waiting;
//                     HD_CoreHelperUpsert_New.UpsertData(connection, transaction, tableName, purchaseIn, _userName, saveStockReport: saveStockReport, stockInOutType: "In");
//
//                     //Upsert bảng mapping
//                     dictResults.TryGetValue(DefaultKeyDictionary.MappingTable, out object valueMapping);
//                     var mappingData = HD_CoreHelperUpsert_New.ConvertObjectToDictionary(valueMapping);
//                     bool isUpdate = purchaseIn.TryGetValue("id", out object Id) && !string.IsNullOrEmpty(Id?.ToString()) && int.Parse(Id.ToString()) > 0;
//                     HD_CoreHelperUpsert_New.UpsertMappingData(connection, transaction, tableName, mappingData, _userName, isUpdate);
//
//
//                     //Phát sinh chỉ thị trả NVL (PurchaseReturn)
//                     if (purchaseInStatus == PurchasingStatus.Block || (purchaseInStatus == PurchasingStatus.NhapKho && quantityNg > 0))
//                     {
//                         dict.TryGetValue("poNo", out var poNo);
//                         dict.TryGetValue("productCode", out var productCode);
//                         dict.TryGetValue("numOfPlan", out var numOfPlan);
//                         dict.TryGetValue("unitPrice", out var unitPrice);
//                         dict.TryGetValue("classification", out var classification);
//                         dict.TryGetValue("lotNo", out var lotNo);
//                         dict.TryGetValue("locationCode", out var locationCode);
//                         dict.TryGetValue("soNo", out var soNo);
//                         dict.TryGetValue("branchCode", out var branchCode);
//                         dict.TryGetValue("supplierCode", out var supplierCode);
//
//                         var insertCmd = new SqlCommand(@"
//                             INSERT INTO Am_Ger.dbo.PurchaseReturn
//                             (PoNo, ReturnDate, ProductCode, WarehouseCode, NumOfPlan, Remaining, UnitPrice, Quantity, Price, SupplierCode, Status, Classification, LotNo, FactoryCode, DepartmentCode, LocationCode, SoNo, BranchCode, AddDateTime, CreateBy, NumberInput)
//                             VALUES (@PoNo, @ReturnDate, @ProductCode, @WarehouseCode, @NumOfPlan, @Remaining, @UnitPrice, 0, 0,@SupplierCode, @Status, @Classification, @LotNo, @FactoryCode, @DepartmentCode, @LocationCode, @SoNo, @BranchCode, GETDATE(), @CreateBy, 0)
//                         ", connection, transaction);
//
//                         insertCmd.Parameters.AddWithValue("@PoNo", poNo ?? DBNull.Value);
//                         insertCmd.Parameters.AddWithValue("@ReturnDate",  DateTime.Now);
//                         insertCmd.Parameters.AddWithValue("@ProductCode", productCode ?? DBNull.Value);
//                         insertCmd.Parameters.AddWithValue("@WarehouseCode", purchaseIn.ContainsKey("warehouseCode") ? purchaseIn["warehouseCode"] : DBNull.Value);
//                         
//                         if (purchaseInStatus == PurchasingStatus.Block)
//                         {
//                             insertCmd.Parameters.AddWithValue("@NumOfPlan", quantity + quantityNg);
//                             insertCmd.Parameters.AddWithValue("@Remaining", quantity + quantityNg);
//                         }
//                         else if (purchaseInStatus == PurchasingStatus.NhapKho)
//                         {
//                             insertCmd.Parameters.AddWithValue("@NumOfPlan", quantityNg);
//                             insertCmd.Parameters.AddWithValue("@Remaining", quantityNg);
//                         }
//                         insertCmd.Parameters.AddWithValue("@UnitPrice", unitPrice ?? 0);
//                         insertCmd.Parameters.AddWithValue("@SupplierCode", supplierCode ?? DBNull.Value);
//                         insertCmd.Parameters.AddWithValue("@Classification", classification ?? DBNull.Value);
//                         insertCmd.Parameters.AddWithValue("@Status", purchaseInStatus);
//                         insertCmd.Parameters.AddWithValue("@LotNo", lotNo ?? DBNull.Value);
//                         insertCmd.Parameters.AddWithValue("@LocationCode", locationCode ?? DBNull.Value);
//                         insertCmd.Parameters.AddWithValue("@FactoryCode", _account.FactoryCode);
//                         insertCmd.Parameters.AddWithValue("@DepartmentCode", _account.DepartmentCode);
//                         insertCmd.Parameters.AddWithValue("@CreateBy", _userName);
//                         insertCmd.Parameters.AddWithValue("@SoNo", soNo);
//                         insertCmd.Parameters.AddWithValue("@BranchCode", branchCode);
//                         await insertCmd.ExecuteNonQueryAsync();
//                     }
//
//                     //Xuất kho trung gian cho trạng thái Nhập kho, block
//                     if (purchaseInStatus == PurchasingStatus.NhapKho || (purchaseInStatus == PurchasingStatus.Block))
//                     {
//                         var dictStockTemp = new Dictionary<string, object>(purchaseIn as IDictionary<string, object>);
//
//                         dictStockTemp.Remove("warehouseCode");
//                         dictStockTemp.Add("warehouseCode", "G1");
//
//                         dictStockTemp.Remove("locationCode");
//                         dictStockTemp.Add("locationCode", "VT01");
//
//                         if (purchaseInStatus == PurchasingStatus.NhapKho)
//                         {
//                             dictStockTemp.Remove("quantity");
//                             dictStockTemp.Add("quantity", quantity);
//                         }
//                         else if (purchaseInStatus == PurchasingStatus.Block)
//                         {
//                             dictStockTemp.Remove("quantityNG");
//                             dictStockTemp.Remove("quantity");
//                             dictStockTemp.Add("quantity", quantity + quantityNg);
//                         }
//
//                         errorList += HD_CoreHelperUpsert_New.StockUpsertInventory(connection, "StockReportInventory", dictStockTemp, stockInOutType:"Out", transaction, _userName);
//                         if (!string.IsNullOrEmpty(errorList))
//                         {
//                             throw new HdsException(new Message(400, errorList));
//                         }
//                     }
//                 }
//
//                     //switch (expandoDict["Classification"])
//                     //{
//                     //    case InputTypeCode.InPlan:
//                     //        expandoDict.TryGetValue("Status", out var purchaseInStatus);
//                     //        bool saveStockReport = purchaseInStatus?.ToString() != PurchasingStatus.NhapTruocQA;
//
//                     //        HD_CoreHelper.UpsertDataDetail(connection, transaction, tableName, data, _userName, stockInOutType: "In", saveStockReport: saveStockReport);
//                     //        break;
//                     //    case InputTypeCode.OutPlan:
//                     //        HD_CoreHelper.UpsertData(connection, transaction, tableName, data, _userName);
//                     //        HD_CoreHelper.StockUpsertInventory(connection, "StockReportInventory", expandoDict, "In", transaction, _userName);
//                     //        break;
//                     //}
//
//                     await transaction.CommitAsync();
//                 return 1;
//             }
//             catch (Exception ex)
//             {
//                 throw;
//             }
//         }
//
//         /// <summary>
//         /// delete item
//         /// </summary>
//         /// <param name="id"></param>
//         /// <returns></returns>
//         public async Task Delete(int id)
//         {
//             ServiceResponseModel res = new();
//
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
//                 var itemInventory =
//                     await _dbContext.StockReportInventories.FirstOrDefaultAsync(a => a.ProductCode.Equals(item.ProductCode) && a.WarehouseCode.Equals(item.WarehouseCode));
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
//                         var po = await _dbContext.PurchaseOrders.FirstOrDefaultAsync(a =>
//                             a.PoNo.Equals(inputItem.PoNo) && a.ProductCode.Equals(inputItem.ProductCode) && a.SupplierCode.Equals(inputItem.SupplierCode));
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
//
//             //return res.OnSuccess();
//         }
//     }
// }