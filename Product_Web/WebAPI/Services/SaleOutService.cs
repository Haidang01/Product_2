// using Microsoft.AspNetCore.Http;
// using Microsoft.EntityFrameworkCore;
// using WebAPI.DataAccess;
// using System;
// using System.Collections.Generic;
// using System.Globalization;
// using System.Linq;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.Language;
// using Libs.Models.SaleOut;
// using Libs.Constants;
// using HD_Helpers;
// using Libs.Models.MasterWorkCenter;
// using HD_Helpers.Models;
// using HD_ExcelHelper;
// using Newtonsoft.Json;
// using OfficeOpenXml;
// using System.IO;
// using static Libs.Constants.WebApi;
// using WebAPI.Exceptions;
// using Microsoft.Extensions.Configuration;
// using Microsoft.Data.SqlClient;
// using WebAPI.Helpers;
// using System.Dynamic;
//
// namespace WebAPI.Services
// {
//     public class SaleOutService : BaseServices
//     {
//         private readonly ApplicationDbContext _dbContext;
//         private CommonServices _commonServices;
//         private readonly string templateFilePath = FilePath.SaleOut_TemplateImport;
//         private readonly string tableName = SCREENS.SaleOut;
//
//         public SaleOutService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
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
//         public async Task<SaleOutControlModel> GetListWH(string langCode, string controlCode)
//         {
//             var result = GetSaleOutControl(_dbContext, langCode, controlCode);
//             if (result == null)
//             {
//                 //return res.OnException(responseCode: 400, data: result);
//             }
//             return result;
//         }
//
//         private SaleOutControlModel GetSaleOutControl(ApplicationDbContext db, string langCode, string controlCode)
//         {
//             SaleOutControlModel _productOutputControl = new SaleOutControlModel();
//             List<LangControlModel> lstLangControl = new List<LangControlModel>();
//
//             //Lay danh sach kho
//             List<MasterWorkCenterModel> lstWH = new List<MasterWorkCenterModel>();
//             var resultLang = _commonServices.GetListMasterWorkCenter(db, group: WorkCenterGroup.Warehouse, warehouseType: WarehouseType.Product);
//             if (resultLang != null && resultLang.Count > 0)
//             {
//                 foreach (var item in resultLang)
//                 {
//                     lstWH.Add(new MasterWorkCenterModel()
//                     {
//                         Code = item.WorkCode,
//                         Name = item.WorkName,
//                         Type = item.Type,
//                         Description = item.Description
//                     });
//                 }
//             }
//             _productOutputControl.ListWarehouse = lstWH;
//
//             return _productOutputControl;
//         }
//
//         /// <summary>
//         /// Lay danh sach PO
//         /// </summary>
//         /// <param name="fromDate"></param>
//         /// <param name="toDate"></param>
//         /// <returns></returns>
//         public async Task<List<ComboboxModel>> GetListSO(DateTime? fromDate, DateTime? toDate)
//         {
//             List<ComboboxModel> lstSO = new();
//             var result = SelectSO(_dbContext, fromDate, toDate);
//             if (result != null && result.Count > 0)
//             {
//                 foreach (var s in result.Select(s => s.SoNo).Distinct().ToList())
//                 {
//                     lstSO.Add(new ComboboxModel()
//                     {
//                         Label = s,
//                         Value = s,
//                     });
//                 }
//             }
//             
//             return lstSO;
//         }
//
//         private List<SaleOut> SelectSO(ApplicationDbContext db, DateTime? fromDate, DateTime? toDate)
//         {
//             string SQL = $"SELECT * FROM SaleOut A WHERE 1 = 1 ";
//             SQL += fromDate == null ? "" : $"AND A.[DeliveryDate] >= '{fromDate}' ";
//             SQL += toDate == null ? "" : $"AND A.[DeliveryDate] <= '{toDate}' ";
//             SQL += $"AND A.[NumOfPlan] > A.[Quantity] ";
//             SQL += _commonServices.SqlWithFactoryAndDepartment(db);
//
//             var result = db.SaleOuts.FromSqlRaw(SQL).AsNoTracking().ToList();
//             return result;
//         }
//
//         private decimal GetQuantityOutputed(ApplicationDbContext db, string po, string itemCode, string lotNo = "")
//         {
//             string SQL = $"SELECT * FROM SaleOut A WHERE 1 = 1 ";
//             SQL += string.IsNullOrEmpty(po) ? "" : $"AND A.[SoNo] = '{po}' ";
//             SQL += string.IsNullOrEmpty(itemCode) ? "" : $"AND A.[ProductCode] = '{itemCode}' ";
//             SQL += string.IsNullOrEmpty(lotNo) ? "" : $"AND A.[LotNo] = '{lotNo}' ";
//             SQL += _commonServices.SqlWithFactoryAndDepartment(db);
//
//             var result = db.SaleOuts.FromSqlRaw(SQL).AsNoTracking().ToList().Sum(a => a.Quantity);
//             return result;
//         }
//
//         public async Task<List<SaleOutUpsertModel>> GetListProductOutput(string so, string warehouseCode, string locationCode)
//         {
//             List<SaleOutUpsertModel> lstPO = new List<SaleOutUpsertModel>();
//             var result = _dbContext.SaleOuts.Where(a => a.SoNo == so && a.NumOfPlan > a.Quantity).ToList();
//             if (result != null && result.Count > 0)
//             {
//                 string msgError = string.Empty;
//                 foreach (var item in result)
//                 {
//                     var lstReportStock = _dbContext.StockReportInventories.Where(a => a.ProductCode == item.ProductCode && a.WarehouseCode == warehouseCode && a.LocationCode == locationCode && a.FactoryCode == _account.FactoryCode && a.DepartmentCode == _account.DepartmentCode && a.EndQty > 0).OrderBy(a => a.LotNo).ToList();
//
//                     if (lstReportStock == null || lstReportStock.Count <= 0)
//                     {
//                         msgError = string.IsNullOrEmpty(msgError) ? item.ProductCode : msgError + "\r\n" + item.ProductCode;
//                         continue;
//                     }
//
//                     decimal quantityPlan = item.NumOfPlan;
//                     decimal quantityReal = item.Quantity;
//
//                     foreach (var productLotNo in lstReportStock)
//                     {
//                         if (quantityPlan <= 0) { break; }
//
//                         SaleOutUpsertModel saleOutUpsertModel = new SaleOutUpsertModel();
//                         saleOutUpsertModel.CopyPropertiesFrom_Old(item);
//                         saleOutUpsertModel.SONo = item.SoNo;
//                         saleOutUpsertModel.LotNo = productLotNo.LotNo;
//                         saleOutUpsertModel.DeliveryDate = item.DeliveryDate.ToString("MM/dd/yyyy");
//                         var detail = await _dbContext.SaleOutDetails.Where(a => a.SaleOutId == item.Id && a.LotNo.Equals(productLotNo.LotNo)).ToListAsync();
//                         if (detail != null && detail.Count > 0)
//                         {
//                             saleOutUpsertModel.NumOfPlan = detail[0].NumOfPlan;
//                             saleOutUpsertModel.Quantity = detail.Sum(a => a.Quantity);
//                         }
//                         else
//                         {
//                             if (productLotNo.EndQty > 0)
//                             {
//                                 saleOutUpsertModel.NumOfPlan = quantityPlan < productLotNo.EndQty ? quantityPlan : productLotNo.EndQty;
//                                 saleOutUpsertModel.Quantity = 0;
//                             }
//                             else
//                             {
//                                 saleOutUpsertModel.NumOfPlan = 0;
//                                 saleOutUpsertModel.Quantity = 0;
//                             }
//                         }
//
//                         quantityPlan -= saleOutUpsertModel.NumOfPlan;
//                         quantityReal -= saleOutUpsertModel.Quantity;
//
//                         lstPO.Add(saleOutUpsertModel);
//                     }
//                 }
//
//                 if (lstPO == null || lstPO.Count <= 0)
//                 {
//                     throw new HdsException(new Message(400, $"Các sản phẩm: {msgError}\r\n không đủ hàng"));
//                 }
//             }
//
//             return lstPO;
//         }
//
//         /// <summary>
//         /// Luu thong tin xuat hang
//         /// </summary>
//         /// <param name="data"></param>
//         /// <param name="user"></param>
//         /// <returns></returns>
//         public async Task<int> SaveProduct(List<SaleOutUpsertModel> data, string user)
//         {
//             string msgError = string.Empty;
//             var result = SaveData(_dbContext, data, user, out msgError, isFromSaleOut: false);
//             if (result != 0)
//             {
//                 //return res.OnException(responseCode: 400, message: msgError, data: result);
//                 throw new HdsException(new Message(400, msgError));
//             }
//             return 1;
//         }
//
//         private int SaveData(ApplicationDbContext db, List<SaleOutUpsertModel> data, string user, out string msgError, bool isFromSaleOut)
//         {
//             using (var trans = db.Database.BeginTransaction())
//             {
//                 try
//                 {
//                     string errorList = "";
//                     var rowIndex = 0;
//                     foreach (var output in data)
//                     {
//                         rowIndex++;
//                         string errorItem = "";
//                         DateTime outputDate = Convert.ToDateTime(output.DeliveryDate);
//
//                         var item = _commonServices.GetMasterItemByProductCode(db, output.ProductCode);
//                         var warehouse = _commonServices.GetMasterWorkCenterByCode(db, output.WarehouseCode);
//                         var location = _commonServices.GetMasterLocationByCode(db, output.LocationCode);
//                         var customerVendor = _commonServices.GetMasterCustomerVendorsByCode(db, output.CustomerCode);
//                         var itemP = _commonServices.GetMasterItemByProductCode(db, output.ProductCode);
//                         if (itemP == null)
//                         {
//                             errorItem += $"Trung tâm công việc {output.WarehouseCode} không tồn tại trên hệ thống. Vui lòng kiểm tra lại!";
//
//                         }
//                         if (warehouse == null)
//                         {
//                             errorItem += $"Trung tâm công việc {output.WarehouseCode} không tồn tại trên hệ thống. Vui lòng kiểm tra lại!";
//
//                         }
//                         if (location == null)
//                         {
//                             errorItem += $"Vị trí {output.LocationCode} không tồn tại trên hệ thống. Vui lòng kiểm tra lại!";
//
//                         }
//                         if (customerVendor == null)
//                         {
//                             errorItem += $"Khách hàng {output.CustomerCode} không tồn tại trên hệ thống. Vui lòng kiểm tra lại!";
//
//                         }
//                         if (errorItem != "") { errorList += $"Dòng thứ {rowIndex}: {errorItem}{Environment.NewLine}"; }
//                         if (errorList != "") { continue; }
//
//                         var reportDetail = db.StockReportInventories
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .FirstOrDefault(a => a.ProductCode == output.ProductCode && a.LotNo == output.LotNo && a.WarehouseCode == output.WarehouseCode && a.LocationCode == output.LocationCode);
//                         //Tồn kho không đủ xuất kho
//                         if (reportDetail == null || (reportDetail?.EndQty ?? 0) < output.Quantity)
//                         {
//                             trans.Rollback();
//                             msgError = $"Sản phẩm '{item.ProductCode}' - Lot '{output.LotNo}' không đủ tồn hàng trong kho '{warehouse.WorkName}'!";
//                             return 1;
//                         }
//
//                         //Trừ tồn kho
//                         reportDetail.QuantityShip += output.Quantity;
//                         var endQty = reportDetail.StartQty + reportDetail.Quantity - reportDetail.QuantityNg - reportDetail.QuantityShip;
//                         reportDetail.EndQty = endQty <= 0 ? 0 : endQty;
//                         reportDetail.TotalOut += output.Quantity;
//                         reportDetail.ModDateTime = DateTime.Now;
//                         reportDetail.UpdateBy = _userName;
//                         reportDetail.UpdVesionNo += 1;
//
//                         db.Entry(reportDetail).State = EntityState.Modified;
//
//                         //Cập nhật chỉ thị xuất hàng
//                         int saleOutId = 0;
//                         decimal saleOutQuantityRemain = 0;
//
//                         var saleOut = db.SaleOuts
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .FirstOrDefault(a => a.SoNo == output.SONo
//                             && a.DeliveryDate.Year == outputDate.Year && a.DeliveryDate.Month == outputDate.Month && a.DeliveryDate.Day == outputDate.Day && a.ProductCode == output.ProductCode && a.CustomerCode == output.CustomerCode);
//                         //Chỉ thị xuất kho chưa tồn tại
//                         if (saleOut == null)
//                         {
//                             //Nhập liệu từ Web
//                             if (isFromSaleOut)
//                             {
//                                 var lastSaleOut = db.SaleOuts
//                                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                                     .OrderByDescending(o => o.Id).FirstOrDefault();
//                                 saleOutId = lastSaleOut != null ? lastSaleOut.Id + 1 : 1;
//                                 saleOutQuantityRemain = output.NumOfPlan - output.Quantity;
//
//                                 SaleOut newSaleOut = new();
//                                 newSaleOut.Id = saleOutId;
//                                 newSaleOut.SoNo = output.SONo;
//                                 newSaleOut.BranchCode = output.BranchCode;
//                                 newSaleOut.ProductCode = output.ProductCode;
//                                 newSaleOut.NumOfPlan = output.NumOfPlan;
//                                 newSaleOut.Quantity = output.Quantity;
//                                 newSaleOut.Remaining = saleOutQuantityRemain;
//                                 newSaleOut.DeliveryDate = outputDate;
//                                 newSaleOut.WarehouseCode = warehouse?.WorkCode;
//                                 newSaleOut.LocationCode = location?.LocationCode;
//                                 newSaleOut.CustomerCode = customerVendor?.ItemCode;
//                                 newSaleOut.DeliveryPlace = output.DeliveryPlace;
//                                 newSaleOut.NumberOutput = 1;
//                                 newSaleOut.LotNo = output.LotNo;
//                                 newSaleOut.UnitPrice = output.UnitPrice == 0 ? _commonServices.GetSalePriceByItem(db, newSaleOut.ProductCode, newSaleOut.CustomerCode)?.Price ?? 0 : output.UnitPrice;
//                                 newSaleOut.Price = newSaleOut.Quantity * newSaleOut.UnitPrice;
//
//                                 newSaleOut.AddDateTime = DateTime.Now;
//                                 newSaleOut.CreateBy = _userName;
//                                 newSaleOut.UpdVesionNo = 0;
//                                 newSaleOut.FactoryCode = _account.FactoryId;
//                                 newSaleOut.DepartmentCode = _account.DepartmentId;
//                                 db.SaleOuts.Add(newSaleOut);
//                             }
//                             //Nhập liệu từ HT
//                             else
//                             {
//                                 trans.Rollback();
//                                 msgError = $"Không tìm thấy Mã đơn hàng '{output.SONo}', mã nhánh SO '{output.BranchCode}' của sản phẩm {output.ProductCode}!";
//                                 return 1;
//                             }
//                         }
//                         else
//                         {
//                             saleOutId = saleOut.Id;
//
//                             //Cập nhật SaleOut từ Web
//                             if (isFromSaleOut)
//                             {
//                                 saleOut.CustomerCode = output.CustomerCode;
//
//                                 saleOut.Quantity += output.Quantity;
//
//                                 saleOutQuantityRemain = saleOut.NumOfPlan - saleOut.Quantity;
//
//                                 saleOut.UnitPrice = output.UnitPrice;
//                                 saleOut.WarehouseCode = output.WarehouseCode;
//                                 saleOut.DeliveryPlace = output.DeliveryPlace;
//                             }
//                             //Cập nhật SaleOut từ HT
//                             else
//                             {
//                                 saleOut.Quantity += output.Quantity;
//                                 saleOutQuantityRemain = saleOut.NumOfPlan - saleOut.Quantity;
//                             }
//
//                             saleOut.LocationCode = output.LocationCode;
//                             saleOut.LotNo = string.IsNullOrEmpty(saleOut.LotNo) ? output.LotNo : string.Format("{0};{1}", saleOut.LotNo, output.LotNo);
//                             saleOut.Price = saleOut.Quantity * output.UnitPrice;
//                             saleOut.Remaining = saleOutQuantityRemain;
//                             saleOut.NumberOutput = saleOut.NumberOutput == null ? 1 : saleOut.NumberOutput.Value + 1;
//
//                             saleOut.ModDateTime = DateTime.Now;
//                             saleOut.UpdateBy = _userName;
//                             saleOut.UpdVesionNo += 1;
//
//                             db.Entry(saleOut).State = EntityState.Modified;
//
//                             //Cập nhật chi tiết xuất hàng
//                             var saleOutDetail = db.SaleOutDetails
//                                 .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                                 .FirstOrDefault(a => a.SoNo == output.SONo
//                                     && a.DeliveryDate.Year == outputDate.Year && a.DeliveryDate.Month == outputDate.Month && a.DeliveryDate.Day == outputDate.Day && a.ProductCode == output.ProductCode && a.CustomerCode == output.CustomerCode && a.LotNo == output.LotNo && (a.NumberOutput ?? 1) == 1 && a.Quantity == 0);
//                             if (saleOutDetail != null)
//                             {
//                                 saleOutDetail.SoNo = output.SONo;
//                                 saleOutDetail.BranchCode = output.BranchCode;
//                                 saleOutDetail.ProductCode = item?.ProductCode;
//                                 saleOutDetail.NumOfPlan = output.NumOfPlan;
//                                 saleOutDetail.Quantity = output.Quantity;
//                                 saleOutDetail.Remaining = saleOutQuantityRemain;
//                                 saleOutDetail.DeliveryDate = outputDate;
//                                 saleOutDetail.WarehouseCode = warehouse?.WorkCode;
//                                 saleOutDetail.LocationCode = location?.LocationCode;
//                                 saleOutDetail.CustomerCode = customerVendor?.ItemCode;
//                                 saleOutDetail.DeliveryPlace = output.DeliveryPlace;
//                                 saleOutDetail.LotNo = output.LotNo;
//                                 saleOutDetail.UnitPrice = output.UnitPrice == 0 ? _commonServices.GetSalePriceByItem(db, saleOutDetail.ProductCode, saleOutDetail.CustomerCode)?.Price ?? 0 : output.UnitPrice;
//                                 saleOutDetail.Price = saleOutDetail.Quantity * saleOutDetail.UnitPrice;
//                                 saleOutDetail.SaleOutId = saleOutId;
//                                 //saleOutDetail.UpdateDescription += _commonServices.UpdateDescription(_userName, output.UpdateDescription);
//
//                                 saleOutDetail.ModDateTime = DateTime.Now;
//                                 saleOutDetail.UpdateBy = _userName;
//                                 saleOutDetail.UpdVesionNo += 1;
//
//                                 db.Entry(saleOutDetail).State = EntityState.Modified;
//                             }
//                             else
//                             {
//                                 SaleOutDetail newData = new();
//                                 newData.SoNo = output.SONo;
//                                 newData.BranchCode = output.BranchCode;
//                                 newData.ProductCode = item?.ProductCode;
//                                 newData.NumOfPlan = output.NumOfPlan;
//                                 newData.Quantity = output.Quantity;
//                                 newData.Remaining = saleOutQuantityRemain;
//                                 newData.DeliveryDate = outputDate;
//                                 newData.WarehouseCode = warehouse?.WorkCode;
//                                 newData.LocationCode = location?.LocationCode;
//                                 newData.CustomerCode = customerVendor?.ItemCode;
//                                 newData.DeliveryPlace = output.DeliveryPlace;
//                                 newData.NumberOutput = 1;
//                                 newData.LotNo = output.LotNo;
//                                 newData.UnitPrice = output.UnitPrice == 0 ? _commonServices.GetSalePriceByItem(db, newData.ProductCode, newData.CustomerCode)?.Price ?? 0 : output.UnitPrice;
//                                 newData.Price = newData.Quantity * newData.UnitPrice;
//                                 newData.SaleOutId = saleOutId;
//
//                                 newData.AddDateTime = DateTime.Now;
//                                 newData.CreateBy = _userName;
//                                 newData.UpdVesionNo = 0;
//                                 newData.FactoryCode = _account.FactoryId;
//                                 newData.DepartmentCode = _account.DepartmentId;
//                                 db.SaleOutDetails.Add(newData);
//                             }
//                         }
//
//                         var saleOder = db.SaleOrders.Where(a => a.SoNo == output.SONo && a.ProductCode == output.ProductCode && a.Status != ConfirmType.Completed).FirstOrDefault();
//                         if (saleOder != null)
//                         {
//                             var saleOderRemaining = saleOder.QuantityRemain - output.Quantity;
//                             saleOder.QuantityReal += output.Quantity;
//                             saleOder.QuantityRemain = saleOderRemaining > 0 ? saleOderRemaining : 0;
//                             saleOder.Status = saleOderRemaining > 0 ? ConfirmType.Shipping : ConfirmType.Completed;
//
//                             db.Entry(saleOder).State = EntityState.Modified;
//                         }
//                         else
//                         {
//                             SaleOrder newSaleOrder = new();
//
//                             newSaleOrder.SoNo = output.SONo;
//                             newSaleOrder.SoDate = outputDate;
//                             newSaleOrder.BranchCode = output.BranchCode;
//                             newSaleOrder.ProductCode = item?.ProductCode;
//                             newSaleOrder.CustomerProductCode = item?.CustomerProductCode;
//                             newSaleOrder.NumOfPlan = output.NumOfPlan;
//                             newSaleOrder.UnitPrice = output.UnitPrice;
//                             newSaleOrder.Price = output.Price;
//                             //newSaleOrder.Sowarehouse = output.SOWarehouse;
//                             newSaleOrder.DeliveryDate = outputDate;
//                             newSaleOrder.CustomerCode = customerVendor?.ItemCode;
//                             newSaleOrder.Status = ConfirmType.Completed;
//                             //newSaleOrder.FactoryCode = factoryCode;
//                             //newSaleOrder.DepartmentCode = departmentCode;
//                             newSaleOrder.QuantityReal = output.Quantity;
//                             newSaleOrder.QuantityRemain = output.NumOfPlan - output.Quantity;
//
//                             newSaleOrder.AddDateTime = DateTime.Now;
//                             newSaleOrder.CreateBy = _userName;
//                             newSaleOrder.UpdVesionNo = 0;
//                             newSaleOrder.FactoryCode = _account.FactoryId;
//                             newSaleOrder.DepartmentCode = _account.DepartmentId;
//
//                             db.SaleOrders.Add(newSaleOrder);
//                         }
//                         db.SaveChanges();
//                     }
//                     if (!string.IsNullOrEmpty(errorList))
//                     {
//                         trans.Rollback();
//                         msgError = errorList;
//                         return -1;
//                     }
//                     trans.Commit();
//                     msgError = string.Empty;
//                     return 0;
//                 }
//                 catch (Exception ex)
//                 {
//                     trans.Rollback();
//                     msgError = ex.Message;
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
//
//             var conditions = $"[Remaining] > 0 ";
//             var listSearch = dictionaryData.ConvertToListSearch();
//
//             foreach (var searchItem in listSearch)
//             {
//                 switch (searchItem.ItemCode)
//                 {
//                     case "Customer":
//                         searchItem.ItemCode = "CustomerCode";
//                         searchItem.ItemValue = _dbContext.MasterCustomerVendors
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .FirstOrDefault(a => a.ItemName.Contains(searchItem.ItemValue))?.ItemCode ?? searchItem.ItemValue;
//                         break;
//                     case "Warehouse":
//                         searchItem.ItemCode = "WarehouseCode";
//                         searchItem.ItemValue = _dbContext.MasterWorkCenters
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .FirstOrDefault(a => a.WorkName.Contains(searchItem.ItemValue))?.WorkCode ?? searchItem.ItemValue;
//                         break;
//                 }
//             }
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
//             var saleOut = await _dbContext.SaleOuts.FirstOrDefaultAsync(a => a.Id == id);
//
//             if (saleOut != null)
//             {
//                 var item = await _dbContext.SaleOuts
//                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                     .FirstOrDefaultAsync(a => a.SoNo == saleOut.SoNo && a.BranchCode == saleOut.BranchCode && a.ProductCode == saleOut.ProductCode);
//                 if (item != null)
//                 {
//                     //return res.OnException(responseCode: 409, message: "Chỉ thị này chỉ được xóa ở 'Quản lý đơn hàng của khách hàng' được nhập kho nên không thể xoá!");
//                 }
//                 var listSaleOutDetail = await _dbContext.SaleOutDetails.Where(a => a.SaleOutId == saleOut.Id).ToListAsync();
//                 if (listSaleOutDetail != null && listSaleOutDetail.Count > 0)
//                 {
//                     //_dbContext.MaterialInputDetails.RemoveRange(inputDetail);
//                     //return res.OnException(responseCode: 409, message: "Chỉ thị đã được nhập kho nên không thể xoá!");
//                 }
//
//                 var reportDetail = await _dbContext.StockReportInventories
//                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                     .FirstOrDefaultAsync(a => a.ProductCode.Equals(saleOut.ProductCode) && a.WarehouseCode.Equals(saleOut.WarehouseCode));
//                 if (reportDetail != null)
//                 {
//                     reportDetail.QuantityShip -= saleOut.Quantity;
//                     var endQty = reportDetail.StartQty + reportDetail.Quantity - reportDetail.QuantityNg - reportDetail.QuantityShip;
//                     reportDetail.EndQty = endQty <= 0 ? 0 : endQty;
//                     reportDetail.TotalOut -= saleOut.Quantity;
//                     reportDetail.ModDateTime = DateTime.Now;
//                     reportDetail.UpdateBy = _userName;
//                     reportDetail.UpdVesionNo += 1;
//
//                     _dbContext.Entry(reportDetail).State = EntityState.Modified;
//                 }
//
//                 _dbContext.SaleOuts.Remove(saleOut);
//                 await _dbContext.SaveChangesAsync();
//             }
//             else
//             {
//                 //return res.OnException(responseCode: 409, message: "Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại.");
//             }
//         }
//
//         /// <summary>
//         /// update or insert
//         /// </summary>
//         /// <param name="model"></param>
//         /// <returns></returns>
//         public async Task<int> Upsert(SaleOutUpsertModel model)
//         {
//             List<SaleOutUpsertModel> data = new List<SaleOutUpsertModel>();
//             data.Add(model);
//
//             string msgError = string.Empty;
//             var result = SaveData(_dbContext, data, _userName, out msgError, isFromSaleOut: true);
//             if (result != 0)
//             {
//                 throw new HdsException(new Message(400, msgError));
//             }
//             return result;
//         }
//
//         public async Task<int> Upsert(ExpandoObject data)
//         {
//             try
//             {
//                 await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//                 await connection.OpenAsync();
//                 await using var transaction = connection.BeginTransaction();
//
//                 HD_CoreHelper.ValidateUpsert(connection, transaction, tableName, data, "Mã xuất");
//
//                 HD_CoreHelper.UpsertData(connection, transaction, tableName, data, _userName, stockInOutType: "Out");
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
//         /// <summary>
//         /// lấy đơn giá
//         /// </summary>
//         /// <param name="itemCode"></param>
//         /// <param name="custCode"></param>
//         /// <returns></returns>
//         public async Task<ServiceResponseModel> GetUnitPrice(SaleOutUnitPriceModel req)
//         {
//             ServiceResponseModel res = new();
//
//             var unitPrice = _commonServices.GetSalePriceByItem(_dbContext, req.ProductCode, req.CustomerCode);
//
//             return res.OnSuccess(data: unitPrice?.Aprice?.ToString("#,##0", new CultureInfo("en-US")));
//         }
//
//         public async Task<int> UploadData1(string base64String)
//         {
//             string errorList = "";
//             int result = 0;
//             try
//             {
//                 var rowHeaderIndex = 1;
//                 var columnMaps = new ColumnMapDto();
//                 columnMaps.AddColumn(header: "Mã đơn hàng", name: "SONo", allowNull: false, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "Mã nhánh So", name: "BranchCode", allowNull: false, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "Mã sản phẩm", name: "ProductCode", allowNull: false, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "Khách hàng", name: "CustomerCode", allowNull: false, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "Số lượng kế hoạch", name: "NumOfPlan", allowNull: false, dataType: EnumList.DataType.Decimal);
//                 columnMaps.AddColumn(header: "Số lượng thực tế", name: "Quantity", allowNull: false, dataType: EnumList.DataType.Decimal);
//                 columnMaps.AddColumn(header: "Đơn giá", name: "UnitPrice", allowNull: false, dataType: EnumList.DataType.Decimal);
//                 columnMaps.AddColumn(header: "Thành tiền", name: "Price", allowNull: false, dataType: EnumList.DataType.Decimal);
//                 columnMaps.AddColumn(header: "Ngày xuất hàng", name: "StockOutDate", allowNull: false, dataType: EnumList.DataType.Date);
//                 columnMaps.AddColumn(header: "Ngày giao hàng", name: "DeliveryDate", allowNull: false, dataType: EnumList.DataType.Date);
//                 columnMaps.AddColumn(header: "Kho xuất", name: "WarehouseCode", allowNull: false, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "LotNo", name: "LotNo", allowNull: false, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "Giao tại", name: "DeliveryPlace", allowNull: false, dataType: EnumList.DataType.String);
//
//                 var excelResponse = ExcelHelper.GetDataFromExcel(base64String, WebApp.SYSTEM_CULTURE_INFO, columnMaps, headerRowIndex: rowHeaderIndex);
//                 errorList += excelResponse.ErrorContent;
//                 var listData = JsonConvert.DeserializeObject<List<SaleOutUpsertModel>>(JsonConvert.SerializeObject(excelResponse.ListData));
//
//                 List<string> listParentItemCode = new();
//                 List<string> listChildItemCode = new();
//                 List<string> listLocationCode = new();
//
//                 List<string> listItemPoNoDuplicate = new();
//                 List<string> listItemBranchCodeDuplicate = new();
//                 List<string> listItemProductCodeDuplicate = new();
//                 List<SaleOrder> listSaleOrder = new();
//                 List<SaleOut> listNewSaleOut = new();
//                 List<MasterItem> listsp = new();
//                 List<MasterCustomerVendor> listCustomer = new();
//                 List<MasterWorkCenter> listWorkCenter = new();
//                 List<SaleOut> listSaleOut = new();
//                 List<SaleOutUpsertModel> listUpload = new();
//
//                 string errMsg = string.Empty;
//                 result = SaveData(_dbContext, listData, _userName, out errMsg, isFromSaleOut: true);
//                 if (result != 0)
//                 {
//                     //return res.OnException(responseCode: 400, data: result, message: errMsg);
//                     errorList += $"{errMsg}";
//                 }
//
//             }
//             catch (Exception ex)
//             {
//                 errorList += $"Message Exception: {ex.Message}, Inner Exception: {ex.InnerException}";
//             }
//
//             if (errorList != "")
//             {
//                 throw new HdsException(new Message(422, errorList));
//             }
//
//             return  result;
//         }
//         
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
//             HD_CoreHelper.UploadDataDetail(connection, transaction, tableName, columns, listData, _userName);
//
//             //try
//             //{
//             //    var rowHeaderIndex = 1;
//             //    var columnMaps = new ColumnMapDto();
//             //    columnMaps.AddColumn(header: "Mã đơn hàng", name: "SONo", allowNull: false, dataType: EnumList.DataType.String);
//             //    columnMaps.AddColumn(header: "Mã nhánh So", name: "BranchCode", allowNull: false, dataType: EnumList.DataType.String);
//             //    columnMaps.AddColumn(header: "Mã sản phẩm", name: "ProductCode", allowNull: false, dataType: EnumList.DataType.String);
//             //    columnMaps.AddColumn(header: "Khách hàng", name: "CustomerCode", allowNull: false, dataType: EnumList.DataType.String);
//             //    columnMaps.AddColumn(header: "Số lượng kế hoạch", name: "NumOfPlan", allowNull: false, dataType: EnumList.DataType.Decimal);
//             //    columnMaps.AddColumn(header: "Số lượng thực tế", name: "Quantity", allowNull: false, dataType: EnumList.DataType.Decimal);
//             //    columnMaps.AddColumn(header: "Đơn giá", name: "UnitPrice", allowNull: false, dataType: EnumList.DataType.Decimal);
//             //    columnMaps.AddColumn(header: "Thành tiền", name: "Price", allowNull: false, dataType: EnumList.DataType.Decimal);
//             //    columnMaps.AddColumn(header: "Ngày xuất hàng", name: "StockOutDate", allowNull: false, dataType: EnumList.DataType.Date);
//             //    columnMaps.AddColumn(header: "Ngày giao hàng", name: "DeliveryDate", allowNull: false, dataType: EnumList.DataType.Date);
//             //    columnMaps.AddColumn(header: "Kho xuất", name: "WarehouseCode", allowNull: false, dataType: EnumList.DataType.String);
//             //    columnMaps.AddColumn(header: "LotNo", name: "LotNo", allowNull: false, dataType: EnumList.DataType.String);
//             //    columnMaps.AddColumn(header: "Giao tại", name: "DeliveryPlace", allowNull: false, dataType: EnumList.DataType.String);
//
//             //    var excelResponse = ExcelHelper.GetDataFromExcel(base64String, WebApp.SYSTEM_CULTURE_INFO, columnMaps, headerRowIndex: rowHeaderIndex);
//             //    errorList += excelResponse.ErrorContent;
//             //    var listData = JsonConvert.DeserializeObject<List<SaleOutUpsertModel>>(JsonConvert.SerializeObject(excelResponse.ListData));
//
//             //    List<string> listParentItemCode = new();
//             //    List<string> listChildItemCode = new();
//             //    List<string> listLocationCode = new();
//
//             //    List<string> listItemPoNoDuplicate = new();
//             //    List<string> listItemBranchCodeDuplicate = new();
//             //    List<string> listItemProductCodeDuplicate = new();
//             //    List<SaleOrder> listSaleOrder = new();
//             //    List<SaleOut> listNewSaleOut = new();
//             //    List<MasterItem> listsp = new();
//             //    List<MasterCustomerVendor> listCustomer = new();
//             //    List<MasterWorkCenter> listWorkCenter = new();
//             //    List<SaleOut> listSaleOut = new();
//             //    List<SaleOutUpsertModel> listUpload = new();
//
//             //    string errMsg = string.Empty;
//             //    result = SaveData(_dbContext, listData, _userName, out errMsg, isFromSaleOut: true);
//             //    if (result != 0)
//             //    {
//             //        //return res.OnException(responseCode: 400, data: result, message: errMsg);
//             //        errorList += $"{errMsg}";
//             //    }
//
//             //}
//             //catch (Exception ex)
//             //{
//             //    errorList += $"Message Exception: {ex.Message}, Inner Exception: {ex.InnerException}";
//             //}
//
//             //if (errorList != "")
//             //{
//             //    throw new HdsException(new Message(422, errorList));
//             //}
//
//             await transaction.CommitAsync();
//             return  result;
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
//         public async Task<bool> CheckQrScanned(string productCode, string qr)
//         {
//             var isExist = false;
//             var lstQrScanned = await _dbContext.SaleOutDetails
//                 .Where(a => a.ProductCode == productCode)
//                 .Select(a => a.Qrcode).ToListAsync();
//             if (lstQrScanned != null && lstQrScanned.Count > 0) isExist = lstQrScanned.Contains(qr);
//
//             return isExist;
//         }
//     }
// }
