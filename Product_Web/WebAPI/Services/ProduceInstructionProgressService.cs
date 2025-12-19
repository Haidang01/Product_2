using Libs.Constants;
using Libs.Models.Commons;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.DataAccess;
using static Libs.Constants.WebApi;
using WebAPI.Helpers;
using HD_Helpers;
using System.Linq;
using Libs.Models.StockReportInventory;
using System;
using Dapper;
using WebAPI.Exceptions;
using Libs.Models.ProduceIn;
using Libs.Models.ProduceInDetail;

namespace WebAPI.Services
{
    public class ProduceInstructionProgressService : BaseServices
    {
        private readonly ApplicationDbContext _dbContext;

        private readonly CommonServices _commonServices;

        //private SystemAccount _account;
        private readonly string tableName = SCREENS.ProduceInstructionProgress;

        public ProduceInstructionProgressService(IHttpContextAccessor accesor, ApplicationDbContext dbContext,
            CommonServices commonServices, IConfiguration config) : base(accesor, config)
        {
            _dbContext = dbContext;
            _commonServices = commonServices;
        }

        public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize,
            int pageIndex)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            var listSearch = dictionaryData.ConvertToListSearch();

            var dynamicList = HD_CoreHelper.GetDataProduceInstructionProgress(connection, tableName, listSearch,
                user: _userName, pageSize: pageSize, pageIndex: pageIndex, tableFrom: SCREENS.ProduceInstruction);
            //var dynamicList = HD_CoreHelper.GetDataProduceInstructionProgress(connection, tableName, listSearch, supplementaryConditions: condition, user: _userName, pageIndex: pageIndex, pageSize: pageSize,);

            return dynamicList;
        }

        // public async Task<List<ProduceInViewDto>> GetDataDetail(string soNo)
        // {
        //     await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        //
        //     var condition = $"[So]=N'{soNo.Trim()}'";
        //     var query = "[So], [WoNo], [WarehouseCode], [ProductCode], [BranchCode]";
        //     var stockReportInventory = HD_CoreHelper.GetDataByConditionsDetail(connection, SCREENS.ProduceIn, null, query: query, condition: condition, user: _userName);
        //     if (stockReportInventory == null)
        //     {
        //         throw new HdsException(new Message(400, "Không tìm thấy dữ liệu"));
        //     }
        //
        //     List<ProduceInViewDto> stockReportDetails = new();
        //
        //     var stockReportInventoryDict = new Dictionary<string, object>(stockReportInventory, StringComparer.OrdinalIgnoreCase);
        //     condition = $"[So]=N'{soNo.Trim()}' AND [BranchCode] = N'{stockReportInventoryDict["BranchCode"]}'";
        //     var data = HD_CoreHelper.GetDataSearch_Old(connection, SCREENS.ProduceIn, null, supplementaryConditions: condition, user: _userName);
        //     if (data != null)
        //     {
        //         foreach (var item in data)
        //         {
        //             ProduceInViewDto obj = new();
        //             obj.ProductCode = item.productCode;
        //             obj.BranchCode = item.branchCode;
        //             obj.Warehouse = item.warehouseCode;
        //             obj.So = item.so;
        //             obj.LotNo = item.lotNo;
        //             var quantityStr = HD_CoreHelper.FormatValueView(item.quantity);
        //             obj.Quantity = quantityStr;
        //             var quantityPlanStr = HD_CoreHelper.FormatValueView(item.quantityPlan);
        //             obj.QuantityPlan = quantityPlanStr;
        //             obj.WoDate = item.woDate;
        //             obj.WoNo = item.woNo;
        //             
        //             double.TryParse(item.quantity?.ToString(), out double quantityValue);
        //             double.TryParse(item.quantityPlan?.ToString(), out double quantityPlanValue);
        //
        //             obj.Percentage = quantityPlanValue != 0 ? Math.Round(quantityValue / quantityPlanValue * 100, 2) : 0;
        //
        //             stockReportDetails.Add(obj);
        //         }
        //     }
        //
        //     return stockReportDetails;
        // }
        public async Task<List<dynamic>> GetDataDetail(string woNo)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            string sql =
                @"SELECT SoNo, BranchCode, WoNo, PlanDate, ProductCode, ProductName, QuantityPlan, QuantityReal, QuantityRemain, FinishRate, Process01, Process02, Process03, Process04, Process05, Process06, Process07, Process08, Process09, 
                                              Process10
                            FROM     dbo.fnProduceCommandProgress(NULL, NULL, @WoNo) AS ProduceInstructionProgress
                            WHERE  (WoNo = @WoNo)";

            var lstItem = connection.Query(sql, new { WoNo = woNo }).ToList();
            return lstItem;
        }

        public async Task<List<ProduceInDetailViewDto>> GetDataDetailProduceIn(string woNo)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            var produceInExists = await connection.ExecuteScalarAsync<int>(@"
        SELECT COUNT(1) FROM ProduceIn p JOIN ProduceInstruction i ON p.ProduceInstructionId = i.ID WHERE i.WoNo = @WoNo",
                new { WoNo = woNo });

            if (produceInExists == 0)
            {
                throw new HdsException(new Message(400,
                    $"WO '{woNo}' chưa có dữ liệu trong ProduceIn."));
            }

            var parameters = new { WoNo = woNo };
            var data = HD_CoreHelper.GetDataByModal(connection, "PRODUCEIN_DETAIL", parameters, _userName);

            List<ProduceInDetailViewDto> result = new();

            foreach (var item in data)
            {
                var obj = new ProduceInDetailViewDto
                {
                    WoNo = item.WoNo,
                    SoNo = item.SoNo,
                    ProductCode = item.productCode,
                    ProductName = item.productName,
                    Warehouse = item.warehouseCode,
                    BranchCode = item.branchCode,
                    Quantity = HD_CoreHelper.FormatValueView(item.quantityReal),
                    QuantityPlan = HD_CoreHelper.FormatValueView(item.quantityPlan),
                    WoDate = item.produceDate,
                    ProcessCode = item.processCode,
                    NumberProcess = item.numberProcess
                };
                result.Add(obj);
            }

            return result;
        }
    }
}