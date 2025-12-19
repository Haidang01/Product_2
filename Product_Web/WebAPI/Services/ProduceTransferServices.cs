// using HD_Helpers;
// using Libs.Constants;
// using Libs.Models.Commons;
// using Libs.Models.ProduceTransfer;
// using Microsoft.AspNetCore.Http;
// using Microsoft.Data.SqlClient;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Configuration;
// using System;
// using System.Collections.Generic;
// using System.Dynamic;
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
//     public class ProduceTransferServices : BaseServices
//     {
//         private readonly ApplicationDbContext _dbContext;
//         private readonly CommonServices _commonServices;
//         private readonly string tableName = SCREENS.ProduceTransfer;
//         public ProduceTransferServices(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
//         {
//             _dbContext = dbContext;
//             _commonServices = commonServices;
//         }
//
//         public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
//         {
//             using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             var conditions = $"[Remaining] > 0" + _commonServices.SqlWithFactoryAndDepartment(_dbContext, tableName);
//
//             var listSearch = dictionaryData.ConvertToListSearch();
//             //listSearch.UpdateSqlColumnName("Warehouse", "Destination");
//             //listSearch.UpdateSqlColumnNumeric("NumOfPlan", "Quantity", "Remaining");
//             foreach (var searchItem in listSearch)
//             {
//                 if (searchItem.ItemCode == "StockOutType")
//                 {
//                     searchItem.ItemValue = ProductStockOutTypeDictionary.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue)).Key ?? searchItem.ItemValue;
//                 }
//             }
//             var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, tableName, listSearch, conditions, pageSize: pageSize, pageIndex: pageIndex);
//
//             return dynamicList;
//         }
//         public async Task<object> GetModalData(int id)
//         {
//             using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             dynamic model = HD_CoreHelper.GetDataDetail(connection, tableName, id);
//             model.Quantity = model.Remaining;
//             return model;
//         }
//
//         public async Task<int> Upsert(object modelData)
//         {
//             var data = (ProduceTranserUpsertModel)modelData;
//             //Update
//             if (data.Id > 0)
//             {
//                 var transer = await _dbContext.ProduceTransfers.FirstOrDefaultAsync(a => a.Id == data.Id);
//                 if (transer == null)
//                 {
//                     //return res.OnException(responseCode: 409, message: "Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại.");
//                 }
//
//                 //Update ProduceTransfer
//                 transer.Quantity += data.Quantity;
//                 transer.Remaining = transer.NumOfPlan - transer.Quantity;
//                 transer.TransferDate = data.TransferDate;
//                 var warehouse = _commonServices.GetMasterWorkCenterByCode(_dbContext, data.WarehouseCode);
//                 transer.WarehouseCode = warehouse.WorkCenterCode;
//                 var fromLocation = _commonServices.GetMasterLocationByCode(_dbContext, data.FromLocationCode);
//                 transer.FromLocationCode = fromLocation.LocationCode;
//                 var destination = _commonServices.GetMasterWorkCenterByCode(_dbContext, data.DestinationCode);
//                 transer.DestinationCode = destination.WorkCenterCode;
//                 var toLocation = _commonServices.GetMasterLocationByCode(_dbContext, data.ToLocationCode);
//                 transer.ToLocationCode = toLocation.LocationCode;
//                 transer.NumberOutput += 1;
//                 //transer.UpdateDescription += _commonServices.UpdateDescription(_userName, data.UpdateDescription);
//
//                 transer.ModDateTime = DateTime.Now;
//                 transer.UpdateBy = _userName;
//                 transer.UpdVesionNo += 1;
//
//                 _dbContext.ProduceTransfers.Update(transer);
//
//                 if (string.IsNullOrEmpty(data.LotNo))
//                 {
//                     var stockReport = await _dbContext.StockReportInventories
//                         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                         .FirstOrDefaultAsync(a => a.ProductCode == transer.ProductCode
//                                                   && a.WarehouseCode == transer.WarehouseCode && a.EndQty > 0);
//                     if (stockReport != null)
//                     {
//                         //res.OnException(message: $"Sản phẩm {transer.ProductCode} không tồn tại trong kho {transer.WarehouseCode}. Vui lòng kiểm tra lại.");
//                     }
//                     data.LotNo = stockReport?.LotNo;
//                 }
//                 //Insert ProduceTransferDetail
//                 var transferDetail = new ProduceTransferDetail();
//                 transferDetail.Wo = transer.Wo;
//                 transferDetail.So = transer.So;
//                 transferDetail.BranchCode = transer.BranchCode;
//                 transferDetail.ProductParentCode = transer.ProductParentCode;
//                 transferDetail.ProductCode = transer.ProductCode;
//                 transferDetail.NumOfPlan = transer.NumOfPlan;
//                 transferDetail.Quantity = data.Quantity;
//                 transferDetail.LotNo = data.LotNo;
//                 transferDetail.Remaining = transferDetail.NumOfPlan - transferDetail.Quantity;
//                 transferDetail.TransferDate = data.TransferDate;
//                 transferDetail.WarehouseCode = transer.WarehouseCode;
//                 transferDetail.DestinationCode = transer.DestinationCode;
//                 transferDetail.StockOutType = transer.StockOutType;
//                 transferDetail.NumberOutput = transer.NumberOutput;
//                 transferDetail.AddDateTime = DateTime.Now;
//                 transferDetail.CreateBy = _userName;
//                 transferDetail.UpdVesionNo = 1;
//                 transferDetail.FactoryCode = _account.FactoryId;
//                 transferDetail.DepartmentCode = _account.DepartmentId;
//                 await _dbContext.ProduceTransferDetails.AddAsync(transferDetail);
//
//
//                 //Inventory Out
//                 var resInventoryOut = await _commonServices.StockUpsertInventoryOut(_dbContext, transer.ProductCode, transer.WarehouseCode, transer.FromLocationCode, stockType: StockType.StockTransfer, lotNo: data.LotNo, quantityShip: data.Quantity);
//                 //if (resInventoryOut.ResponseCode != 200)
//                 //{
//                 //    resInventoryOut.OnException(resInventoryOut.ResponseCode, resInventoryOut.Message, resInventoryOut.DevMessage, resInventoryOut.Data);
//                 //}
//                 if (!string.IsNullOrEmpty(resInventoryOut.Message))
//                 {
//                     throw new HdsException(new Message(400, resInventoryOut.Message));
//                 }
//
//                 //Inventory In
//                 var resInventory = await _commonServices.StockUpsertInventoryIn(_dbContext, transer.ProductCode, transer.DestinationCode, transer.ToLocationCode, data.Quantity, lotNo: data.LotNo, stockInDate: data.TransferDate, stockType: StockType.StockTransfer);
//                 //if (resInventory.ResponseCode != 200)
//                 //{
//                 //    resInventory.OnException(resInventory.ResponseCode, resInventory.Message, resInventory.DevMessage, resInventory.Data);
//                 //}
//                 if (!string.IsNullOrEmpty(resInventory.Message))
//                 {
//                     throw new HdsException(new Message(400, resInventoryOut.Message));
//                 }
//             }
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
//                 HD_CoreHelper_New.ValidateUpsert(connection, transaction, tableName, data, "Mã chuyển kho", out Dictionary<string, object> dictResults, _userName);
//                 if (dictResults != null)
//                 {
//                     //Upsert bảng chính
//                     dictResults.TryGetValue(tableName, out object value);
//                     var purchaseIn = HD_CoreHelper_New.ConvertObjectToDictionary(value);
//                     HD_CoreHelper_New.UpsertData(connection, transaction, tableName, purchaseIn, _userName, saveStockReport: true, stockInOutType: "Transfer");
//
//                     //Upsert bảng mapping
//                     dictResults.TryGetValue(DefaultKeyDictionary.MappingTable, out object valueMapping);
//                     var mappingData = HD_CoreHelper_New.ConvertObjectToDictionary(valueMapping);
//                     bool isUpdate = purchaseIn.TryGetValue("id", out object Id) && !string.IsNullOrEmpty(Id?.ToString()) && int.Parse(Id.ToString()) > 0;
//                     HD_CoreHelper_New.UpsertMappingData(connection, transaction, tableName, mappingData, _userName, isUpdate);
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
//         public async Task Delete(int id)
//         {
//             using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//             connection.Open();
//             using var transaction = connection.BeginTransaction();
//
//             var condition = $"[ID] = '{id}'";
//             var errorList = HD_CoreHelper.DeleteData(connection, tableName, condition, transaction);
//
//             if (!string.IsNullOrEmpty(errorList))
//             {
//                 transaction.Rollback();
//                 throw new HdsException(new Message(400, errorList));
//             }
//
//             transaction.Commit();
//         }
//     }
// }
