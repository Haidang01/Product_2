// using Microsoft.AspNetCore.Http;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Configuration;
// using System;
// using System.Collections.Generic;
// using System.Globalization;
// using System.Linq;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.ProduceInDetail;
// using Libs.Constants;
// using HD_WebHelper;
// using HD_Helpers;
// using static Libs.Constants.WebApi;
// using WebAPI.DataAccess;
// using Libs.Models.MasterProductProcess;
// using Libs.Models.PurchaseInDetail;
// using System.IO;
// using Microsoft.Data.SqlClient;
// using WebAPI.Helpers;
//
// namespace WebAPI.Services
// {
//     public class ProduceInDetailService : BaseServices
//     {
//         private readonly ApplicationDbContext _dbContext;
//         private CommonServices _commonServices;
//         //private SystemAccount _account;
//         private readonly string tableName = SCREENS.ProduceInDetail;
//
//         public ProduceInDetailService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, IConfiguration config, CommonServices commonServices) : base(accesor, config)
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
//             //var lstAccount = await _dbContext.SystemAccounts.ToListAsync();
//             using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             var conditions = $" {tableName}.[Status] in ('{ProduceInStatus.NhapKho}','{ProduceInStatus.NhapTrichRutBangTay}', '{ProduceInStatus.Block}') ";
//             // var conditions = $"{tableName}.[StatusRecord] <> 'D' AND {tableName}.[Status] <> '{ProduceInStatus.NhapTrichRutBangTay}' ";
//             var listSearch = dictionaryData.ConvertToListSearch();
//             foreach (var searchItem in listSearch)
//             {
//                 switch (searchItem.ItemCode)
//                 {
//                     case "WarehouseCode":
//                         var workCenter = _dbContext.MasterWorkCenters
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .FirstOrDefault(a => a.Group.Equals(WorkCenterGroup.Warehouse) && a.Type.Equals(WarehouseType.Material) && a.WorkName.Contains(searchItem.ItemValue));
//                         searchItem.ItemValue = workCenter?.WorkCode ?? searchItem.ItemValue;
//                         break;
//                     case "Status":
//                         searchItem.ItemValue = DictionaryProduceStatus.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue)).Key;
//                         break;
//                     case "Classification":
//                         searchItem.ItemValue = InputTypeCodeDictionary.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue)).Key;
//                         break;
//                 }
//             }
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
//
//         }
//
//         /// <summary>
//         /// Get item detail
//         /// </summary>
//         /// <param name="id"></param>
//         /// <returns></returns>
//         public async Task<object> GetDataById(int id)
//         {
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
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
//         /// <summary>
//         /// Update or Insert
//         /// </summary>
//         /// <param name="data"></param>
//         /// <returns></returns>
//         public async Task<int> Upsert(ProduceInDetailUpsertModel data)
//         {
//             var produceInDetail = await _dbContext.ProduceInDetails.FirstOrDefaultAsync(a => a.Id == data.Id);
//             if (produceInDetail != null)
//             {
//                 string status = produceInDetail.Status;
//                 decimal remaining = 0;
//                 decimal changeQty = 0;
//                 int numInput = 0;
//                 var listProduceInDetail = await _dbContext.ProduceInDetails
//                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                     .Where(a => a.InputId == produceInDetail.InputId && !a.StatusRecord.Equals('D')).OrderBy(a => a.NumberInput).ToListAsync();
//                 remaining = listProduceInDetail[0].NumOfPlan;
//                 foreach (var detail in listProduceInDetail)
//                 {
//                     if (remaining <= 0) //Xóa bản ghi dư thừa sau khi sửa số lượng
//                     {
//                         _dbContext.ProduceInDetails.Remove(detail);
//                     }
//                     else
//                     {
//                         numInput++;
//                         detail.NumberInput = numInput;
//                         if (detail.Id == produceInDetail.Id)  //Update số lượng nhập theo id
//                         {
//                             changeQty = detail.Quantity - data.Quantity;
//                             detail.Quantity = data.Quantity;
//                             detail.Status = data.Status;
//                             remaining -= detail.Quantity;
//                             detail.Remaining = remaining;
//                             detail.LocationCode = data.LocationCode;
//                             detail.CartonPerPallet = data.QuantityPerCarton;
//                             detail.WarehouseCode = data.WarehouseCode;
//                             detail.Price = detail.Quantity * detail.UnitPrice;
//                             detail.ModDateTime = DateTime.Now;
//                             detail.UpdateBy = _userName;
//                             detail.UpdVesionNo += 1;
//                             //detail.UpdateDescription += _commonServices.UpdateDescription(_userName, data.UpdateDescription);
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
//                             //detail.UpdateDescription += _commonServices.UpdateDescription(_userName, data.UpdateDescription);
//
//                             _dbContext.Entry(detail).State = EntityState.Modified;
//                         }
//                     }
//                 }
//                 var warehouse = _commonServices.GetMasterWorkCenterByCode(_dbContext, data.WarehouseCode);
//
//                 //Trạng thái đổi từ "Nhập trước kiểm tra" sang "Nhập sau kiểm tra" ==> Tăng tồn kho
//                 if (status == ProduceInStatus.NhapTruocQA && data.Status != ProduceInStatus.NhapTruocQA)
//                 {
//                     var product = await _dbContext.MasterItems
//                         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                         .FirstOrDefaultAsync(a => a.CustomerProductCode == data.ProductCode);
//                     await _commonServices.StockUpsertInventoryIn(_dbContext, data.ProductCode, data.WarehouseCode, null, data.Quantity, lotNo: data.LotNo, stockInDate: data.ScanDate, stockType: StockType.ProduceIn);
//                 }
//
//                 //Trạng thái đổi từ "Nhập sau kiểm tra" sang "Nhập trước kiểm tra" ==> Giảm lại tồn kho
//                 if (status != ProduceInStatus.NhapTruocQA && data.Status == ProduceInStatus.NhapTruocQA)
//                 {
//                     var product = await _dbContext.MasterItems
//                         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                         .FirstOrDefaultAsync(a => a.CustomerProductCode == data.ProductCode);
//                     await _commonServices.StockUpsertInventoryIn(_dbContext, data.ProductCode, data.WarehouseCode, null, -data.Quantity, lotNo: data.LotNo, stockInDate: data.ScanDate, stockType: StockType.ProduceIn);
//                 }
//
//                 var produceIn = await _dbContext.ProduceIns.FirstOrDefaultAsync(a => a.Id == produceInDetail.InputId);
//                 if (produceIn != null)
//                 {
//                     produceIn.Quantity -= changeQty;
//                     produceIn.Remaining = produceIn.NumOfPlan - produceIn.Quantity;
//                     produceIn.NumberInput = numInput <= 1 ? 1 : numInput;
//                     produceIn.ModDateTime = DateTime.Now;
//                     produceIn.UpdateBy = _userName;
//                     produceIn.UpdVesionNo += 1;
//
//                     _dbContext.Entry(produceIn).State = EntityState.Modified;
//
//                     if (produceIn.Quantity == 0)
//                     {
//                         var produceCommand = await _dbContext.ProduceCommands
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .FirstOrDefaultAsync(a => a.Wo.Equals(produceIn.WoNo) && a.ProductCode.Equals(produceIn.ProductCode));
//                         if (produceCommand != null)
//                         {
//                             produceCommand.Completed = "N";
//
//                             _dbContext.Entry(produceCommand).State = EntityState.Modified;
//                         }
//                     }
//                 }
//             }
//
//             await _dbContext.SaveChangesAsync();
//
//             return data.Id;
//         }
//
//         /// <summary>
//         /// delete item
//         /// </summary>
//         /// <param name="id"></param>
//         /// <returns></returns>
//         public async Task<ServiceResponseModel> Delete(int id)
//         {
//             ServiceResponseModel res = new();
//
//             var item = await _dbContext.ProduceInDetails.FirstOrDefaultAsync(a => a.Id == id);
//             if (item != null)
//             {
//                 decimal remaining = 0;
//                 decimal changeQty = 0;
//                 int numInput = 0;
//                 var lstItem = await _dbContext.ProduceInDetails.Where(a => a.InputId == item.InputId).OrderBy(a => a.NumberInput).ToListAsync();
//                 remaining = lstItem[0].NumOfPlan;
//                 foreach (var i in lstItem)
//                 {
//                     if (remaining <= 0) //Xóa bản ghi dư thừa sau khi sửa số lượng
//                     {
//                         _dbContext.ProduceInDetails.Remove(i);
//                     }
//                     else
//                     {
//                         if (i.Id == item.Id)  //Update số lượng nhập theo id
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
//                 var inputItem = await _dbContext.ProduceIns.FirstOrDefaultAsync(a => a.Id == item.InputId);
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
//                         var wo = await _dbContext.ProduceCommands
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .FirstOrDefaultAsync(a => a.Wo.Equals(inputItem.WoNo) && a.ProductCode.Equals(inputItem.ProductCode));
//                         if (wo != null)
//                         {
//                             wo.Completed = "N";
//
//                             _dbContext.Entry(wo).State = EntityState.Modified;
//                         }
//                     }
//                 }
//             }
//
//             await _dbContext.SaveChangesAsync();
//
//             return res.OnSuccess();
//         }
//     }
// }
