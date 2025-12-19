// using Microsoft.AspNetCore.Http;
// using Microsoft.EntityFrameworkCore;
// using WebAPI.DataAccess;
// using System;
// using System.Collections.Generic;
// using System.Globalization;
// using System.Linq;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.StockWithdrawal;
// using HD_Helpers;
// using static Libs.Constants.WebApi;
// using Microsoft.Extensions.Configuration;
// using System.IO;
// using Microsoft.Data.SqlClient;
// using WebAPI.Helpers;
// using System.Dynamic;
// using Dapper;
// using Libs.Constants;
//
// namespace WebAPI.Services
// {
//     public class StockWithdrawalService : BaseServices
//     {
//         private readonly ApplicationDbContext _dbContext;
//         private readonly CommonServices _commonServices;
//         private readonly string tableName = SCREENS.StockWithdrawal;
//
//         public StockWithdrawalService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
//         {
//             _dbContext = dbContext;
//             _commonServices = commonServices;
//         }
//
//         public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
//         {
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             var listSearch = dictionaryData.ConvertToListSearch();
//
//             var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, tableName, listSearch, "", pageSize: pageSize, pageIndex: pageIndex);
//
//             return dynamicList;
//         }
//
//         /// <summary>
//         /// lấy danh sách nhập thực tế sx
//         /// </summary>
//         /// <param name="id"></param>
//         /// <returns></returns>
//         public async Task<StockWithdrawalViewModel> GetManufacturingDetail1(int id)
//         {
//             StockWithdrawalViewModel viewRes = new StockWithdrawalViewModel();
//             if (id > 0)
//             {
//                 var wd = await _dbContext.StockWithdrawals.FirstOrDefaultAsync(a => a.Id == id);
//                 string sqlDetail = $"SELECT * FROM {SCREENS.ProduceInDetail} WHERE 1 = 1 ";
//                 sqlDetail += $"AND [ID] = {wd.LineInputId} ";
//
//                 var item = await _dbContext.ProduceInDetails.FromSqlRaw(sqlDetail).FirstOrDefaultAsync();
//
//                 if (item != null)
//                 {
//                     viewRes.WO = item.WoNo;
//                     viewRes.ProductCode = item.ProductCode;
//                 }
//             }
//             else
//             {
//                 string sql = $"SELECT * FROM {SCREENS.ProduceInDetail} WHERE 1 = 1 ";
//                 sql += $"AND [Status] = '{ProduceInStatus.NhapTrichRutBangTay}' ";
//                 //sql += $"AND ([NumberProcess] IS NULL OR [NumberProcess] = (SELECT MAX([NumberProcess]) FROM ProduceIn WHERE [Status] = '{ProduceInStatus.NhapTangThanhPham}')) ";
//                 sql += _commonServices.SqlWithFactoryAndDepartment(_dbContext);
//
//                 var listInput = await _dbContext.ProduceInDetails.FromSqlRaw(sql).ToListAsync();
//
//                 List<ComboboxModel> ls = new();
//                 foreach (var item in listInput)
//                 {
//                     ComboboxModel cbb = new();
//                     cbb.Value = item.WoNo;
//                     cbb.Label = item.WoNo;
//                     ls.Add(cbb);
//                 }
//                 viewRes.WoCombobox = ls;
//
//             }
//             return viewRes;
//         }
//         
//         public async Task<List<ComboboxModel>> GetProductOptionsByWo(string wo)
//         {
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//             await connection.OpenAsync();
//             await using var transaction = connection.BeginTransaction();
//
//             string sql = @"
//                 SELECT ProduceInDetail.ProductCode
//                 FROM ProduceInDetail
//                 JOIN MasterItem mi ON ProduceInDetail.ProductCode = mi.ProductCode
//                 WHERE ProduceInDetail.WoNo = @wo
//                 AND ProduceInDetail.[Status] = @status
//             ";
//
//             sql += HD_CoreHelper.SqlWithFactoryAndDepartment(connection, _userName, transaction, SCREENS.ProduceInDetail);
//
//             var parameters = new
//             {
//                 wo,
//                 status = ProduceInStatus.NhapTrichRutBangTay
//             };
//
//             var listInput = await connection.QueryAsync(sql, parameters, transaction);
//
//             var items = listInput.ToList();
//             if (items.Any())
//             {
//                 var itemComboboxModels = new List<ComboboxModel>();
//                 foreach (var item in items)
//                 {
//                     ComboboxModel cbb = new()
//                     {
//                         Value = item.ProductCode,
//                         Label = $"{item.ProductCode} ({_commonServices.GetMasterItemByProductCode(_dbContext, item.ProductCode).ProductName})"
//                     };
//                     itemComboboxModels.Add(cbb);
//                 }
//                 return itemComboboxModels;
//             }
//             return null;
//         }
//         public async Task<StockWithdrawalViewModel> GetManufacturingDetail(int id)
//         {
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//             await connection.OpenAsync();
//             await using var transaction = connection.BeginTransaction();
//
//             StockWithdrawalViewModel viewRes = new StockWithdrawalViewModel();
//             if (id > 0)
//             {
//                 var wd = HD_CoreHelper.GetDataByConditions(connection, tableName, transaction, condition: $"[ID]='{id}'", user: _userName);
//                 var item = HD_CoreHelper.GetDataByConditions(connection, "ProduceIn", transaction, condition: $"[ID]='{wd.LineInputID}'", user: _userName);
//                 if (item != null)
//                 {
//                     viewRes.WO = item.WoNo;
//                     viewRes.ProductCode = item.ProductCode;
//                 }
//             }
//             else
//             {
//                 string sql = $"SELECT * FROM ProduceInDetail WHERE 1 = 1 ";
//                 sql += $"AND [Status] = '{ProduceInStatus.NhapTrichRutBangTay}' ";
//                 //sql += $"AND ([NumberProcess] IS NULL OR [NumberProcess] = (SELECT MAX([NumberProcess]) FROM ProduceIn WHERE [Status] = '{ProduceInStatus.NhapTangThanhPham}'))";
//
//                 sql += HD_CoreHelper.SqlWithFactoryAndDepartment(connection, _userName, transaction, SCREENS.ProduceInDetail);
//
//                 var listInput = connection.Query(sql, transaction: transaction).ToList();
//                 if (listInput != null && listInput.Count > 0)
//                 {
//                     List<ComboboxModel> woComboboxModels = new List<ComboboxModel>();
//                     foreach (var item in listInput)
//                     {
//                         var wo = woComboboxModels.FirstOrDefault(a => a.Value == item.WoNo);
//                         if (wo != null) continue;
//
//                         ComboboxModel cbb = new();
//                         cbb.Value = item.WoNo;
//                         cbb.Label = item.WoNo;
//
//                         woComboboxModels.Add(cbb);
//                     }
//                     viewRes.WoCombobox = woComboboxModels;
//
//                     //List<ComboboxModel> itemComboboxModels = new List<ComboboxModel>();
//                     //var listFilterProductCode = listInput.Select(a => a.ProductCode).ToList();
//                     //foreach (var item in listFilterProductCode)
//                     //{
//                     //    ComboboxModel cbb = new();
//                     //    cbb.Value = item;
//                     //    cbb.Label = item;
//
//                     //    itemComboboxModels.Add(cbb);
//                     //}
//                     //viewRes.ProductCombobox = itemComboboxModels;
//                 }
//             }
//             //StockWithdrawalViewModel viewRes = new StockWithdrawalViewModel();
//             //if (id > 0)
//             //{
//             //    var wd = await _dbContext.StockWithdrawals.FirstOrDefaultAsync(a => a.Id == id);
//             //    string sqlDetail = $"SELECT * FROM ProduceIn WHERE 1 = 1 ";
//             //    sqlDetail += $"AND [ID] = {wd.LineInputId} ";
//
//             //    var item = await _dbContext.ProduceIns.FromSqlRaw(sqlDetail).FirstOrDefaultAsync();
//
//             //    if (item != null)
//             //    {
//             //        viewRes.WO = item.WoNo;
//             //        viewRes.ProductCode = item.ProductCode;
//             //    }
//             //}
//             //else
//             //{
//             //    string sql = $"SELECT * FROM ProduceIn WHERE 1 = 1 ";
//             //    sql += $"AND ([Status] = '{ProduceInStatus.NhapTangThanhPham}' OR [Status] = '{ProduceInStatus.NhapTrichRutBangTay}') ";
//             //    sql += $"AND ([NumberProcess] IS NULL OR [NumberProcess] = (SELECT MAX([NumberProcess]) FROM ProduceIn WHERE [Status] = '{ProduceInStatus.NhapTangThanhPham}')) ";
//             //    sql += _commonServices.SqlWithFactoryAndDepartment(_dbContext);
//
//             //    var listInput = await _dbContext.ProduceIns.FromSqlRaw(sql).ToListAsync();
//
//             //    List<ComboboxModel> ls = new();
//             //    foreach (var item in listInput)
//             //    {
//             //        ComboboxModel cbb = new();
//             //        cbb.Value = item.WoNo;
//             //        cbb.Label = item.WoNo;
//             //        ls.Add(cbb);
//             //    }
//             //    viewRes.WOs = ls;
//
//             //    var listFilterProductCode = listInput.Select(a => a.ProductCode).ToList();
//             //    viewRes.Products = _commonServices.GetMasterItemCombobox(_dbContext, MasterItemType.SemiProductAndProduct, listFilterProductCode);
//             //}
//             return viewRes;
//         }
//
//         public async Task<object> GetBom1(string wo, string productCode)
//         {
//             var stockWithdrawals = await _dbContext.StockWithdrawals.ToListAsync();
//
//             var stockWithdrawal = stockWithdrawals.FirstOrDefault(x => x.ProductParentCode == productCode && x.Wo == wo);
//             if (stockWithdrawal != null)
//             {
//                 //return res.OnException(message: "Đã có dữ liệu trích rút thực tế sản xuất!");
//             }
//
//             List<object> list = new();
//             string sql = $"SELECT * FROM ProduceIn WHERE [WONo] = '{wo}' AND [ProductCode] = '{productCode}' ";
//             sql += $"AND [Status] = '{ProduceInStatus.NhapTangThanhPham}' OR [Status] = '{ProduceInStatus.NhapTrichRutBangTay}'";
//             sql += $"AND ([NumberProcess] IS NULL OR [NumberProcess] = (SELECT MAX(NumberProcess) FROM ProduceIn WHERE [Status] = '{ProduceInStatus.NhapTangThanhPham}')) ";
//             sql += _commonServices.SqlWithFactoryAndDepartment(_dbContext);
//
//             var line = await _dbContext.ProduceIns.FromSqlRaw(sql).FirstOrDefaultAsync();
//             if (line != null)
//             {
//                 var bom = _commonServices.GetBOM(_dbContext, line.ProductCode);
//                 if (bom != null && bom.Count > 0)
//                 {
//                     foreach (var item in bom)
//                     {
//                         var withdrawalDetail = await _dbContext.StockWithdrawals.FirstOrDefaultAsync(a => a.LineInputId == line.Id && a.ProductCode.Equals(item.ProductChildCode));
//                         var prod = _commonServices.GetMasterItemByProductCode(_dbContext, item.ProductChildCode);
//                         // get lotNo cũ nhất của sản phẩm trong kho
//                         var stockReport = await _dbContext.StockReportInventories
//                             .Where(w => w.ProductCode == item.ProductChildCode && w.WarehouseCode == prod.WithdrawalCode && w.Quantity > 0)
//                             .OrderBy(w => w.StockInDate)
//                             .FirstOrDefaultAsync();
//
//
//                         list.Add(new
//                         {
//                             Id = withdrawalDetail?.Id ?? 0,
//                             ProductParent = item.ProductParentCode,
//                             ProductCode = prod?.ProductCode,
//                             prod?.ProductName,
//                             UsageRate = item.UsageRate.ToString("#,0.#", new CultureInfo("en-US")),
//                             WithdrawalNumOfPlan = (line.Quantity * item.UsageRate).ToString("#,0.#", new CultureInfo("en-US")),
//                             WithdrawalQty = withdrawalDetail == null ? (line.Quantity * item.UsageRate).ToString("#,0.#", new CultureInfo("en-US")) : withdrawalDetail.Quantity.ToString("#,0.#", new CultureInfo("en-US")),
//                             LineId = line.Id,
//                             LotNo = stockReport?.LotNo
//                         });
//                     }
//                 }
//             }
//             return list;
//         }
//         public async Task<object> GetBom(string wo, string productCode)
//         {
//             var stockWithdrawals = await _dbContext.StockWithdrawals.ToListAsync();
//
//             var stockWithdrawal = stockWithdrawals.FirstOrDefault(x => x.ProductParentCode == productCode && x.Wo == wo);
//             if (stockWithdrawal != null)
//             {
//                 //return res.OnException(message: "Đã có dữ liệu trích rút thực tế sản xuất!");
//             }
//
//             List<object> list = new();
//             string sql = $"SELECT * FROM {SCREENS.ProduceInDetail} WHERE [WONo] = '{wo}' AND [ProductCode] = '{productCode}' ";
//             sql += $"AND [Status] = '{ProduceInStatus.NhapTrichRutBangTay}'";
//             //sql += $"AND ([NumberProcess] IS NULL OR [NumberProcess] = (SELECT MAX(NumberProcess) FROM ProduceIn WHERE [Status] = '{ProduceInStatus.NhapTangThanhPham}')) ";
//             sql += _commonServices.SqlWithFactoryAndDepartment(_dbContext);
//
//             var line = await _dbContext.ProduceInDetails.FromSqlRaw(sql).FirstOrDefaultAsync();
//             if (line != null)
//             {
//                 var bom = _commonServices.GetBOM(_dbContext, line.ProductCode);
//                 if (bom != null && bom.Count > 0)
//                 {
//                     foreach (var item in bom)
//                     {
//                         var withdrawalDetail = await _dbContext.StockWithdrawals.FirstOrDefaultAsync(a => a.LineInputId == line.Id && a.ProductCode.Equals(item.ProductChildCode));
//                         var prod = _commonServices.GetMasterItemByProductCode(_dbContext, item.ProductChildCode);
//                         // get lotNo cũ nhất của sản phẩm trong kho
//                         var stockReport = await _dbContext.StockReportInventories
//                             .Where(w => w.ProductCode == item.ProductChildCode && w.WarehouseCode == prod.WithdrawalCode && w.Quantity > 0)
//                             .OrderBy(w => w.StockInDate)
//                             .FirstOrDefaultAsync();
//
//
//                         list.Add(new
//                         {
//                             Id = withdrawalDetail?.Id ?? 0,
//                             ProductParent = item.ProductParentCode,
//                             ProductCode = prod?.ProductCode,
//                             prod?.ProductName,
//                             //UsageRate = item.UsageRate.ToString("#,0.#", new CultureInfo("en-US")),
//                             //WithdrawalNumOfPlan = (line.Quantity * item.UsageRate).ToString("#,0.#", new CultureInfo("en-US")),
//                             //WithdrawalQty = withdrawalDetail == null ? (line.Quantity * item.UsageRate).ToString("#,0.#", new CultureInfo("en-US")) : withdrawalDetail.Quantity.ToString("#,0.#", new CultureInfo("en-US")),
//                             UsageRate = Libs.Helpers.Helpers.FormatDecimal(item.UsageRate, new CultureInfo("en-US")),
//                             WithdrawalNumOfPlan = Libs.Helpers.Helpers.FormatDecimal((line.Quantity * item.UsageRate), new CultureInfo("en-US")),
//                             WithdrawalQty = withdrawalDetail == null ? Libs.Helpers.Helpers.FormatDecimal((line.Quantity * item.UsageRate), new CultureInfo("en-US")) : Libs.Helpers.Helpers.FormatDecimal(withdrawalDetail.Quantity, new CultureInfo("en-US")),
//                             LineId = line.Id,
//                             LotNo = stockReport?.LotNo
//                         });
//                     }
//                 }
//             }
//             return list;
//         }
//
//         public async Task<int> Upsert(List<StockWithdrawalUpsertModel> data)
//         {
//             foreach (var item in data.Where(a => !a.WithdrawalQty.Equals("0") && !string.IsNullOrEmpty(a.WithdrawalQty)).ToList())
//             {
//                 var updateStock = new StockWithdrawal();
//                 decimal numChange = 0;
//
//                 if (item.Id > 0)
//                 {
//                     var withdrawal = await _dbContext.StockWithdrawals.FirstOrDefaultAsync(a => a.Id == item.Id);
//                     if (withdrawal != null)
//                     {
//                         updateStock = withdrawal;
//                         numChange = decimal.Parse(item.WithdrawalQty) - withdrawal.Quantity;
//
//                         withdrawal.Quantity = decimal.Parse(item.WithdrawalQty);
//                         withdrawal.Remaining = withdrawal.NumOfPlan - withdrawal.Quantity;
//                         withdrawal.ModDateTime = DateTime.Now;
//                         withdrawal.LotNo = item.LotNo;
//                         withdrawal.UpdateBy = _userName;
//                         withdrawal.UpdVesionNo += 1;
//                         //withdrawal.UpdateDescription += _commonServices.UpdateDescription(_userName, item.UpdateDescription);
//
//                         _dbContext.Entry(withdrawal).State = EntityState.Modified;
//                     }
//                 }
//                 else
//                 {
//                     var itemLine = await _dbContext.ProduceIns.FirstOrDefaultAsync(a => a.Id == item.LineId);
//                     if (itemLine != null)
//                     {
//                         var prod = _commonServices.GetMasterItemByProductCode(_dbContext, item.ProductCode);
//                         //add trích rút thực tế
//                         var resultWithdrawal = SelectWithdrawalDetail(_dbContext, itemLine.ProductCode, item.ProductCode, itemLine.WoNo, prod.WithdrawalCode);
//
//                         StockWithdrawal withdrawal = new StockWithdrawal();
//
//                         decimal remaining = 0;
//                         if (resultWithdrawal != null)
//                         {
//                             remaining = resultWithdrawal.Remaining - withdrawal.Quantity <= 0 ? 0 : resultWithdrawal.Remaining - withdrawal.Quantity;
//                         }
//                         else
//                         {
//                             remaining = withdrawal.NumOfPlan - withdrawal.Quantity <= 0 ? 0 : withdrawal.NumOfPlan - withdrawal.Quantity;
//                         }
//
//                         withdrawal.So = itemLine.So;
//                         withdrawal.BranchCode = itemLine.BranchCode;
//                         withdrawal.Wo = itemLine.WoNo;
//                         withdrawal.ProductParentCode = itemLine.ProductCode;
//                         withdrawal.ProductCode = item.ProductCode;
//                         withdrawal.NumOfPlan = decimal.Parse(item.WithdrawalNumOfPlan);
//                         withdrawal.LotNo = item.LotNo;
//                         withdrawal.Quantity = decimal.Parse(item.WithdrawalQty);
//                         withdrawal.Remaining = remaining;
//                         withdrawal.NumberOutput = itemLine.NumberInput;
//                         withdrawal.WarehouseCode = prod.WithdrawalCode;
//                         withdrawal.WithdrawalDateTime = DateTime.Now.Date;
//                         withdrawal.LineInputId = itemLine.Id;
//                         withdrawal.AddDateTime = DateTime.Now;
//                         withdrawal.CreateBy = _userName;
//                         withdrawal.UpdVesionNo = 0;
//                         withdrawal.FactoryCode = _account.FactoryId;
//                         withdrawal.DepartmentCode = _account.DepartmentId;
//                         updateStock = withdrawal;
//                         numChange = decimal.Parse(item.WithdrawalQty);
//
//                         await _dbContext.StockWithdrawals.AddAsync(withdrawal);
//
//                     }
//                 }
//
//                 if (numChange > 0)
//                 {
//                     var resInventory = await _commonServices.StockUpsertInventoryOut(_dbContext, updateStock.ProductCode, updateStock.WarehouseCode, null, quantityShip: numChange, lotNo: item.LotNo, stockType: StockType.StockTransfer); ;
//                     if (resInventory.ResponseCode != 200)
//                     {
//                         //return res.OnException(resInventory.ResponseCode, resInventory.Message, resInventory.DevMessage, resInventory.Data);
//                     }
//                 }
//                 else
//                 {
//                     numChange = Math.Abs(numChange);
//                     var resInventory = await _commonServices.StockUpsertInventoryIn(_dbContext, updateStock.ProductCode, updateStock.WarehouseCode, null, numChange, lotNo: item.LotNo, stockInDate: new DateTime(), stockType: StockType.StockTransfer);
//                     if (resInventory.ResponseCode != 200)
//                     {
//                         //return res.OnException(resInventory.ResponseCode, resInventory.Message, resInventory.DevMessage, resInventory.Data);
//                     }
//                 }
//
//             }
//
//             await _dbContext.SaveChangesAsync();
//
//             return 1;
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
//                 var lstDataTable = expandoDict["DataTable"] as List<dynamic>;
//                 foreach (var kvp in lstDataTable)
//                 {
//                     var dataDict = new Dictionary<string, object>(kvp, StringComparer.OrdinalIgnoreCase);
//                     decimal numChange = 0;
//                     dataDict.TryGetValue("WithdrawalQty", out var wdQty);
//                     wdQty = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(wdQty?.ToString()) ? "0" : wdQty);
//
//                     if (int.Parse(dataDict["Id"].ToString()) > 0)
//                     {
//                         var condition = $"[ID]=N'{dataDict["Id"]}'";
//                         var withdrawal = HD_CoreHelper.GetDataByConditions(connection, tableName, transaction, condition: condition, user: _userName);
//                         if (withdrawal != null)
//                         {
//                             var withdrawalDict = new Dictionary<string, object>(withdrawal, StringComparer.OrdinalIgnoreCase);
//                             withdrawalDict.TryGetValue("Quantity", out var qty);
//                             qty = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(qty.ToString()) ? "0" : qty);
//
//                             numChange = decimal.Parse(wdQty.ToString()) - decimal.Parse(qty.ToString());
//                             withdrawal.Quantity = decimal.Parse(wdQty.ToString());
//
//                             HD_CoreHelper.UpsertData(connection, transaction, tableName, withdrawal, _userName);
//
//                             if (numChange > 0)
//                             {
//                                 HD_CoreHelper.StockUpsertInventory(connection, "StockReportInventory", withdrawalDict, "Out", transaction, _userName);
//                             }
//                             else
//                             {
//                                 HD_CoreHelper.StockUpsertInventory(connection, "StockReportInventory", withdrawalDict, "In", transaction, _userName);
//                             }
//                         }
//                     }
//                     else
//                     {
//                         var condition = $"[ID]=N'{dataDict["LineId"]}'";
//                         var produceIn = HD_CoreHelper.GetDataByConditions(connection, SCREENS.ProduceInDetail, transaction, condition: condition, user: _userName);
//                         if (produceIn != null)
//                         {
//                             var produceInDict = new Dictionary<string, object>(produceIn, StringComparer.OrdinalIgnoreCase);
//
//                             decimal remaining = 0;
//                             condition = $"[ProductCode]=N'{dataDict["ProductCode"]}'";
//                             var product = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, condition: condition, user: _userName);
//                             var productDict = new Dictionary<string, object>(product, StringComparer.OrdinalIgnoreCase);
//
//                             condition = $"[ProductParentCode]=N'{dataDict["ProductParent"]}' AND [ProductCode]=N'{dataDict["ProductCode"]}' AND [WO]=N'{produceInDict["WoNo"]}' AND [WarehouseCode]=N'{productDict["WithdrawalCode"]}'";
//                             var withdrawal = HD_CoreHelper.GetDataByConditions(connection, "StockWithdrawal", transaction, condition: condition, user: _userName);
//
//                             dynamic d = new ExpandoObject();
//                             ((IDictionary<string, object>)d)["So"] = produceInDict["So"];
//                             ((IDictionary<string, object>)d)["BranchCode"] = produceInDict["BranchCode"];
//                             ((IDictionary<string, object>)d)["Wo"] = produceInDict["WoNo"];
//                             ((IDictionary<string, object>)d)["ProductParentCode"] = produceInDict["ProductCode"];
//                             ((IDictionary<string, object>)d)["ProductCode"] = dataDict["ProductCode"];
//                             dataDict.TryGetValue("WithdrawalNumOfPlan", out var wdNumOfPlan);
//                             wdNumOfPlan = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(wdNumOfPlan?.ToString()) ? "0" : wdNumOfPlan);
//                             ((IDictionary<string, object>)d)["NumOfPlan"] = decimal.Parse(wdNumOfPlan.ToString());
//                             ((IDictionary<string, object>)d)["LotNo"] = dataDict["LotNo"];
//                             ((IDictionary<string, object>)d)["Quantity"] = decimal.Parse(wdQty.ToString());
//                             numChange = decimal.Parse(wdQty.ToString());
//                             ((IDictionary<string, object>)d)["Remaining"] = remaining;
//                             ((IDictionary<string, object>)d)["WarehouseCode"] = productDict["WithdrawalCode"];
//                             ((IDictionary<string, object>)d)["WithdrawalDateTime"] = DateTime.Now.Date;
//                             ((IDictionary<string, object>)d)["LineInputId"] = produceInDict["Id"];
//                             ((IDictionary<string, object>)d)["LocationCode"] = produceInDict["LocationCode"];
//
//                             HD_CoreHelper.UpsertData(connection, transaction, tableName, d, _userName);
//
//                             var dDict = new Dictionary<string, object>(d, StringComparer.OrdinalIgnoreCase);
//                             if (numChange > 0)
//                             {
//                                 HD_CoreHelper.StockUpsertInventory(connection, "StockReportInventory", dDict, "Out", transaction, _userName);
//                             }
//                             else
//                             {
//                                 HD_CoreHelper.StockUpsertInventory(connection, "StockReportInventory", dDict, "In", transaction, _userName);
//                             }
//                         }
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
//         private DataAccess.StockWithdrawal SelectWithdrawalDetail(ApplicationDbContext db, string productParentCode, string productCode, string wo, string warehouse)
//         {
//             string SQL = $"SELECT * FROM StockWithdrawal A WHERE 1 = 1 ";
//             SQL += string.IsNullOrEmpty(productParentCode) ? "" : $"AND A.[ProductParentCode] = '{productParentCode}' ";
//             SQL += string.IsNullOrEmpty(productCode) ? "" : $"AND A.[ProductCode] = '{productCode}' ";
//             SQL += string.IsNullOrEmpty(wo) ? "" : $"AND A.[WO] = '{wo}' ";
//             SQL += string.IsNullOrEmpty(warehouse) ? "" : $"AND A.[WarehouseCode] = '{warehouse}' ";
//             SQL += _commonServices.SqlWithFactoryAndDepartment(db);
//
//             var result = db.StockWithdrawals.FromSqlRaw(SQL).AsNoTracking().OrderByDescending(a => a.NumberOutput).FirstOrDefault();
//             return result;
//         }
//     }
// }
