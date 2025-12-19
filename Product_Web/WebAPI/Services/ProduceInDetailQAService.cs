// using HD_Helpers;
// using HD_WebHelper;
// using Libs.Constants;
// using Libs.Models.Commons;
// using Libs.Models.MasterProductProcess;
// using Libs.Models.ProduceInDetail;
// using Microsoft.AspNetCore.Http;
// using Microsoft.Data.SqlClient;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Configuration;
// using System;
// using System.Collections.Generic;
// using System.Globalization;
// using System.IO;
// using System.Linq;
// using System.Threading.Tasks;
// using WebAPI.DataAccess;
// using WebAPI.Exceptions;
// using WebAPI.Helpers;
// using static Libs.Constants.WebApi;
// using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
//
// namespace WebAPI.Services
// {
//     public class ProduceInDetailQaService : BaseServices
//     {
//         private readonly ApplicationDbContext _dbContext;
//         private CommonServices _commonServices;
//         private readonly string screenCode = SCREENS.ProduceInDetailQA;
//         public ProduceInDetailQaService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, IConfiguration config, CommonServices commonServices) : base(accesor, config)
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
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             var conditions = $"AND {SCREENS.ProduceInDetail}.[Status] IN ('{ProduceInStatus.NhapTruocQA}', '{ProduceInStatus.Waiting}') "; /*+ _commonServices.SqlWithFactoryAndDepartment(_dbContext);*/
//             var listSearch = dictionaryData.ConvertToListSearch();
//             foreach (var searchItem in listSearch)
//             {
//                 switch (searchItem.ItemCode)
//                 {
//                     case "WarehouseCode":
//                         var workCenter = _dbContext.MasterWorkCenters.FirstOrDefault(a => a.WorkCenterGroup.Equals(WorkCenterGroup.Warehouse) && a.WarehouseType.Equals(WarehouseType.Material) && a.WorkCenterName.Contains(searchItem.ItemValue));
//                         searchItem.ItemValue = workCenter?.WorkCenterCode ?? searchItem.ItemValue;
//                         break;
//                     case "Status":
//                         searchItem.ItemValue = DictionaryProduceStatus.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue)).Key;
//                         break;
//                     case "Classification":
//                         searchItem.ItemValue = InputTypeCodeDictionary.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue)).Key;
//                         break;
//                 }
//             }
//             var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, SCREENS.ProduceInDetail, listSearch, conditions, pageSize: pageSize, pageIndex: pageIndex);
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
//         /// <summary>
//         /// Get item detail
//         /// </summary>
//         /// <param name="id"></param>
//         /// <returns></returns>
//         public async Task<object> GetDataById(int id)
//         {
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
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
//         /// <summary>
//         /// Update or Insert
//         /// </summary>
//         /// <param name="data"></param>
//         /// <returns></returns>
//         public async Task<int> Upsert(ProduceInDetailUpsertModel data)
//         {
//             using var transaction = await _dbContext.Database.BeginTransactionAsync();
//
//             try
//             {
//                 var produceInDetail = await _dbContext.ProduceInDetails.FirstOrDefaultAsync(a => a.Id == data.Id);
//                 if (produceInDetail != null)
//                 {
//                     string status = produceInDetail.Status;
//                     decimal remaining = 0;
//                     decimal changeQty = 0;
//                     int numInput = 0;
//                     var listProduceInDetail = await _dbContext.ProduceInDetails.Where(a => a.Id == produceInDetail.Id && !a.StatusRecord.Equals('D')).OrderBy(a => a.NumberInput).ToListAsync();
//                     remaining = listProduceInDetail[0].NumOfPlan;
//                     foreach (var detail in listProduceInDetail)
//                     {
//                             numInput++;
//                             detail.NumberInput = numInput;
//                             if (detail.Id == produceInDetail.Id)  //Update số lượng nhập theo id
//                             {
//                                 changeQty = detail.Quantity - data.Quantity;
//                                 detail.Quantity = data.Quantity;
//                                 detail.Status = data.Status;
//                                 detail.ErrorDescription = data.ErrorDescription;
//                                 detail.ErrorList = data.ErrorList;
//                                 detail.LocationCode = data.LocationCode;
//                                 detail.CartonPerPallet = data.CartonPerPallet;
//                                 detail.QuantityPallet = data.QuantityPallet;
//                                 detail.WarehouseCode = data.WarehouseCode;
//                                 remaining -= detail.Quantity;
//                                 detail.Remaining = remaining;
//                                 detail.Price = detail.Quantity * detail.UnitPrice;
//                                 //detail.UpdateDescription += _commonServices.UpdateDescription(_userName, data.UpdateDescription);
//
//                                 detail.ModDateTime = DateTime.Now;
//                                 detail.UpdateBy = _userName;
//                                 detail.UpdVesionNo += 1;
//
//                                 _dbContext.Entry(detail).State = EntityState.Modified;
//                             }
//                             else //Update số lượng còn lại của các lần nhập so với chỉ thị nhập
//                             {
//                                 remaining -= detail.Quantity;
//                                 detail.Remaining = remaining;
//                                 detail.ErrorDescription = data.ErrorDescription;
//                                 detail.ErrorList = data.ErrorList;
//                                 detail.CartonPerPallet = data.CartonPerPallet;
//                                 detail.QuantityPallet = data.QuantityPallet;
//                                 detail.ModDateTime = DateTime.Now;
//                                 detail.UpdateBy = _userName;
//                                 detail.UpdVesionNo += 1;
//                                 //detail.UpdateDescription += _commonServices.UpdateDescription(_userName, data.UpdateDescription);
//
//                                 _dbContext.Entry(detail).State = EntityState.Modified;
//                             }
//                         
//                     }
//
//                     var warehouse = await _dbContext.MasterWorkCenters.FirstOrDefaultAsync(a => a.WorkCenterCode == data.WarehouseCode);
//
//                     //Trạng thái ban đầu = "Nhập trước kiểm tra"
//                     if (status == ProduceInStatus.NhapTruocQA || status == ProduceInStatus.Waiting)
//                     {
//                         var product = await _dbContext.MasterItems.FirstOrDefaultAsync(a => a.ProductCode == data.ProductCode);
//                         
//                         //Tăng tồn kho
//                         //Trạng thái nhập kho, nhập kho trích rút bằng tay, nhập kho không rút,  ==> Tăng tồn kho
//                         //Trạng thái block thì nhập toàn bộ số lượng vào NG
//                         if (data.Status != ProduceInStatus.NhapTruocQA && data.Status != ProduceInStatus.Waiting && data.Status != ProduceInStatus.Block)
//                         {
//                             await _commonServices.StockUpsertInventoryIn(_dbContext, data.ProductCode, data.WarehouseCode, data.LocationCode, data.Quantity, stockInDate: data.ScanDate, stockType: StockType.ProduceIn, quantityNg: data.QuantityNg, lotNo: data.LotNo);
//                         }
//                         else if (data.Status == ProduceInStatus.Block)
//                         {
//                             await _commonServices.StockUpsertInventoryIn(_dbContext, data.ProductCode, data.WarehouseCode, data.LocationCode, quantity:0 , quantityNg: data.Quantity + data.QuantityNg, lotNo: data.LotNo, stockInDate: data.ScanDate, stockType: StockType.ProduceIn);
//                         }
//
//                         //TẠM
//                         //Trừ kho trung gian 
//                         // if (data.Status == ProduceInStatus.NhapTrichRutBangTay || data.Status == ProduceInStatus.NhapKho || data.Status == ProduceInStatus.Block)
//                         // {
//                         //     var warehouseWithdraw = product.Classification == MasterItemType.Fg ? "G3" : "G2";
//                         //     var locationWithdraw = product.Classification == MasterItemType.Fg ? "VT03" : "VT012";
//                         //     var response = await _commonServices.StockUpsertInventoryOut(_dbContext, data.ProductCode, warehouseWithdraw, locationWithdraw, stockType: StockType.ProduceIn, quantityNg: 0, lotNo: data.LotNo, quantityShip: data.Quantity + data.QuantityNg);
//                         //     if (response.ResponseCode != 200)
//                         //     {
//                         //         throw new HdsException(new Message(400, response.Message));
//                         //     }
//                         // }
//                     }
//
//                     //Trạng thái đổi từ "Nhập sau kiểm tra" sang "Nhập trước kiểm tra" ==> Giảm lại tồn kho
//                     if (status != ProduceInStatus.NhapTruocQA && data.Status == ProduceInStatus.NhapTruocQA)
//                     {
//                         var product = await _dbContext.MasterItems.FirstOrDefaultAsync(a => a.CustomerProductCode == data.ProductCode);
//                         await _commonServices.StockUpsertInventoryIn(_dbContext, data.ProductCode, data.WarehouseCode, null, -data.Quantity, lotNo: data.LotNo, stockInDate: data.ScanDate, stockType: StockType.ProduceIn);
//                     }
//
//                     var produceIn = await _dbContext.ProduceIns.FirstOrDefaultAsync(a => a.Id == produceInDetail.InputId);
//                     if (produceIn != null)
//                     {
//                         produceIn.Quantity -= changeQty;
//                         produceIn.ErrorList = data.ErrorList;
//                         produceIn.CartonPerPallet = data.CartonPerPallet;
//                         produceIn.QuantityPallet = data.QuantityPallet;
//                         produceIn.ErrorDescription = data.ErrorDescription;
//                         produceIn.Remaining = produceIn.NumOfPlan - produceIn.Quantity;
//                         produceIn.NumberInput = numInput <= 1 ? 1 : numInput;
//                         produceIn.ModDateTime = DateTime.Now;
//                         produceIn.UpdateBy = _userName;
//                         produceIn.UpdVesionNo += 1;
//
//                         _dbContext.Entry(produceIn).State = EntityState.Modified;
//
//                         if (produceIn.Quantity == 0)
//                         {
//                             var produceCommand = await _dbContext.ProduceCommands.FirstOrDefaultAsync(a => a.Wo.Equals(produceIn.WoNo) && a.ProductCode.Equals(produceIn.ProductCode));
//                             if (produceCommand != null)
//                             {
//                                 produceCommand.Completed = "N";
//
//                                 _dbContext.Entry(produceCommand).State = EntityState.Modified;
//                             }
//                         }
//                     }
//                 }
//
//                 await _dbContext.SaveChangesAsync();
//                 await transaction.CommitAsync();
//                 
//                 return data.Id;
//             }
//             catch (Exception ex)
//             {
//                 await transaction.RollbackAsync();
//                 Console.WriteLine(ex.Message);
//                 throw;
//             }
//         }
//
//         /// <summary>
//         /// delete item
//         /// </summary>
//         /// <param name="id"></param>
//         /// <returns></returns>
//         //public async Task<ServiceResponseModel> Delete(int id)
//         //{
//         //    ServiceResponseModel res = new();
//         //    using (var _db = new ApplicationDbContext(_dbContext))
//         //    {
//         //        var item = await _db.ProduceInDetails.FirstOrDefaultAsync(a => a.Id == id);
//         //        if (item != null)
//         //        {
//         //            decimal remaining = 0;
//         //            decimal changeQty = 0;
//         //            int numInput = 0;
//         //            var lstItem = await _db.ProduceInDetails.Where(a => a.InputId == item.InputId).OrderBy(a => a.NumberInput).ToListAsync();
//         //            remaining = lstItem[0].NumOfPlan;
//         //            foreach (var i in lstItem)
//         //            {
//         //                if (remaining <= 0) //Xóa bản ghi dư thừa sau khi sửa số lượng
//         //                {
//         //                    _db.ProduceInDetails.Remove(i);
//         //                }
//         //                else
//         //                {
//         //                    if (i.Id == item.Id)  //Update số lượng nhập theo id
//         //                    {
//         //                        changeQty = i.Quantity;
//         //                        i.StatusRecord = "D";
//         //                        i.ModDateTime = DateTime.Now;
//         //                        i.UpdateBy = _userName;
//         //                        i.UpdVesionNo += 1;
//
//         //                        _db.Entry(i).State = EntityState.Modified;
//         //                    }
//         //                    else //Update số lượng còn lại của các lần nhập so với chỉ thị nhập
//         //                    {
//         //                        numInput++;
//         //                        i.NumberInput = numInput;
//         //                        remaining -= i.Quantity;
//         //                        i.Remaining = remaining;
//         //                        i.ModDateTime = DateTime.Now;
//         //                        i.UpdateBy = _userName;
//         //                        i.UpdVesionNo += 1;
//
//         //                        _db.Entry(i).State = EntityState.Modified;
//         //                    }
//         //                }
//         //            }
//
//         //            var itemInventory = await _db.StockReportInventories.FirstOrDefaultAsync(a => a.ProductCode.Equals(item.ProductCode) && a.WarehouseCode.Equals(item.WarehouseCode));
//         //            if (itemInventory != null)
//         //            {
//         //                itemInventory.Quantity -= changeQty;
//         //                var endQty = itemInventory.StartQty + itemInventory.Quantity - itemInventory.QuantityNg - itemInventory.QuantityShip;
//         //                itemInventory.EndQty = endQty <= 0 ? 0 : endQty;
//         //                itemInventory.TotalIn -= changeQty;
//         //                itemInventory.ModDateTime = DateTime.Now;
//         //                itemInventory.UpdateBy = _userName;
//         //                itemInventory.UpdVesionNo += 1;
//
//         //                _db.Entry(itemInventory).State = EntityState.Modified;
//         //            }
//
//         //            var inputItem = await _db.ProduceIns.FirstOrDefaultAsync(a => a.Id == item.InputId);
//         //            if (inputItem != null)
//         //            {
//         //                inputItem.Quantity -= changeQty;
//         //                inputItem.Remaining = inputItem.NumOfPlan - inputItem.Quantity;
//         //                inputItem.NumberInput = numInput <= 1 ? 1 : numInput;
//         //                inputItem.ModDateTime = DateTime.Now;
//         //                inputItem.UpdateBy = _userName;
//         //                inputItem.UpdVesionNo += 1;
//
//         //                _db.Entry(inputItem).State = EntityState.Modified;
//
//         //                if (inputItem.Quantity < inputItem.NumOfPlan)
//         //                {
//         //                    var wo = await _db.ProduceCommands.FirstOrDefaultAsync(a => a.Wo.Equals(inputItem.Wono) && a.ProductCode.Equals(inputItem.ProductCode));
//         //                    if (wo != null)
//         //                    {
//         //                        wo.Completed = "N";
//
//         //                        _db.Entry(wo).State = EntityState.Modified;
//         //                    }
//         //                }
//         //            }
//         //        }
//
//         //        await _db.SaveChangesAsync();
//         //    }
//
//         //    return res.OnSuccess();
//         //}
//     }
// }
