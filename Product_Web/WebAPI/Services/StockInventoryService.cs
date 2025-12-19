// using Microsoft.AspNetCore.Http;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Configuration;
// using WebAPI.DataAccess;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.StockInventory;
// using HD_Helpers;
// using Libs.Models.MasterWorkCenter;
// using static Libs.Constants.WebApi;
// using System.IO;
// using Microsoft.Data.SqlClient;
// using WebAPI.Helpers;
// using Libs.Constants;
//
// namespace WebAPI.Services
// {
//     public class StockInventoryService : BaseServices
//     {
//         private readonly ApplicationDbContext _dbContext;
//         private readonly CommonServices _commonServices;
//         //private SystemAccount _account;
//         private readonly string tableName = SCREENS.StockInventory;
//
//         public StockInventoryService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, IConfiguration config, CommonServices commonService) : base(accesor, config)
//         {
//             _dbContext = dbContext;
//             _commonServices = commonService;
//         }
//
//         /// <summary>
//         /// Lay danh sach ngon ngu Control app va danh sach kho
//         /// </summary>
//         /// <param name="langCode"></param>
//         /// <param name="controlCode"></param>
//         /// <returns></returns>
//         public async Task<StockInventoryControlModel> GetListWH(string langCode, string controlCode)
//         {
//             var result = GetInventoryControl(_dbContext, langCode, controlCode);
//             if (result == null)
//             {
//                 //return res.OnException(responseCode: 400, data: result);
//             }
//             return result;
//         }
//
//         private StockInventoryControlModel GetInventoryControl(ApplicationDbContext db, string langCode, string controlCode)
//         {
//             StockInventoryControlModel _inventoryControl = new StockInventoryControlModel();
//             //List<ItemMasterModel> lstItem = new List<ItemMasterModel>();
//
//             ////Lay danh sach item
//             //var resultItem = ListItemMaster(db);
//             //if (resultItem != null && resultItem.Count > 0)
//             //{
//             //    foreach (var item in resultItem)
//             //    {
//             //        lstItem.Add(new ItemMasterModel()
//             //        {
//             //            ProductCode = item.ProductCode,
//             //            ProductName = item.ProductName,
//             //            InternalCode = item.InternalCode,
//             //            Irfid = item.Irfid,
//             //            Classification = item.Classification
//             //        });
//             //    }
//
//             //    _inventoryControl.ListItemMaster = lstItem;
//             //}
//             //else
//             //{
//             //    return null;
//             //}
//
//             //Lay danh sach kho
//             List<MasterWorkCenterModel> lstWH = new List<MasterWorkCenterModel>();
//             var resultLang = SelectWarehouse(db);
//             if (resultLang != null && resultLang.Count > 0)
//             {
//                 foreach (var item in resultLang)
//                 {
//                     lstWH.Add(new MasterWorkCenterModel()
//                     {
//                         Code = item.WorkCenterCode,
//                         Name = item.WorkCenterName,
//                         Type = item.WarehouseType,
//                         Description = item.Description
//                     });
//                 }
//             }
//             _inventoryControl.ListWarehouse = lstWH;
//
//             return _inventoryControl;
//         }
//
//         private List<DataAccess.MasterWorkCenter> SelectWarehouse(ApplicationDbContext db)
//         {
//             string SQL = $"SELECT * FROM MasterWorkCenter A WHERE A.[Group] = '{WorkCenterGroup.Warehouse}' ";
//             SQL += _commonServices.SqlWithFactoryAndDepartment(db);
//
//             var result = db.MasterWorkCenters.FromSqlRaw(SQL).AsNoTracking().ToList();
//             return result;
//         }
//
//         private List<DataAccess.MasterItem> ListItemMaster(ApplicationDbContext db)
//         {
//             string SQL = $"SELECT * FROM MasterItems A ";
//
//             var result = db.MasterItems.FromSqlRaw(SQL).AsNoTracking().ToList();
//             return result;
//         }
//
//         /// <summary>
//         /// Luu Inventory
//         /// </summary>
//         /// <param name="data"></param>
//         /// <param name="user"></param>
//         /// <returns></returns>
//         public async Task<int> SaveInventory(StockInventoryUpsertModel data)
//         {
//             var result = SaveData(_dbContext, data);
//             if (result != 0)
//             {
//                 //return res.OnException(responseCode: 400, data: result);
//             }
//             return 1;
//         }
//
//         private int SaveData(ApplicationDbContext db, StockInventoryUpsertModel data)
//         {
//             using (var trans = db.Database.BeginTransaction())
//             {
//                 try
//                 {
//                     foreach (var input in data.ListDataInventory)
//                     {
//                         var itemP = _commonServices.GetMasterItemByProductCode(db, input.ProductCode);
//                         var item = db.StockInventories.AsNoTracking()
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .FirstOrDefault(a => a.ProductCode == input.ProductCode
//                                                  && a.WarehouseCode == input.WarehouseCode
//                                                  && a.LocationCode == input.LocationCode
//                                                  && a.LotNo == input.LotNo);
//                         var reportItem = db.StockReportInventories
//                             .FirstOrDefault(r => r.ProductCode == input.ProductCode
//                                                  && r.WarehouseCode == input.WarehouseCode
//                                                  && r.LocationCode == input.LocationCode
//                                                  && r.LotNo == input.LotNo);
//                         if (item != null)
//                         {
//                             item.QuantityStock = reportItem?.EndQty ?? 0;
//                             item.Quantity += input.Quantity ?? 0;
//                             item.QuantityCheck = input.Quantity - item.QuantityStock;
//                             item.ModDateTime = DateTime.Now;
//                             item.UpdateBy = _userName;
//                             item.UpdVesionNo += 1;
//
//                             db.Entry(item).State = EntityState.Modified;
//                         }
//                         else
//                         {
//                             StockInventory inventoryItem = new StockInventory();
//                             inventoryItem.ProductCode = itemP?.ProductCode ?? input.ProductCode;
//                             inventoryItem.WarehouseCode = input.WarehouseCode;
//                             inventoryItem.QuantityStock = reportItem?.EndQty ?? 0;
//                             inventoryItem.QuantityCheck = input.Quantity - inventoryItem.QuantityStock;
//                             inventoryItem.LocationCode = input.LocationCode;
//                             inventoryItem.LotNo = input.LotNo;
//                             inventoryItem.InventoryDate = input.InventoryDate;
//                             inventoryItem.Status = StockStatus.StockNotUpdate;
//                             inventoryItem.Quantity = input.Quantity ?? 0;
//                             inventoryItem.AddDateTime = DateTime.Now;
//                             inventoryItem.CreateBy = _userName;
//                             inventoryItem.UpdVesionNo = 0;
//                             inventoryItem.FactoryCode = _account.FactoryId;
//                             inventoryItem.DepartmentCode = _account.DepartmentId;
//                             db.StockInventories.Add(inventoryItem);
//                         }
//
//                         db.SaveChanges();
//                     }
//
//                     trans.Commit();
//                     return 0;
//                 }
//                 catch (Exception ex)
//                 {
//                     trans.Rollback();
//                     return -1;
//                 }
//             }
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
//             var listSearch = dictionaryData.ConvertToListSearch();
//
//             foreach (var searchItem in listSearch)
//             {
//                 if (searchItem.ItemCode == "TaxKubu")
//                 {
//                     searchItem.ItemValue = TaxTypeDictionary.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue))
//                         .Key;
//                 }
//             }
//             var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, tableName, listSearch, pageSize: pageSize, pageIndex: pageIndex);
//
//             return dynamicList;
//         }
//
//         /// <summary>
//         /// delete item
//         /// </summary>
//         /// <param name="id"></param>
//         /// <returns></returns>
//         public async Task Delete(int id)
//         {
//             var item = await _dbContext.StockInventories.FirstOrDefaultAsync(a => a.Id == id);
//             if (item != null)
//             {
//                 _dbContext.StockInventories.Remove(item);
//
//                 var reportItem = await _dbContext.StockReportInventories
//                     .FirstOrDefaultAsync(r => r.ProductCode == item.ProductCode
//                                               && r.WarehouseCode == item.WarehouseCode
//                                               && r.LotNo == item.LotNo);
//                 if (reportItem != null)
//                 {
//                     var quantityCheck = item.QuantityCheck ?? 0;
//                     var quantity = item.Quantity ?? 0;
//
//                     if (quantityCheck != 0)
//                     {
//                         reportItem.EndQty -= quantityCheck;
//                     }
//
//                     if (quantity != 0)
//                     {
//                         reportItem.QuantityShip += quantity;
//                     }
//
//                     reportItem.ModDateTime = DateTime.Now;
//                     reportItem.UpdateBy = _userName;
//                     reportItem.UpdVesionNo += 1;
//
//                     _dbContext.StockReportInventories.Update(reportItem);
//                 }
//
//                 await _dbContext.SaveChangesAsync();
//             }
//             else
//             {
//                 //return res.OnException(responseCode: 409,
//                     //message: "Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại.");
//             }
//         }
//
//         public async Task<StockInventoryViewModel> GetModalData(int id)
//         {
//             // Declare Modal Data
//             var modalData = new StockInventoryViewModel();
//
//             var stockIn = await _dbContext.StockInventories.FirstOrDefaultAsync(a => a.Id == id);
//             if (stockIn != null)
//             {
//                 modalData.Id = stockIn.Id;
//                 modalData.InventoryDate = stockIn.InventoryDate != null
//                     ? stockIn.InventoryDate.Value.ToString("yyyy-MM-dd")
//                     : null;
//                 modalData.ProductCode = stockIn.ProductCode;
//                 modalData.WarehouseCode = stockIn.WarehouseCode;
//                 modalData.LotNo = stockIn.LotNo;
//                 //modalData.Quantity = stockIn.Quantity.ToString(NUMBER_FORMAT);
//             }
//
//             modalData.InventoryDates = await _commonServices.GetInventoryPeriodCombobox(_dbContext);
//
//             return modalData;
//         }
//
//         public async Task<bool> UpdateInventory(DateTime inventoryDate)
//         {
//             try
//             {
//                 var listInventory = new List<StockInventory>();
//                 var newInventoryItems = new List<StockReportInventory>();
//                 var listReportStock = new List<StockReportInventory>();
//
//                 var inventory = await _dbContext.StockInventories
//                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                     .Where(a => a.InventoryDate.Value.Day == inventoryDate.Day)
//                     .ToListAsync();
//
//                 foreach (var item in inventory)
//                 {
//                     item.Status = StockStatus.StockIsUpdate;
//                     item.UpdateBy = _userName;
//                     item.ModDateTime = DateTime.Now;
//                     item.UpdVesionNo += 1;
//
//                     var reportStock = await _dbContext.StockReportInventories
//                         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                         .FirstOrDefaultAsync(a =>
//                             a.ProductCode == item.ProductCode && a.WarehouseCode == item.WarehouseCode && a.LocationCode == item.LocationCode &&
//                             a.LotNo == item.LotNo);
//
//                     if (reportStock != null)
//                     {
//                         // Kiểm tra giá trị null
//                         var currentQty = item.Quantity ?? 0; // Số lượng thực tế từ item
//                         var reportEndQty = reportStock?.EndQty ?? 0; // Số lượng tồn kho hiện tại
//
//                         var quantityDifference = currentQty - reportEndQty; // Tính chênh lệch
//
//                         if (quantityDifference != 0)
//                         {
//                             reportStock.EndQty = (reportStock.EndQty + quantityDifference) <= 0 ? 0 : (reportStock.EndQty + quantityDifference); // Cập nhật số lượng tồn kho
//                             reportStock.QuantityShip = (reportStock.QuantityShip - quantityDifference) <= 0 ? 0 : (reportStock.QuantityShip - quantityDifference); // Cập nhật số lượng xuất kho
//
//                             //// Kiểm tra nếu số lượng chênh lệch là âm
//                             //if (quantityDifference < 0) // Nếu số lượng thực tế nhỏ hơn tồn kho
//                             //{
//                             //    // Nếu tồn kho (QuantityShip) đủ để trừ
//                             //    if (reportStock.QuantityShip >= Math.Abs(quantityDifference))
//                             //    {
//                             //        reportStock.QuantityShip -= Math.Abs(quantityDifference); // Giảm QuantityShip
//                             //    }
//                             //    else
//                             //    {
//                             //        // Nếu không đủ, chỉ cập nhật đến 0
//                             //        reportStock.QuantityShip = 0;
//                             //    }
//                             //}
//                             //else // Nếu số lượng thực tế lớn hơn tồn kho
//                             //{
//                             //    reportStock.Quantity += Math.Abs(quantityDifference); // Tăng Quantity
//                             //}
//
//                             // Cập nhật thông tin sửa đổi
//                             reportStock.ModDateTime = DateTime.Now;
//                             reportStock.UpdateBy = _userName;
//                             reportStock.UpdVesionNo += 1;
//
//                             listReportStock.Add(reportStock);
//                         }
//                     }
//                     else
//                     {
//                         // Tạo mới bản ghi trong StockReportInventory
//                         StockReportInventory newReportStock = new StockReportInventory
//                         {
//                             ProductCode = item.ProductCode,
//                             WarehouseCode = item.WarehouseCode,
//                             LocationCode = item.LocationCode,
//                             LotNo = item.LotNo,
//                             StartQty = 0,
//                             Quantity = item.Quantity ?? 0,
//                             QuantityNg = 0,
//                             QuantityShip = 0,
//                             EndQty = item.Quantity ?? 0,
//                             StockInDate = item.InventoryDate,
//                             Period = inventoryDate.ToString("dd/MM/yyyy"),
//                             AddDateTime = DateTime.Now,
//                             CreateBy = _userName,
//                             UpdVesionNo = 0,
//                             FactoryCode = _account.FactoryCode,
//                             DepartmentCode = _account.DepartmentCode
//                         };
//                         newInventoryItems.Add(newReportStock);
//                     }
//
//                     listInventory.Add(item);
//                 }
//
//                 // Cập nhật dữ liệu
//                 _dbContext.StockInventories.UpdateRange(listInventory);
//                 _dbContext.StockReportInventories.UpdateRange(listReportStock);
//                 await _dbContext.StockReportInventories.AddRangeAsync(newInventoryItems);
//
//                 await _dbContext.SaveChangesAsync();
//             }
//             catch (Exception e)
//             {
//                 Console.WriteLine(e);
//                 throw;
//             }
//
//             return true;
//         }
//     }
// }
