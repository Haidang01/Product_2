//using Microsoft.AspNetCore.Http;
//using Microsoft.EntityFrameworkCore;
//using WebAPI.DataAccess;
//using System.Globalization;
//using System.Linq;
//using System.Threading.Tasks;
//using Libs.Models.Commons;
//using Libs.Constants;
//using HD_WebHelper;
//using HD_Helpers;
//using System.Collections.Generic;
//using Libs.Models.StockReportInventory;
//using WebAPI.Exceptions;
//using Microsoft.Data.SqlClient;
//using Microsoft.EntityFrameworkCore.Metadata.Internal;
//using static Libs.Constants.WebApi;
//using WebAPI.Helpers;
//using Microsoft.Extensions.Configuration;
//using System.IO;
//using System;

//namespace WebAPI.Services
//{
//    public class StockReportInventoryService : BaseServices
//    {
//        private readonly ApplicationDbContext _dbContext;
//        private CommonServices _commonServices;
//        private readonly string tableName = SCREENS.StockReportInventory;

//        public StockReportInventoryService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
//        {
//            _dbContext = dbContext;
//            _commonServices = commonServices;
//        }

//        /// <summary>
//        /// Search
//        /// </summary>
//        /// <param name="data"></param>
//        /// <returns></returns>
//        public async Task<List<StockReportInventoryViewDto>> GetData1(Dictionary<string, string> dictionarySearch)
//        {
//            string sql = @"SELECT * FROM StockReportInventory WHERE 1 = 1";
//            var lstAccount = await _dbContext.UserAccounts.ToListAsync();

//            var listSearch = dictionarySearch.ConvertToListSearch();
//            listSearch.UpdateSqlColumnNumeric("StartQty", "Quantity", "QuantityNG", "QuantityShip", "EndQty");
//            foreach (var searchItem in listSearch)
//            {
//                if (searchItem.ItemCode == "Warehouse")
//                {
//                    searchItem.ItemCode = "WarehouseName";
//                }
//            }

//            sql += listSearch.BuildSqlCondition();
//            // sql += _commonServices.SqlWithFactoryAndDepartment(_dbContext);

//            var factories =
//                await _dbContext.MasterFactories.ToDictionaryAsync(wc => wc.FactoryCode, wc => wc.FactoryName);
//            var departments =
//                await _dbContext.MasterDepartments.ToDictionaryAsync(wc => wc.DepartmentCode, wc => wc.DepartmentName);
//            var masterItems =
//                await _dbContext.MasterItems.ToListAsync();
//            try
//            {
//                var data = await _dbContext.StockReportInventories
//                .FromSqlRaw(sql)
//                .AsNoTracking()
//                .ToListAsync();
//                var result = data
//                .GroupBy(a => new { a.ProductCode, a.WarehouseCode, a.DepartmentCode, a.FactoryCode })
//                .Select(g => new StockReportInventoryViewDto
//                {
//                    Id = g.First().Id,
//                    ProductCode = g.Key.ProductCode,
//                    WarehouseCode = g.Key.WarehouseCode,
//                    StartQty = g.Sum(a => a.StartQty).ToString("#,##0", new CultureInfo("en-US")),
//                    StockInQty = g.Sum(a => a.Quantity).ToString("#,##0", new CultureInfo("en-US")),
//                    QuantityNG = g.Sum(a => a.QuantityNg).ToString("#,##0", new CultureInfo("en-US")),
//                    StockOutQty = g.Sum(a => a.QuantityShip).ToString("#,##0", new CultureInfo("en-US")),
//                    EndQty = g.Sum(a => a.EndQty).ToString("#,##0", new CultureInfo("en-US")),
//                    Period = g.First().Period,
//                    StockInDate = g.Max(a => a.StockInDate).Value.ToString("dd/MM/yyyy"),
//                    Factory = Libs.Helpers.Helpers.GetDataName(factories, g.First().FactoryCode),
//                    Department = Libs.Helpers.Helpers.GetDataName(departments, g.First().DepartmentCode),
//                    QuantityStockMin = masterItems.FirstOrDefault(a => a.ProductCode == g.First().ProductCode).QuantityStockMin.ToString(),
//                    QuantityStockMax = masterItems.FirstOrDefault(a => a.ProductCode == g.First().ProductCode).QuantityStockMax.ToString(),
//                    LogCreate = CommonServices.FormatCreateDateUser(g.First().AddDateTime, g.First().CreateBy,
//                        _userName, lstAccount),
//                    LogUpdate = CommonServices.FormatCreateDateUser(g.First().ModDateTime, g.First().UpdateBy,
//                        _userName, lstAccount),
//                })
//                .OrderBy(a => a.Warehouse)
//                .ThenBy(a => a.ProductCode)
//                .ToList();
//                return result;
//            }
//            catch (System.Exception ex)
//            {

//                throw;
//            }

//        }
//        public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
//        {
//            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//            var listSearch = dictionaryData.ConvertToListSearch();

//            var dynamicList = HD_CoreHelper.GetDataStockReport(connection, tableName, listSearch, user: _userName, pageSize: pageSize, pageIndex: pageIndex);

//            return dynamicList;
//        }

//        /// <summary>
//        /// delete item
//        /// </summary>
//        /// <param name="id"></param>
//        /// <returns></returns>
//        public async Task<ServiceResponseModel> Delete(int id)
//        {
//            ServiceResponseModel res = new();

//            var item = await _dbContext.StockReportInventories.FirstOrDefaultAsync(a => a.Id == id);
//            if (item != null)
//            {
//                _dbContext.StockReportInventories.Remove(item);
//                await _dbContext.SaveChangesAsync();
//            }
//            else
//            {
//                return res.OnException(responseCode: 409, message: "Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại.");
//            }

//            return res.OnSuccess();
//        }

//        public async Task<List<StockReportInventoryDetailDto>> GetDataDetailStock1(int id)
//        {
//            // Lấy stock report ban đầu với các trường cần thiết
//            var stockReport = await _dbContext.StockReportInventories
//                .Where(a => a.Id == id)
//                .Select(a => new
//                {
//                    a.WarehouseCode,
//                    a.ProductCode
//                })
//                .FirstOrDefaultAsync();

//            if (stockReport == null)
//            {
//                throw new HdsException(new Message(400, "Không tìm thấy dữ liệu"));
//            }

//            var stockReportDetails = await _dbContext.StockReportInventories
//                .Where(a => a.WarehouseCode == stockReport.WarehouseCode
//                            && a.ProductCode == stockReport.ProductCode
//                            && a.EndQty > 0)
//                .Select(x => new StockReportInventoryDetailDto
//                {
//                    Product = $"{x.ProductCode} ({_commonServices.GetMasterItemByProductCode(_dbContext, x.ProductCode).ProductName})",
//                    Warehouse = $"{x.WarehouseCode} ({_commonServices.GetMasterWorkCenterByCode(_dbContext, x.WarehouseCode).WorkName})",
//                    LotNo = x.LotNo,
//                    QuantityStock = x.EndQty.ToString(),
//                    StockInDate = x.StockInDate.Value.ToString("dd/MM/yyyy"),
//                })
//                .ToListAsync();

//            return stockReportDetails;
//        }
//        public async Task<List<StockReportInventoryDetailDto>> GetDataDetailStock(int id)
//        {
//            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

//            var condition = $"[ID]={id}";
//            var query = "[WarehouseCode], [ProductCode], [LocationCode]";
//            var stockReportInventory = HD_CoreHelper.GetDataByConditions(connection, tableName, null, query: query, condition: condition, user: _userName);
//            if (stockReportInventory == null)
//            {
//                throw new HdsException(new Message(400, "Không tìm thấy dữ liệu"));
//            }

//            List<StockReportInventoryDetailDto> stockReportDetails = new();

//            var stockReportInventoryDict = new Dictionary<string, object>(stockReportInventory, StringComparer.OrdinalIgnoreCase);
//            condition = $"[WarehouseCode]=N'{stockReportInventoryDict["WarehouseCode"]}' AND [LocationCode] = N'{stockReportInventoryDict["LocationCode"]}' AND [ProductCode]=N'{stockReportInventoryDict["ProductCode"]}' AND [EndQty] > 0";
//            var data = HD_CoreHelper.GetDataSearch(connection, tableName, null, supplementaryConditions: condition, user: _userName);
//            if (data != null)
//            {
//                foreach (var item in data)
//                {
//                    StockReportInventoryDetailDto obj = new();
//                    obj.Product = item.productCode;
//                    obj.Warehouse = item.warehouseCode;
//                    obj.Location = item.locationCode;
//                    obj.LotNo = item.lotNo;
//                    var endQty = HD_CoreHelper.FormatValueView(item.endQty);
//                    obj.QuantityStock = endQty;
//                    obj.StockInDate = item.stockInDate;

//                    stockReportDetails.Add(obj);
//                }
//            }

//            return stockReportDetails;
//        }
//    }
//}
