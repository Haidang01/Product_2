// using Microsoft.AspNetCore.Http;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Configuration;
// using WebAPI.DataAccess;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.Language;
// using Libs.Models.StockTransfer;
// using Libs.Constants;
// using HD_Helpers;
// using Libs.Models.MasterWorkCenter;
// using OfficeOpenXml;
// using System.IO;
// using static Libs.Constants.WebApi;
// using Microsoft.Data.SqlClient;
// using WebAPI.Helpers;
// using WebAPI.Exceptions;
// using System.Dynamic;
// using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
//
// namespace WebAPI.Services
// {
//     public class StockTransferService : BaseServices
//     {
//         private readonly ApplicationDbContext _dbContext;
//         private CommonServices _commonServices;
//         private readonly string templateFilePath = FilePath.StockTransfer_TemplateImport;
//         private readonly string tableName = SCREENS.StockTransfer;
//
//         public StockTransferService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
//         {
//             _dbContext = dbContext;
//             _commonServices = commonServices;
//         }
//
//         /// <summary>
//         /// Lay danh sach ngon ngu Control app va danh sach kho
//         /// </summary>
//         /// <param name="langCode"></param>
//         /// <param name="controlCode"></param>
//         /// <returns></returns>
//         public async Task<StockTransferControlModel> GetListWH(string langCode, string controlCode)
//         {
//             var result = GetChangeLocationControl(_dbContext, langCode, controlCode);
//             if (result == null)
//             {
//                 //return res.OnException(responseCode: 400, data: result);
//             }
//             return result;
//         }
//
//         private StockTransferControlModel GetChangeLocationControl(ApplicationDbContext db, string langCode, string controlCode)
//         {
//             StockTransferControlModel _changeLocationControl = new StockTransferControlModel();
//             List<LangControlModel> lstLangControl = new List<LangControlModel>();
//
//             //Lay danh sach ngon ngu Control app
//             //var resultLangControl = SelectLangControl(db, langCode, controlCode);
//             //if (resultLangControl != null && resultLangControl.Count > 0)
//             //{
//             //    foreach (var item in resultLangControl)
//             //    {
//             //        lstLangControl.Add(new LangControlModel()
//             //        {
//             //            LangCode = item.LanguageCode,
//             //            ControlCode = item.ControlCode,
//             //            Contents = item.Contents
//             //        });
//             //    }
//
//             //    _changeLocationControl.ListLangControl = lstLangControl;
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
//                         Type = item.Type,
//                         Description = item.Description
//                     });
//                 }
//             }
//             _changeLocationControl.ListWarehouse = lstWH;
//
//             return _changeLocationControl;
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
//         /// <summary>
//         /// Lay danh sach Delivery
//         /// </summary>
//         /// <param name="fromDate"></param>
//         /// <param name="toDate"></param>
//         /// <returns></returns>
//         public async Task<List<StockTransferUpsertModel>> GetListDelivery(DateTime? fromDate, DateTime? toDate, string fromWH, string toWH)
//         {
//             List<StockTransferUpsertModel> lstDelivery = new List<StockTransferUpsertModel>();
//             var result = SelectDelivery(_dbContext, fromDate, toDate, fromWH, toWH);
//             if (result != null && result.Count > 0)
//             {
//                 foreach (var item in result)
//                 {
//                     var i = _commonServices.GetMasterItemByProductCode(_dbContext, item.ProductCode);
//                     var qtyChanged = GetQuantityChanged(_dbContext, item.DeliveryNo, item.ProductCode);    //lay so luong da chuyen
//
//                     if (item.QuantityPlan > qtyChanged)
//                     {
//                         lstDelivery.Add(new StockTransferUpsertModel()
//                         {
//                             DeliveryNo = item.DeliveryNo,
//                             DeliveryDate = item.DeliveryDate.ToString("MM/dd/yyyy"),
//                             ProductCode = i.ProductCode,
//                             ProductName = i.ProductName,
//                             RfidCode = i.Irfid,
//                             QuantityPlan = item.QuantityPlan,
//                             Quantity = qtyChanged,
//                             WarehouseCode = item.WarehouseCode,
//                             WarehouseFromName = _commonServices.GetMasterWorkCenterByCode(_dbContext, item.WarehouseCode).WorkCenterName,
//                             DestinationCode = item.DestinationCode,
//                             WarehouseToName = _commonServices.GetMasterWorkCenterByCode(_dbContext, item.DestinationCode).WorkCenterName, 
//                         });
//                     }
//                 }
//
//                 if (lstDelivery == null || lstDelivery.Count <= 0)
//                 {
//                     //return res.OnException(responseCode: 400, data: lstDelivery);
//                 }
//                 return lstDelivery;
//             }
//             else
//             {
//                 //return res.OnException(responseCode: 400, data: lstDelivery);
//                 return null;
//             }
//         }
//
//         private List<StockTransfer> SelectDelivery(ApplicationDbContext db, DateTime? fromDate, DateTime? toDate, string fromWH, string toWH)
//         {
//             string SQL = $"SELECT * FROM StockTransfer A WHERE 1 = 1 ";
//             SQL += fromDate == null ? "" : $"AND A.[DeliveryDate] >= '{fromDate}' ";
//             SQL += toDate == null ? "" : $"AND A.[DeliveryDate] <= '{toDate}' ";
//             SQL += string.IsNullOrEmpty(fromWH) ? "" : $"AND A.[WarehouseCode] = '{fromWH}' ";
//             SQL += string.IsNullOrEmpty(toWH) ? "" : $"AND A.[DestinationCode] = '{toWH}' ";
//             SQL += _commonServices.SqlWithFactoryAndDepartment(db);
//
//             var result = db.StockTransfers.FromSqlRaw(SQL).AsNoTracking().ToList();
//             return result;
//         }
//
//         private decimal GetQuantityChanged(ApplicationDbContext db, string delivery, string itemCode)
//         {
//             string SQL = $"SELECT * FROM StockTransfer A WHERE 1 = 1 ";
//             SQL += string.IsNullOrEmpty(delivery) ? "" : $"AND A.[DeliveryNo] = '{delivery}' ";
//             SQL += string.IsNullOrEmpty(itemCode) ? "" : $"AND A.[ProductCode] = '{itemCode}' ";
//             SQL += _commonServices.SqlWithFactoryAndDepartment(db);
//
//             var result = db.StockTransfers.FromSqlRaw(SQL).AsNoTracking().ToList().Sum(a => a.Quantity);
//             return result;
//         }
//
//         /// <summary>
//         /// Luu chuyen kho
//         /// </summary>
//         /// <param name="data"></param>
//         /// <param name="user"></param>
//         /// <returns></returns>
//         public async Task<int> SaveWarehouseTransfer(List<StockTransferUpsertModel> data, string user)
//         {
//             string msgError = string.Empty;
//             var result = await SaveData(_dbContext, data, user);
//             if (result.ResponseCode != 0)
//             {
//                 //return res.OnException(responseCode: 400, data: res.ResponseCode, message: res.Message);
//             }
//
//             return 1;
//         }
//
//         private async Task<ServiceResponseModel> SaveData(ApplicationDbContext db, List<StockTransferUpsertModel> data,
//             string user)
//         {
//             ServiceResponseModel res = new();
//             using (var trans = db.Database.BeginTransaction())
//             {
//                 try
//                 {
//                     string errorList = "";
//                     var rowIndex = 0;
//                     StockReportInventory inventoryUpload = new();
//                     foreach (var change in data)
//                     {
//                         rowIndex++;
//                         string errorItem = "";
//
//                         DateTime changeDate = string.IsNullOrEmpty(change.DeliveryDate)
//                             ? DateTime.Now
//                             : Convert.ToDateTime(change.DeliveryDate);
//
//                         var itemP = _commonServices.GetMasterItemByProductCode(db, change.ProductCode);
//                         var itemWHF = _commonServices.GetMasterWorkCenterByCode(db, change.WarehouseCode);
//                         var itemWHT = _commonServices.GetMasterWorkCenterByCode(db, change.DestinationCode);
//                         var itemLF = _commonServices.GetMasterLocationByCode(db, change.FromLocationCode);
//                         var itemLT = _commonServices.GetMasterLocationByCode(db, change.ToLocationCode);
//                         if (itemP == null)
//                         {
//                             errorItem += $"Mã sản phẩm {change.ProductCode} không tồn tại trên hệ thống. Vui lòng kiểm tra lại!";
//                         }
//
//                         if (itemWHF == null)
//                         {
//                             errorItem += $"Mã kho đi {change.WarehouseCode} không tồn tại trên hệ thống. Vui lòng kiểm tra lại!";
//                         }
//                         if (itemLF == null)
//                         {
//                             errorItem += $"Mã vị trí đi {change.FromLocationCode} không tồn tại trên hệ thống. Vui lòng kiểm tra lại!";
//                         }
//
//                         if (itemWHT == null)
//                         {
//                             errorItem += $"Mã kho đến {change.DestinationCode} không tồn tại trên hệ thống. Vui lòng kiểm tra lại!";
//                         }
//                         if (itemLT == null)
//                         {
//                             errorItem += $"Mã vị trí đến {change.ToLocationCode} không tồn tại trên hệ thống. Vui lòng kiểm tra lại!";
//                         }
//
//                         if (errorItem != "")
//                         {
//                             errorList += $"Dòng thứ {rowIndex}: {errorItem}{Environment.NewLine}";
//                         }
//
//                         if (errorList != "")
//                         {
//                             continue;
//                         }
//
//                         var item = db.StockTransfers.AsNoTracking()
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .FirstOrDefault(a =>
//                                 a.DeliveryNo == change.DeliveryNo
//                                 && a.DeliveryDate.Year == changeDate.Year && a.DeliveryDate.Month == changeDate.Month &&
//                                 a.DeliveryDate.Day == changeDate.Day && a.ProductCode == change.ProductCode &&
//                                 a.WarehouseCode == change.WarehouseCode && a.FromLocationCode == change.FromLocationCode &&
//                                 a.DestinationCode == change.DestinationCode && a.ToLocationCode == change.ToLocationCode);
//                         if (item != null) //Co chi thi
//                         {
//                             var itemPF = db.StockReportInventories.AsNoTracking()
//                                 .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                                 .FirstOrDefault(a =>
//                                     a.ProductCode == change.ProductCode &&
//                                     a.WarehouseCode == change.WarehouseCode && 
//                                     a.LocationCode == change.FromLocationCode &&
//                                     a.LotNo == change.LotNo);
//                             if ((itemPF?.EndQty ?? 0) >=
//                                 change.Quantity) //Check so luong item trong kho du hay khong so voi chi thi
//                             {
//                                 //tru so luong item trong kho hien tai
//                                 itemPF.QuantityShip += change.Quantity;
//                                 var endQty = itemPF.StartQty + itemPF.Quantity - itemPF.QuantityNg -
//                                              itemPF.QuantityShip;
//                                 itemPF.EndQty = endQty <= 0 ? 0 : endQty;
//                                 itemPF.TotalOut += change.Quantity;
//                                 itemPF.UpdatedDateTime = DateTime.Now;
//                                 itemPF.UpdatedBy = _userName;
//                                 itemPF.FactoryCode = _account.FactoryCode;
//                                 itemPF.DepartmentCode = _account.DepartmentCode;
//                                 itemPF.UpdatedVersionNo += 1;
//
//                                 db.Entry(itemPF).State = EntityState.Modified;
//
//                                 await _commonServices.StockUpsertInventoryOut(_dbContext,
//                                     productCode: change.ProductCode,
//                                     warehouseCode: change.WarehouseCode,
//                                     locationCode: change.FromLocationCode,
//                                     quantityShip: change.Quantity, lotNo: change.LotNo,
//                                     stockType: StockType.StockTransfer);
//
//                                 //cong so luong item vao kho chuyen den
//                                 await _commonServices.StockUpsertInventoryIn(_dbContext,
//                                     productCode: change.ProductCode,
//                                     warehouseCode: change.DestinationCode,
//                                     locationCode: change.ToLocationCode,
//                                     quantity: change.Quantity, lotNo: change.LotNo,
//                                     stockInDate: DateTime.Parse(change.DeliveryDate),
//                                     stockType: StockType.StockTransfer);
//
//                                 var itemDetail0 = db.StockTransferDetails.AsNoTracking()
//                                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                                     .FirstOrDefault(a => a.DeliveryNo == change.DeliveryNo &&
//                                                          a.DeliveryDate.Year == changeDate.Year &&
//                                                          a.DeliveryDate.Month == changeDate.Month &&
//                                                          a.DeliveryDate.Day == changeDate.Day &&
//                                                          a.ProductCode == change.ProductCode &&
//                                                          a.WarehouseCode == change.WarehouseCode &&
//                                                          a.FromLocationCode == change.FromLocationCode &&
//                                                          a.DestinationCode == change.DestinationCode &&
//                                                          a.ToLocationCode == change.ToLocationCode &&
//                                                          a.LotNo == change.LotNo && a.Quantity == 0);
//                                 if (itemDetail0 != null)
//                                 {
//                                     itemDetail0.DeliveryNo = change.DeliveryNo;
//                                     itemDetail0.ProductCode = itemP?.ProductCode;
//                                     itemDetail0.QuantityPlan = change.QuantityPlan;
//                                     itemDetail0.Quantity = change.Quantity;
//                                     itemDetail0.Remaining = item.Remaining - itemDetail0.Quantity <= 0
//                                         ? 0
//                                         : item.Remaining - itemDetail0.Quantity;
//                                     itemDetail0.DeliveryDate = changeDate;
//                                     itemDetail0.WarehouseCode = itemWHF?.WorkCenterCode;
//                                     itemDetail0.LotNo = change.LotNo;
//                                     itemDetail0.WarehouseType = itemWHF?.WarehouseType;
//                                     itemDetail0.DestinationCode = itemWHT?.WorkCenterCode;
//                                     itemDetail0.DestinationType = itemWHT?.WarehouseType;
//                                     itemDetail0.FromLocationCode = itemLF?.LocationCode;
//                                     itemDetail0.ToLocationCode = itemLT?.LocationCode;
//                                     itemDetail0.CreatedDateTime = DateTime.Now;
//                                     itemDetail0.CreatedBy = _userName;
//                                     itemDetail0.UpdatedVersionNo += 1;
//                                     itemDetail0.TransferId = item.Id;
//                                     itemDetail0.FactoryCode = _account.FactoryCode;
//                                     itemDetail0.DepartmentCode = _account.DepartmentCode;
//
//                                     db.Entry(itemDetail0).State = EntityState.Modified;
//
//                                     item.Quantity += change.Quantity;
//                                     item.Remaining = item.QuantityPlan - item.Quantity;
//                                     item.UpdatedDateTime = DateTime.Now;
//                                     item.FactoryCode = _account.FactoryCode;
//                                     item.DepartmentCode = _account.DepartmentCode;
//                                     item.UpdatedBy = _userName;
//                                     item.UpdatedVersionNo += 1;
//
//                                     db.Entry(item).State = EntityState.Modified;
//                                 }
//                                 else
//                                 {
//                                     StockTransferDetail changeDetail = new();
//                                     changeDetail.DeliveryNo = change.DeliveryNo;
//                                     changeDetail.ProductCode = itemP?.ProductCode;
//                                     changeDetail.QuantityPlan = change.QuantityPlan;
//                                     changeDetail.Quantity = change.Quantity;
//                                     changeDetail.Remaining = item.Remaining - changeDetail.Quantity <= 0
//                                         ? 0
//                                         : item.Remaining - changeDetail.Quantity;
//                                     changeDetail.DeliveryDate = changeDate;
//                                     changeDetail.WarehouseCode = itemWHF?.WorkCenterCode;
//                                     changeDetail.WarehouseType = itemWHF?.Type;
//                                     changeDetail.DestinationCode = itemWHT?.WorkCenterCode;
//                                     changeDetail.FromLocationCode = itemLF?.LocationCode;
//                                     changeDetail.ToLocationCode = itemLT?.LocationCode;
//                                     changeDetail.LotNo = change.LotNo;
//                                     changeDetail.DestinationType = itemWHT?.Type;
//                                     changeDetail.NumberTransfer =
//                                         item.NumberTransfer == null ? 1 : item.NumberTransfer.Value + 1;
//                                     changeDetail.CreatedDateTime = DateTime.Now;
//                                     changeDetail.CreatedBy = _userName;
//                                     changeDetail.FactoryCode = _account.FactoryCode;
//                                     changeDetail.DepartmentCode = _account.DepartmentCode;
//                                     changeDetail.UpdatedVersionNo = 0;
//                                     changeDetail.TransferId = item.Id;
//
//                                     db.StockTransferDetails.Add(changeDetail);
//
//                                     item.Quantity += change.Quantity;
//                                     item.Remaining = item.QuantityPlan - item.Quantity;
//                                     item.NumberTransfer =
//                                         item.NumberTransfer == null ? 1 : item.NumberTransfer.Value + 1;
//                                     item.UpdatedDateTime = DateTime.Now;
//                                     item.FactoryCode = _account.FactoryCode;
//                                     item.DepartmentCode = _account.DepartmentCode;
//                                     item.UpdatedBy = _userName;
//                                     item.UpdatedVersionNo += 1;
//
//                                     db.Entry(item).State = EntityState.Modified;
//                                 }
//                             }
//                             else
//                             {
//                                 if (data.Count() == 1)
//                                 {
//                                     trans.Rollback();
//                                     res.ResponseCode = 1;
//                                     res.Message = "Không đủ số lượng trong kho";
//                                     return res;
//                                 }
//                             }
//                         }
//                         else //ngoai chi thi
//                         {
//                             var itemPF = inventoryUpload;
//                             if (itemPF.Id == 0)
//                             {
//                                 itemPF = db.StockReportInventories.AsNoTracking()
//                                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                                     .FirstOrDefault(a => a.ProductCode == change.ProductCode
//                                                          && a.WarehouseCode == change.WarehouseCode
//                                                          && a.LocationCode == change.FromLocationCode
//                                                          && a.LotNo == change.LotNo);
//                             }
//
//                             if ((itemPF?.EndQty ?? 0) >= change.Quantity) //Check so luong item trong kho du hay khong so voi chi thi
//                             {
//                                 await _commonServices.StockUpsertInventoryOut(db, productCode: change.ProductCode,
//                                      warehouseCode: change.WarehouseCode,
//                                      locationCode: change.FromLocationCode, quantityShip: change.Quantity, lotNo: change.LotNo, stockType: StockType.StockTransfer);
//
//                                 await _commonServices.StockUpsertInventoryIn(db, productCode: change.ProductCode,
//                                      warehouseCode: change.DestinationCode, locationCode: change.ToLocationCode, quantity: change.Quantity, lotNo: change.LotNo, stockInDate: DateTime.Parse(change.DeliveryDate), stockType: StockType.StockTransfer);
//
//                                 //cong so luong item vao kho chuyen den
//                                 StockTransfer changeLocation = new();
//                                 changeLocation.DeliveryNo = change.DeliveryNo;
//                                 changeLocation.DeliveryDate = changeDate;
//                                 changeLocation.ProductCode = itemP?.ProductCode;
//                                 changeLocation.WarehouseCode = itemWHF?.WorkCenterCode;
//                                 changeLocation.WarehouseType = itemWHF?.Type;
//                                 changeLocation.QuantityPlan = change.QuantityPlan;
//                                 changeLocation.Quantity = change.Quantity;
//                                 changeLocation.Remaining = (changeLocation.QuantityPlan - changeLocation.Quantity) < 0
//                                     ? 0
//                                     : (changeLocation.QuantityPlan - changeLocation.Quantity);
//                                 changeLocation.DestinationCode = itemWHT?.WorkCenterCode;
//                                 changeLocation.DestinationType = itemWHT?.Type;
//                                 changeLocation.FromLocationCode = itemLF?.LocationCode;
//                                 changeLocation.ToLocationCode = itemLT?.LocationCode;
//                                 changeLocation.NumberTransfer = 1;
//                                 changeLocation.FactoryCode = _account.FactoryCode;
//                                 changeLocation.DepartmentCode = _account.DepartmentCode;
//                                 changeLocation.CreatedDateTime = DateTime.Now;
//                                 changeLocation.CreatedBy = _userName;
//                                 changeLocation.UpdatedVersionNo = 0;
//
//                                 db.StockTransfers.Add(changeLocation);
//                                 db.SaveChanges();
//
//                                 StockTransferDetail changeDetail = new();
//                                 changeDetail.DeliveryNo = change.DeliveryNo;
//                                 changeDetail.ProductCode = itemP?.ProductCode;
//                                 changeDetail.QuantityPlan = change.QuantityPlan;
//                                 changeDetail.Quantity = change.Quantity;
//                                 changeDetail.Remaining = (changeLocation.QuantityPlan - changeLocation.Quantity) < 0
//                                     ? 0
//                                     : (changeLocation.QuantityPlan - changeLocation.Quantity);
//                                 changeDetail.DeliveryDate = changeDate;
//                                 changeDetail.WarehouseCode = itemWHF?.WorkCenterCode;
//                                 changeDetail.WarehouseType = itemWHF?.Type;
//                                 changeDetail.DestinationCode = itemWHT?.WorkCenterCode;
//                                 changeDetail.DestinationType = itemWHT?.Type;
//                                 changeDetail.FromLocationCode = itemLF?.LocationCode;
//                                 changeDetail.ToLocationCode = itemLT?.LocationCode;
//                                 changeDetail.NumberTransfer = 1;
//                                 changeDetail.LotNo = change.LotNo;
//                                 changeDetail.CreatedDateTime = DateTime.Now;
//                                 changeDetail.CreatedBy = _userName;
//                                 changeDetail.UpdatedVersionNo = 0;
//                                 changeDetail.FactoryCode = _account.FactoryCode;
//                                 changeDetail.DepartmentCode = _account.DepartmentCode;
//                                 changeDetail.TransferId = changeLocation.Id;
//
//                                 db.StockTransferDetails.Add(changeDetail);
//                             }
//                             else
//                             {
//                                 if (data.Count() == 1)
//                                 {
//                                     trans.Rollback();
//                                     res.ResponseCode = 1;
//                                     res.Message = "Không đủ số lượng trong kho";
//                                     return res;
//                                 }
//                             }
//                         }
//
//                         db.SaveChanges();
//                     }
//
//                     trans.Commit();
//                     res.ResponseCode = 0;
//                     res.Message = string.Empty;
//                     return res;
//                 }
//                 catch (Exception ex)
//                 {
//                     trans.Rollback();
//                     res.ResponseCode = -1;
//                     res.Message = ex.Message;
//                     return res;
//                 }
//             }
//         }
//
//         /// <summary>
//         /// Search
//         /// </summary>
//         /// <param name="data"></param>
//         /// <returns></returns>
//         public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionarySearch, int pageSize, int pageIndex)
//         {
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//             var conditions = $"[Remaining] > 0";
//             var listSearch = dictionarySearch.ConvertToListSearch();
//             var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, tableName, listSearch, conditions, pageSize: pageSize, pageIndex: pageIndex);
//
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
//             using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             var model = HD_CoreHelper.GetDataDetail(connection, tableName, id);
//
//             return model;
//         }
//
//         /// <summary>
//         /// delete item
//         /// </summary>
//         /// <param name="id"></param>
//         /// <returns></returns>
//         public async Task Delete(int id)
//         {
//
//             var item = await _dbContext.StockTransfers.FirstOrDefaultAsync(a => a.Id == id);
//             if (item != null)
//             {
//                 var transferDetail = await _dbContext.StockTransferDetails.Where(a => a.TransferId == id).ToListAsync();
//                 if (transferDetail != null && transferDetail.Count > 0)
//                 {
//                     if (transferDetail.Sum(a => a.Quantity) > 0)
//                     {
//                         //return res.OnException(responseCode: 409, message: "Chỉ thị đã được nhập.");
//                     }
//                 }
//
//                 var itemInventoryWHTo = await _dbContext.StockReportInventories
//                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                     .FirstOrDefaultAsync(a =>
//                         a.ProductCode.Equals(item.ProductCode) && a.WarehouseCode.Equals(item.DestinationCode));
//                 if (itemInventoryWHTo != null)
//                 {
//                     itemInventoryWHTo.Quantity -= item.Quantity;
//                     var endQty = itemInventoryWHTo.StartQty + itemInventoryWHTo.Quantity -
//                                  itemInventoryWHTo.QuantityNg - itemInventoryWHTo.QuantityShip;
//                     itemInventoryWHTo.EndQty = endQty <= 0 ? 0 : endQty;
//                     itemInventoryWHTo.TotalIn -= item.Quantity;
//                     itemInventoryWHTo.UpdatedDateTime = DateTime.Now;
//                     itemInventoryWHTo.UpdatedBy = _userName;
//                     itemInventoryWHTo.UpdatedVersionNo += 1;
//
//                     _dbContext.Entry(itemInventoryWHTo).State = EntityState.Modified;
//                 }
//
//                 var itemInventoryWHFrom = await _dbContext.StockReportInventories
//                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                     .FirstOrDefaultAsync(a =>
//                         a.ProductCode.Equals(item.ProductCode) && a.WarehouseCode.Equals(item.WarehouseCode));
//                 if (itemInventoryWHFrom != null)
//                 {
//                     itemInventoryWHFrom.QuantityShip -= item.Quantity;
//                     var endQty = itemInventoryWHFrom.StartQty + itemInventoryWHFrom.Quantity -
//                                  itemInventoryWHFrom.QuantityNg - itemInventoryWHFrom.QuantityShip;
//                     itemInventoryWHFrom.EndQty = endQty <= 0 ? 0 : endQty;
//                     itemInventoryWHFrom.TotalOut -= item.Quantity;
//                     itemInventoryWHFrom.UpdatedDateTime = DateTime.Now;
//                     itemInventoryWHFrom.UpdatedBy = _userName;
//                     itemInventoryWHFrom.UpdatedVersionNo += 1;
//
//                     _dbContext.Entry(itemInventoryWHFrom).State = EntityState.Modified;
//                 }
//
//                 _dbContext.StockTransfers.Remove(item);
//                 await _dbContext.SaveChangesAsync();
//             }
//             else
//             {
//                 //return res.OnException(responseCode: 409,
//                 //message: "Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại.");
//             }
//
//             //return res.OnSuccess();
//         }
//
//         public async Task<int> Upsert1(StockTransferUpsertModel model)
//         {
//             ServiceResponseModel res = new ServiceResponseModel();
//             List<StockTransferUpsertModel> data = new List<StockTransferUpsertModel>();
//             data.Add(model);
//
//             if (model.WarehouseCode == model.DestinationCode)
//             {
//                 throw new HdsException(new Message(400, $"Kho đến và kho đi không được trùng nhau"));
//             }
//
//             if (!CheckWarehouse1(_dbContext, model.ProductCode, model.WarehouseCode, model.DestinationCode))
//             {
//                 throw new HdsException(new Message(400, $"Không thể chuyển kho từ {model.WarehouseFromName} sang {model.WarehouseToName}"));
//             }
//
//             string msgError = string.Empty;
//             res = await SaveData(_dbContext, data, string.Empty);
//             if (res.ResponseCode != 0)
//             {
//                 throw new HdsException(new Message(400, res.Message));
//             }
//
//             return 1;
//         }
//
//         private bool CheckWarehouse1(ApplicationDbContext db, string productCode, string warehouseFrom,
//             string warehouseTo)
//         {
//             var whf = _commonServices.GetMasterWorkCenterByCode(db, warehouseFrom);
//             var wht = _commonServices.GetMasterWorkCenterByCode(db, warehouseTo);
//             var prod = _commonServices.GetMasterItemByProductCode(db, productCode);
//
//             bool transferWH = false;
//             switch (whf.Type)
//             {
//                 case WarehouseType.Material:
//                     transferWH = wht.Type.Equals(WarehouseType.Material) || wht.Type.Equals(WarehouseType.Line);
//                     break;
//                 case WarehouseType.Line:
//                     if (prod.Classification.Equals(MasterItemType.Raw))
//                     {
//                         transferWH = wht.Type.Equals(WarehouseType.Line) || wht.Type.Equals(WarehouseType.Material);
//                     }
//                     else
//                     {
//                         transferWH = wht.Type.Equals(WarehouseType.Line) || wht.Type.Equals(WarehouseType.Product);
//                     }
//
//                     break;
//                 case WarehouseType.Product:
//                     transferWH = wht.Type.Equals(WarehouseType.Product) || wht.Type.Equals(WarehouseType.Line);
//                     break;
//             }
//
//             return transferWH;
//         }
//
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
//                 HD_CoreHelper.ValidateUpsert(connection, transaction, tableName, data, "Mã chuyển kho");
//
//                 var expandoDict = new Dictionary<string, object>(data, StringComparer.OrdinalIgnoreCase);
//                 if (expandoDict["WarehouseCode"] == expandoDict["DestinationCode"])
//                 {
//                     throw new HdsException(new Message(400, $"Kho đến và kho đi không được trùng nhau"));
//                 }
//
//                 if (!CheckWarehouse(connection, expandoDict["ProductCode"].ToString(), expandoDict["WarehouseCode"].ToString(), expandoDict["DestinationCode"].ToString(), transaction, _userName))
//                 {
//                     throw new HdsException(new Message(400, $"Không thể chuyển kho từ {expandoDict["WarehouseCode"]} sang {expandoDict["DestinationCode"]}"));
//                 }
//
//                 //HD_CoreHelper.UpsertDataDetail(connection, transaction, tableName, data, _userName, stockInOutType: "In");
//                 var condition = $"[DeliveryNo]=N'{expandoDict["DeliveryNo"]}' AND [DeliveryDate]=N'{expandoDict["DeliveryDate"]}' AND [WarehouseCode]=N'{expandoDict["WarehouseCode"]}' AND [DestinationCode]=N'{expandoDict["DestinationCode"]}'";
//                 var item = HD_CoreHelper.GetDataByConditions(connection, tableName, transaction, condition: condition, user: _userName);
//                 if (item == null)
//                 {
//                     condition = $"[ProductCode]=N'{expandoDict["ProductCode"]}' AND [WarehouseCode]=N'{expandoDict["WarehouseCode"]}' AND [LotNo]=N'{expandoDict["LotNo"]}'";
//                     var itemPF = HD_CoreHelper.GetDataByConditions(connection, "StockReportInventory", transaction, condition: condition, user: _userName);
//                     if (itemPF != null)
//                     {
//                         expandoDict.TryGetValue("Quantity", out object qty);
//                         qty = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(qty?.ToString()) ? "0" : qty);
//                         if (decimal.Parse((itemPF?.EndQty ?? "0").ToString()) >= decimal.Parse(qty.ToString()))
//                         {
//                             errorList += HD_CoreHelper.StockUpsertInventory(connection, "StockReportInventory", expandoDict, "Transfer", transaction, _userName);
//
//                             HD_CoreHelper.UpsertData(connection, transaction, tableName, data, _userName);
//                         }
//                         else
//                         {
//                             await transaction.RollbackAsync();
//                             throw new HdsException(new Message(400, $"Sản phẩm {expandoDict["ProductCode"]} không đủ số lượng trong kho {expandoDict["WarehouseCode"]}"));
//                         }
//                     }
//                     else
//                     {
//                         await transaction.RollbackAsync();
//                         throw new HdsException(new Message(400, $"Sản phẩm {expandoDict["ProductCode"]} không đủ số lượng trong kho {expandoDict["WarehouseCode"]}"));
//                     }
//                 }
//
//                 await transaction.CommitAsync();
//                 return 1;
//             }
//             catch (Exception ex)
//             {
//
//                 throw;
//             }
//         }
//
//         private bool CheckWarehouse(SqlConnection connection, string productCode, string warehouseFrom,
//             string warehouseTo, SqlTransaction transaction, string user)
//         {
//             var whf = HD_CoreHelper.GetDataByConditions(connection, "MasterWorkCenter", transaction, condition: $"[WorkCenterCode]=N'{warehouseFrom}'", user: user);
//             var wht = HD_CoreHelper.GetDataByConditions(connection, "MasterWorkCenter", transaction, condition: $"[WorkCenterCode]=N'{warehouseTo}'", user: user);
//             var prod = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, condition: $"[ProductCode]=N'{productCode}'", user: user);
//
//             bool transferWH = false;
//             switch (whf.Type)
//             {
//                 case WarehouseType.Material:
//                     transferWH = wht.Type.Equals(WarehouseType.Material) || wht.Type.Equals(WarehouseType.Line);
//                     break;
//                 case WarehouseType.Line:
//                     if (prod.Classification.Equals(MasterItemType.Raw))
//                     {
//                         transferWH = wht.Type.Equals(WarehouseType.Line) || wht.Type.Equals(WarehouseType.Material);
//                     }
//                     else
//                     {
//                         transferWH = wht.Type.Equals(WarehouseType.Line) || wht.Type.Equals(WarehouseType.Product);
//                     }
//
//                     break;
//                 case WarehouseType.Product:
//                     transferWH = wht.Type.Equals(WarehouseType.Product) || wht.Type.Equals(WarehouseType.Line);
//                     break;
//             }
//
//             return transferWH;
//         }
//
//         //public async Task<ServiceResponseModel> UploadData(string base64String)
//         //{
//         //    ServiceResponseModel res = new();
//         //    string errorList = "";
//         //    int result = 0;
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
//         //            if (_account.UserGroupCode != "Admin" && factoryCode != _account.FactoryCode) { errorList += $"Tài khoản không thuộc nhà máy {factoryCode}{Environment.NewLine}"; }
//
//         //            departmentCode = (string)excelWorksheet.Cells["B2"].Value;
//         //            if (_account.UserGroupCode != "Admin" && departmentCode != _account.DepartmentCode) { errorList += $"Tài khoản không thuộc bộ phận {departmentCode}{Environment.NewLine}"; }
//
//         //            if (errorList != "")
//         //            {
//         //                return res.OnException(message: "Phát sinh lỗi khi upload data. Vui lòng kiểm tra lại file log!", data: errorList);
//         //            }
//         //        }
//
//         //        var rowHeaderIndex = 3;
//         //        var columnMaps = new ColumnMapModel();
//         //        columnMaps.Add(columnHeader: "Mã chỉ thị chuyển kho", columnName: "DeliveryNo", allowNull: false);
//         //        columnMaps.Add(columnHeader: "Mã sản phẩm", columnName: "ProductCode", allowNull: false);
//         //        columnMaps.Add(columnHeader: "Số lượng kế hoạch", columnName: "QuantityPlan", allowNull: false, columnType: ColumnType.Interger);
//         //        columnMaps.Add(columnHeader: "Số lượng thực tế", columnName: "Quantity", allowNull: false, columnType: ColumnType.Interger);
//         //        columnMaps.Add(columnHeader: "Từ kho", columnName: "WarehouseCode", allowNull: false);
//         //        columnMaps.Add(columnHeader: "Đến kho", columnName: "DestinationCode", allowNull: false);
//         //        columnMaps.Add(columnHeader: "Ngày chuyển kho", columnName: "DeliveryDate", allowNull: false, columnType: ColumnType.Date);
//
//         //        var excelResponse = ExcelHelper.GetDataFromExcel(base64String, WebApp.SYSTEM_CULTURE_INFO, columnMaps, headerRowIndex: rowHeaderIndex);
//         //        errorList += excelResponse.ErrorContent;
//         //        var listData = JsonConvert.DeserializeObject<List<StockTransferUpsertModel>>(JsonConvert.SerializeObject(excelResponse.ListData));
//
//         //        List<string> listParentItemCode = new();
//         //        List<string> listChildItemCode = new();
//         //        List<string> listLocationCode = new();
//
//         //        List<string> listItemPoNoDuplicate = new();
//         //        List<string> listItemBranchCodeDuplicate = new();
//         //        List<string> listItemProductCodeDuplicate = new();
//         //        List<SaleOrder> listSaleOrder = new();
//         //        List<SaleOut> listNewSaleOut = new();
//         //        List<MasterItem> listsp = new();
//         //        List<MasterCustomerVendor> listCustomer = new();
//         //        List<MasterWorkCenter> listWorkCenter = new();
//         //        List<SaleOut> listSaleOut = new();
//         //        List<StockTransferUpsertModel> listUpload = new();
//
//         //        var rowIndex = rowHeaderIndex;
//         //        foreach (var model in listData)
//         //        {
//         //            rowIndex++;
//         //            string errorItem = "";
//         //            if (!CheckWarehouse(_dbContext, model.ProductCode, model.WarehouseCode, model.DestinationCode))
//         //            {
//         //                errorItem += $"Không thể chuyển kho từ {model.WarehouseName} sang {model.DestinationName}";
//         //            }
//         //            if (model.WarehouseCode == model.DestinationCode)
//         //            {
//         //                errorItem += $"Kho đến và kho đi không được trùng nhau {model.WarehouseCode} sang {model.DestinationCode}";
//         //            }
//         //            if (errorItem != "") { errorList += $"Dòng thứ {rowIndex}: {errorItem}{Environment.NewLine}"; }
//         //            if (errorList != "") { continue; }
//
//         //        }
//         //        if (errorList == "")
//         //        {
//         //            string errMsg = string.Empty;
//         //            result = SaveData(_dbContext, listData, string.Empty, out errMsg);
//         //            if (result != 0)
//         //            {
//         //                errorList += $"{errMsg}";
//         //            }
//         //        }
//
//         //    }
//         //    catch (Exception ex)
//         //    {
//         //        errorList += $"Message Exception: {ex.Message}, Inner Exception: {ex.InnerException}";
//         //    }
//
//         //    if (errorList != "")
//         //    {
//         //        return res.OnException(message: "Phát sinh lỗi khi upload data. Vui lòng kiểm tra lại file log!", data: errorList);
//         //    }
//
//         //    return res.OnSuccess(data: result);
//         //}
//         public async Task<int> UploadData(string base64String)
//         {
//             string errorList = "";
//             int result = 0;
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//             await connection.OpenAsync();
//             await using var transaction = connection.BeginTransaction();
//
//             errorList = HD_CoreHelper.ValidateUpload(connection, tableName, base64String, transaction, out List<SystemOperationUpsert> columns, out List<ExpandoObject> listData, out int rowIndex);
//             if (!string.IsNullOrEmpty(errorList))
//             {
//                 await transaction.RollbackAsync();
//                 throw new HdsException(new Message(400, errorList));
//             }
//
//             foreach (ExpandoObject data in listData)
//             {
//                 var expandoDict = new Dictionary<string, object>(data, StringComparer.OrdinalIgnoreCase);
//
//                 var condition = $"[ProductCode]=N'{expandoDict["ProductCode"]}' AND [WarehouseCode]=N'{expandoDict["WarehouseCode"]}' AND [LotNo]=N'{expandoDict["LotNo"]}'";
//                 var itemPF = HD_CoreHelper.GetDataByConditions(connection, "StockReportInventory", transaction, condition: condition, user: _userName);
//                 if (itemPF != null)
//                 {
//                     expandoDict.TryGetValue("Quantity", out object qty);
//                     qty = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(qty?.ToString()) ? "0" : qty);
//                     if (decimal.Parse((itemPF?.EndQty ?? "0").ToString()) >= decimal.Parse(qty.ToString()))
//                     {
//                         HD_CoreHelper.StockUpsertInventory(connection, "StockReportInventory", expandoDict, "Transfer", transaction, _userName);
//
//                         HD_CoreHelper.UpsertData(connection, transaction, tableName, data, _userName);
//                     }
//                     else
//                     {
//                         await transaction.RollbackAsync();
//                         throw new HdsException(new Message(400, $"Sản phẩm {expandoDict["ProductCode"]} không đủ số lượng trong kho {expandoDict["WarehouseCode"]}"));
//                     }
//                 }
//             }
//
//             await transaction.CommitAsync();
//             return result;
//         }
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
//                 worksheet.Cells["B1"].Value = _account.FactoryCode;
//                 worksheet.Cells["B2"].Value = _account.DepartmentCode;
//
//                 excelBytes = templatePackage.GetAsByteArray();
//             }
//
//             string base64String = Convert.ToBase64String(excelBytes);
//             return base64String;
//         }
//
//         public async Task<bool> CheckQrScanned(string productCode, string qr)
//         {
//             var isExist = false;
//             var lstQrScanned = await _dbContext.StockTransferDetails
//                 .Where(a => a.ProductCode == productCode)
//                 .Select(a => a.Qrcode).ToListAsync();
//             if (lstQrScanned != null && lstQrScanned.Count > 0) isExist = lstQrScanned.Contains(qr);
//
//             return isExist;
//         }
//     }
// }
