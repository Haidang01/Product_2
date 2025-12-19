// using Microsoft.AspNetCore.Http;
// using WebAPI.DataAccess;
// using System;
// using System.Linq;
// using System.Threading.Tasks;
// using System.Collections.Generic;
// using HD_Helpers;
// using System.IO;
// using OfficeOpenXml;
// using WebAPI.Exceptions;
// using Microsoft.Extensions.Configuration;
// using Microsoft.Data.SqlClient;
// using WebAPI.Helpers;
// using Libs.Constants;
// using Libs.Models.Commons;
// using Microsoft.EntityFrameworkCore;
//
// namespace WebAPI.Services
// {
//     public class ProduceTraceabilityService : BaseServices
//     {
//         private readonly string _tableName = SCREENS.ProduceTraceability;
//         private readonly ApplicationDbContext _dbContext;
//
//         public ProduceTraceabilityService(IHttpContextAccessor accessor, IConfiguration config, ApplicationDbContext dbContext) : base(accessor, config)
//         {
//             _dbContext = dbContext;
//         }
//
//         public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize,
//             int pageIndex)
//         {
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             var listSearch = dictionaryData.ConvertToListSearch();
//             var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection,_tableName, listSearch, pageSize: pageSize , pageIndex: pageIndex, tableView: "SaleOutDetail");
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
//             var model = HD_CoreHelper.GetDataDetail(connection, _tableName, id);
//
//             return model;
//         }
//         /// <summary>
//         /// delete item
//         /// </summary>
//         /// <param name="id"></param>
//         /// <returns></returns>
//         public async Task Delete(List<string> ids)
//         {
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//             connection.Open();
//             await using var transaction = connection.BeginTransaction();
//             var idList = string.Join(",", ids.Select(id => $"'{id}'"));
//             var condition = $"[ID] IN ({idList})";
//             var errorList = HD_CoreHelper.DeleteData(connection, _tableName, condition, transaction);
//
//             if (!string.IsNullOrEmpty(errorList))
//             {
//                 transaction.Rollback();
//                 throw new HdsException(new Message(400, errorList));
//             }
//
//             transaction.Commit();
//         }
//
//         public async Task<object> GetProduceDetail(string branchCode, string soNo, string batchNo)
//         {
//             var data = await (
//                 from p in _dbContext.ProduceInDetails
//                 join w in _dbContext.MasterWorkCenters
//                     on p.WarehouseCode equals w.WorkCenterCode
//                 join i in _dbContext.MasterItems
//                     on p.ProductCode equals i.ProductCode
//                 join m in _dbContext.MasterMachines
//                     on p.MachineCode equals m.MachineCode
//                     join pt in _dbContext.ProduceTransfers
//                     on p.WoNo equals pt.Wo 
//                 where (p.BranchCode == branchCode && p.So == soNo) || (batchNo.Contains(p.BatchNoTotal))
//                 select new
//                 {
//                     p.WoNo,
//                     p.So,
//                     p.ProductCode,
//                     i.ProductName,
//                     p.LotNo,
//                     p.Quantity,
//                     p.QuantityNg,
//                     p.WoDate,
//                     p.WarehouseCode,
//                     p.ProcessCode,
//                     p.MachineCode
//                 }
//             ).ToListAsync();
//
//
//             return data;
//         }
//
//
//         public async Task<object> GetPurchaseDetail(string branchCode, string soNo, string batchNo)
//         {
//             var data = await (
//                 from p in _dbContext.PurchaseInDetails
//
//                 join w in _dbContext.MasterWorkCenters
//                     on p.WarehouseCode equals w.WorkCenterCode into wj
//                 from w in wj.DefaultIfEmpty()
//
//                 join s in _dbContext.MasterCustomerVendors
//                     on p.SupplierCode equals s.CustomerVendorCode into sj
//                 from s in sj.DefaultIfEmpty()
//
//                 join pd in _dbContext.MasterItems
//                     on p.ProductCode equals pd.ProductCode
//
//                 join pt in (
//                     from t in _dbContext.ProduceTransfers
//                     group t by t.So into g
//                     select new
//                     {
//                         So = g.Key,
//                         DestinationCode = g.Max(x => x.DestinationCode)
//                     }
//                 ) on p.SoNo equals pt.So into ptj
//                 from pt in ptj.DefaultIfEmpty()
//
//                 join dest in _dbContext.MasterWorkCenters
//                     on pt.DestinationCode equals dest.WorkCenterCode into destj
//                 from dest in destj.DefaultIfEmpty()
//                 where (p.BranchCode == branchCode && p.SoNo == soNo) || (batchNo.Contains(p.BatchNoTotal))
//                 select new
//                 {
//                     p.PoNo,
//                     p.SoNo,
//                     p.ProductCode,
//                     pd.ProductName,
//                     p.LotNo,
//                     p.Quantity,
//                     p.QuantityNg,
//                     p.Remaining,
//                     p.UnitPrice,
//                     p.Price,
//                     p.ScanDate,
//
//                     // Kho chứa (nhập từ nhà cung cấp)
//                     p.WarehouseCode,
//                     WarehouseName = w.WorkCenterName ?? "",
//
//                     // Kho trích rút (kho dùng)
//                     DestinationCode = pt.DestinationCode,
//                     DestinationName = dest.WorkCenterName ?? "",
//
//                     p.SupplierCode,
//                     SupplierName = s.CustomerVendorName ?? ""
//                 }
//             ).ToListAsync();
//
//
//             return data;
//         }
//
//
//     }
// }