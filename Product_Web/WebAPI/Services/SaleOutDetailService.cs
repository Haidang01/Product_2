// using Microsoft.AspNetCore.Http;
// using Microsoft.EntityFrameworkCore;
// using WebAPI.DataAccess;
// using System;
// using System.Globalization;
// using System.Linq;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.SaleOutDetail;
// using Libs.Constants;
// using HD_WebHelper;
// using HD_Helpers;
// using System.Collections.Generic;
// using static Libs.Constants.WebApi;
// using Microsoft.Extensions.Configuration;
// using System.IO;
// using Microsoft.Data.SqlClient;
// using WebAPI.Helpers;
// using Dapper;
// using System.Dynamic;
//
// namespace WebAPI.Services
// {
//     public class SaleOutDetailService : BaseServices
//     {
//         private readonly ApplicationDbContext _dbContext;
//         private CommonServices _commonServices;
//         private readonly string tableName = SCREENS.SaleOutDetail;
//
//         public SaleOutDetailService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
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
//         public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionarySearch, int pageSize, int pageIndex)
//         {
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//             var listSearch = dictionarySearch.ConvertToListSearch();
//             foreach (var searchItem in listSearch)
//             {
//                 switch (searchItem.ItemCode)
//                 {
//                     // TAM
//                     // case "Customer":
//                     //     searchItem.ItemCode = "CustomerCode";
//                     //     searchItem.ItemValue = _dbContext.MasterCustomerVendors
//                     //         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                     //         .FirstOrDefault(a => a.ItemName.Contains(searchItem.ItemValue))?.ItemCode ?? searchItem.ItemValue;
//                     //     break;
//                     // case "Warehouse":
//                     //     searchItem.ItemCode = "WarehouseCode";
//                     //     searchItem.ItemValue = _dbContext.MasterWorkCenters
//                     //         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                     //         .FirstOrDefault(a => a.WorkName.Contains(searchItem.ItemValue))?.WorkCode ?? searchItem.ItemValue;
//                     //     break;
//                 }
//             }
//             var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, tableName, listSearch, pageSize: pageSize, pageIndex: pageIndex);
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
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             var model = HD_CoreHelper.GetDataDetail(connection, tableName, id);
//
//             return model;
//         }
//
//         /// <summary>
//         /// Update or Insert
//         /// </summary>
//         /// <param name="data"></param>
//         /// <returns></returns>
//         public async Task<int> Upsert1(SaleOutDetailUpsertModel data)
//         {
//             DateTime scanDate = DateTime.Parse(data.DeliveryDate);
//             DateTime MinDate = new DateTime(scanDate.Year, scanDate.Month, 1);
//             DateTime MaxDate = DateTime.Now;
//             if (DateTime.Now.Year > scanDate.Year || DateTime.Now.Year == scanDate.Year && DateTime.Now.Month >= scanDate.Month)
//             {
//                 MaxDate = MinDate.AddMonths(1).AddDays(-1);
//             }
//
//             if (scanDate < MinDate || scanDate > MaxDate)
//             {
//                 //return res.OnException(message: $"Ngày giao hàng phải nằm trong khoảng {MinDate.ToString("dd/MM/yyyy")} đến {MaxDate.ToString("dd/MM/yyyy")}");
//             }
//
//             var saleOutDetail = await _dbContext.SaleOutDetails.FirstOrDefaultAsync(a => a.Id == data.Id);
//             if (saleOutDetail != null)
//             {
//                 decimal remaining = 0;
//                 decimal changeQty = 0;
//                 int numOutput = 0;
//                 var listSaleOutDetail = await _dbContext.SaleOutDetails.Where(a => a.SaleOutId == saleOutDetail.SaleOutId).OrderBy(a => a.NumberOutput).ToListAsync();
//                 remaining = listSaleOutDetail[0].NumOfPlan;
//                 foreach (var i in listSaleOutDetail)
//                 {
//                     if (remaining <= 0) //Xóa bản ghi dư thừa sau khi sửa số lượng
//                     {
//                         _dbContext.SaleOutDetails.Remove(i);
//                     }
//                     else
//                     {
//                         numOutput++;
//                         i.NumberOutput = numOutput;
//                         if (i.Id == saleOutDetail.Id)  //Update số lượng nhập theo id
//                         {
//                             changeQty = i.Quantity - data.Quantity;
//                             i.Quantity = data.Quantity;
//                             remaining -= i.Quantity;
//                             i.Remaining = remaining;
//                             i.Price = i.Quantity * i.UnitPrice;
//                             i.ModDateTime = DateTime.Now;
//                             i.UpdateBy = _userName;
//                             i.UpdVesionNo += 1;
//
//                             _dbContext.Entry(i).State = EntityState.Modified;
//                         }
//                         else //Update số lượng còn lại của các lần nhập so với chỉ thị nhập
//                         {
//                             remaining -= i.Quantity;
//                             i.Remaining = remaining;
//                             i.ModDateTime = DateTime.Now;
//                             i.UpdateBy = _userName;
//                             i.UpdVesionNo += 1;
//
//                             _dbContext.Entry(i).State = EntityState.Modified;
//                         }
//                     }
//                     //i.UpdateDescription += _commonServices.UpdateDescription(_userName, data.UpdateDescription);
//
//                 }
//
//                 var itemInventory = await _dbContext.StockReportInventories
//                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                     .FirstOrDefaultAsync(a => a.ProductCode.Equals(saleOutDetail.ProductCode) && a.WarehouseCode.Equals(saleOutDetail.WarehouseCode));
//                 if (itemInventory != null)
//                 {
//                     itemInventory.QuantityShip -= changeQty;
//                     var endQty = itemInventory.StartQty + itemInventory.Quantity - itemInventory.QuantityNg - itemInventory.QuantityShip;
//                     itemInventory.EndQty = endQty <= 0 ? 0 : endQty;
//                     itemInventory.TotalOut -= changeQty;
//                     itemInventory.ModDateTime = DateTime.Now;
//                     itemInventory.UpdateBy = _userName;
//                     itemInventory.UpdVesionNo += 1;
//
//                     _dbContext.Entry(itemInventory).State = EntityState.Modified;
//                 }
//
//                 var saleOut = await _dbContext.SaleOuts.FirstOrDefaultAsync(a => a.Id == saleOutDetail.SaleOutId);
//                 if (saleOut != null)
//                 {
//                     saleOut.Quantity -= changeQty;
//                     saleOut.Remaining = saleOut.NumOfPlan - saleOut.Quantity;
//                     saleOut.NumberOutput = numOutput <= 1 ? 1 : numOutput;
//                     saleOut.ModDateTime = DateTime.Now;
//                     saleOut.UpdateBy = _userName;
//                     saleOut.UpdVesionNo += 1;
//
//                     _dbContext.Entry(saleOut).State = EntityState.Modified;
//                 }
//             }
//
//             await _dbContext.SaveChangesAsync();
//
//             return data.Id;
//         }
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
//                             HD_CoreHelper.UpsertDataDetail(connection, transaction, tableName, data, _userName, stockInOutType: "Out");
//                             break;
//                             //case InputTypeCode.OutPlan:
//                             //    HD_CoreHelper.UpsertData(connection, transaction, tableName, data, _userName);
//                             //    HD_CoreHelper.StockUpsertInventory(connection, "StockReportInventory", expandoDict, "In", transaction, _userName);
//                             //    break;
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
//         /// <summary>
//         /// delete item
//         /// </summary>
//         /// <param name="id"></param>
//         /// <returns></returns>
//         public async Task<ServiceResponseModel> Delete(int id)
//         {
//             ServiceResponseModel res = new();
//
//             var saleOutDetail = await _dbContext.SaleOutDetails.FirstOrDefaultAsync(a => a.Id == id);
//             if (saleOutDetail != null)
//             {
//                 decimal remaining = 0;
//                 decimal changeQty = 0;
//                 int numOutput = 0;
//                 var listSaleOutDetail = await _dbContext.SaleOutDetails.Where(a => a.SaleOutId == saleOutDetail.SaleOutId).OrderBy(a => a.NumberOutput).ToListAsync();
//                 remaining = listSaleOutDetail[0].NumOfPlan;
//                 foreach (var i in listSaleOutDetail)
//                 {
//                     if (remaining <= 0) //Xóa bản ghi dư thừa sau khi sửa số lượng
//                     {
//                         _dbContext.SaleOutDetails.Remove(i);
//                     }
//                     else
//                     {
//                         if (i.Id == saleOutDetail.Id)  //Update số lượng nhập theo id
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
//                             numOutput++;
//                             i.NumberOutput = numOutput;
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
//                 var reportDetail = await _dbContext.StockReportInventories
//                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                     .FirstOrDefaultAsync(a => a.ProductCode.Equals(saleOutDetail.ProductCode) && a.WarehouseCode.Equals(saleOutDetail.WarehouseCode));
//                 if (reportDetail != null)
//                 {
//                     reportDetail.QuantityShip -= changeQty;
//                     var endQty = reportDetail.StartQty + reportDetail.Quantity - reportDetail.QuantityNg - reportDetail.QuantityShip;
//                     reportDetail.EndQty = endQty <= 0 ? 0 : endQty;
//                     reportDetail.TotalOut -= changeQty;
//                     reportDetail.ModDateTime = DateTime.Now;
//                     reportDetail.UpdateBy = _userName;
//                     reportDetail.UpdVesionNo += 1;
//
//                     _dbContext.Entry(reportDetail).State = EntityState.Modified;
//                 }
//
//                 var saleOut = await _dbContext.SaleOuts.FirstOrDefaultAsync(a => a.Id == saleOutDetail.SaleOutId);
//                 if (saleOut != null)
//                 {
//                     saleOut.Quantity -= changeQty;
//                     saleOut.Remaining = saleOut.NumOfPlan - saleOut.Quantity;
//                     saleOut.NumberOutput = numOutput <= 1 ? 1 : numOutput;
//                     saleOut.ModDateTime = DateTime.Now;
//                     saleOut.UpdateBy = _userName;
//                     saleOut.UpdVesionNo += 1;
//
//                     _dbContext.Entry(saleOut).State = EntityState.Modified;
//                 }
//             }
//
//             await _dbContext.SaveChangesAsync();
//
//             return res.OnSuccess();
//         }
//     }
// }
