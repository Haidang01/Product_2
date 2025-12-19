// using Dapper;
// using HD_Helpers;
// using HD_WebHelper;
// using Libs.Constants;
// using Libs.Models.Commons;
// using Libs.Models.StockReportDetail;
// using Libs.Models.StockReportInventory;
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
//
// namespace WebAPI.Services
// {
//     public class StockReportDetailService : BaseServices
//     {
//         private CommonServices _commonServices;
//         private readonly string tableName = SCREENS.StockReportDetail;
//         private string connectionString { get; set; }
//
//         public StockReportDetailService(IHttpContextAccessor accesor, CommonServices commonServices, IConfiguration config) : base(accesor, config)
//         {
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
//             try
//             {
//                 await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//                 //var condition = $"[FactoryCode] = N'NM02'";
//                 var listSearch = dictionarySearch.ConvertToListSearch();
//                 var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, tableName, listSearch, pageSize: pageSize, pageIndex: pageIndex, tableView: SCREENS.VStockReportDetail);
//
//                 var listWorkCenter = connection.Query<MasterWorkCenter>("SELECT * FROM dbo.MasterWorkCenter").ToList();
//                 var listLocation = connection.Query<MasterLocation>("SELECT * FROM dbo.MasterLocation").ToList();
//
//                 foreach (var item in dynamicList.Data)
//                 {
//                     if (item.warehouseCode != null)
//                     {
//                         item.warehouseName = listWorkCenter.FirstOrDefault(f => f.WorkCode == item.warehouseCode).WorkName;
//                     }
//
//                     if (item.fromLocationCode != null)
//                     {
//                         item.fromLocationName = listLocation.FirstOrDefault(f => f.LocationCode == item.fromLocationCode).LocationName;
//
//                     }
//
//                     if (item.destinationCode != null)
//                     {
//                         item.destinationName = listWorkCenter.FirstOrDefault(f => f.WorkCode == item.destinationCode).WorkName;
//                     }
//
//                     if (item.toLocationCode != null)
//                     {
//                         item.toLocationName = listLocation.FirstOrDefault(f => f.LocationCode == item.toLocationCode).LocationName;
//                     }
//                 }
//
//                 return dynamicList;
//             }
//             catch (Exception ex)
//             {
//
//                 throw;
//             }
//         }
//     }
// }
