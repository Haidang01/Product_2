// using Microsoft.AspNetCore.Http;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Configuration;
// using WebAPI.DataAccess;
// using System.Collections.Generic;
// using System;
// using System.Linq;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.ProduceTransferDetail;
// using HD_Helpers;
// using static Libs.Constants.WebApi;
// using System.IO;
// using Microsoft.Data.SqlClient;
// using WebAPI.Helpers;
// using Libs.Constants;
//
// namespace WebAPI.Services
// {
//     public class ProduceTransferDetailServices : BaseServices
//     {
//         private readonly ApplicationDbContext _dbContext;
//         private readonly CommonServices _commonServices;
//         private readonly string tableName =SCREENS.ProduceTransferDetail;
//
//         public ProduceTransferDetailServices(IHttpContextAccessor accesor, ApplicationDbContext dbContext,
//             CommonServices commonServices, IConfiguration config) : base(accesor, config)
//         {
//             _dbContext = dbContext;
//             _commonServices = commonServices;
//         }
//
//         public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize,
//             int pageIndex)
//         {
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             //var conditions = $"[Remaining] > 0" + _commonServices.SqlWithFactoryAndDepartment(_dbContext);
//
//             var listSearch = dictionaryData.ConvertToListSearch();
//             //listSearch.UpdateSqlColumnName("Warehouse", "Destination");
//             //listSearch.UpdateSqlColumnNumeric("NumOfPlan", "Quantity", "Remaining");
//             foreach (var searchItem in listSearch)
//             {
//                 if (searchItem.ItemCode == "StockOutType")
//                 {
//                     searchItem.ItemValue =
//                         ProductStockOutTypeDictionary.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue)).Key ??
//                         searchItem.ItemValue;
//                 }
//             }
//
//             var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, tableName, listSearch,
//                 pageSize: pageSize, pageIndex: pageIndex);
//
//             return dynamicList;
//         }
//
//         public async Task<object> GetModalData(int id)
//         {
//             using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             var model = HD_CoreHelper.GetDataDetail(connection, tableName, id);
//
//             return model;
//         }
//
//         /// <summary>
//         /// Insert or Update Produce Transfer
//         /// </summary>
//         /// <param name="data"></param>
//         /// <returns></returns>
//         public async Task<int> Upsert(object model)
//         {
//             var data = (ProduceTranserDetailUpsertModel)model;
//             //Update
//             if (data.Id > 0)
//             {
//                 decimal QuantityDifferent = 0;
//                 var transerDetail = await _dbContext.ProduceTransferDetails.FirstOrDefaultAsync(a => a.Id == data.Id);
//                 if (transerDetail == null)
//                 {
//                     //return res.OnException(responseCode: 409, message: "Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại.");
//                 }
//
//                 QuantityDifferent = data.Quantity - transerDetail.Quantity;
//
//                 //Update ProduceTransferDetail
//                 transerDetail.Quantity = data.Quantity;
//                 transerDetail.Remaining = transerDetail.NumOfPlan - transerDetail.Quantity;
//                 transerDetail.TransferDate = data.TransferDate;
//                 //transerDetail.UpdateDescription += _commonServices.UpdateDescription(_userName, data.UpdateDescription);
//                 transerDetail.LotNo = data.LotNo;
//
//                 transerDetail.ModDateTime = DateTime.Now;
//                 transerDetail.UpdateBy = _userName;
//                 transerDetail.UpdVesionNo += 1;
//
//                 _dbContext.ProduceTransferDetails.Update(transerDetail);
//
//                 //Update ProduceTransfer
//                 var transer = await _dbContext.ProduceTransfers
//                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                     .FirstOrDefaultAsync(a =>
//                         a.Wo.Equals(transerDetail.Wo) && a.ProductCode.Equals(transerDetail.ProductCode));
//                 if (QuantityDifferent != 0 && transer == null)
//                 {
//                     //return res.OnException(responseCode: 409, message: "Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại.");
//                 }
//
//                 transer.Quantity += QuantityDifferent;
//                 transer.Remaining = transer.NumOfPlan - transer.Quantity;
//                 if (transerDetail.TransferDate > transer.TransferDate)
//                 {
//                     transer.TransferDate = transerDetail.TransferDate;
//                 }
//
//                 transer.ModDateTime = DateTime.Now;
//                 transer.UpdateBy = _userName;
//                 transer.UpdVesionNo += 1;
//
//                 _dbContext.ProduceTransfers.Update(transer);
//             }
//
//             await _dbContext.SaveChangesAsync();
//
//             return data.Id;
//         }
//
//         /// <summary>
//         /// Delete Produce Transfer
//         /// </summary>
//         /// <param name="id"></param>
//         /// <returns></returns>
//         public async Task<ServiceResponseModel> Delete(int id)
//         {
//             ServiceResponseModel res = new();
//
//             var transfer = await _dbContext.ProduceTransferDetails.FirstOrDefaultAsync(a => a.Id == id);
//             if (transfer != null)
//             {
//                 _dbContext.ProduceTransferDetails.Remove(transfer);
//                 await _dbContext.SaveChangesAsync();
//             }
//             else
//             {
//                 return res.OnException(responseCode: 409,
//                     message: "Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại.");
//             }
//
//             return res.OnSuccess();
//         }
//     }
// }