// using Dapper;
// using HD_ExcelHelper;
// using HD_Helpers;
// using HD_Helpers.Models;
// using HD_WebHelper;
// using Libs.Constants;
// using Libs.Models.Commons;
// using Libs.Models.InputType;
// using Libs.Models.Language;
// using Libs.Models.MasterWorkCenter;
// using Libs.Models.PurchaseReturn;
// using Microsoft.AspNetCore.Http;
// using Microsoft.Data.SqlClient;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Configuration;
// using Newtonsoft.Json;
// using OfficeOpenXml;
// using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
// using System;
// using System.Collections.Generic;
// using System.Dynamic;
// using System.Globalization;
// using System.IO;
// using System.Linq;
// using System.Threading.Tasks;
// using WebAPI.DataAccess;
// using WebAPI.Exceptions;
// using WebAPI.Helpers;
// using static Libs.Constants.WebApi;
//
// namespace WebAPI.Services
// {
//     public class PurchaseReturnService : BaseServices
//     {
//         private readonly ApplicationDbContext _dbContext;
//
//         private CommonServices _commonServices;
//
//         //private readonly string templateFilePath = FilePath.PurchaseIn_TemplateImport;
//         private readonly string tableName = SCREENS.PurchaseReturn;
//
//         public PurchaseReturnService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
//         {
//             _dbContext = dbContext;
//             _commonServices = commonServices;
//         }
//
//         public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
//         {
//             using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             var conditions = $"[Remaining] > 0";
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
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             dynamic model = HD_CoreHelper.GetDataDetail(connection, tableName, id);
//             model.Quantity = model.NumOfPlan - model.Quantity;
//             model.Price = model.UnitPrice * model.Quantity;
//             return model;
//         }
//
//         public async Task<int> Upsert(ExpandoObject data)
//         {
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//             await connection.OpenAsync();
//             await using var transaction = connection.BeginTransaction();
//
//             try
//             {
//                 // Validate dữ liệu trước khi lưu
//                 HD_CoreHelperUpsert_New.ValidateUpsert(
//                     connection,
//                     transaction,
//                     tableName,
//                     data,
//                     "Mã nhập kho",
//                     out Dictionary<string, object> dictResults,
//                     _userName
//                 );
//
//                 if (dictResults != null)
//                 {
//                     // Lấy dữ liệu từ dictResults
//                     dictResults.TryGetValue(tableName, out object value);
//                     var purchaseReturn = HD_CoreHelperUpsert_New.ConvertObjectToDictionary(value);
//                     var purchaseReturnDic = new Dictionary<string, object>(purchaseReturn, StringComparer.OrdinalIgnoreCase);
//
//                     // Kiểm tra tồn kho trước khi ghi
//                     if (!decimal.TryParse(purchaseReturnDic.GetValueOrDefault("remaining")?.ToString(), out var quantityRemaining))
//                         quantityRemaining = 0;
//
//                     if (quantityRemaining < 0)
//                     {
//                         await transaction.RollbackAsync();
//                         throw new HdsException(new Message(400, "Số lượng nhập không được lớn hơn số lượng kế hoạch.\n"));
//                     }
//
//                     // Kiểm tra trạng thái
//                     purchaseReturn.TryGetValue("Status", out var purchaseInStatus);
//                     bool saveStockReport = !string.IsNullOrEmpty(purchaseInStatus?.ToString()) &&
//                                            purchaseInStatus?.ToString() != PurchasingStatus.NhapTruocQA;
//
//                     // Upsert bảng chính (PurchaseReturn)
//                     HD_CoreHelperUpsert_New.UpsertData(connection, transaction, tableName, purchaseReturn, _userName,
//                         saveStockReport: saveStockReport, stockInOutType: "In");
//
//                     // Map dữ liệu
//                     var qty = decimal.Parse(purchaseReturnDic["quantity"].ToString() ?? "0");
//                     var productCode = purchaseReturnDic["productCode"].ToString();
//                     var warehouseCode = purchaseReturnDic["warehouseCode"].ToString();
//                     var lotNo = purchaseReturnDic.GetValueOrDefault("lotNo")?.ToString();
//                     var locationCode = purchaseReturnDic.GetValueOrDefault("locationCode")?.ToString();
//                     var factoryCode = _account.FactoryId;
//                     var departmentCode = _account.DepartmentId;
//
//                     // ===========================================
//                     // 1. INSERT PurchaseReturnDetail
//                     // ===========================================
//                     var sqlInsertDetail = @"
//                 INSERT INTO PurchaseReturnDetail (
//                     PoNo, ProductCode, WarehouseCode, NumOfPlan, Quantity, Remaining, UnitPrice, Price,
//                     ReturnDate, SupplierCode, Status, Classification, LotNo,
//                     AddDateTime, CreateBy, ModDateTime, UpdateBy, UpdVesionNo,
//                     SoNo, BranchCode, FactoryCode, DepartmentCode, LocationCode, NumberInput
//                 )
//                 VALUES (
//                     @PoNo, @ProductCode, @WarehouseCode, @NumOfPlan, @Quantity, @Remaining, @UnitPrice, @Price,
//                     @ReturnDate, @SupplierCode, @Status, @Classification, @LotNo,
//                     GETDATE(), @CreateBy, GETDATE(), @UpdateBy, 1,
//                     @SoNo, @BranchCode, @FactoryCode, @DepartmentCode, @LocationCode, @NumberInput
//                 )";
//
//                     var parametersDetail = new
//                     {
//                         PoNo = purchaseReturnDic["poNo"],
//                         ProductCode = productCode,
//                         WarehouseCode = warehouseCode,
//                         NumOfPlan = purchaseReturnDic["numOfPlan"],
//                         Quantity = qty,
//                         Remaining = purchaseReturnDic["remaining"],
//                         UnitPrice = purchaseReturnDic["unitPrice"],
//                         Price = purchaseReturnDic["price"],
//                         ReturnDate = purchaseReturnDic["returnDate"],
//                         SupplierCode = purchaseReturnDic["supplierCode"],
//                         Status = purchaseReturnDic.GetValueOrDefault("status"),
//                         Classification = purchaseReturnDic.GetValueOrDefault("classification"),
//                         LotNo = lotNo,
//                         CreateBy = _userName,
//                         UpdateBy = _userName,
//                         SoNo = purchaseReturnDic.GetValueOrDefault("soNo"),
//                         BranchCode = purchaseReturnDic.GetValueOrDefault("branchCode"),
//                         FactoryCode = factoryCode,
//                         DepartmentCode = departmentCode,
//                         LocationCode = locationCode,
//                         NumberInput = (int.TryParse(purchaseReturnDic.GetValueOrDefault("numberInput")?.ToString(), out var num) ? num : 0) + 1
//                     };
//
//                     await connection.ExecuteAsync(sqlInsertDetail, parametersDetail, transaction);
//
//                     // ===========================================
//                     // 2. INSERT StockReportDetail
//                     // ===========================================
//                     var sqlStockReportDetail = @"
//                                                 INSERT INTO StockReportDetail (
//                                                     StockType, StockNo, StockDate, WarehouseCode, ProductCode, LotNo,
//                                                     QuantityIn, QuantityOut, QuantityNg,
//                                                     AddDateTime, CreateBy, ModDateTime, UpdateBy, UpdVesionNo,
//                                                     FactoryCode, DepartmentCode, LocationCode
//                                                 )
//                                                 VALUES (
//                                                     @StockType, @StockNo, GETDATE(), @WarehouseCode, @ProductCode, @LotNo,
//                                                     0, 0, @QuantityNg,
//                                                     GETDATE(), @CreateBy, GETDATE(), @UpdateBy, 1,
//                                                     @FactoryCode, @DepartmentCode, @LocationCode
//                                                 )";
//
//                     await connection.ExecuteAsync(sqlStockReportDetail, new
//                     {
//                         StockType = "PurchaseReturn",
//                         StockNo = purchaseReturnDic.GetValueOrDefault("poNo"),
//                         WarehouseCode = warehouseCode,
//                         ProductCode = productCode,
//                         LotNo = lotNo,
//                         QuantityNg = qty, // Quantity sẽ ghi vào QuantityNg
//                         CreateBy = _userName,
//                         UpdateBy = _userName,
//                         FactoryCode = factoryCode,
//                         DepartmentCode = departmentCode,
//                         LocationCode = locationCode
//                     }, transaction);
//
//                     var sqlUpdateInventory = @"
//                                                 UPDATE StockReportInventory
//                                                 SET 
//                                                     QuantityNG = QuantityNG + @QuantityNg,
//                                                     EndQty = StartQty + Quantity + QuantityNG - QuantityShip,
//                                                     ModDateTime = GETDATE(),
//                                                     UpdateBy = @UpdateBy
//                                                 WHERE WarehouseCode = @WarehouseCode
//                                                   AND ProductCode = @ProductCode
//                                                   AND ISNULL(LotNo, '') = ISNULL(@LotNo, '')
//                                                   AND ISNULL(LocationCode, '') = ISNULL(@LocationCode, '')";
//
//                     var rowsAffected = await connection.ExecuteAsync(sqlUpdateInventory, new
//                     {
//                         QuantityNg = qty,
//                         UpdateBy = _userName,
//                         WarehouseCode = warehouseCode,
//                         ProductCode = productCode,
//                         LotNo = lotNo,
//                         LocationCode = locationCode
//                     }, transaction);
//
//                     if (rowsAffected == 0)
//                     {
//                         var sqlGetWarehouseType = @"
//                             SELECT [Type] 
//                             FROM MasterWorkCenter
//                             WHERE WorkCode = @WarehouseCode";
//
//                         var warehouseType = await connection.ExecuteScalarAsync<string>(
//                             sqlGetWarehouseType,
//                             new { WarehouseCode = warehouseCode },
//                             transaction
//                         );
//                         if (string.IsNullOrEmpty(warehouseType))
//                             warehouseType = "Material";
//
//                         var sqlInsertInventory = @"
//                             INSERT INTO StockReportInventory (
//                                 WarehouseType, FactoryCode, DepartmentCode, ProductCode,
//                                 StartQty, Quantity, QuantityNG, QuantityShip, EndQty,
//                                 WarehouseCode, LotNo, StockInDate, LocationCode, AddDateTime, CreateBy
//                             )
//                             VALUES (
//                                 @WarehouseType, @FactoryCode, @DepartmentCode, @ProductCode,
//                                 0, 0, @QuantityNg, 0, @QuantityNg,
//                                 @WarehouseCode, @LotNo, GETDATE(), @LocationCode, GETDATE(), @CreateBy
//                             )";
//             
//                         await connection.ExecuteAsync(sqlInsertInventory, new
//                         {
//                             WarehouseType = warehouseType,
//                             FactoryCode = factoryCode,
//                             DepartmentCode = departmentCode,
//                             ProductCode = productCode,
//                             QuantityNg = qty,
//                             WarehouseCode = warehouseCode,
//                             LotNo = lotNo,
//                             LocationCode = locationCode,
//                             CreateBy = _userName
//                         }, transaction);
//                     }
//
//                     // ===========================================
//                     // 4. Update Mapping Table
//                     // ===========================================
//                     dictResults.TryGetValue(DefaultKeyDictionary.MappingTable, out object valueMapping);
//                     var mappingData = HD_CoreHelperUpsert_New.ConvertObjectToDictionary(valueMapping);
//                     bool isUpdate = purchaseReturn.TryGetValue("id", out object Id) &&
//                                     !string.IsNullOrEmpty(Id?.ToString()) &&
//                                     int.Parse(Id.ToString()) > 0;
//
//                     HD_CoreHelperUpsert_New.UpsertMappingData(connection, transaction, tableName, mappingData, _userName, isUpdate);
//                 }
//
//                 await transaction.CommitAsync();
//                 return 1;
//             }
//             catch (Exception)
//             {
//                 await transaction.RollbackAsync();
//                 throw;
//             }
//         }
//
//         public async Task Delete(int id)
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
//         public async Task<bool> UploadData(string base64String)
//         {
//             ServiceResponseModel res = new();
//             string errorList = "";
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//             await connection.OpenAsync();
//             await using var transaction = connection.BeginTransaction();
//
//             errorList = HD_CoreHelper.ValidateUpload(connection, tableName, base64String, transaction, out List<SystemOperationUpsert> columns, out List<ExpandoObject> listData,
//                 out int rowIndex);
//
//             foreach (var data in listData)
//             {
//                 var expandoDict = new Dictionary<string, object>(data, StringComparer.OrdinalIgnoreCase);
//                 expandoDict.TryGetValue("Status", out var purchaseInStatus);
//                 var itemDictStatus = DictionaryPurchasingStatus.FirstOrDefault(w => w.Value == purchaseInStatus?.ToString());
//                 var status = itemDictStatus.Key;
//                 bool saveStockReport = purchaseInStatus?.ToString() != PurchasingStatus.NhapTruocQA;
//
//                 if (saveStockReport)
//                 {
//                     errorList += HD_CoreHelper.StockUpsertInventory(connection, "StockReportInventory", expandoDict, "In", transaction, _userName);
//                 }
//             }
//
//             if (!string.IsNullOrEmpty(errorList))
//             {
//                 transaction.Rollback();
//                 throw new HdsException(new Message(400, errorList));
//             }
//
//
//             HD_CoreHelper.UploadData(connection, transaction, tableName, columns, listData, _userName);
//
//             await transaction.CommitAsync();
//             return true;
//         }
//
//         //public async Task<string> DownloadTemplate()
//         //{
//
//         //    byte[] excelBytes;
//         //    // Load the template file using ExcelPackage
//         //    var templateFile = new FileInfo(templateFilePath);
//         //    using (var templatePackage = new ExcelPackage(templateFile))
//         //    {
//         //        ExcelWorksheet worksheet = templatePackage.Workbook.Worksheets[0];
//
//         //        worksheet.Cells["B1"].Value = _account.FactoryId;
//         //        worksheet.Cells["B2"].Value = _account.DepartmentId;
//
//         //        excelBytes = templatePackage.GetAsByteArray();
//         //    }
//
//         //    string base64String = Convert.ToBase64String(excelBytes);
//         //    return base64String;
//         //}
//
//         public async Task<int> SaveMaterial1(List<ExpandoObject> data, string user)
//         {
//             foreach (var item in data)
//             {
//                 var d = await Upsert(item);
//             }
//
//             return 1;
//         }
//
//         #region old
//
//         /// <summary>
//         /// Lay danh sach ngon ngu Control app va danh sach kho
//         /// </summary>
//         /// <param name="langCode"></param>
//         /// <param name="controlCode"></param>
//         /// <returns></returns>
//         public async Task<ServiceResponseModel> GetListWH(string langCode, string controlCode)
//         {
//             ServiceResponseModel res = new();
//
//             var result = GetMaterialInputControl(_dbContext, langCode, controlCode);
//             if (result == null)
//             {
//                 return res.OnException(responseCode: 400, data: result);
//             }
//
//             return res.OnSuccess(data: result);
//         }
//
//         private PurchaseReturnControlModel GetMaterialInputControl(ApplicationDbContext db, string langCode, string controlCode)
//         {
//             PurchaseReturnControlModel _materialInputControl = new PurchaseReturnControlModel();
//             List<LangControlModel> lstLangControl = new List<LangControlModel>();
//
//             //Lay danh sach kho
//             List<MasterWorkCenterModel> lstWH = new List<MasterWorkCenterModel>();
//             var resultLang = _commonServices.GetListMasterWorkCenter(db, group: WorkCenterGroup.Warehouse, warehouseType: WarehouseType.Material);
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
//
//             _materialInputControl.ListWarehouse = lstWH;
//
//             return _materialInputControl;
//         }
//
//         /// <summary>
//         /// Lay danh sach PO
//         /// </summary>
//         /// <param name="fromDate"></param>
//         /// <param name="toDate"></param>
//         /// <returns></returns>
//         public async Task<List<PurchaseReturnPoModel>> GetListPO(DateTime? fromDate, DateTime? toDate)
//         {
//             List<PurchaseReturnPoModel> lstPO = new();
//             var result = SelectPO(_dbContext, fromDate, toDate);
//             if (result != null && result.Count > 0)
//             {
//                 foreach (var item in result.Select(a => a.PoNo).Distinct().ToList())
//                 {
//                     var dataInputed = GetDataInputedByPO(_dbContext, item); //lay du lieu da nhap theo PO
//                     if (dataInputed == null || dataInputed.Count <= 0)
//                     {
//                         List<InputStatusModel> inputStatus = new List<InputStatusModel>();
//                         inputStatus.Add(new InputStatusModel()
//                         {
//                             Type = PurchasingStatus.NhapTruocQA,
//                             Name = "Nhập trước kiểm tra"
//                         });
//                         //inputStatus.Add(new InputStatusModel()
//                         //{
//                         //    Type = PurchasingStatus.NhapKho,
//                         //    Name = "Nhập kho"
//                         //});
//
//                         foreach (var itemP in result.Where(a => a.PoNo.Equals(item)).ToList())
//                         {
//                             var i = _commonServices.GetMasterItemByProductCode(_dbContext, itemP.ProductCode);
//                             var qtyInputed = GetQuantityInputed(_dbContext, itemP.PoNo, itemP.ProductCode); //lay so luong tong da nhap
//
//                             lstPO.Add(new PurchaseReturnPoModel()
//                             {
//                                 PONo = itemP.PoNo,
//                                 DeliveryDate = itemP.DeliveryDate,
//                                 ProductCode = i.ProductCode,
//                                 ProductName = i.ProductName,
//                                 RfidCode = i.Irfid,
//                                 NumOfOrders = itemP.NumOfOrders,
//                                 SupplierCode = itemP.SupplierCode,
//                                 Quantity = qtyInputed,
//                                 ListStatus = inputStatus
//                             });
//                         }
//                     }
//                     else
//                     {
//                         var type = dataInputed.FirstOrDefault().Status;
//                         if (result.Where(a => a.PoNo.Equals(item)).Sum(a => a.NumOfOrders) > dataInputed.Sum(a => a.Quantity))
//                         {
//                             List<InputStatusModel> inputStatus = new List<InputStatusModel>();
//                             switch (type)
//                             {
//                                 case PurchasingStatus.NhapTruocQA:
//                                     inputStatus.Add(new InputStatusModel()
//                                     {
//                                         Type = PurchasingStatus.NhapTruocQA,
//                                         Name = "Nhập trước kiểm tra"
//                                     });
//                                     break;
//                                 case PurchasingStatus.NhapSauQA:
//                                     inputStatus.Add(new InputStatusModel()
//                                     {
//                                         Type = PurchasingStatus.NhapSauQA,
//                                         Name = "Nhập sau kiểm tra"
//                                     });
//                                     break;
//                                 //case PurchasingStatus.NhapKho:
//                                 //    inputStatus.Add(new InputStatusModel()
//                                 //    {
//                                 //        Type = PurchasingStatus.NhapKho,
//                                 //        Name = "Nhập kho"
//                                 //    });
//                                 //    break;
//                             }
//
//                             foreach (var itemP in result.Where(a => a.PoNo.Equals(item)).ToList())
//                             {
//                                 var i = _commonServices.GetMasterItemByProductCode(_dbContext, itemP.ProductCode);
//                                 var qtyInputed = GetQuantityInputed(_dbContext, itemP.PoNo, itemP.ProductCode);
//                                 if (itemP.NumOfOrders > qtyInputed)
//                                 {
//                                     lstPO.Add(new PurchaseReturnPoModel()
//                                     {
//                                         PONo = itemP.PoNo,
//                                         DeliveryDate = itemP.DeliveryDate,
//                                         ProductCode = i.ProductCode,
//                                         ProductName = i.ProductName,
//                                         RfidCode = i.Irfid,
//                                         NumOfOrders = itemP.NumOfOrders,
//                                         SupplierCode = itemP.SupplierCode,
//                                         Quantity = qtyInputed,
//                                         ListStatus = inputStatus
//                                     });
//                                 }
//                             }
//                         }
//                         else
//                         {
//                             var dataTruocQA = dataInputed.FirstOrDefault(a => a.Status == PurchasingStatus.NhapTruocQA);
//                             if (dataTruocQA != null)
//                             {
//                                 type = dataTruocQA.Status;
//                             }
//
//                             if (type.Equals(PurchasingStatus.NhapTruocQA))
//                             {
//                                 List<InputStatusModel> inputStatus = new List<InputStatusModel>();
//                                 inputStatus.Add(new InputStatusModel()
//                                 {
//                                     Type = PurchasingStatus.NhapSauQA,
//                                     Name = "Nhập sau kiểm tra"
//                                 });
//
//                                 foreach (var itemP in result.Where(a => a.PoNo.Equals(item) && a.Status != ConfirmOrderStatus.Completed).ToList())
//                                 {
//                                     var i = _commonServices.GetMasterItemByProductCode(_dbContext, itemP.ProductCode);
//                                     var qtyInputed = GetQuantityInputed(_dbContext, itemP.PoNo, itemP.ProductCode);
//
//                                     lstPO.Add(new PurchaseReturnPoModel()
//                                     {
//                                         PONo = itemP.PoNo,
//                                         DeliveryDate = itemP.DeliveryDate,
//                                         ProductCode = i.ProductCode,
//                                         ProductName = i.ProductName,
//                                         RfidCode = i.Irfid,
//                                         NumOfOrders = itemP.NumOfOrders,
//                                         SupplierCode = itemP.SupplierCode,
//                                         Quantity = qtyInputed,
//                                         ListStatus = inputStatus
//                                     });
//                                 }
//                             }
//                         }
//                     }
//                 }
//
//                 if (lstPO == null || lstPO.Count <= 0)
//                 {
//                     return lstPO;
//                 }
//
//                 return lstPO;
//             }
//             else
//             {
//                 return lstPO;
//             }
//         }
//
//         private List<PurchaseOrder> SelectPO(ApplicationDbContext db, DateTime? fromDate, DateTime? toDate)
//         {
//             string SQL = $"SELECT * FROM PurchaseOrder A WHERE 1 = 1 AND A.[Completed] = 'N' ";
//             SQL += fromDate == null ? "" : $"AND A.[DeliveryDate] >= '{fromDate}' ";
//             SQL += toDate == null ? "" : $"AND A.[DeliveryDate] <= '{toDate}' ";
//             SQL += _commonServices.SqlWithFactoryAndDepartment(db);
//
//             var result = db.PurchaseOrders.FromSqlRaw(SQL).AsNoTracking().ToList();
//             return result;
//         }
//
//         private decimal GetQuantityInputed(ApplicationDbContext db, string po, string itemCode)
//         {
//             string SQL = $"SELECT * FROM PurchaseIn A WHERE 1 = 1 ";
//             SQL += string.IsNullOrEmpty(po) ? "" : $"AND A.[PONo] = '{po}' ";
//             SQL += string.IsNullOrEmpty(itemCode) ? "" : $"AND A.[ProductCode] = '{itemCode}' ";
//             SQL += _commonServices.SqlWithFactoryAndDepartment(db);
//
//             var result = db.PurchaseIns.FromSqlRaw(SQL).AsNoTracking().ToList().Sum(a => a.Quantity);
//             return result;
//         }
//
//         private List<PurchaseIn> GetDataInputedByPO(ApplicationDbContext db, string po)
//         {
//             string SQL = $"SELECT * FROM PurchaseIn A WHERE 1 = 1 ";
//             SQL += string.IsNullOrEmpty(po) ? "" : $"AND A.[PONo] = '{po}' ";
//             SQL += $"AND A.[Quantity] > 0 ";
//             SQL += $"AND A.[Quantity] <= A.[NumOfPlan] ";
//             SQL += _commonServices.SqlWithFactoryAndDepartment(db);
//
//             var result = db.PurchaseIns.FromSqlRaw(SQL).AsNoTracking().ToList();
//             return result;
//         }
//
//         /// <summary>
//         /// Luu NVL
//         /// </summary>
//         /// <param name="data"></param>
//         /// <param name="user"></param>
//         /// <returns></returns>
//         public async Task<int> SaveMaterial(List<PurchaseReturnUpsertModel> data, string user)
//         {
//             var res = await SaveData(_dbContext, data);
//             if (res.ResponseCode != 0)
//             {
//                 //return res.OnException(responseCode: 400, data: res.ResponseCode, message: res.Message);
//                 throw new HdsException(new Message(400, $"{res.Message}"));
//             }
//
//             return 1;
//         }
//
//         private async Task<ServiceResponseModel> SaveData(ApplicationDbContext db, List<PurchaseReturnUpsertModel> data, bool isUpload = false)
//         {
//             ServiceResponseModel res = new();
//
//             string errorList = "";
//             using (var trans = db.Database.BeginTransaction())
//             {
//                 try
//                 {
//                     var rowIndex = 0;
//                     foreach (var input in data)
//                     {
//                         rowIndex++;
//                         string errorItem = "";
//                         var product = _commonServices.GetMasterItemByProductCode(db, input.ProductCode);
//
//                         decimal remaining = 0;
//                         decimal qtyOK = input.Quantity - input.QuantityNG;
//                         int inputId = 0;
//                         PurchaseReturn currentPurchaseReturn = new();
//
//                         //1. PurchaseReturn
//                         var purchaseReturn = db.PurchaseReturns
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .FirstOrDefault(a => a.PoNo.Equals(input.PoNo) && a.ProductCode.Equals(input.ProductCode) && a.SupplierCode.Equals(input.SupplierCode));
//                         if (purchaseReturn != null)
//                         {
//                             inputId = purchaseReturn.Id;
//                             currentPurchaseReturn = purchaseReturn;
//                             if (!string.IsNullOrEmpty(purchaseReturn.Status) && purchaseReturn.Status.Equals(PurchasingStatus.NhapTruocQA))
//                             {
//                                 //Trạng thái nhập "Nhập trước QA" => nhập tiếp
//                                 //Trạng thái nhập "Nhập sau QA" => update trạng thái
//                                 if (input.Status.Equals(PurchasingStatus.NhapTruocQA))
//                                 {
//                                     purchaseReturn.Quantity += qtyOK;
//                                     remaining = purchaseReturn.Remaining = (purchaseReturn.NumOfPlan - purchaseReturn.Quantity) < 0
//                                         ? 0
//                                         : (purchaseReturn.NumOfPlan - purchaseReturn.Quantity);
//                                     purchaseReturn.WarehouseCode = input.WarehouseCode;
//                                     purchaseReturn.LocationCode = input.LocationCode;
//                                     purchaseReturn.ReturnDate = input.ScanDate;
//                                     purchaseReturn.LotNo = input.LotNo;
//                                     purchaseReturn.Status = input.Status;
//                                     purchaseReturn.Classification = input.Classification;
//
//                                     purchaseReturn.NumberInput = purchaseReturn.NumberInput == null ? 1 : purchaseReturn.NumberInput.Value + 1;
//                                     purchaseReturn.ModDateTime = DateTime.Now;
//                                     purchaseReturn.UpdateBy = _userName;
//                                     purchaseReturn.UpdVesionNo += 1;
//
//                                     db.Entry(purchaseReturn).State = EntityState.Modified;
//                                 }
//                                 else
//                                 {
//                                     purchaseReturn.Status = input.Status;
//                                     purchaseReturn.Classification = input.Classification;
//
//                                     purchaseReturn.ModDateTime = DateTime.Now;
//                                     purchaseReturn.UpdateBy = _userName;
//                                     purchaseReturn.UpdVesionNo += 1;
//
//                                     db.Entry(purchaseReturn).State = EntityState.Modified;
//                                 }
//                             }
//                             else
//                             {
//                                 purchaseReturn.Quantity += qtyOK;
//                                 remaining = purchaseReturn.Remaining =
//                                     (purchaseReturn.NumOfPlan - purchaseReturn.Quantity) < 0 ? 0 : (purchaseReturn.NumOfPlan - purchaseReturn.Quantity);
//                                 purchaseReturn.WarehouseCode = input.WarehouseCode;
//                                 purchaseReturn.LocationCode = input.LocationCode;
//                                 purchaseReturn.ReturnDate = input.ScanDate;
//                                 purchaseReturn.LotNo = input.LotNo;
//                                 purchaseReturn.Status = input.Status;
//                                 purchaseReturn.Classification = input.Classification;
//                                 purchaseReturn.Price = purchaseReturn.Quantity * purchaseReturn.UnitPrice;
//
//                                 purchaseReturn.NumberInput = purchaseReturn.NumberInput == null ? 1 : purchaseReturn.NumberInput.Value + 1;
//                                 purchaseReturn.ModDateTime = DateTime.Now;
//                                 purchaseReturn.UpdateBy = _userName;
//                                 purchaseReturn.UpdVesionNo += 1;
//
//                                 db.Entry(purchaseReturn).State = EntityState.Modified;
//                             }
//                         }
//                         else
//                         {
//                             inputId = (db.PurchaseIns.OrderByDescending(a => a.Id).FirstOrDefault()?.Id ?? 0) + 1;
//
//                             PurchaseReturn inputItem = new();
//                             inputItem.PoNo = input.PoNo;
//                             inputItem.ProductCode = product?.ProductCode;
//                             inputItem.WarehouseCode = input.WarehouseCode;
//                             inputItem.LocationCode = input.LocationCode;
//                             inputItem.NumOfPlan = input.NumOfPlan;
//                             inputItem.Quantity = qtyOK;
//                             remaining = inputItem.Remaining = (inputItem.NumOfPlan - inputItem.Quantity) < 0 ? 0 : (inputItem.NumOfPlan - inputItem.Quantity);
//                             inputItem.Price = input.Price;
//                             inputItem.UnitPrice = input.UnitPrice;
//                             inputItem.SupplierCode = input.SupplierCode;
//                             inputItem.NumberInput = 1;
//                             inputItem.ReturnDate = input.ScanDate;
//                             inputItem.LotNo = input.LotNo;
//                             inputItem.Status = input.Status;
//                             inputItem.Classification = input.Classification;
//                             inputItem.AddDateTime = DateTime.Now;
//                             inputItem.CreateBy = _userName;
//                             inputItem.UpdVesionNo = 0;
//                             inputItem.FactoryCode = _account.FactoryId;
//                             inputItem.DepartmentCode = _account.DepartmentId;
//                             db.PurchaseReturns.Add(inputItem);
//
//                             currentPurchaseReturn = inputItem;
//                         }
//
//                         //2. PurchaseInDetail
//                         if (!string.IsNullOrEmpty(currentPurchaseReturn?.Status) && currentPurchaseReturn.Status.Equals(PurchasingStatus.NhapSauQA))
//                         {
//                             //Trạng thái nhập "Nhập sau QA" => update trạng thái
//                             var purchaseInDetails = db.PurchaseInDetails.Where(a => a.InputId == inputId).ToList();
//                             if (purchaseInDetails != null && purchaseInDetails.Count > 0)
//                             {
//                                 foreach (var i in purchaseInDetails)
//                                 {
//                                     i.Status = input.Status;
//                                     i.Classification = input.Classification;
//
//                                     i.ModDateTime = DateTime.Now;
//                                     i.UpdateBy = _userName;
//                                     i.UpdVesionNo += 1;
//
//                                     db.Entry(i).State = EntityState.Modified;
//                                 }
//                             }
//                         }
//                         else
//                         {
//                             PurchaseInDetail newDetail = new();
//                             newDetail.PoNo = input.PoNo;
//                             newDetail.SoNo = currentPurchaseReturn.SoNo;
//                             newDetail.BranchCode = currentPurchaseReturn.BranchCode;
//                             newDetail.ProductCode = product?.ProductCode;
//                             newDetail.WarehouseCode = input.WarehouseCode;
//                             newDetail.LocationCode = input.LocationCode;
//                             newDetail.SupplierCode = input.SupplierCode;
//                             newDetail.NumOfPlan = input.NumOfPlan;
//                             newDetail.Quantity = qtyOK;
//                             newDetail.QuantityNg = input.QuantityNG;
//                             newDetail.Remaining = remaining > 0 ? remaining : 0;
//                             //newDetail.UnitPrice = input.UnitPrice == 0 ? _commonServices.GetPurchasePriceByItem(db, newDetail.ProductCode, newDetail.SupplierCode)?.Price ?? 0 : input.UnitPrice;
//                             newDetail.UnitPrice = currentPurchaseReturn.UnitPrice;
//                             newDetail.Price = newDetail.Quantity * newDetail.UnitPrice;
//                             newDetail.ScanDate = input.ScanDate;
//                             newDetail.LotNo = input.LotNo;
//                             newDetail.Status = input.Status;
//                             newDetail.Classification = input.Classification;
//
//                             newDetail.NumberInput = currentPurchaseReturn.NumberInput ?? 1;
//                             newDetail.AddDateTime = DateTime.Now;
//                             newDetail.CreateBy = _userName;
//                             newDetail.UpdVesionNo = 0;
//                             newDetail.InputId = inputId;
//                             newDetail.FactoryCode = _account.FactoryId;
//                             newDetail.DepartmentCode = _account.DepartmentId;
//                             newDetail.Qrcode = input.QrCode;
//
//                             db.PurchaseInDetails.Add(newDetail);
//                         }
//
//                         //3. PurchaseOrder
//                         //if (!input.Status.Equals(PurchasingStatus.NhapTruocQA))
//                         //{
//                         //    var po = db.PurchaseOrders
//                         //        .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                         //        .FirstOrDefault(a => a.PoNo.Equals(input.PoNo) && a.ProductCode.Equals(input.ProductCode) && a.SupplierCode.Equals(input.SupplierCode));
//                         //    if (po != null)
//                         //    {
//                         //        //po.Completed = "Y";
//                         //        po.QuantityReal += qtyOK;
//                         //        po.QuantityRemain = remaining;
//                         //        po.Status = remaining <= 0 ? ConfirmOrderStatus.Completed : ConfirmOrderStatus.Importing;
//                         //        db.Entry(po).State = EntityState.Modified;
//                         //    }
//                         //}
//
//                         //4. Cộng tồn kho
//                         if (input.Status.Equals(PurchasingStatus.NhapKho) || input.Status.Equals(PurchasingStatus.NhapSauQA))
//                         {
//                             var warehouse = _commonServices.GetMasterWorkCenterByCode(db, input.WarehouseCode);
//                             var location = _commonServices.GetMasterLocationByCode(db, input.LocationCode);
//
//                             await _commonServices.StockUpsertInventoryIn(db, input.ProductCode, input.WarehouseCode, input.LocationCode, qtyOK, input.ScanDate,
//                                 StockType.PurchaseIn, quantityNg: input.QuantityNG, lotNo: input.LotNo);
//
//                             //var reportStock = db.StockReportInventories.AsNoTracking().FirstOrDefault(a => a.ProductCode.Equals(input.ProductCode) && a.WarehouseCode.Equals(input.WarehouseCode));
//                             //if (reportStock != null)
//                             //{
//                             //    reportStock.Quantity += qtyOK;
//                             //    reportStock.QuantityNg += input.QuantityNG;
//                             //    var endQty = reportStock.StartQty + reportStock.Quantity - reportStock.QuantityNg - reportStock.QuantityShip;
//                             //    reportStock.EndQty = endQty <= 0 ? 0 : endQty;
//                             //    reportStock.TotalIn += input.Quantity;
//
//                             //    reportStock.ModDateTime = DateTime.Now;
//                             //    reportStock.UpdateBy = _userName;
//                             //    reportStock.UpdVesionNo += 1;
//
//                             //    db.Entry(reportStock).State = EntityState.Modified;
//                             //}
//                             //else
//                             //{
//                             //var warehouse = _commonServices.GetMasterWorkCenterByCode(db, input.WarehouseCode);
//                             //if (warehouse == null)
//                             //{
//                             //	errorItem += $"Trung tâm công việc {input.WarehouseCode} không tồn tại trên hệ thống. Vui lòng kiểm tra lại!";
//
//                             //	if (errorItem != "") { errorList += $"Dòng thứ {rowIndex}: {errorItem}{Environment.NewLine}"; }
//                             //	if (errorList != "") { continue; }
//                             //}
//
//                             //StockReportInventory inventory = new();
//                             //                        inventory.ProductCode = product?.InternalCode;
//                             //                        inventory.ProductName = product?.ProductName;
//                             //                        inventory.StartQty = 0;
//                             //                        inventory.Quantity = qtyOK;
//                             //                        inventory.QuantityNg = input.QuantityNG;
//                             //                        inventory.QuantityShip = 0;
//                             //                        var endQty = inventory.StartQty + inventory.Quantity - inventory.QuantityNg - inventory.QuantityShip;
//                             //                        inventory.EndQty = endQty <= 0 ? 0 : endQty;
//
//                             //                        inventory.WarehouseCode = warehouse?.WorkCode;
//                             //                        inventory.WarehouseName = warehouse?.WorkName;
//                             //                        inventory.WarehouseType = warehouse?.Type;
//                             //                        inventory.TotalIn = input.Quantity;
//                             //                        inventory.TotalOut = 0;
//
//                             //                        inventory.AddDateTime = DateTime.Now;
//                             //                        inventory.CreateBy = _userName;
//                             //                        inventory.UpdVesionNo = 0;
//
//                             //                        db.StockReportInventories.Add(inventory);
//                             //                    }
//                         }
//
//                         db.SaveChanges();
//                     }
//
//                     if (!string.IsNullOrEmpty(errorList))
//                     {
//                         trans.Rollback();
//                         res.Message = errorList;
//                         res.ResponseCode = -1;
//
//                         return res;
//                     }
//
//                     trans.Commit();
//                     res.Message = string.Empty;
//                     res.ResponseCode = 0;
//
//                     return res;
//                 }
//                 catch (Exception ex)
//                 {
//                     trans.Rollback();
//                     res.Message = errorList;
//                     res.ResponseCode = -1;
//                     //errMsg = ex.Message;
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
//         //public async Task<List<PurchaseInViewDto>> GetData(Dictionary<string, string> dictionarySearch)
//         //{
//         //    string sql = @"SELECT * FROM PurchaseIn WHERE 1 = 1 AND Remaining > 0";
//
//         //    var listSearch = dictionarySearch.ConvertToListSearch();
//         //    var lstAccount = await _dbContext.SystemAccounts.ToListAsync();
//
//         //    listSearch.UpdateSqlColumnNumeric("NumOfPlan", "Quantity", "QuantityNG", "Remaining", "UnitPrice", "Price");
//
//         //    foreach (var searchItem in listSearch)
//         //    {
//         //        switch (searchItem.ItemCode)
//         //        {
//         //            case "Warehouse":
//         //                searchItem.ItemValue = "WarehouseCode";
//         //                var wcSearch = _dbContext.MasterWorkCenters.Where(s => s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode).FirstOrDefault(a => a.Group.Equals(WorkCenterGroup.Warehouse) && a.Type.Equals(WarehouseType.Material) && a.WorkName.Contains(searchItem.ItemValue));
//         //                searchItem.ItemValue = wcSearch?.WorkCode ?? searchItem.ItemValue;
//         //                break;
//         //            case "Supplier":
//         //                searchItem.ItemValue = "SupplierCode";
//         //                var cvSearch = _dbContext.MasterCustomerVendors.Where(s => s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode).FirstOrDefault(a => (a.Type == int.Parse(CustomVendorGroup.Vendor) || a.Type == int.Parse(CustomVendorGroup.Other)) && a.ItemName.Contains(searchItem.ItemValue));
//         //                searchItem.ItemValue = cvSearch?.ItemCode ?? searchItem.ItemValue;
//         //                break;
//         //            case "Status":
//         //                searchItem.ItemValue = DictionaryPurchasingStatus.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue)).Key;
//         //                break;
//         //            case "Classification":
//         //                searchItem.ItemValue = DictionaryPurchasingStatus.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue)).Key;
//         //                break;
//         //        }
//         //    }
//         //    sql += listSearch.BuildSqlCondition();
//         //    sql += _commonServices.SqlWithFactoryAndDepartment(_dbContext);
//
//         //    var factories = await _dbContext.MasterFactories.ToDictionaryAsync(wc => wc.FactoryCode, wc => wc.FactoryName);
//         //    var departments = await _dbContext.MasterDepartments.ToDictionaryAsync(wc => wc.DepartmentCode, wc => wc.DepartmentName);
//
//         //    var lstItem = await _dbContext.PurchaseIns.FromSqlRaw(sql).Select(a => new PurchaseInViewDto
//         //    {
//         //        Id = a.Id,
//         //        PoNo = a.Pono,
//         //        So = a.So,
//         //        BranchCode = a.BranchCode,
//         //        ProductCode = a.ProductCode,
//         //        ProductName = a.ProductName,
//         //        NumOfPlan = a.NumOfPlan.ToString("#,##0", new CultureInfo("en-US")),
//         //        Quantity = a.Quantity.ToString("#,##0", new CultureInfo("en-US")),
//         //        QuantityNg = a.QuantityNg.ToString("#,##0", new CultureInfo("en-US")),
//         //        RemainingQty = a.Remaining.ToString("#,##0", new CultureInfo("en-US")),
//         //        NumberInputed = a.NumberInput == null ? "" : a.NumberInput.Value.ToString(),
//         //        ScanDate = a.ScanDate == null ? null : a.ScanDate.Value.ToString("MM/dd/yyyy"),
//         //        Supplier = _commonServices.GetMasterCustomerVendorsByCode(_dbContext, a.SupplierCode).ItemName,
//         //        Status = a.Status == null ? "" : (a.Status == PurchasingStatus.NhapTruocQA ? $"<span class='badge badge-warning' style='font-size: 98%'>{DictionaryPurchasingStatus.GetValueOrDefault(a.Status)}</span>" : $"<span class='badge badge-primary' style='font-size: 98%'>{DictionaryPurchasingStatus.GetValueOrDefault(a.Status)}</span>"),
//         //        //Status = a.Status.Equals(PurchasingStatus.Nhaptruocktra) ? DictionaryPurchasingStatus[PurchasingStatus.Nhaptruocktra]
//         //        //: a.Status.Equals(PurchasingStatus.Nhapsauktra) ? DictionaryPurchasingStatus[PurchasingStatus.Nhapsauktra] : a.Status.Equals(PurchasingStatus.Nhapkho) ? DictionaryPurchasingStatus[PurchasingStatus.Nhapkho] : string.Empty,
//         //        Warehouse = _commonServices.GetMasterWorkCenterByCode(_dbContext, a.WarehouseCode).WorkName,
//         //        Classification = a.Classification.Equals(InputTypeCode.InPlan) ? InputTypeCodeDictionary[InputTypeCode.InPlan] : InputTypeCodeDictionary[InputTypeCode.OutPlan],
//         //        LotNo = a.LotNo,
//         //        UnitPrice = a.UnitPrice.ToString("#,##0", new CultureInfo("en-US")),
//         //        Price = a.Price.ToString("#,##0", new CultureInfo("en-US")),
//         //        Factory = Libs.Helpers.Helpers.GetDataName(factories, a.FactoryCode),
//         //        Department = Libs.Helpers.Helpers.GetDataName(departments, a.DepartmentCode),
//         //        LogCreate = CommonServices.FormatCreateDateUser(a.AddDateTime, a.CreateBy, _userName, lstAccount),
//         //        LogUpdate = CommonServices.FormatCreateDateUser(a.ModDateTime, a.UpdateBy, _userName, lstAccount),
//         //        //UpdateDescription = a.UpdateDescription
//         //    }).OrderBy(a => a.PoNo).ThenBy(a => a.ProductCode).ThenBy(a => a.NumberInputed).ToListAsync();
//
//         //    return lstItem;
//         //}
//
//         ///// <summary>
//         ///// Get item detail
//         ///// </summary>
//         ///// <param name="id"></param>
//         ///// <returns></returns>
//         //public async Task<PurchaseInViewModel> GetDataById(int id)
//         //{
//         //    PurchaseInViewModel viewRes = new PurchaseInViewModel();
//
//         //    PurchaseIn nvl = await _dbContext.PurchaseIns.FirstOrDefaultAsync(a => a.Id == id);
//         //    if (nvl != null)
//         //    {
//         //        viewRes.Id = nvl.Id;
//         //        viewRes.PoNo = nvl.Pono;
//         //        viewRes.ProductCode = nvl.ProductCode;
//         //        viewRes.LotNo = nvl.LotNo;
//         //        viewRes.Status = nvl.Status;
//         //        viewRes.NumOfPlan = nvl.NumOfPlan.ToString("#,##0", new CultureInfo("en-US"));
//         //        viewRes.Quantity = nvl.Quantity.ToString("#,##0", new CultureInfo("en-US"));
//         //        viewRes.QuantityNG = nvl.QuantityNg.ToString("#,##0", new CultureInfo("en-US"));
//         //        viewRes.Remaining = nvl.Remaining.ToString("#,##0", new CultureInfo("en-US"));
//         //        viewRes.ScanDate = nvl.ScanDate == null ? DateTime.Now.ToString("yyyy-MM-dd") : nvl.ScanDate.Value.ToString("yyyy-MM-dd");
//         //        viewRes.Classification = nvl.Classification.Equals(InputTypeCode.InPlan) ? InputTypeCodeDictionary[InputTypeCode.InPlan] : InputTypeCodeDictionary[InputTypeCode.OutPlan];
//         //        viewRes.Supplier = nvl.SupplierCode;
//         //        viewRes.UnitPrice = nvl.UnitPrice.ToString("#,##0", new CultureInfo("en-US"));
//         //        viewRes.Price = nvl.Price.ToString("#,##0", new CultureInfo("en-US"));
//         //        viewRes.Warehouse = nvl.WarehouseCode;
//         //    }
//         //    else
//         //    {
//         //        viewRes.ScanDate = DateTime.Now.ToString("yyyy-MM-dd");
//         //    }
//
//         //    List<ComboboxModel> ls = new();
//         //    viewRes.Products = _commonServices.GetMasterItemCombobox(_dbContext, MasterItemType.Material);
//         //    viewRes.ProductCode = viewRes.ProductCode ?? viewRes.Products?.FirstOrDefault()?.Value.ToString();
//         //    viewRes.Suppliers = _commonServices.GetMasterCustomerVendorsCombobox(_dbContext, CustomVendorGroup.Vendor);
//         //    viewRes.Supplier = viewRes.Supplier ?? viewRes.Suppliers?.FirstOrDefault()?.Value.ToString();
//         //    viewRes.Classifications = _commonServices.GetDictionaryCombobx(InputTypeOutPlanDictionary);
//         //    viewRes.Warehouses = _commonServices.GetMasterWorkCenterCombobox(_dbContext, group: WorkCenterGroup.Warehouse, warehouseType: WarehouseType.Material);
//         //    viewRes.StatusLs = _commonServices.GetDictionaryCombobx(DictionaryPurchasingStatus);
//
//         //    var unitPrice = _commonServices.GetPurchasePriceByItem(_dbContext, viewRes.ProductCode, viewRes.Supplier, viewRes.ScanDate);
//         //    if (unitPrice != null)
//         //    {
//         //        viewRes.UnitPrice = string.IsNullOrEmpty(viewRes.UnitPrice) ? unitPrice.Price.HasValue ? unitPrice.Price.Value.ToString("#,##0", new CultureInfo("en-US")) : string.Empty : viewRes.UnitPrice;
//         //    }
//
//         //    return viewRes;
//         //}
//         public async Task Delete(List<string> ids)
//         {
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//             await connection.OpenAsync();
//             await using var transaction = connection.BeginTransaction();
//             try
//             {
//                 // Ghép list ID thành chuỗi
//                 var idList = string.Join(",", ids.Select(id => $"'{id}'"));
//
//                 // Điều kiện WHERE
//                 var condition = $"[ID] IN ({idList})";
//
//                 // 1. Lấy danh sách PoNo từ PurchaseReturn để xóa trong PurchaseReturnDetail
//                 var poNos = await connection.QueryAsync<string>(
//                     $"SELECT PoNo FROM Am_Ger.dbo.PurchaseReturn WHERE {condition}",
//                     transaction: transaction
//                 );
//
//                 if (poNos.Any())
//                 {
//                     var poNoList = string.Join(",", poNos.Select(poNo => $"'{poNo}'"));
//                     var detailCondition = $"[PoNo] IN ({poNoList})";
//
//                     // 2. Xóa dữ liệu trong PurchaseReturnDetail
//                     var errorDetail = HD_CoreHelper.DeleteData(connection, "Am_Ger.dbo.PurchaseReturnDetail", detailCondition, transaction);
//                     if (!string.IsNullOrEmpty(errorDetail))
//                     {
//                         await transaction.RollbackAsync();
//                         throw new HdsException(new Message(400, errorDetail));
//                     }
//                 }
//
//                 // 3. Xóa dữ liệu trong PurchaseReturn (Header)
//                 var errorHeader = HD_CoreHelper.DeleteData(connection, "PurchaseReturn", condition, transaction);
//                 if (!string.IsNullOrEmpty(errorHeader))
//                 {
//                     await transaction.RollbackAsync();
//                     throw new HdsException(new Message(400, errorHeader));
//                 }
//
//                 // Commit khi xóa thành công cả Detail và Header
//                 await transaction.CommitAsync();
//             }
//             catch (Exception ex)
//             {
//                 await transaction.RollbackAsync();
//                 throw new HdsException(new Message(500, $"Lỗi khi xóa dữ liệu: {ex.Message}"));
//             }
//         }
//
//
//         /// <summary>
//         /// Update or Insert
//         /// </summary>
//         /// <param name="data"></param>
//         /// <returns></returns>
//         public async Task<ServiceResponseModel> Upsert(PurchaseReturnUpsertModel data)
//         {
//             ServiceResponseModel res = new();
//             List<PurchaseReturnUpsertModel> lsData = new List<PurchaseReturnUpsertModel>();
//             lsData.Add(data);
//
//             string errMsg = string.Empty;
//             res = await SaveData(_dbContext, lsData);
//             if (res.ResponseCode != 0)
//             {
//                 return res.OnException(responseCode: 400, data: res.ResponseCode, message: res.Message);
//             }
//
//             return res.OnSuccess(data: res.ResponseCode);
//         }
//
//         /// <summary>
//         /// lấy danh sách nvl theo po
//         /// </summary>
//         /// <param name="pono"></param>
//         /// <returns></returns>
//         public async Task<ServiceResponseModel> GetListMaterialVendor(string pono)
//         {
//             ServiceResponseModel res = new();
//             PurchaseReturnVendorModel viewres = new();
//
//             List<ComboboxModel> ls = new();
//             var lstItemPoNo = await _dbContext.PurchaseOrders
//                 .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                 .Where(x => x.PoNo == pono).ToListAsync();
//             foreach (var item in lstItemPoNo.GroupBy(x => x.ProductCode).Select(g => g.FirstOrDefault()).ToList())
//             {
//                 ComboboxModel cbb = new();
//                 cbb.Value = item.ProductCode;
//                 cbb.Label = item.ProductCode;
//                 cbb.Description = item.NumOfOrders.ToString("#,##0", new CultureInfo("en-US"));
//                 ls.Add(cbb);
//             }
//
//             viewres.ListItem = ls;
//
//             ls = new List<ComboboxModel>();
//             foreach (var item in lstItemPoNo.GroupBy(x => x.SupplierCode).Select(g => g.FirstOrDefault()).ToList())
//             {
//                 var vender = _commonServices.GetMasterCustomerVendorsByCode(_dbContext, item.SupplierCode);
//                 if (vender != null)
//                 {
//                     ComboboxModel cbb = new();
//                     cbb.Value = vender.ItemCode;
//                     cbb.Label = vender.ItemName;
//                     ls.Add(cbb);
//                 }
//             }
//
//             viewres.ListVendor = ls;
//
//             return res.OnSuccess(data: viewres);
//         }
//
//         public async Task<bool> UploadData1(string base64String)
//         {
//             ServiceResponseModel res = new();
//             string errorList = "";
//             try
//             {
//                 string factoryCode;
//                 string departmentCode;
//                 byte[] buffer = Convert.FromBase64String(base64String);
//                 using (MemoryStream newStream = new MemoryStream(buffer))
//                 {
//                     using ExcelPackage excelPackage = new ExcelPackage(newStream);
//                     ExcelWorksheet excelWorksheet;
//                     excelWorksheet = excelPackage.Workbook.Worksheets[0];
//
//                     factoryCode = (string)excelWorksheet.Cells["B1"].Value;
//                     if (_account.UserGroupCode != "Admin" && factoryCode != _account.FactoryCode)
//                     {
//                         errorList += $"Tài khoản không thuộc nhà máy {factoryCode}{Environment.NewLine}";
//                     }
//
//                     departmentCode = (string)excelWorksheet.Cells["B2"].Value;
//                     if (_account.UserGroupCode != "Admin" && departmentCode != _account.DepartmentCode)
//                     {
//                         errorList += $"Tài khoản không thuộc bộ phận {departmentCode}{Environment.NewLine}";
//                     }
//
//                     if (errorList != "")
//                     {
//                         throw new HdsException(new Message(422, errorList));
//                     }
//                 }
//
//                 var rowHeaderIndex = 3;
//                 var columnMaps = new ColumnMapDto();
//                 columnMaps.AddColumn(header: "Mã đơn mua nguyên vật liệu", name: "PoNo", allowNull: false, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "Mã sản phẩm", name: "ProductCode", allowNull: false, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "Số lượng kế hoạch", name: "NumOfPlan", allowNull: false, dataType: EnumList.DataType.Decimal);
//                 columnMaps.AddColumn(header: "Số lượng thực tế", name: "Quantity", allowNull: false, dataType: EnumList.DataType.Decimal);
//                 columnMaps.AddColumn(header: "Số lượng NG", name: "QuantityNG", allowNull: false, dataType: EnumList.DataType.Decimal);
//                 columnMaps.AddColumn(header: "Đơn giá", name: "UnitPrice", allowNull: false, dataType: EnumList.DataType.Decimal);
//                 columnMaps.AddColumn(header: "Thành tiền", name: "Price", allowNull: false, dataType: EnumList.DataType.Decimal);
//                 columnMaps.AddColumn(header: "Nhà cung cấp", name: "SupplierCode", allowNull: false, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "Ngày nhập kho", name: "ScanDate", allowNull: false, dataType: EnumList.DataType.Date);
//                 columnMaps.AddColumn(header: "Phân loại", name: "Classification", allowNull: false, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "Kho nhập", name: "WarehouseCode", allowNull: false, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "Lot No", name: "LotNo", allowNull: false, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "Trạng thái", name: "Status", allowNull: false, dataType: EnumList.DataType.String);
//
//                 var excelResponse = ExcelHelper.GetDataFromExcel(base64String, WebApp.SYSTEM_CULTURE_INFO, columnMaps, headerRowIndex: rowHeaderIndex);
//                 errorList += excelResponse.ErrorContent;
//                 var listData = JsonConvert.DeserializeObject<List<PurchaseReturnUpsertModel>>(JsonConvert.SerializeObject(excelResponse.ListData));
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
//                 List<PurchaseReturnUpsertModel> listUpload = new();
//                 foreach (var item in listData)
//                 {
//                     if (item.Status != "")
//                     {
//                         string[] type = item.Status.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);
//                         item.Status = type[0];
//                     }
//
//                     if (item.Classification != "")
//                     {
//                         string[] type = item.Classification.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);
//                         item.Classification = type[0];
//                     }
//
//                     listUpload.Add(item);
//                 }
//
//                 res = await SaveData(_dbContext, listUpload);
//                 if (res.ResponseCode != 0)
//                 {
//                     throw new HdsException(new Message(422, res.Message));
//                 }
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
//             return true;
//         }
//
//         public async Task<bool> CheckQrScanned(string productCode, string purchasingStatus, string qr)
//         {
//             var isExist = false;
//             var lstQrScanned = await _dbContext.PurchaseInDetails
//                 .Where(a => a.ProductCode == productCode && a.Status == purchasingStatus)
//                 .Select(a => a.Qrcode).ToListAsync();
//             if (lstQrScanned != null && lstQrScanned.Count > 0) isExist = lstQrScanned.Contains(qr);
//
//             return isExist;
//         }
//
//         #endregion
//     }
// }