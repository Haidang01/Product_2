using Dapper;
using HD_ExcelHelper;
using HD_Helpers;
using HD_Helpers.Models;
using Libs.Constants;
using Libs.Models.Commons;
using Libs.Models.ProduceInstruction;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.DataAccess;
using WebAPI.Exceptions;
using WebAPI.Helpers;
using static Libs.Constants.WebApi;
using static PdfSharp.Capabilities;

namespace WebAPI.Services
{
    public class ProduceInstructionService : BaseServices
    {
        private readonly ApplicationDbContext _dbContext;

        private readonly CommonServices _commonServices;

        //private SystemAccount _account;
        private readonly string templateFilePath = FilePath.ProduceInstruction_TemplateImport;
        private readonly string tableName = SCREENS.ProduceInstruction;

        public ProduceInstructionService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
        {
            _dbContext = dbContext;
            _commonServices = commonServices;
        }

        //----------------------------------------DAPPER-----------------------------------------------------//
        public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            var listSearch = dictionaryData.ConvertToListSearch();
            foreach (var searchItem in listSearch)
            {
                switch (searchItem.ItemCode.ToLower())
                {
                    case "Status":
                        searchItem.ItemValue = ProduceInstructionTypeDictionary.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue)).Key;
                        break;
                }
            }

            var condition = $"Status != '{ProduceInstructionType.Completed}'";
            var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, tableName, listSearch, supplementaryConditions: condition, user: _userName, pageIndex: pageIndex,
                pageSize: pageSize);

            return dynamicList;
        }

        public async Task<List<ComboboxModel>> GetProductListBySo(string so)
        {
            var productCodes = await _dbContext.SaleOrders
                .Where(x => x.SoNo == so)
                .Select(x => x.Product.ProductCode)
                .Distinct()
                .ToListAsync();

            var parentProducts = await _dbContext.MasterItems
                .Where(x => productCodes.Contains(x.ProductCode))
                .Select(x => new ComboboxModel
                {
                    Value = x.ProductCode,
                    Label = $"{x.ProductCode} ({x.ProductName})"
                })
                .ToListAsync();

            var dateNowInt = DateHelper.ConvertToInt(DateTime.Now);
            var productOptions = await _dbContext.MasterBoms
                .Where(b => productCodes.Contains(b.ProductParent.ProductCode) &&
                            (b.StartDate <= dateNowInt && (b.EndDate == null || b.EndDate >= dateNowInt)))
                .Select(b => new ComboboxModel
                {
                    Value = b.ProductChild.ProductCode,
                    Label = $"{b.ProductChild.ProductCode} ({b.ProductChild.ProductCode})"
                })
                .ToListAsync();

            var result = parentProducts.Concat(productOptions)
                .GroupBy(x => x.Value)
                .Select(x => x.First())
                .ToList();

            return result;
        }


        public async Task<PaginatedResult<dynamic>> GetDataHistory1(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
        {
            //string sql = $@"SELECT * FROM ProduceInstruction WHERE 1 = 1 AND Status = '{ProduceInstructionType.Completed}'";

            //var listSearch = dictionaryData.ConvertToListSearch();
            //listSearch.UpdateSqlColumnNumeric("NumOfPlan", "Quantity");
            //foreach (var searchItem in listSearch)
            //{
            //    if (searchItem.ItemCode == "Status")
            //    {
            //        searchItem.ItemValue = ProduceInstructionTypeDictionary.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue)).Key;
            //    }
            //}
            //sql += listSearch.BuildSqlCondition();
            //sql += _commonServices.SqlWithFactoryAndDepartment(_dbContext);

            //var factories = await _dbContext.MasterFactories.ToDictionaryAsync(wc => wc.FactoryCode, wc => wc.FactoryName);
            //var departments = await _dbContext.MasterDepartments.ToDictionaryAsync(wc => wc.DepartmentCode, wc => wc.DepartmentName);
            //var lstAccount = await _dbContext.SystemAccounts.ToListAsync();

            //var lstItem = await _dbContext.ProduceInstructions.FromSqlRaw(sql).Select(a => new ProduceInstructionHistoryViewDto
            //{
            //    Id = a.Id,
            //    ShipNo = a.So,
            //    BranchCode = a.BranchCode,
            //    WorkNo = a.Wo,
            //    ProductCode = a.ProductCode,
            //    ProductName = a.ProductName,
            //    WarehouseName = a.WarehouseName,
            //    MachineCode = a.MachineCode != null ? _commonServices.GetMasterMachine(_dbContext, a.MachineCode).MachineName : "",
            //    NumOfPlan = a.NumOfPlan.ToString("#,##0", new CultureInfo("en-US")),
            //    Quantity = a.Quantity == null ? "0" : a.Quantity.Value.ToString("#,##0", new CultureInfo("en-US")),
            //    PlanDate = a.PlanDate.ToString("MM/dd/yyyy"),
            //    ReleasedDate = a.ReleasedDate.ToString("MM/dd/yyyy"),
            //    Status = _commonServices.GetDictionaryValue(ProduceInstructionTypeDictionary, a.Status.ToString()),
            //    IsCreatedTransfer = a.IsCreatedTransfer != null && a.IsCreatedTransfer.Value == true ? "Đã tạo chỉ thị chuyển kho" : "Chưa tạo chỉ thị chuyển kho",
            //    Factory = Libs.Helpers.Helpers.GetDataName(factories, a.FactoryCode),
            //    Department = Libs.Helpers.Helpers.GetDataName(departments, a.DepartmentCode),
            //    LogCreate = CommonServices.FormatCreateDateUser(a.AddDateTime, a.CreateBy, _userName, lstAccount),
            //    LogUpdate = CommonServices.FormatCreateDateUser(a.ModDateTime, a.UpdateBy, _userName, lstAccount),
            //    //UpdateDescription = a.UpdateDescription
            //}).ToListAsync();

            //return lstItem;

            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            var listSearch = dictionaryData.ConvertToListSearch();
            foreach (var searchItem in listSearch)
            {
                switch (searchItem.ItemCode.ToLower())
                {
                    case "Status":
                        searchItem.ItemValue = ProduceInstructionTypeDictionary.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue)).Key;
                        break;
                }
            }

            var condition = $"Status = '{ProduceInstructionType.Completed}'";
            var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, tableName, listSearch, supplementaryConditions: condition, user: _userName, pageIndex: pageIndex,
                pageSize: pageSize);

            return dynamicList;
        }

        public async Task<object> GetDataById1(Guid id)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            dynamic model = HD_CoreHelper.GetDataDetail(connection, tableName, id);
            var product = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", null, condition: $"[ProductCode] = N'{model.ProductCode?.ToString()}'");
            model.CartonPerPallet = product?.CartonPerPallet ?? 0;

            if (model.CartonPerPallet > 0)
            {
                model.QuantityPallet = HD_CoreHelper.PalletNumber(model.NumOfPlan, model.CartonPerPallet);
            }
            else
            {
                model.QuantityPallet = 0;
            }

            return model;
        }

        public async Task<int> Upsert1(ExpandoObject data)
        {
            try
            {
                await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
                await connection.OpenAsync();
                await using var transaction = connection.BeginTransaction();

                var errorList = string.Empty;

                HD_CoreHelperOld.ValidateUpsert(connection, transaction, tableName, data, "Mã chỉ thị");
                HD_CoreHelperOld.UpsertData(connection, transaction, tableName, data, _userName);

                var expandoDict = new Dictionary<string, object>((IDictionary<string, object>)data, StringComparer.OrdinalIgnoreCase);
                var itemMaster = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, condition: $"[ProductCode] = N'{expandoDict["productCode"]}'",
                    user: _userName);
                if (expandoDict.TryGetValue("id", out object Id) && !string.IsNullOrEmpty(Id?.ToString()) && int.Parse(Id.ToString()) > 0)
                {
                    //Update trích rút
                    var condition = $"[Wo] = N'{expandoDict["wo"]}' AND [ProductParentCode] = N'{expandoDict["productCode"]}'";
                    var listProduceWithdrawal =
                        HD_CoreHelper.GetListDataByConditions(connection, "ProduceWithdrawal", expandoDict, transaction, condition: condition, user: _userName);
                    if (listProduceWithdrawal != null && listProduceWithdrawal.Count > 0)
                    {
                        foreach (var withdrawal in listProduceWithdrawal)
                        {
                            //var numOfPlan = Convert.ToDecimal(expandoDict["numOfPlan"], new CultureInfo("en-US"));
                            //withdrawal.NumOfPlan = numOfPlan * decimal.Parse(withdrawal.UsageRate.ToString());
                            expandoDict.TryGetValue("numOfPlan", out var objectNumOfPlan);
                            HD_CoreHelper.FormatValueUpsert(objectNumOfPlan, out decimal numOfPlan);
                            HD_CoreHelper.FormatValueUpsert(withdrawal.UsageRate, out decimal usageRate);

                            withdrawal.NumOfPlan = (numOfPlan * usageRate).ToString("G29");
                            errorList += HD_CoreHelperOld.UpdateData(connection, "ProduceWithdrawal", null, withdrawal, _userName, transaction);
                        }
                    }
                    else
                    {
                        condition =
                            $"[ProductParentCode] = N'{expandoDict["productCode"]}' AND (CAST([StartDate] AS DATE) <= N'{DateTime.Now.ToString("yyyy/MM/dd")}' AND ([EndDate] IS NULL OR CAST([EndDate] AS DATE) >= N'{DateTime.Now.ToString("yyyy/MM/dd")}'))";
                        var lstBom = HD_CoreHelper.GetListDataByConditions(connection, "MasterBom", expandoDict, transaction, condition: condition, user: _userName);
                        if (lstBom != null && lstBom.Count > 0)
                        {
                            foreach (var bom in lstBom)
                            {
                                var bomDict = new Dictionary<string, object>(bom, StringComparer.OrdinalIgnoreCase);

                                bomDict.TryGetValue("UsageRate", out var usageRate);
                                usageRate = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(usageRate?.ToString()) ? "1" : usageRate);
                                var slc = decimal.Parse(HD_CoreHelper.FormatValueUpsert(expandoDict["numOfPlan"]).ToString()) * decimal.Parse(usageRate.ToString());
                                var child = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, condition: $"[ProductCode] = N'{bomDict["ProductChildCode"]}'",
                                    user: _userName);

                                dynamic withdrawal = new ExpandoObject();
                                withdrawal.wo = expandoDict.TryGetValue("Wo", out object wo) ? wo : null;
                                withdrawal.so = expandoDict.TryGetValue("So", out object so) ? so : null;
                                withdrawal.branchCode = expandoDict.TryGetValue("BranchCode", out object branch) ? branch : null;
                                withdrawal.productParentCode = itemMaster?.ProductCode;
                                withdrawal.productParentName = itemMaster?.ProductName;
                                withdrawal.productCode = child?.ProductCode;
                                withdrawal.productName = child?.ProductName;
                                withdrawal.numOfPlan = slc;
                                withdrawal.usageRate = usageRate;
                                withdrawal.warehouseCode = child?.WarehouseCode;
                                withdrawal.warehouseName = child?.WarehouseName;
                                withdrawal.destinationCode = child?.WithdrawalCode;
                                withdrawal.destinationName = child?.WithdrawalName;
                                withdrawal.withdrawalDateTime = expandoDict.TryGetValue("releasedDate", out object releasedDate) ? releasedDate : null;

                                errorList += HD_CoreHelperOld.InsertData(connection, "ProduceWithdrawal", null, withdrawal, string.Empty, string.Empty, _userName, transaction);
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(errorList))
                    {
                        transaction.Rollback();
                        throw new HdsException(new Message(400, errorList));
                    }
                }
                else
                {
                    var type = expandoDict["type"];
                    expandoDict.TryGetValue("NumOfPlan", out object numOfPlan);
                    numOfPlan = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(numOfPlan?.ToString()) ? "0" : numOfPlan);

                    //Trích rút bom
                    var condition =
                        $"[ProductParentCode] = N'{expandoDict["productCode"]}' AND (CAST([StartDate] AS DATE) <= N'{DateTime.Now.ToString("yyyy/MM/dd")}' AND ([EndDate] IS NULL OR CAST([EndDate] AS DATE) >= N'{DateTime.Now.ToString("yyyy/MM/dd")}'))";
                    var lstBom = HD_CoreHelper.GetListDataByConditions(connection, "MasterBom", expandoDict, transaction, condition: condition, user: _userName);
                    if (lstBom != null && lstBom.Count > 0)
                    {
                        foreach (var bom in lstBom)
                        {
                            var bomDict = new Dictionary<string, object>(bom, StringComparer.OrdinalIgnoreCase);

                            bomDict.TryGetValue("UsageRate", out var usageRate);
                            usageRate = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(usageRate?.ToString()) ? "1" : usageRate);
                            var slc = decimal.Parse(numOfPlan.ToString()) * decimal.Parse(usageRate.ToString());
                            var child = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, condition: $"[ProductCode] = N'{bomDict["ProductChildCode"]}'",
                                user: _userName);

                            dynamic withdrawal = new ExpandoObject();
                            withdrawal.wo = expandoDict.TryGetValue("Wo", out object wo) ? wo : null;
                            withdrawal.so = expandoDict.TryGetValue("So", out object so) ? so : null;
                            withdrawal.branchCode = expandoDict.TryGetValue("BranchCode", out object branch) ? branch : null;
                            withdrawal.productParentCode = itemMaster?.ProductCode;
                            withdrawal.productParentName = itemMaster?.ProductName;
                            withdrawal.productCode = child?.ProductCode;
                            withdrawal.productName = child?.ProductName;
                            withdrawal.numOfPlan = slc;
                            withdrawal.usageRate = usageRate;
                            withdrawal.warehouseCode = child?.WarehouseCode;
                            withdrawal.warehouseName = child?.WarehouseName;
                            withdrawal.destinationCode = child?.WithdrawalCode;
                            withdrawal.destinationName = child?.WithdrawalName;
                            withdrawal.withdrawalDateTime = expandoDict.TryGetValue("releasedDate", out object releasedDate) ? releasedDate : null;

                            errorList += HD_CoreHelperOld.InsertData(connection, "ProduceWithdrawal", null, withdrawal, string.Empty, string.Empty, _userName, transaction);
                        }
                    }

                    if (!string.IsNullOrEmpty(errorList))
                    {
                        transaction.Rollback();
                        throw new HdsException(new Message(400, errorList));
                    }
                }

                await transaction.CommitAsync();
                return 1;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // public async Task<int> Upsert2(ExpandoObject data)
        // {
        //     try
        //     {
        //         await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        //         await connection.OpenAsync();
        //         await using var transaction = connection.BeginTransaction();
        //
        //         var errorList = string.Empty;
        //
        //         HD_CoreHelper_New.ValidateUpsert(connection, transaction, tableName, data, "Mã chỉ thị", out Dictionary<string, object> dictResults, _userName);
        //         if (dictResults != null)
        //         {
        //             //Upsert bảng chính
        //             dictResults.TryGetValue(tableName, out object valuePC);
        //             var pc = HD_CoreHelper_New.ConvertObjectToDictionary(valuePC);
        //             HD_CoreHelper_New.UpsertData(connection, transaction, tableName, pc, _userName);
        //
        //             //Upsert bảng mapping
        //             dictResults.TryGetValue(DefaultKeyDictionary.MappingTable, out object valueMapping);
        //             var mappingData = HD_CoreHelper_New.ConvertObjectToDictionary(valueMapping);
        //             bool isUpdate = pc.TryGetValue("id", out object Id1) && !string.IsNullOrEmpty(Id1?.ToString()) && int.Parse(Id1.ToString()) > 0;
        //             HD_CoreHelper_New.UpsertMappingData(connection, transaction, tableName, mappingData, _userName, isUpdate);
        //
        //             var itemMaster = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, condition: $"[ProductCode] = N'{pc["productCode"]}'",
        //                 user: _userName);
        //             if (pc.TryGetValue("id", out object Id) && !string.IsNullOrEmpty(Id?.ToString()) && int.Parse(Id.ToString()) > 0)
        //             {
        //                 //Update trích rút
        //                 var condition = $"[Wo] = N'{pc["wo"]}' AND [ProductParentCode] = N'{pc["productCode"]}'";
        //                 var listProduceWithdrawal = HD_CoreHelper.GetListDataByConditions(connection, "ProduceWithdrawal", pc, transaction, condition: condition, user: _userName);
        //                 if (listProduceWithdrawal != null && listProduceWithdrawal.Count > 0)
        //                 {
        //                     foreach (var withdrawal in listProduceWithdrawal)
        //                     {
        //                         //var numOfPlan = Convert.ToDecimal(expandoDict["numOfPlan"], new CultureInfo("en-US"));
        //                         //withdrawal.NumOfPlan = numOfPlan * decimal.Parse(withdrawal.UsageRate.ToString());
        //                         pc.TryGetValue("numOfPlan", out var objectNumOfPlan);
        //                         HD_CoreHelper.FormatValueUpsert(objectNumOfPlan, out decimal numOfPlan);
        //                         HD_CoreHelper.FormatValueUpsert(withdrawal.UsageRate, out decimal usageRate);
        //
        //                         withdrawal.NumOfPlan = (numOfPlan * usageRate).ToString("G29");
        //                         errorList += HD_CoreHelper.UpdateData(connection, "ProduceWithdrawal", null, withdrawal, _userName, transaction);
        //                     }
        //                 }
        //                 else
        //                 {
        //                     condition =
        //                         $"[ProductParentCode] = N'{pc["productCode"]}' AND (CAST([StartDate] AS DATE) <= N'{DateTime.Now.ToString("yyyy/MM/dd")}' AND ([EndDate] IS NULL OR CAST([EndDate] AS DATE) >= N'{DateTime.Now.ToString("yyyy/MM/dd")}'))";
        //                     var lstBom = HD_CoreHelper.GetListDataByConditions(connection, "MasterBom", pc, transaction, condition: condition, user: _userName);
        //                     if (lstBom != null && lstBom.Count > 0)
        //                     {
        //                         foreach (var bom in lstBom)
        //                         {
        //                             var bomDict = new Dictionary<string, object>(bom, StringComparer.OrdinalIgnoreCase);
        //
        //                             bomDict.TryGetValue("UsageRate", out var usageRate);
        //                             usageRate = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(usageRate?.ToString()) ? "1" : usageRate);
        //                             var slc = decimal.Parse(HD_CoreHelper.FormatValueUpsert(pc["numOfPlan"]).ToString()) * decimal.Parse(usageRate.ToString());
        //                             var child = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction,
        //                                 condition: $"[ProductCode] = N'{bomDict["ProductChildCode"]}'", user: _userName);
        //
        //                             dynamic withdrawal = new ExpandoObject();
        //                             withdrawal.wo = pc.TryGetValue("Wo", out object wo) ? wo : null;
        //                             withdrawal.so = pc.TryGetValue("So", out object so) ? so : null;
        //                             withdrawal.branchCode = pc.TryGetValue("BranchCode", out object branch) ? branch : null;
        //                             withdrawal.productParentCode = itemMaster?.ProductCode;
        //                             withdrawal.productParentName = itemMaster?.ProductName;
        //                             withdrawal.productCode = child?.ProductCode;
        //                             withdrawal.productName = child?.ProductName;
        //                             withdrawal.numOfPlan = slc;
        //                             withdrawal.usageRate = usageRate;
        //                             withdrawal.warehouseCode = child?.WarehouseCode;
        //                             withdrawal.warehouseName = child?.WarehouseName;
        //                             withdrawal.destinationCode = child?.WithdrawalCode;
        //                             withdrawal.destinationName = child?.WithdrawalName;
        //                             withdrawal.withdrawalDateTime = pc.TryGetValue("releasedDate", out object releasedDate) ? releasedDate : null;
        //
        //                             errorList += HD_CoreHelper.InsertData(connection, "ProduceWithdrawal", null, withdrawal, string.Empty, string.Empty, _userName, transaction);
        //                         }
        //                     }
        //                 }
        //
        //                 if (!string.IsNullOrEmpty(errorList))
        //                 {
        //                     transaction.Rollback();
        //                     throw new HdsException(new Message(400, errorList));
        //                 }
        //
        //             }
        //             else
        //             {
        //                 var type = pc["type"];
        //                 pc.TryGetValue("NumOfPlan", out object numOfPlan);
        //                 numOfPlan = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(numOfPlan?.ToString()) ? "0" : numOfPlan);
        //
        //                 //Trích rút bom
        //                 var condition =
        //                     $"[ProductParentCode] = N'{pc["productCode"]}' AND (CAST([StartDate] AS DATE) <= N'{DateTime.Now.ToString("yyyy/MM/dd")}' AND ([EndDate] IS NULL OR CAST([EndDate] AS DATE) >= N'{DateTime.Now.ToString("yyyy/MM/dd")}'))";
        //                 var lstBom = HD_CoreHelper.GetListDataByConditions(connection, "MasterBom", pc, transaction, condition: condition, user: _userName);
        //                 if (lstBom != null && lstBom.Count > 0)
        //                 {
        //                     foreach (var bom in lstBom)
        //                     {
        //                         var bomDict = new Dictionary<string, object>(bom, StringComparer.OrdinalIgnoreCase);
        //
        //                         bomDict.TryGetValue("UsageRate", out var usageRate);
        //                         usageRate = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(usageRate?.ToString()) ? "1" : usageRate);
        //                         var slc = decimal.Parse(numOfPlan.ToString()) * decimal.Parse(usageRate.ToString());
        //                         var child = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, condition: $"[ProductCode] = N'{bomDict["ProductChildCode"]}'",
        //                             user: _userName);
        //
        //                         dynamic withdrawal = new ExpandoObject();
        //                         withdrawal.wo = pc.TryGetValue("Wo", out object wo) ? wo : null;
        //                         withdrawal.so = pc.TryGetValue("So", out object so) ? so : null;
        //                         withdrawal.branchCode = pc.TryGetValue("BranchCode", out object branch) ? branch : null;
        //                         withdrawal.productParentCode = itemMaster?.ProductCode;
        //                         withdrawal.productParentName = itemMaster?.ProductName;
        //                         withdrawal.productCode = child?.ProductCode;
        //                         withdrawal.productName = child?.ProductName;
        //                         withdrawal.numOfPlan = slc;
        //                         withdrawal.usageRate = usageRate;
        //                         withdrawal.warehouseCode = child?.WarehouseCode;
        //                         withdrawal.warehouseName = child?.WarehouseName;
        //                         withdrawal.destinationCode = child?.WithdrawalCode;
        //                         withdrawal.destinationName = child?.WithdrawalName;
        //                         withdrawal.withdrawalDateTime = pc.TryGetValue("releasedDate", out object releasedDate) ? releasedDate : null;
        //
        //                         errorList += HD_CoreHelper.InsertData(connection, "ProduceWithdrawal", null, withdrawal, string.Empty, string.Empty, _userName, transaction);
        //                     }
        //                 }
        //
        //                 if (!string.IsNullOrEmpty(errorList))
        //                 {
        //                     transaction.Rollback();
        //                     throw new HdsException(new Message(400, errorList));
        //                 }
        //             }
        //
        //
        //             //Update List BatchNo
        //             var woNo = pc["wo"];
        //             var productCode = pc["productCode"];
        //             var listProduceInstructionListBatchNo = await _dbContext.ProduceInstructionBatchNos.Where(a => a. == woNo.ToString() && a.ProductCode == productCode.ToString()).ToListAsync();
        //             pc.TryGetValue("listBatchNo", out var objectListBatchNo);
        //             var listBatchNo = objectListBatchNo?.ToString()?
        //                             .Split(',', StringSplitOptions.RemoveEmptyEntries) // bỏ phần tử rỗng
        //                             .Select(x => x.Trim()) // bỏ khoảng trắng
        //                             .ToList()
        //                             ?? new List<string>();
        //
        //             if (listProduceInstructionListBatchNo != null && listProduceInstructionListBatchNo.Count > 0)
        //             {
        //                 _dbContext.ProduceInstructionListBatchNos.RemoveRange(listProduceInstructionListBatchNo);
        //                 await _dbContext.SaveChangesAsync();
        //             }
        //             if(listBatchNo != null && listBatchNo.Count > 0)
        //             {
        //                 foreach (var batchNo in listBatchNo)
        //                 {
        //                     dynamic batchNoDetail = new ExpandoObject();
        //                     batchNoDetail.woNo = woNo ?? null;
        //                     batchNoDetail.productCode = productCode ?? null;
        //                     batchNoDetail.batchNo = batchNo ?? null;
        //                     batchNoDetail.quantity = 0;
        //
        //                     errorList += HD_CoreHelper.InsertData(connection, "ProduceInstructionListBatchNo", null, batchNoDetail, string.Empty, string.Empty, _userName, transaction);
        //                 }
        //                 if (!string.IsNullOrEmpty(errorList))
        //                 {
        //                     transaction.Rollback();
        //                     throw new HdsException(new Message(400, errorList));
        //                 }
        //             }    
        //             
        //             
        //         }
        //
        //         await transaction.CommitAsync();
        //         return 1;
        //     }
        //     catch (Exception ex)
        //     {
        //         throw;
        //     }
        // }
        // public async Task<int> Upsert1(ExpandoObject data)
        // {
        //     try
        //     {
        //         await using var connection = new SqlConnection(connectionString);
        //         await connection.OpenAsync();
        //         await using var transaction = connection.BeginTransaction();
        //
        //         //HD_CoreHelper.ValidateUpsert(connection, transaction, tableName, data, "Mã đơn hàng");
        //         //HD_CoreHelper.UpsertData(connection, transaction, tableName, data, _userName);
        //
        //         var errorList = string.Empty;
        //
        //         var keyStr = string.Empty;
        //         var valueStr = string.Empty;
        //
        //         var sql = $"SELECT * FROM {Libs.Constants.SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
        //         var columns = connection.Query<SystemOperationUpsert>(sql, new { ScreenCode = tableName }, transaction: transaction).ToList();
        //
        //         var expandoDict = new Dictionary<string, object>((IDictionary<string, object>)data, StringComparer.OrdinalIgnoreCase);
        //         var keyValuePair = expandoDict.FirstOrDefault();
        //         var itemMaster = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, $"[ProductCode] = N'{expandoDict["productCode"]}'", _userName);
        //         if (expandoDict.TryGetValue("id", out object Id) && !string.IsNullOrEmpty(Id?.ToString()) && int.Parse(Id.ToString()) > 0)
        //         {
        //             sql = $"SELECT * FROM {tableName} WHERE [ID] = @ID";
        //             var item = connection.Query(sql, new { id = Id }, transaction: transaction).FirstOrDefault();
        //             if (item == null)
        //             {
        //                 transaction.Rollback();
        //                 throw new HdsException(new Message(400, $"Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại."));
        //             }
        //
        //             //Edit
        //             errorList += HD_CoreHelper.UpdateData(connection, tableName, columns, expandoDict, _userName, transaction);
        //             if (!string.IsNullOrEmpty(errorList))
        //             {
        //                 transaction.Rollback();
        //                 throw new HdsException(new Message(400, errorList));
        //             }
        //
        //             //Update ProduceIn
        //             var condition = $"[WoNo] = N'{expandoDict["wo"]}' AND [ProductCode] = N'{expandoDict["productCode"]}'";
        //             var listProduceIn = HD_CoreHelper.GetListDataByConditions(connection, "ProduceIn", transaction, condition, _userName);
        //             if (listProduceIn != null && listProduceIn.Count > 0)
        //             {
        //                 decimal remaining = 0;
        //                 foreach (var produceIn in listProduceIn)
        //                 {
        //                     produceIn.NumOfPlan = expandoDict["numOfPlan"].ToString();
        //                     if (remaining > 0)
        //                     {
        //                         remaining -= decimal.Parse(produceIn.Quantity);
        //                         produceIn.Remaining = remaining.ToString();
        //                     }
        //                     else
        //                     {
        //                         var numOfPlan = decimal.Parse(produceIn.NumOfPlan);
        //                         var qty = decimal.Parse(produceIn.Quantity.ToString());
        //                         remaining = (numOfPlan - qty);
        //                         produceIn.Remaining = remaining.ToString();
        //                     }
        //
        //                     errorList += HD_CoreHelper.UpdateData(connection, "ProduceIn", null, produceIn, _userName, transaction);
        //                 }
        //             }
        //             else
        //             {
        //                 //Add ProduceIn
        //                 condition = $"[ProductCode] = N'{expandoDict["productCode"]}'";
        //                 var lstProcess = HD_CoreHelper.GetListDataByConditions(connection, "MasterProductProcess", transaction, condition, _userName);
        //                 if (lstProcess == null) { lstProcess = new List<dynamic> { }; }
        //                 if (lstProcess.Count == 0) { lstProcess.Add(null); }
        //
        //                 foreach (var process in lstProcess)
        //                 {
        //                     dynamic produceIn = new ExpandoObject();
        //                     produceIn.woNo = expandoDict["wo"].ToString();
        //                     produceIn.so = expandoDict["so"].ToString();
        //                     produceIn.branchCode = expandoDict["branchCode"].ToString();
        //                     produceIn.productCode = itemMaster?.ProductCode;
        //                     produceIn.productName = itemMaster?.ProductName;
        //                     produceIn.numOfPlan = expandoDict["numOfPlan"].ToString();
        //                     produceIn.quantity = 0;
        //                     produceIn.quantityNG = 0;
        //                     produceIn.woDate = DateTime.Now.ToString("yyyy/MM/dd");
        //                     produceIn.remaining = decimal.Parse(produceIn.numOfPlan) - decimal.Parse(produceIn.quantity.ToString());
        //                     produceIn.warehouseCode = expandoDict["warehouseCode"].ToString();
        //                     produceIn.classification = "I";
        //                     produceIn.processCode = process?.ProcessCode;
        //                     produceIn.numberProcess = process?.NumberProcess;
        //                     produceIn.numberInput = 0;
        //
        //                     errorList += HD_CoreHelper.InsertData(connection, "ProduceIn", null, produceIn, keyStr, valueStr, _userName, transaction);
        //                 }
        //             }
        //             if (!string.IsNullOrEmpty(errorList))
        //             {
        //                 transaction.Rollback();
        //                 throw new HdsException(new Message(400, errorList));
        //             }
        //
        //             //Update trích rút
        //             condition = $"[Wo] = N'{expandoDict["wo"]}' AND [ProductParentCode] = N'{expandoDict["productCode"]}'";
        //             var listProduceWithdrawal = HD_CoreHelper.GetListDataByConditions(connection, "ProduceWithdrawal", transaction, condition, _userName);
        //             if (listProduceWithdrawal != null && listProduceWithdrawal.Count > 0)
        //             {
        //                 foreach (var withdrawal in listProduceWithdrawal)
        //                 {
        //                     withdrawal.NumOfPlan = decimal.Parse(expandoDict["numOfPlan"].ToString()) * decimal.Parse(withdrawal.UsageRate.ToString());
        //                     errorList += HD_CoreHelper.UpdateData(connection, "ProduceWithdrawal", null, withdrawal, _userName, transaction);
        //                 }
        //             }
        //             else
        //             {
        //                 condition = $"[ProductParentCode] = N'{expandoDict["productCode"]}' AND ([StartDate] <= N'{DateTime.Now.ToString("yyyy/MM/dd")}' AND ([EndDate] IS NULL OR [EndDate] >= N'{DateTime.Now.ToString("yyyy/MM/dd")}'))";
        //                 var lstBom = HD_CoreHelper.GetListDataByConditions(connection, "MasterBom", transaction, condition, _userName);
        //                 if (lstBom != null && lstBom.Count > 0)
        //                 {
        //                     foreach (var bom in lstBom)
        //                     {
        //                         var slc = decimal.Parse(expandoDict["numOfPlan"].ToString()) * decimal.Parse(bom.UsageRate.ToString());
        //                         var child = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, $"[ProductCode] = N'{bom.ProductChildCode}'", _userName);
        //
        //                         dynamic withdrawal = new ExpandoObject();
        //                         withdrawal.wo = expandoDict["wo"].ToString();
        //                         withdrawal.so = expandoDict["so"].ToString();
        //                         withdrawal.branchCode = expandoDict["branchCode"].ToString();
        //                         withdrawal.productParentCode = itemMaster?.ProductCode;
        //                         withdrawal.productParentName = itemMaster?.ProductName;
        //                         withdrawal.productCode = child?.ProductCode;
        //                         withdrawal.productName = child?.ProductName;
        //                         withdrawal.numOfPlan = slc.ToString();
        //                         withdrawal.usageRate = bom.UsageRate.ToString();
        //                         withdrawal.warehouseCode = child?.WarehouseCode;
        //                         withdrawal.warehouseName = child?.WarehouseName;
        //                         withdrawal.destinationCode = child?.WithdrawalCode;
        //                         withdrawal.destinationName = child?.WithdrawalName;
        //                         withdrawal.withdrawalDateTime = expandoDict["releasedDate"].ToString();
        //
        //                         errorList += HD_CoreHelper.InsertData(connection, "ProduceWithdrawal", null, withdrawal, keyStr, valueStr, _userName, transaction);
        //                     }
        //                 }
        //             }
        //             if (!string.IsNullOrEmpty(errorList))
        //             {
        //                 transaction.Rollback();
        //                 throw new HdsException(new Message(400, errorList));
        //             }
        //         }
        //         else
        //         {
        //             string condition = string.Empty;
        //             var type = expandoDict["type"];
        //             if (expandoDict["type"].Equals(InputTypeCode.InPlan))
        //             {
        //                 //Validate
        //                 condition = $"[So] != N'{expandoDict["so"]}' AND [Wo] = N'{expandoDict["wo"]}'";
        //                 var checkProduceInstruction = HD_CoreHelper.GetDataByConditions(connection, tableName, transaction, condition, _userName);
        //                 if (checkProduceInstruction != null)
        //                 {
        //                     transaction.Rollback();
        //                     throw new HdsException(new Message(400, $"Chỉ thị sản xuất {expandoDict["wo"]} đã tồn tại. Vui lòng kiểm tra lại."));
        //                 }
        //
        //             }
        //
        //             condition = $"[So] = N'{expandoDict["so"]}' AND [Wo] = N'{expandoDict["wo"]}' AND [ProductCode] = N'{expandoDict["productCode"]}'";
        //             var produceCommand = HD_CoreHelper.GetDataByConditions(connection, tableName, transaction, condition, _userName);
        //             if (produceCommand != null)
        //             {
        //                 transaction.Rollback();
        //                 throw new HdsException(new Message(400, $"Chỉ thị sản xuất {expandoDict["Wo"]} cho sản phẩm {expandoDict["ProductCode"]} đã tồn tại. Vui lòng kiểm tra lại."));
        //             }
        //
        //             //Add
        //             errorList += HD_CoreHelper.InsertData(connection, tableName, columns, expandoDict, keyStr, valueStr, _userName, transaction);
        //             if (!string.IsNullOrEmpty(errorList))
        //             {
        //                 transaction.Rollback();
        //                 throw new HdsException(new Message(400, errorList));
        //             }
        //
        //             //Add ProduceIn
        //             condition = $"[ProductCode] = N'{expandoDict["productCode"]}'";
        //             var lstProcess = HD_CoreHelper.GetListDataByConditions(connection, "MasterProductProcess", transaction, condition, _userName);
        //             if (lstProcess == null) { lstProcess = new List<dynamic> { }; }
        //             if (lstProcess.Count == 0) { lstProcess.Add(null); }
        //
        //             foreach (var process in lstProcess)
        //             {
        //                 dynamic produceIn = new ExpandoObject();
        //                 produceIn.woNo = expandoDict["wo"].ToString();
        //                 produceIn.so = expandoDict["so"].ToString();
        //                 produceIn.branchCode = expandoDict["branchCode"].ToString();
        //                 produceIn.productCode = itemMaster?.ProductCode;
        //                 produceIn.productName = itemMaster?.ProductName;
        //                 produceIn.numOfPlan = expandoDict["numOfPlan"].ToString();
        //                 produceIn.quantity = 0;
        //                 produceIn.quantityNG = 0;
        //                 produceIn.woDate = DateTime.Now.ToString("yyyy/MM/dd");
        //                 produceIn.remaining = decimal.Parse(produceIn.numOfPlan) - decimal.Parse(produceIn.quantity.ToString());
        //                 produceIn.warehouseCode = expandoDict["warehouseCode"].ToString();
        //
        //                 if (type.Equals(InputTypeCode.InPlan))
        //                 {
        //                     produceIn.classification = "I";
        //                 }
        //                 else
        //                 {
        //                     produceIn.classification = "E";
        //                 }
        //                 produceIn.processCode = process?.ProcessCode;
        //                 produceIn.numberProcess = process?.NumberProcess;
        //                 produceIn.numberInput = 0;
        //
        //                 errorList += HD_CoreHelper.InsertData(connection, "ProduceIn", null, produceIn, keyStr, valueStr, _userName, transaction);
        //             }
        //
        //             if (!string.IsNullOrEmpty(errorList))
        //             {
        //                 transaction.Rollback();
        //                 throw new HdsException(new Message(400, errorList));
        //             }
        //
        //             //Trích rút bom
        //             condition = $"[ProductParentCode] = N'{expandoDict["productCode"]}' AND ([StartDate] <= N'{DateTime.Now.ToString("yyyy/MM/dd")}' AND ([EndDate] IS NULL OR [EndDate] >= N'{DateTime.Now.ToString("yyyy/MM/dd")}'))";
        //             var lstBom = HD_CoreHelper.GetListDataByConditions(connection, "MasterBom", transaction, condition, _userName);
        //             if (lstBom != null && lstBom.Count > 0)
        //             {
        //                 foreach (var bom in lstBom)
        //                 {
        //                     var slc = decimal.Parse(expandoDict["numOfPlan"].ToString()) * decimal.Parse(bom.UsageRate.ToString());
        //                     var child = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, $"[ProductCode] = N'{bom.ProductChildCode}'", _userName);
        //
        //                     dynamic withdrawal = new ExpandoObject();
        //                     withdrawal.wo = expandoDict["wo"].ToString();
        //                     withdrawal.so = expandoDict["so"].ToString();
        //                     withdrawal.branchCode = expandoDict["branchCode"].ToString();
        //                     withdrawal.productParentCode = itemMaster?.ProductCode;
        //                     withdrawal.productParentName = itemMaster?.ProductName;
        //                     withdrawal.productCode = child?.ProductCode;
        //                     withdrawal.productName = child?.ProductName;
        //                     withdrawal.numOfPlan = slc.ToString();
        //                     withdrawal.usageRate = bom.UsageRate.ToString();
        //                     withdrawal.warehouseCode = child?.WarehouseCode;
        //                     withdrawal.warehouseName = child?.WarehouseName;
        //                     withdrawal.destinationCode = child?.WithdrawalCode;
        //                     withdrawal.destinationName = child?.WithdrawalName;
        //                     withdrawal.withdrawalDateTime = expandoDict["releasedDate"].ToString();
        //
        //                     errorList += HD_CoreHelper.InsertData(connection, "ProduceWithdrawal", null, withdrawal, keyStr, valueStr, _userName, transaction);
        //                 }
        //             }
        //             if (!string.IsNullOrEmpty(errorList))
        //             {
        //                 transaction.Rollback();
        //                 throw new HdsException(new Message(400, errorList));
        //             }
        //         }
        //
        //         await transaction.CommitAsync();
        //         return 0;
        //     }
        //     catch (Exception ex)
        //     {
        //
        //         throw;
        //     }
        // }

        public async Task Delete1(int id)
        {
            using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            connection.Open();
            using var transaction = connection.BeginTransaction();
            var errorList = string.Empty;

            var sql = $"SELECT * FROM {tableName} WHERE [Id] = @Id";
            var item = connection.Query(sql, new { Id = id }, transaction: transaction).FirstOrDefault();
            var expandoDict = new Dictionary<string, object>((IDictionary<string, object>)item, StringComparer.OrdinalIgnoreCase);

            sql = $"SELECT * FROM {Libs.Constants.SCREENS.SystemOperationDelete} WHERE [ScreenCode] = @ScreenCode";
            var systemOperationDeletes = connection.Query<SystemOperationDelete>(sql, new { ScreenCode = tableName }, transaction: transaction).ToList();

            errorList = HD_CoreHelper.ValidateDeleteDataOld(connection, expandoDict, systemOperationDeletes, transaction, _userName);
            if (!string.IsNullOrEmpty(errorList))
            {
                transaction.Rollback();
                throw new HdsException(new Message(400, errorList));
            }

            //Xóa ProduceInstruction
            var condition = $"[ID] = '{expandoDict["ID"]}'";
            errorList = HD_CoreHelper.DeleteDataOld(connection, tableName, condition, transaction);
            if (!string.IsNullOrEmpty(errorList))
            {
                transaction.Rollback();
                throw new HdsException(new Message(400, errorList));
            }

            transaction.Rollback();
        }

        public async Task<bool> UploadData1(string base64String)
        {
            try
            {
                var errorList = "";
                await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
                connection.Open();
                await using var transaction = connection.BeginTransaction();

                errorList = HD_CoreHelper.ValidateUpload(connection, tableName, base64String, transaction, out List<SystemOperationUpsert> columns,
                    out List<ExpandoObject> listData, out int rowIndex);
                if (!string.IsNullOrEmpty(errorList))
                {
                    transaction.Rollback();
                    throw new HdsException(new Message(400, errorList));
                }

                //errorList = CheckProductOfSaleOrder(connection, listData, transaction, _userName, rowIndex);
                //if (!string.IsNullOrEmpty(errorList))
                //{
                //    transaction.Rollback();
                //    throw new HdsException(new Message(400, errorList));
                //}

                HD_CoreHelper.UploadData(connection, transaction, tableName, columns, listData, _userName);
                var listProduceInstructionListBatchNos = await _dbContext.ProduceInstructionBatchNos.ToListAsync();

                foreach (ExpandoObject data in listData)
                {
                    var expandoDict = new Dictionary<string, object>((IDictionary<string, object>)data, StringComparer.OrdinalIgnoreCase);
                    var itemMaster = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, condition: $"[ProductCode] = N'{expandoDict["productCode"]}'",
                        user: _userName);
                    if (expandoDict.TryGetValue("id", out object Id) && !string.IsNullOrEmpty(Id?.ToString()) && int.Parse(Id.ToString()) > 0)
                    {
                        //Update trích rút
                        var condition = $"[Wo] = N'{expandoDict["wo"]}' AND [ProductParentCode] = N'{expandoDict["productCode"]}'";
                        var listProduceWithdrawal =
                            HD_CoreHelper.GetListDataByConditions(connection, "ProduceWithdrawal", expandoDict, transaction, condition: condition, user: _userName);
                        if (listProduceWithdrawal != null && listProduceWithdrawal.Count > 0)
                        {
                            foreach (var withdrawal in listProduceWithdrawal)
                            {
                                withdrawal.NumOfPlan = decimal.Parse(expandoDict["numOfPlan"].ToString()) * decimal.Parse(withdrawal.UsageRate.ToString());
                                errorList += HD_CoreHelperOld.UpdateData(connection, "ProduceWithdrawal", null, withdrawal, _userName, transaction);
                            }
                        }
                        else
                        {
                            condition =
                                $"[ProductParentCode] = N'{expandoDict["productCode"]}' AND ([StartDate] <= N'{DateTime.Now.ToString("yyyy/MM/dd")}' AND ([EndDate] IS NULL OR [EndDate] >= N'{DateTime.Now.ToString("yyyy/MM/dd")}'))";
                            var lstBom = HD_CoreHelper.GetListDataByConditions(connection, "MasterBom", expandoDict, transaction, condition: condition, user: _userName);
                            if (lstBom != null && lstBom.Count > 0)
                            {
                                foreach (var bom in lstBom)
                                {
                                    var bomDict = new Dictionary<string, object>(bom, StringComparer.OrdinalIgnoreCase);

                                    bomDict.TryGetValue("UsageRate", out var usageRate);
                                    usageRate = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(usageRate?.ToString()) ? "1" : usageRate);
                                    var slc = decimal.Parse(expandoDict["numOfPlan"].ToString()) * decimal.Parse(usageRate.ToString());
                                    var child = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction,
                                        condition: $"[ProductCode] = N'{bomDict["ProductChildCode"]}'", user: _userName);

                                    dynamic withdrawal = new ExpandoObject();
                                    withdrawal.wo = expandoDict["wo"].ToString();
                                    withdrawal.so = expandoDict["so"].ToString();
                                    withdrawal.branchCode = expandoDict["branchCode"].ToString();
                                    withdrawal.productParentCode = itemMaster?.ProductCode;
                                    withdrawal.productParentName = itemMaster?.ProductName;
                                    withdrawal.productCode = child?.ProductCode;
                                    withdrawal.productName = child?.ProductName;
                                    withdrawal.numOfPlan = slc.ToString();
                                    withdrawal.usageRate = usageRate.ToString();
                                    withdrawal.warehouseCode = child?.WarehouseCode;
                                    withdrawal.warehouseName = child?.WarehouseName;
                                    withdrawal.destinationCode = child?.WithdrawalCode;
                                    withdrawal.destinationName = child?.WithdrawalName;
                                    withdrawal.withdrawalDateTime = expandoDict["releasedDate"].ToString();

                                    errorList += HD_CoreHelperOld.InsertData(connection, "ProduceWithdrawal", null, withdrawal, string.Empty, string.Empty, _userName, transaction);
                                }
                            }
                        }

                        if (!string.IsNullOrEmpty(errorList))
                        {
                            transaction.Rollback();
                            throw new HdsException(new Message(400, errorList));
                        }
                    }
                    else
                    {
                        //Trích rút bom
                        var condition =
                            $"[ProductParentCode] = N'{expandoDict["productCode"]}' AND ([StartDate] <= N'{DateTime.Now.ToString("yyyy/MM/dd")}' AND ([EndDate] IS NULL OR [EndDate] >= N'{DateTime.Now.ToString("yyyy/MM/dd")}'))";
                        var lstBom = HD_CoreHelper.GetListDataByConditions(connection, "MasterBom", expandoDict, transaction, condition: condition, user: _userName);
                        if (lstBom != null && lstBom.Count > 0)
                        {
                            foreach (var bom in lstBom)
                            {
                                var bomDict = new Dictionary<string, object>(bom, StringComparer.OrdinalIgnoreCase);

                                bomDict.TryGetValue("UsageRate", out var usageRate);
                                usageRate = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(usageRate?.ToString()) ? "1" : usageRate);
                                var slc = decimal.Parse(expandoDict["numOfPlan"].ToString()) * decimal.Parse(usageRate.ToString());
                                var child = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, condition: $"[ProductCode] = N'{bomDict["ProductChildCode"]}'",
                                    user: _userName);

                                dynamic withdrawal = new ExpandoObject();
                                withdrawal.wo = expandoDict["wo"].ToString();
                                withdrawal.so = expandoDict["so"].ToString();
                                withdrawal.branchCode = expandoDict["branchCode"].ToString();
                                withdrawal.productParentCode = itemMaster?.ProductCode;
                                withdrawal.productParentName = itemMaster?.ProductName;
                                withdrawal.productCode = child?.ProductCode;
                                withdrawal.productName = child?.ProductName;
                                withdrawal.numOfPlan = slc;
                                withdrawal.usageRate = usageRate;
                                withdrawal.warehouseCode = child?.WarehouseCode;
                                withdrawal.warehouseName = child?.WarehouseName;
                                withdrawal.destinationCode = child?.WithdrawalCode;
                                withdrawal.destinationName = child?.WithdrawalName;
                                withdrawal.withdrawalDateTime = expandoDict["releasedDate"].ToString();

                                errorList += HD_CoreHelperOld.InsertData(connection, "ProduceWithdrawal", null, withdrawal, string.Empty, string.Empty, _userName, transaction);
                            }
                        }

                        if (!string.IsNullOrEmpty(errorList))
                        {
                            transaction.Rollback();
                            throw new HdsException(new Message(400, errorList));
                        }
                    }

                    //Update List BatchNo
                    var woNo = expandoDict["wo"].ToString();
                    var productCode = expandoDict["productCode"].ToString();
                    expandoDict.TryGetValue("listBatchNo", out var objectListBatchNo);
                    var listBatchNo = objectListBatchNo?.ToString()?
                                    .Split(',', StringSplitOptions.RemoveEmptyEntries) // bỏ phần tử rỗng
                                    .Select(x => x.Trim()) // bỏ khoảng trắng
                                    .ToList()
                                    ?? new List<string>();

                    // var listProduceInstructionListBatchNo = listProduceInstructionListBatchNos.Where(a => a.WoNo == woNo && a.Product == productCode).ToList();
                    //
                    //
                    // if (listProduceInstructionListBatchNo != null && listProduceInstructionListBatchNo.Count > 0)
                    // {
                    //     _dbContext.ProduceInstructionListBatchNos.RemoveRange(listProduceInstructionListBatchNo);
                    //     await _dbContext.SaveChangesAsync();
                    // }
                    if (listBatchNo != null && listBatchNo.Count > 0)
                    {
                        foreach (var batchNo in listBatchNo)
                        {
                            dynamic batchNoDetail = new ExpandoObject();
                            batchNoDetail.WoNo = woNo ?? null;
                            batchNoDetail.ProductCode = productCode ?? null;
                            batchNoDetail.BatchNo = batchNo ?? null;
                            batchNoDetail.Quantity = 0;

                            errorList += HD_CoreHelperOld.InsertData(connection, "ProduceInstructionListBatchNo", null, batchNoDetail, string.Empty, string.Empty, _userName, transaction);
                        }
                        if (!string.IsNullOrEmpty(errorList))
                        {
                            transaction.Rollback();
                            throw new HdsException(new Message(400, errorList));
                        }
                    }

                }

                //var keyStr = string.Empty;
                //var valueStr = string.Empty;

                //foreach (ExpandoObject data in listData)
                //{
                //    var expandoDict = new Dictionary<string, object>((IDictionary<string, object>)data, StringComparer.OrdinalIgnoreCase);
                //    expandoDict["Type"] = InputTypeCode.InPlan;

                //    var condition = $"[So] != N'{expandoDict["so"]}' AND [Wo] = N'{expandoDict["wo"]}'";
                //    var produceCommand = HD_CoreHelper.GetDataByConditions(connection, tableName, transaction, condition, _userName);
                //    if (produceCommand != null)
                //    {
                //        transaction.Rollback();
                //        throw new HdsException(new Message(400, $"Chỉ thị sản xuất {expandoDict["wo"]} đã tồn tại. Vui lòng kiểm tra lại."));
                //    }

                //    //Add
                //    errorList = HD_CoreHelper.InsertData(connection, tableName, columns, expandoDict, keyStr, valueStr, _userName, transaction);
                //    if (!string.IsNullOrEmpty(errorList))
                //    {
                //        transaction.Rollback();
                //        throw new HdsException(new Message(400, errorList));
                //    }

                //    ////Add ProduceIn
                //    //condition = $"[ProductCode] = N'{expandoDict["productCode"]}'";
                //    //var lstProcess = HD_CoreHelper.GetListDataByConditions(connection, "MasterProductProcess", transaction, condition, _userName);
                //    //if (lstProcess == null) { lstProcess = new List<dynamic> { }; }
                //    //if (lstProcess.Count == 0) { lstProcess.Add(null); }

                //    //foreach (var process in lstProcess)
                //    //{
                //    //    dynamic produceIn = new ExpandoObject();
                //    //    produceIn.woNo = expandoDict["wo"].ToString();
                //    //    produceIn.so = expandoDict["so"].ToString();
                //    //    produceIn.branchCode = expandoDict["branchCode"].ToString();
                //    //    produceIn.productCode = expandoDict["productCode"].ToString();
                //    //    produceIn.numOfPlan = expandoDict["numOfPlan"].ToString();
                //    //    produceIn.quantity = 0;
                //    //    produceIn.quantityNG = 0;
                //    //    produceIn.woDate = DateTime.Now.ToString("yyyy/MM/dd");
                //    //    produceIn.remaining = decimal.Parse(produceIn.numOfPlan) - decimal.Parse(produceIn.quantity.ToString());
                //    //    produceIn.warehouseCode = expandoDict["warehouseCode"].ToString();
                //    //    produceIn.classification = "I";
                //    //    produceIn.processCode = process?.ProcessCode;
                //    //    produceIn.numberProcess = process?.NumberProcess;
                //    //    produceIn.numberInput = 0;

                //    //    errorList += HD_CoreHelper.InsertData(connection, "ProduceIn", null, produceIn, keyStr, valueStr, _userName, transaction);
                //    //}

                //    //if (!string.IsNullOrEmpty(errorList))
                //    //{
                //    //    transaction.Rollback();
                //    //    throw new HdsException(new Message(400, errorList));
                //    //}

                //    ////Trích rút bom
                //    //condition = $"[ProductParentCode] = N'{expandoDict["productCode"]}' AND ([StartDate] <= N'{DateTime.Now.ToString("yyyy/MM/dd")}' AND ([EndDate] IS NULL OR [EndDate] >= N'{DateTime.Now.ToString("yyyy/MM/dd")}'))";
                //    //var lstBom = HD_CoreHelper.GetListDataByConditions(connection, "MasterBom", transaction, condition, _userName);
                //    //if (lstBom != null && lstBom.Count > 0)
                //    //{
                //    //    foreach (var bom in lstBom)
                //    //    {
                //    //        var slc = decimal.Parse(expandoDict["numOfPlan"].ToString()) * decimal.Parse(bom.UsageRate.ToString());
                //    //        var child = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, $"[ProductCode] = N'{bom.ProductChildCode}'", _userName);

                //    //        dynamic withdrawal = new ExpandoObject();
                //    //        withdrawal.wo = expandoDict["wo"].ToString();
                //    //        withdrawal.so = expandoDict["so"].ToString();
                //    //        withdrawal.branchCode = expandoDict["branchCode"].ToString();
                //    //        withdrawal.productParentCode = expandoDict["productCode"].ToString();
                //    //        withdrawal.productCode = child?.ProductCode;
                //    //        withdrawal.productName = child?.ProductName;
                //    //        withdrawal.numOfPlan = slc.ToString();
                //    //        withdrawal.usageRate = bom.UsageRate.ToString();
                //    //        withdrawal.warehouseCode = child?.WarehouseCode;
                //    //        withdrawal.warehouseName = child?.WarehouseName;
                //    //        withdrawal.destinationCode = child?.WithdrawalCode;
                //    //        withdrawal.destinationName = child?.WithdrawalName;
                //    //        withdrawal.withdrawalDateTime = expandoDict["releasedDate"].ToString();

                //    //        errorList += HD_CoreHelper.InsertData(connection, "ProduceWithdrawal", null, withdrawal, keyStr, valueStr, _userName, transaction);
                //    //    }
                //    //}
                //    //if (!string.IsNullOrEmpty(errorList))
                //    //{
                //    //    transaction.Rollback();
                //    //    throw new HdsException(new Message(400, errorList));
                //    //}
                //}

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        private string CheckProductOfSaleOrder(SqlConnection connection, List<ExpandoObject> listData, SqlTransaction transaction, string user, int rowIndex)
        {
            string errorList = "";

            foreach (ExpandoObject data in listData)
            {
                string errorItem = string.Empty;

                rowIndex++;
                var expandoDict = new Dictionary<string, object>((IDictionary<string, object>)data, StringComparer.OrdinalIgnoreCase);
                var boms = HD_CoreHelper.GetListDataByConditions(connection, "MasterBom", expandoDict, transaction, user: user);
                var saleOrders = HD_CoreHelper.GetListDataByConditions(connection, "SaleOrder", expandoDict, transaction, user: user);

                var parentBoms = boms.Where(b => b.ProductParentCode == expandoDict["ProductCode"].ToString() || b.ProductChildCode == expandoDict["ProductCode"].ToString())
                    .Select(b => b.ProductParentCode).ToList();

                var parentbyChildBoms = boms.Where(b => parentBoms.Contains(b.ProductChildCode)).Select(b => b.ProductParentCode).ToList();

                var checkBom = saleOrders.Where(s => (parentBoms.Contains(s.ProductCode) || parentbyChildBoms.Contains(s.ProductCode)) && s.PoNo == expandoDict["So"].ToString())
                    .FirstOrDefault();
                if (checkBom == null)
                {
                    errorItem += $"Mã sản phẩm '{expandoDict["ProductCode"]}' không thuộc BOM của mã đơn hàng '{expandoDict["So"]}'. Vui lòng kiểm tra lại file upload! ";
                }

                if (errorItem != "")
                {
                    errorList += $"Dòng thứ {rowIndex}: {errorItem}{Environment.NewLine}";
                }
            }

            return errorList;
        }

        public async Task<List<ComboboxModel>> GetListBranch(string sono)
        {
            using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            List<ComboboxModel> lsBranch = new();

            var sql = $"SELECT DISTINCT(BranchCode) FROM {SCREENS.SaleOrder} WHERE [SoNo] = '{sono}' AND ([BranchCode] != '' AND [BranchCode] IS NOT NULL)";
            sql += HD_CoreHelper.SqlWithFactoryAndDepartment(connection, _userName, null, SCREENS.SaleOrder);
            var branchs = connection.Query<string>(sql).ToList();

            foreach (var item in branchs)
            {
                ComboboxModel cbb = new();
                cbb.Value = item;
                cbb.Label = item;
                lsBranch.Add(cbb);
            }

            return lsBranch;
        }

        public async Task<List<ComboboxModel>> GetListWo()
        {
            using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            List<ComboboxModel> lsBranch = new();

            var sql = $"SELECT DISTINCT(Wo) FROM {SCREENS.ProduceInstruction} WHERE 1 = 1";
            sql += HD_CoreHelper.SqlWithFactoryAndDepartment(connection, _userName, null, SCREENS.ProduceInstruction);
            var wos = connection.Query<string>(sql).ToList();

            foreach (var item in wos)
            {
                ComboboxModel cbb = new();
                cbb.Value = item;
                cbb.Label = item;
                lsBranch.Add(cbb);
            }

            return lsBranch;
        }

        //public async Task<int> Upsert1(ExpandoObject data)
        //{
        //    try
        //    {
        //        using var connection = new SqlConnection(connectionString);
        //        connection.Open();
        //        using var transaction = connection.BeginTransaction();
        //        var errorList = string.Empty;

        //        var keyStr = string.Empty;
        //        var valueStr = string.Empty;

        //        var sql = $"SELECT * FROM {Libs.Constants.SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
        //        var columns = connection.Query<SystemOperationUpsert>(sql, new { ScreenCode = tableName }, transaction: transaction).ToList();

        //        var expandoDict = new Dictionary<string, object>((IDictionary<string, object>)data, StringComparer.OrdinalIgnoreCase);
        //        var keyValuePair = expandoDict.FirstOrDefault();
        //        var itemMaster = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, $"[ProductCode] = N'{expandoDict["productCode"]}'", _userName);
        //        if (expandoDict.TryGetValue("id", out object Id) && !string.IsNullOrEmpty(Id?.ToString()) && int.Parse(Id.ToString()) > 0)
        //        {
        //            sql = $"SELECT * FROM {tableName} WHERE [ID] = @ID";
        //            var item = connection.Query(sql, new { id = Id }, transaction: transaction).FirstOrDefault();
        //            if (item == null)
        //            {
        //                transaction.Rollback();
        //                throw new HdsException(new Message(400, $"Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại."));
        //            }

        //            //Edit
        //            errorList += HD_CoreHelper.UpdateData(connection, tableName, columns, expandoDict, _userName, transaction);
        //            if (!string.IsNullOrEmpty(errorList))
        //            {
        //                transaction.Rollback();
        //                throw new HdsException(new Message(400, errorList));
        //            }

        //            //Update ProduceIn
        //            var condition = $"[WoNo] = N'{expandoDict["wo"]}' AND [ProductCode] = N'{expandoDict["productCode"]}'";
        //            var listProduceIn = HD_CoreHelper.GetListDataByConditions(connection, "ProduceIn", transaction, condition, _userName);
        //            if (listProduceIn != null && listProduceIn.Count > 0)
        //            {
        //                decimal remaining = 0;
        //                foreach (var produceIn in listProduceIn)
        //                {
        //                    produceIn.NumOfPlan = expandoDict["numOfPlan"].ToString();
        //                    if (remaining > 0)
        //                    {
        //                        remaining -= decimal.Parse(produceIn.Quantity);
        //                        produceIn.Remaining = remaining.ToString();
        //                    }
        //                    else
        //                    {
        //                        var numOfPlan = decimal.Parse(produceIn.NumOfPlan);
        //                        var qty = decimal.Parse(produceIn.Quantity.ToString());
        //                        remaining = (numOfPlan - qty);
        //                        produceIn.Remaining = (numOfPlan - qty).ToString();
        //                    }

        //                    errorList += HD_CoreHelper.UpdateData(connection, "ProduceIn", null, produceIn, _userName, transaction);
        //                }
        //            }
        //            else
        //            {
        //                //Add ProduceIn
        //                condition = $"[ProductCode] = N'{expandoDict["productCode"]}'";
        //                var lstProcess = HD_CoreHelper.GetListDataByConditions(connection, "MasterProductProcess", transaction, condition, _userName);
        //                if (lstProcess != null && lstProcess.Count > 0)
        //                {
        //                    foreach (var process in lstProcess)
        //                    {
        //                        dynamic produceIn = new ExpandoObject();
        //                        produceIn.woNo = expandoDict["wo"].ToString();
        //                        produceIn.so = expandoDict["so"].ToString();
        //                        produceIn.branchCode = expandoDict["branchCode"].ToString();
        //                        produceIn.productCode = itemMaster?.ProductCode;
        //                        produceIn.productName = itemMaster?.ProductName;
        //                        produceIn.numOfPlan = expandoDict["numOfPlan"].ToString();
        //                        produceIn.quantity = 0;
        //                        produceIn.quantityNG = 0;
        //                        produceIn.woDate = DateTime.Now.ToString("yyyy/MM/dd");
        //                        produceIn.remaining = decimal.Parse(produceIn.numOfPlan) - decimal.Parse(produceIn.quantity.ToString());
        //                        produceIn.warehouseCode = expandoDict["warehouseCode"].ToString();
        //                        produceIn.classification = "I";
        //                        produceIn.processCode = process.ProcessCode;
        //                        produceIn.numberProcess = process.NumberProcess;
        //                        produceIn.numberInput = 0;

        //                        errorList += HD_CoreHelper.InsertData(connection, "ProduceIn", null, produceIn, keyStr, valueStr, _userName, transaction);
        //                    }
        //                }
        //                else
        //                {
        //                    dynamic produceIn = new ExpandoObject();
        //                    produceIn.woNo = expandoDict["wo"].ToString();
        //                    produceIn.so = expandoDict["so"].ToString();
        //                    produceIn.branchCode = expandoDict["branchCode"].ToString();
        //                    produceIn.productCode = itemMaster?.ProductCode;
        //                    produceIn.productName = itemMaster?.ProductName;
        //                    produceIn.numOfPlan = expandoDict["numOfPlan"].ToString();
        //                    produceIn.quantity = 0;
        //                    produceIn.quantityNG = 0;
        //                    produceIn.woDate = DateTime.Now.ToString("yyyy/MM/dd");
        //                    produceIn.remaining = decimal.Parse(produceIn.numOfPlan) - decimal.Parse(produceIn.quantity.ToString());
        //                    produceIn.warehouseCode = expandoDict["warehouseCode"].ToString();
        //                    produceIn.classification = "I";
        //                    produceIn.processCode = null;
        //                    produceIn.numberProcess = null;
        //                    produceIn.numberInput = 0;

        //                    errorList += HD_CoreHelper.InsertData(connection, "ProduceIn", null, produceIn, keyStr, valueStr, _userName, transaction);
        //                }
        //            }
        //            if (!string.IsNullOrEmpty(errorList))
        //            {
        //                transaction.Rollback();
        //                throw new HdsException(new Message(400, errorList));
        //            }

        //            //Update trích rút
        //            condition = $"[Wo] = N'{expandoDict["wo"]}' AND [ProductParentCode] = N'{expandoDict["productCode"]}'";
        //            var listProduceWithdrawal = HD_CoreHelper.GetListDataByConditions(connection, "ProduceWithdrawal", transaction, condition, _userName);
        //            if (listProduceWithdrawal != null && listProduceWithdrawal.Count > 0)
        //            {
        //                foreach (var withdrawal in listProduceWithdrawal)
        //                {
        //                    withdrawal.NumOfPlan = decimal.Parse(expandoDict["numOfPlan"].ToString()) * decimal.Parse(withdrawal.UsageRate.ToString());

        //                    errorList += HD_CoreHelper.UpdateData(connection, "ProduceWithdrawal", null, withdrawal, _userName, transaction);
        //                }
        //            }
        //            else
        //            {
        //                condition = $"[ProductParentCode] = N'{expandoDict["productCode"]}' AND ([StartDate] <= N'{DateTime.Now.ToString("yyyy/MM/dd")}' AND ([EndDate] IS NULL OR [EndDate] >= N'{DateTime.Now.ToString("yyyy/MM/dd")}'))";
        //                var lstBom = HD_CoreHelper.GetListDataByConditions(connection, "MasterBom", transaction, condition, _userName);
        //                if (lstBom != null && lstBom.Count > 0)
        //                {
        //                    foreach (var bom in lstBom)
        //                    {
        //                        var slc = decimal.Parse(expandoDict["numOfPlan"].ToString()) * decimal.Parse(bom.UsageRate.ToString());
        //                        var child = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, $"[ProductCode] = N'{bom.ProductChildCode}'", _userName);

        //                        dynamic withdrawal = new ExpandoObject();
        //                        withdrawal.wo = expandoDict["wo"].ToString();
        //                        withdrawal.so = expandoDict["so"].ToString();
        //                        withdrawal.branchCode = expandoDict["branchCode"].ToString();
        //                        withdrawal.productParentCode = itemMaster?.ProductCode;
        //                        withdrawal.productParentName = itemMaster?.ProductName;
        //                        withdrawal.productCode = child?.ProductCode;
        //                        withdrawal.productName = child?.ProductName;
        //                        withdrawal.numOfPlan = slc.ToString();
        //                        withdrawal.usageRate = bom.UsageRate.ToString();
        //                        withdrawal.warehouseCode = child?.WarehouseCode;
        //                        withdrawal.warehouseName = child?.WarehouseName;
        //                        withdrawal.destinationCode = child?.WithdrawalCode;
        //                        withdrawal.destinationName = child?.WithdrawalName;
        //                        withdrawal.withdrawalDateTime = expandoDict["releasedDate"].ToString();

        //                        errorList += HD_CoreHelper.InsertData(connection, "ProduceWithdrawal", null, withdrawal, keyStr, valueStr, _userName, transaction);
        //                    }
        //                }
        //            }
        //            if (!string.IsNullOrEmpty(errorList))
        //            {
        //                transaction.Rollback();
        //                throw new HdsException(new Message(400, errorList));
        //            }
        //        }
        //        else
        //        {
        //            if (expandoDict["type"].Equals(InputTypeCode.InPlan))
        //            {
        //                //Validate
        //                var condition = $"[So] != N'{expandoDict["so"]}' AND [Wo] = N'{expandoDict["wo"]}'";
        //                var produceCommand = HD_CoreHelper.GetDataByConditions(connection, tableName, transaction, condition, _userName);
        //                if (produceCommand != null)
        //                {
        //                    transaction.Rollback();
        //                    throw new HdsException(new Message(400, $"Chỉ thị sản xuất {expandoDict["wo"]} đã tồn tại. Vui lòng kiểm tra lại."));
        //                }

        //                condition = $"[So] = N'{expandoDict["so"]}' AND [Wo] = N'{expandoDict["wo"]}' AND [ProductCode] = N'{expandoDict["productCode"]}'";
        //                produceCommand = HD_CoreHelper.GetDataByConditions(connection, tableName, transaction, condition, _userName);
        //                if (produceCommand != null)
        //                {
        //                    transaction.Rollback();
        //                    throw new HdsException(new Message(400, $"Chỉ thị sản xuất {expandoDict["Wo"]} cho sản phẩm {expandoDict["ProductCode"]} đã tồn tại. Vui lòng kiểm tra lại."));
        //                }

        //                //Add
        //                errorList += HD_CoreHelper.InsertData(connection, tableName, columns, expandoDict, keyStr, valueStr, _userName, transaction);
        //                if (!string.IsNullOrEmpty(errorList))
        //                {
        //                    transaction.Rollback();
        //                    throw new HdsException(new Message(400, errorList));
        //                }

        //                //Add ProduceIn
        //                condition = $"[ProductCode] = N'{expandoDict["productCode"]}'";
        //                var lstProcess = HD_CoreHelper.GetListDataByConditions(connection, "MasterProductProcess", transaction, condition, _userName);
        //                if (lstProcess != null && lstProcess.Count > 0)
        //                {
        //                    foreach (var process in lstProcess)
        //                    {
        //                        dynamic produceIn = new ExpandoObject();
        //                        produceIn.woNo = expandoDict["wo"].ToString();
        //                        produceIn.so = expandoDict["so"].ToString();
        //                        produceIn.branchCode = expandoDict["branchCode"].ToString();
        //                        produceIn.productCode = itemMaster?.ProductCode;
        //                        produceIn.productName = itemMaster?.ProductName;
        //                        produceIn.numOfPlan = expandoDict["numOfPlan"].ToString();
        //                        produceIn.quantity = 0;
        //                        produceIn.quantityNG = 0;
        //                        produceIn.woDate = DateTime.Now.ToString("yyyy/MM/dd");
        //                        produceIn.remaining = decimal.Parse(produceIn.numOfPlan) - decimal.Parse(produceIn.quantity.ToString());
        //                        produceIn.warehouseCode = expandoDict["warehouseCode"].ToString();
        //                        produceIn.classification = "I";
        //                        produceIn.processCode = process.ProcessCode;
        //                        produceIn.numberProcess = process.NumberProcess;
        //                        produceIn.numberInput = 0;

        //                        errorList += HD_CoreHelper.InsertData(connection, "ProduceIn", null, produceIn, keyStr, valueStr, _userName, transaction);
        //                    }
        //                }
        //                else
        //                {
        //                    dynamic produceIn = new ExpandoObject();
        //                    produceIn.woNo = expandoDict["wo"].ToString();
        //                    produceIn.so = expandoDict["so"].ToString();
        //                    produceIn.branchCode = expandoDict["branchCode"].ToString();
        //                    produceIn.productCode = itemMaster?.ProductCode;
        //                    produceIn.productName = itemMaster?.ProductName;
        //                    produceIn.numOfPlan = expandoDict["numOfPlan"].ToString();
        //                    produceIn.quantity = 0;
        //                    produceIn.quantityNG = 0;
        //                    produceIn.woDate = DateTime.Now.ToString("yyyy/MM/dd");
        //                    produceIn.remaining = decimal.Parse(produceIn.numOfPlan) - decimal.Parse(produceIn.quantity.ToString());
        //                    produceIn.warehouseCode = expandoDict["warehouseCode"].ToString();
        //                    produceIn.classification = "I";
        //                    produceIn.processCode = null;
        //                    produceIn.numberProcess = null;
        //                    produceIn.numberInput = 0;

        //                    errorList += HD_CoreHelper.InsertData(connection, "ProduceIn", null, produceIn, keyStr, valueStr, _userName, transaction);
        //                }
        //                if (!string.IsNullOrEmpty(errorList))
        //                {
        //                    transaction.Rollback();
        //                    throw new HdsException(new Message(400, errorList));
        //                }

        //                //Trích rút bom
        //                condition = $"[ProductParentCode] = N'{expandoDict["productCode"]}' AND ([StartDate] <= N'{DateTime.Now.ToString("yyyy/MM/dd")}' AND ([EndDate] IS NULL OR [EndDate] >= N'{DateTime.Now.ToString("yyyy/MM/dd")}'))";
        //                var lstBom = HD_CoreHelper.GetListDataByConditions(connection, "MasterBom", transaction, condition, _userName);
        //                if (lstBom != null && lstBom.Count > 0)
        //                {
        //                    foreach (var bom in lstBom)
        //                    {
        //                        var slc = decimal.Parse(expandoDict["numOfPlan"].ToString()) * decimal.Parse(bom.UsageRate.ToString());
        //                        var child = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, $"[ProductCode] = N'{bom.ProductChildCode}'", _userName);

        //                        dynamic withdrawal = new ExpandoObject();
        //                        withdrawal.wo = expandoDict["wo"].ToString();
        //                        withdrawal.so = expandoDict["so"].ToString();
        //                        withdrawal.branchCode = expandoDict["branchCode"].ToString();
        //                        withdrawal.productParentCode = itemMaster?.ProductCode;
        //                        withdrawal.productParentName = itemMaster?.ProductName;
        //                        withdrawal.productCode = child?.ProductCode;
        //                        withdrawal.productName = child?.ProductName;
        //                        withdrawal.numOfPlan = slc.ToString();
        //                        withdrawal.usageRate = bom.UsageRate.ToString();
        //                        withdrawal.warehouseCode = child?.WarehouseCode;
        //                        withdrawal.warehouseName = child?.WarehouseName;
        //                        withdrawal.destinationCode = child?.WithdrawalCode;
        //                        withdrawal.destinationName = child?.WithdrawalName;
        //                        withdrawal.withdrawalDateTime = expandoDict["releasedDate"].ToString();

        //                        errorList += HD_CoreHelper.InsertData(connection, "ProduceWithdrawal", null, withdrawal, keyStr, valueStr, _userName, transaction);
        //                    }
        //                }
        //                if (!string.IsNullOrEmpty(errorList))
        //                {
        //                    transaction.Rollback();
        //                    throw new HdsException(new Message(400, errorList));
        //                }
        //            }
        //            else
        //            {
        //                //Validate
        //                var condition = $"[So] = N'{expandoDict["so"]}' AND [Wo] = N'{expandoDict["wo"]}' AND [ProductCode] = N'{expandoDict["productCode"]}'";
        //                var produceCommand = HD_CoreHelper.GetDataByConditions(connection, tableName, transaction, condition, _userName);
        //                if (produceCommand != null)
        //                {
        //                    transaction.Rollback();
        //                    throw new HdsException(new Message(400, $"Chỉ thị sản xuất {expandoDict["Wo"]} cho sản phẩm {expandoDict["ProductCode"]} đã tồn tại. Vui lòng kiểm tra lại."));
        //                }

        //                //Add
        //                errorList += HD_CoreHelper.InsertData(connection, tableName, columns, expandoDict, keyStr, valueStr, _userName, transaction);
        //                if (!string.IsNullOrEmpty(errorList))
        //                {
        //                    transaction.Rollback();
        //                    throw new HdsException(new Message(400, errorList));
        //                }

        //                //Add ProduceIn
        //                condition = $"[ProductCode] = N'{expandoDict["productCode"]}'";
        //                var lstProcess = HD_CoreHelper.GetListDataByConditions(connection, "MasterProductProcess", transaction, condition, _userName);
        //                if (lstProcess != null && lstProcess.Count > 0)
        //                {
        //                    foreach (var process in lstProcess)
        //                    {
        //                        dynamic produceIn = new ExpandoObject();
        //                        produceIn.woNo = expandoDict["wo"].ToString();
        //                        produceIn.so = expandoDict["so"].ToString();
        //                        produceIn.branchCode = expandoDict["branchCode"].ToString();
        //                        produceIn.productCode = itemMaster?.ProductCode;
        //                        produceIn.productName = itemMaster?.ProductName;
        //                        produceIn.numOfPlan = expandoDict["numOfPlan"].ToString();
        //                        produceIn.quantity = 0;
        //                        produceIn.quantityNG = 0;
        //                        produceIn.woDate = DateTime.Now.ToString("yyyy/MM/dd");
        //                        produceIn.remaining = decimal.Parse(produceIn.numOfPlan) - produceIn.quantity;
        //                        produceIn.warehouseCode = expandoDict["warehouseCode"].ToString();
        //                        produceIn.classification = "E";
        //                        produceIn.processCode = process.ProcessCode;
        //                        produceIn.numberProcess = process.NumberProcess;
        //                        produceIn.numberInput = 0;

        //                        errorList += HD_CoreHelper.InsertData(connection, "ProduceIn", null, produceIn, keyStr, valueStr, _userName, transaction);
        //                    }
        //                }
        //                else
        //                {
        //                    dynamic produceIn = new ExpandoObject();
        //                    produceIn.woNo = expandoDict["wo"].ToString();
        //                    produceIn.so = expandoDict["so"].ToString();
        //                    produceIn.branchCode = expandoDict["branchCode"].ToString();
        //                    produceIn.productCode = itemMaster?.ProductCode;
        //                    produceIn.productName = itemMaster?.ProductName;
        //                    produceIn.numOfPlan = expandoDict["numOfPlan"].ToString();
        //                    produceIn.quantity = 0;
        //                    produceIn.quantityNG = 0;
        //                    produceIn.woDate = DateTime.Now.ToString("yyyy/MM/dd");
        //                    produceIn.remaining = decimal.Parse(produceIn.numOfPlan) - produceIn.quantity;
        //                    produceIn.warehouseCode = expandoDict["warehouseCode"].ToString();
        //                    produceIn.classification = "E";
        //                    produceIn.processCode = null;
        //                    produceIn.numberProcess = null;
        //                    produceIn.numberInput = 0;

        //                    errorList += HD_CoreHelper.InsertData(connection, "ProduceIn", null, produceIn, keyStr, valueStr, _userName, transaction);
        //                }
        //                if (!string.IsNullOrEmpty(errorList))
        //                {
        //                    transaction.Rollback();
        //                    throw new HdsException(new Message(400, errorList));
        //                }

        //                //Trích rút bom
        //                condition = $"[ProductParentCode] = N'{expandoDict["productCode"]}' AND ([StartDate] <= N'{DateTime.Now.ToString("yyyy/MM/dd")}' AND ([EndDate] IS NULL OR [EndDate] >= N'{DateTime.Now.ToString("yyyy/MM/dd")}'))";
        //                var lstBom = HD_CoreHelper.GetListDataByConditions(connection, "MasterBom", transaction, condition, _userName);
        //                if (lstBom != null && lstBom.Count > 0)
        //                {
        //                    foreach (var bom in lstBom)
        //                    {
        //                        var slc = decimal.Parse(expandoDict["numOfPlan"].ToString()) * bom.UsageRate;
        //                        var child = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, $"[ProductCode] = N'{bom.ProductChildCode}'", _userName);

        //                        dynamic withdrawal = new ExpandoObject();
        //                        withdrawal.wo = expandoDict["wo"].ToString();
        //                        withdrawal.so = expandoDict["so"].ToString();
        //                        withdrawal.branchCode = expandoDict["branchCode"].ToString();
        //                        withdrawal.productParentCode = itemMaster?.ProductCode;
        //                        withdrawal.productParentName = itemMaster?.ProductName;
        //                        withdrawal.productCode = child?.ProductCode;
        //                        withdrawal.productName = child?.ProductName;
        //                        withdrawal.numOfPlan = slc;
        //                        withdrawal.usageRate = bom.UsageRate;
        //                        withdrawal.warehouseCode = child?.WarehouseCode;
        //                        withdrawal.warehouseName = child?.WarehouseName;
        //                        withdrawal.destinationCode = child?.WithdrawalCode;
        //                        withdrawal.destinationName = child?.WithdrawalName;
        //                        withdrawal.withdrawalDateTime = expandoDict["releasedDate"].ToString();

        //                        errorList += HD_CoreHelper.InsertData(connection, "ProduceWithdrawal", null, withdrawal, keyStr, valueStr, _userName, transaction);
        //                    }
        //                }
        //                if (!string.IsNullOrEmpty(errorList))
        //                {
        //                    transaction.Rollback();
        //                    throw new HdsException(new Message(400, errorList));
        //                }
        //            }
        //        }

        //        transaction.Commit();
        //        return 0;
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        #region code old

        /// <summary>
        /// Search
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        // public async Task<List<ProduceInstructionSearchModel>> GetData(Dictionary<string, string> dictionaryData)
        // {
        //     string sql = $@"SELECT * FROM ProduceInstruction WHERE 1 = 1 AND Status != '{ProduceInstructionType.Completed}'";
        //
        //     var listSearch = dictionaryData.ConvertToListSearch();
        //     listSearch.UpdateSqlColumnNumeric("NumOfPlan", "Quantity");
        //     foreach (var searchItem in listSearch)
        //     {
        //         if (searchItem.ItemCode == "Status")
        //         {
        //             searchItem.ItemValue = ProduceInstructionTypeDictionary.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue)).Key;
        //         }
        //     }
        //
        //     sql += listSearch.BuildSqlCondition();
        //     sql += _commonServices.SqlWithFactoryAndDepartment(_dbContext);
        //
        //     var factories = await _dbContext.MasterFactories.ToDictionaryAsync(wc => wc.FactoryCode, wc => wc.FactoryName);
        //     var departments = await _dbContext.MasterDepartments.ToDictionaryAsync(wc => wc.DepartmentCode, wc => wc.DepartmentName);
        //     var lstAccount = await _dbContext.UserAccounts.ToListAsync();
        //
        //     var lstItem = await _dbContext.ProduceInstructions.FromSqlRaw(sql).Select(a => new ProduceInstructionSearchModel
        //     {
        //         Id = a.Id,
        //         ShipNo = a.So,
        //         BranchCode = a.BranchCode,
        //         WorkNo = a.Wo,
        //         ProductCode = a.ProductCode,
        //         MachineCode = a.MachineCode != null ? _commonServices.GetMasterMachine(_dbContext, a.MachineCode).MachineName : "",
        //         NumOfPlan = a.NumOfPlan.ToString("#,##0", new CultureInfo("en-US")),
        //         Quantity = a.Quantity == null ? "0" : a.Quantity.Value.ToString("#,##0", new CultureInfo("en-US")),
        //         PlanDate = a.PlanDate.ToString("MM/dd/yyyy"),
        //         ReleasedDate = a.ReleasedDate.ToString("MM/dd/yyyy"),
        //         Status = _commonServices.GetDictionaryValue(ProduceInstructionTypeDictionary, a.Status.ToString()),
        //         IsCreatedTransfer = a.IsCreatedTransfer != null && a.IsCreatedTransfer.Value == true ? "Đã tạo chỉ thị chuyển kho" : "Chưa tạo chỉ thị chuyển kho",
        //         Factory = Libs.Helpers.Helpers.GetDataName(factories, a.FactoryCode),
        //         Department = Libs.Helpers.Helpers.GetDataName(departments, a.DepartmentCode),
        //         LogCreate = CommonServices.FormatCreateDateUser(a.AddDateTime, a.CreateBy, _userName, lstAccount),
        //         LogUpdate = CommonServices.FormatCreateDateUser(a.ModDateTime, a.UpdateBy, _userName, lstAccount),
        //         //UpdateDescription = a.UpdateDescription
        //     }).ToListAsync();
        //
        //     return lstItem;
        // }

        // public async Task<List<ProduceInstructionHistoryViewDto>> GetDataHistory(Dictionary<string, string> dictionaryData)
        // {
        //     string sql = $@"SELECT * FROM ProduceInstruction WHERE 1 = 1 AND (Status = '{ProduceInstructionType.Completed}' OR Remaining <= 0)";
        //
        //     var listSearch = dictionaryData.ConvertToListSearch();
        //     listSearch.UpdateSqlColumnNumeric("NumOfPlan", "Quantity");
        //     foreach (var searchItem in listSearch)
        //     {
        //         if (searchItem.ItemCode == "Status")
        //         {
        //             searchItem.ItemValue = ProduceInstructionTypeDictionary.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue)).Key;
        //         }
        //     }
        //
        //     sql += listSearch.BuildSqlCondition();
        //     sql += _commonServices.SqlWithFactoryAndDepartment(_dbContext);
        //
        //     var factories = await _dbContext.MasterFactories.ToDictionaryAsync(wc => wc.FactoryCode, wc => wc.FactoryName);
        //     var departments = await _dbContext.MasterDepartments.ToDictionaryAsync(wc => wc.DepartmentCode, wc => wc.DepartmentName);
        //     var lstAccount = await _dbContext.UserAccounts.ToListAsync();
        //
        //     var lstItem = await _dbContext.ProduceInstructions.FromSqlRaw(sql).Select(a => new ProduceInstructionHistoryViewDto
        //     {
        //         Id = a.Id,
        //         ShipNo = a.So,
        //         BranchCode = a.BranchCode,
        //         WorkNo = a.Wo,
        //         ProductCode = a.ProductCode,
        //         MachineCode = a.MachineCode != null ? _commonServices.GetMasterMachine(_dbContext, a.MachineCode).MachineName : "",
        //         NumOfPlan = a.NumOfPlan.ToString("#,##0", new CultureInfo("en-US")),
        //         Quantity = a.Quantity == null ? "0" : a.Quantity.Value.ToString("#,##0", new CultureInfo("en-US")),
        //         PlanDate = a.PlanDate.ToString("MM/dd/yyyy"),
        //         ReleasedDate = a.ReleasedDate.ToString("MM/dd/yyyy"),
        //         Status = _commonServices.GetDictionaryValue(ProduceInstructionTypeDictionary, a.Status.ToString()),
        //         IsCreatedTransfer = a.IsCreatedTransfer != null && a.IsCreatedTransfer.Value == true ? "Đã tạo chỉ thị chuyển kho" : "Chưa tạo chỉ thị chuyển kho",
        //         Factory = Libs.Helpers.Helpers.GetDataName(factories, a.FactoryCode),
        //         Department = Libs.Helpers.Helpers.GetDataName(departments, a.DepartmentCode),
        //         LogCreate = CommonServices.FormatCreateDateUser(a.AddDateTime, a.CreateBy, _userName, lstAccount),
        //         LogUpdate = CommonServices.FormatCreateDateUser(a.ModDateTime, a.UpdateBy, _userName, lstAccount),
        //         //UpdateDescription = a.UpdateDescription
        //     }).ToListAsync();
        //
        //     return lstItem;
        // }
        //
        // /// <summary>
        // /// Get item detail
        // /// </summary>
        // /// <param name="id"></param>
        // /// <returns></returns>
        // public async Task<ProduceInstructionViewModel> GetDataById(int id)
        // {
        //     ProduceInstructionViewModel result = new();
        //     ProduceInstruction produceCommand = await _dbContext.ProduceInstructions.FirstOrDefaultAsync(a => a.Id == id);
        //     if (produceCommand != null)
        //     {
        //         result.Id = produceCommand.Id;
        //         result.ShipNo = produceCommand.So;
        //         result.BranchCode = produceCommand.BranchCode;
        //         result.WorkNo = produceCommand.Wo;
        //         result.ProductCode = produceCommand.ProductCode;
        //         result.NumOfPlan = produceCommand.NumOfPlan.ToString("#,##0", new CultureInfo("en-US"));
        //         result.Quantity = produceCommand.Quantity.HasValue ? produceCommand.Quantity.Value.ToString("#,##0", new CultureInfo("en-US")) : "0";
        //         result.PlanDate = produceCommand.PlanDate.ToString("yyyy-MM-dd");
        //         result.ReleasedDate = produceCommand.ReleasedDate.ToString("yyyy-MM-dd");
        //         result.Status = produceCommand.Status;
        //         result.Type = produceCommand.Type;
        //         result.MachineCode = produceCommand.MachineCode;
        //         result.WarehouseCode = produceCommand.WarehouseCode;
        //     }
        //     else
        //     {
        //         result.PlanDate = DateTime.Now.ToString("yyyy-MM-dd");
        //         result.ReleasedDate = DateTime.Now.ToString("yyyy-MM-dd");
        //     }
        //
        //     List<ComboboxModel> ls = new();
        //
        //     var dataSaleOrders = await _dbContext.SaleOrders
        //         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //         .Select(a => a.SoNo).Distinct().ToListAsync();
        //     foreach (var order in dataSaleOrders)
        //     {
        //         ComboboxModel cbb = new();
        //         cbb.Value = order;
        //         cbb.Label = order;
        //         ls.Add(cbb);
        //     }
        //
        //     result.ShipNoLs = ls;
        //     result.Products = await _commonServices.GetProductComboboxAsync(new List<string>
        //         { MasterItemType.SemiFg, MasterItemType.Fg });
        //     result.StatusLs = _commonServices.GetDictionaryCombobx(ProduceInstructionTypeDictionary);
        //     result.Machines = _commonServices.GetMachineCodeCombobox(_dbContext);
        //     result.Warehouses = _commonServices.GetMasterWorkCenterCombobox(_dbContext, group: WorkCenterGroup.Warehouse);
        //     result.Types = _commonServices.GetTypeCodeCombobox(_dbContext);
        //
        //     return result;
        // }
        //
        // /// <summary>
        // /// Create Produce Transfer Warehouse Data
        // /// </summary>
        // /// <returns></returns>
        // public async Task<bool> CreateProduceTransfer1(string selectDate)
        // {
        //     DateTime checkDate;
        //     DateTime.TryParse(selectDate, out checkDate);
        //
        //     var listProduceInstruction = await _dbContext.ProduceInstructions
        //         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //         .Where(i => i.IsCreatedTransfer == false && i.ReleasedDate <= checkDate).ToListAsync();
        //     var listWO = listProduceInstruction.Select(a => a.Wo);
        //
        //     var listProduceWithdrawal = await _dbContext.ProduceWithdrawals
        //         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //         .Where(w => listWO.Contains(w.Wo)).ToListAsync();
        //     var listItemProductCode = listProduceWithdrawal.Select(pw => pw.ProductCode).ToList();
        //
        //     var listMasterItem = await _dbContext.MasterItems
        //         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //         .Where(i => listItemProductCode.Contains(i.ProductCode)).ToListAsync();
        //     var listProduceTransfer = await _dbContext.ProduceTransfers
        //         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //         .ToListAsync();
        //
        //     foreach (ProduceInstruction produceCommand in listProduceInstruction)
        //     {
        //         var withdrawalMaterials = listProduceWithdrawal.Where(w => w.Wo == produceCommand.Wo && w.ProductParentCode == produceCommand.ProductCode).ToList();
        //
        //         foreach (ProduceWithdrawal withdrawal in withdrawalMaterials)
        //         {
        //             var itemMaster = listMasterItem.FirstOrDefault(i => i.ProductCode == withdrawal.ProductCode);
        //             if (itemMaster == null)
        //             {
        //                 //return res.OnException(message: $"Trích rút nguyên liệu của chỉ thị '{produceCommand.Wo}' có mã sản phẩm {withdrawal.ProductCode} không tồn tại trong master!");
        //             }
        //
        //             var isModifiedCheckTransfer = false;
        //             var checkTransfer = listProduceTransfer.FirstOrDefault(t =>
        //                 t.ProductCode == withdrawal.ProductCode && itemMaster.StockOutType == ProductStockOutType.Date && t.TransferDate == withdrawal.WithdrawalDateTime);
        //             if (checkTransfer == null)
        //             {
        //                 checkTransfer = _dbContext.ProduceTransfers.Local
        //                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //                     .ToList().FirstOrDefault(t =>
        //                         t.ProductCode == withdrawal.ProductCode && itemMaster.StockOutType == ProductStockOutType.Date && t.TransferDate == withdrawal.WithdrawalDateTime);
        //             }
        //             else
        //             {
        //                 isModifiedCheckTransfer = true;
        //             }
        //
        //             if (itemMaster.StockOutType == ProductStockOutType.ProduceInstruction || itemMaster.StockOutType == ProductStockOutType.Date && checkTransfer == null)
        //             {
        //                 var newTransfer = new ProduceTransfer();
        //
        //                 if (itemMaster.StockOutType == ProductStockOutType.ProduceInstruction)
        //                 {
        //                     newTransfer.Wo = produceCommand.Wo;
        //                     newTransfer.So = produceCommand.So;
        //                     newTransfer.BranchCode = produceCommand.BranchCode;
        //                     newTransfer.ProductParentCode = withdrawal.ProductParentCode;
        //                 }
        //                 else if (itemMaster.StockOutType == ProductStockOutType.Date)
        //                 {
        //                     //Format WO: "XKyyMMxxx". Example: XK2306001
        //                     string keyPattern = "XK";
        //                     string woPattern = keyPattern + DateTime.Today.ToString("yyMM");
        //                     var maxTransferDb = listProduceTransfer.Where(t => t.Wo != null && t.Wo.Length >= woPattern.Length && t.Wo.Substring(0, woPattern.Length) == woPattern)
        //                         .OrderByDescending(t => t.Wo).ToList();
        //                     int newId = 1;
        //                     if (maxTransferDb.Count > 0)
        //                     {
        //                         int.TryParse(maxTransferDb[0].Wo.Substring(woPattern.Length, 3), out int maxIdDb);
        //                         newId = maxIdDb + 1;
        //                     }
        //
        //                     var maxTransferLocal = _dbContext.ProduceTransfers.Local
        //                         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //                         .Where(t => t.Wo != null && t.Wo.Length >= woPattern.Length && t.Wo.Substring(0, woPattern.Length) == woPattern).OrderByDescending(t => t.Wo)
        //                         .ToList();
        //                     if (maxTransferLocal.Count > 0)
        //                     {
        //                         int.TryParse(maxTransferLocal[0].Wo.Substring(woPattern.Length, 3), out int maxIdLocal);
        //                         if (maxIdLocal + 1 > newId)
        //                         {
        //                             newId = maxIdLocal + 1;
        //                         }
        //                     }
        //
        //                     newTransfer.Wo = woPattern + newId.ToString("000");
        //                 }
        //
        //                 newTransfer.ProductCode = withdrawal.ProductCode;
        //                 newTransfer.ProductParentCode = withdrawal.ProductParentCode;
        //                 newTransfer.NumOfPlan = withdrawal.NumOfPlan;
        //                 newTransfer.Quantity = 0;
        //                 newTransfer.Remaining = withdrawal.NumOfPlan;
        //                 newTransfer.TransferDate = withdrawal.WithdrawalDateTime;
        //                 newTransfer.WarehouseCode = itemMaster.WarehouseCode;
        //                 newTransfer.DestinationCode = itemMaster.WithdrawalCode;
        //                 newTransfer.StockOutType = itemMaster.StockOutType;
        //                 newTransfer.FactoryCode = _account.FactoryId;
        //                 newTransfer.DepartmentCode = _account.DepartmentId;
        //
        //                 newTransfer.NumberOutput = 0;
        //                 newTransfer.CreateBy = _userName;
        //                 newTransfer.AddDateTime = DateTime.Now;
        //                 newTransfer.UpdVesionNo = 1;
        //
        //                 await _dbContext.ProduceTransfers.AddAsync(newTransfer);
        //             }
        //             else if (itemMaster.StockOutType == ProductStockOutType.Date && checkTransfer != null)
        //             {
        //                 checkTransfer.NumOfPlan += withdrawal.NumOfPlan;
        //                 checkTransfer.Remaining += withdrawal.NumOfPlan;
        //
        //                 checkTransfer.NumberOutput += 1;
        //                 checkTransfer.UpdateBy = _userName;
        //                 checkTransfer.ModDateTime = DateTime.Now;
        //                 checkTransfer.UpdVesionNo += 1;
        //                 if (isModifiedCheckTransfer)
        //                 {
        //                     _dbContext.Entry(checkTransfer).State = EntityState.Modified;
        //                 }
        //             }
        //         }
        //
        //         if (withdrawalMaterials.Count > 0)
        //         {
        //             produceCommand.IsCreatedTransfer = true;
        //             _dbContext.Entry(produceCommand).State = EntityState.Modified;
        //         }
        //     }
        //
        //     await _dbContext.SaveChangesAsync();
        //
        //     return true;
        // }
        //
        // public async Task<bool> CreateProduceTransfer(string selectDate)
        // {
        //     await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        //     await connection.OpenAsync();
        //     await using var transaction = connection.BeginTransaction();
        //
        //     DateTime checkDate;
        //     DateTime.TryParse(selectDate, out checkDate);
        //
        //     var listProduceInstruction = await _dbContext.ProduceInstructions
        //         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //         .Where(i => i.IsCreatedTransfer == false && i.ReleasedDate <= checkDate).ToListAsync();
        //     //var condition = $"[IsCreatedTransfer]=0 AND [ReleasedDate]<='{checkDate}'";
        //     //var listProduceInstruction = HD_CoreHelper.GetListDataByConditions(connection, "ProduceInstruction", null, transaction, condition: condition, user: _userName);
        //     var listWO = listProduceInstruction.Select(a => a.Wo);
        //
        //     var listProduceWithdrawal = await _dbContext.ProduceWithdrawals
        //         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //         .Where(w => listWO.Contains(w.Wo)).ToListAsync();
        //     //condition = 
        //     //var listProduceWithdrawal = HD_CoreHelper.GetListDataByConditions(connection, "ProduceWithdrawal", null, transaction, condition: condition, user: _userName);
        //     var listItemProductCode = listProduceWithdrawal.Select(pw => pw.ProductCode).ToList();
        //
        //     var listMasterItem = await _dbContext.MasterItems
        //         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //         .Where(i => listItemProductCode.Contains(i.ProductCode)).ToListAsync();
        //     var listProduceTransfer = await _dbContext.ProduceTransfers
        //         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //         .ToListAsync();
        //
        //     foreach (ProduceInstruction produceCommand in listProduceInstruction)
        //     {
        //         var withdrawalMaterials = listProduceWithdrawal.Where(w => w.Wo == produceCommand.Wo && w.ProductParentCode == produceCommand.ProductCode).ToList();
        //
        //         foreach (ProduceWithdrawal withdrawal in withdrawalMaterials)
        //         {
        //             var itemMaster = listMasterItem.FirstOrDefault(i => i.ProductCode == withdrawal.ProductCode);
        //             if (itemMaster == null)
        //             {
        //                 //return res.OnException(message: $"Trích rút nguyên liệu của chỉ thị '{produceCommand.Wo}' có mã sản phẩm {withdrawal.ProductCode} không tồn tại trong master!");
        //             }
        //
        //             var isModifiedCheckTransfer = false;
        //             var checkTransfer = listProduceTransfer.FirstOrDefault(t =>
        //                 t.ProductCode == withdrawal.ProductCode && itemMaster.StockOutType == ProductStockOutType.Date && t.TransferDate == withdrawal.WithdrawalDateTime);
        //             if (checkTransfer == null)
        //             {
        //                 checkTransfer = _dbContext.ProduceTransfers.Local
        //                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //                     .ToList().FirstOrDefault(t =>
        //                         t.ProductCode == withdrawal.ProductCode && itemMaster.StockOutType == ProductStockOutType.Date && t.TransferDate == withdrawal.WithdrawalDateTime);
        //             }
        //             else
        //             {
        //                 isModifiedCheckTransfer = true;
        //             }
        //
        //             if (itemMaster.StockOutType == ProductStockOutType.ProduceInstruction || itemMaster.StockOutType == ProductStockOutType.Date && checkTransfer == null)
        //             {
        //                 var newTransfer = new ProduceTransfer();
        //
        //                 if (itemMaster.StockOutType == ProductStockOutType.ProduceInstruction)
        //                 {
        //                     newTransfer.Wo = produceCommand.Wo;
        //                     newTransfer.So = produceCommand.So;
        //                     newTransfer.BranchCode = produceCommand.BranchCode;
        //                     newTransfer.ProductParentCode = withdrawal.ProductParentCode;
        //                 }
        //                 else if (itemMaster.StockOutType == ProductStockOutType.Date)
        //                 {
        //                     //Format WO: "XKyyMMxxx". Example: XK2306001
        //                     string keyPattern = "XK";
        //                     string woPattern = keyPattern + DateTime.Today.ToString("yyMM");
        //                     var maxTransferDb = listProduceTransfer.Where(t => t.Wo != null && t.Wo.Length >= woPattern.Length && t.Wo.Substring(0, woPattern.Length) == woPattern)
        //                         .OrderByDescending(t => t.Wo).ToList();
        //                     int newId = 1;
        //                     if (maxTransferDb.Count > 0)
        //                     {
        //                         int.TryParse(maxTransferDb[0].Wo.Substring(woPattern.Length, 3), out int maxIdDb);
        //                         newId = maxIdDb + 1;
        //                     }
        //
        //                     var maxTransferLocal = _dbContext.ProduceTransfers.Local
        //                         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //                         .Where(t => t.Wo != null && t.Wo.Length >= woPattern.Length && t.Wo.Substring(0, woPattern.Length) == woPattern).OrderByDescending(t => t.Wo)
        //                         .ToList();
        //                     if (maxTransferLocal.Count > 0)
        //                     {
        //                         int.TryParse(maxTransferLocal[0].Wo.Substring(woPattern.Length, 3), out int maxIdLocal);
        //                         if (maxIdLocal + 1 > newId)
        //                         {
        //                             newId = maxIdLocal + 1;
        //                         }
        //                     }
        //
        //                     newTransfer.Wo = woPattern + newId.ToString("000");
        //                 }
        //
        //                 newTransfer.ProductCode = withdrawal.ProductCode;
        //                 newTransfer.ProductParentCode = withdrawal.ProductParentCode;
        //                 newTransfer.NumOfPlan = withdrawal.NumOfPlan;
        //                 newTransfer.Quantity = 0;
        //                 newTransfer.Remaining = withdrawal.NumOfPlan;
        //                 newTransfer.TransferDate = withdrawal.WithdrawalDateTime;
        //                 newTransfer.WarehouseCode = itemMaster.WarehouseCode;
        //                 newTransfer.DestinationCode = itemMaster.WithdrawalCode;
        //                 newTransfer.StockOutType = itemMaster.StockOutType;
        //                 newTransfer.BatchNo = produceCommand.BatchNoTotal;
        //                 newTransfer.FactoryCode = _account.FactoryId;
        //                 newTransfer.DepartmentCode = _account.DepartmentId;
        //
        //                 newTransfer.NumberOutput = 0;
        //                 newTransfer.CreateBy = _userName;
        //                 newTransfer.AddDateTime = DateTime.Now;
        //                 newTransfer.UpdVesionNo = 1;
        //
        //                 await _dbContext.ProduceTransfers.AddAsync(newTransfer);
        //             }
        //             else if (itemMaster.StockOutType == ProductStockOutType.Date && checkTransfer != null)
        //             {
        //                 checkTransfer.NumOfPlan += withdrawal.NumOfPlan;
        //                 checkTransfer.Remaining += withdrawal.NumOfPlan;
        //
        //                 checkTransfer.NumberOutput += 1;
        //                 checkTransfer.UpdateBy = _userName;
        //                 checkTransfer.ModDateTime = DateTime.Now;
        //                 checkTransfer.UpdVesionNo += 1;
        //                 if (isModifiedCheckTransfer)
        //                 {
        //                     _dbContext.Entry(checkTransfer).State = EntityState.Modified;
        //                 }
        //             }
        //         }
        //
        //         if (withdrawalMaterials.Count > 0)
        //         {
        //             produceCommand.IsCreatedTransfer = true;
        //             _dbContext.Entry(produceCommand).State = EntityState.Modified;
        //         }
        //     }
        //
        //     await _dbContext.SaveChangesAsync();
        //
        //     return true;
        // }

        /// <summary>
        /// Insert or Update item
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        // public async Task<int> Upsert(ProduceInstructionUpsertModel data)
        // {
        //     using (var trans = _dbContext.Database.BeginTransaction())
        //     {
        //         var masterItem = _commonServices.GetMasterItemByProductCode(_dbContext, data.ProductCode);
        //         //Edit
        //         if (data.Id > 0)
        //         {
        //             var produceCommand = await _dbContext.ProduceInstructions.FirstOrDefaultAsync(a => a.Id == data.Id);
        //             if (produceCommand == null)
        //             {
        //                 trans.Rollback();
        //                 //return res.OnException(responseCode: 409, message: "Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại.");
        //             }
        //
        //             produceCommand.So = data.ShipNo;
        //             produceCommand.BranchCode = data.BranchCode;
        //             produceCommand.Wo = data.WorkNo;
        //             produceCommand.ProductCode = data.ProductCode;
        //             produceCommand.NumOfPlan = data.NumOfPlan;
        //             produceCommand.Quantity = data.Quantity;
        //             produceCommand.PlanDate = data.PlanDate;
        //             produceCommand.ReleasedDate = data.ReleasedDate;
        //             produceCommand.Status = data.Status;
        //             //item.Qrcode = data.Qrcode;
        //             //produceCommand.MachineCode = data.MachineCode;
        //             produceCommand.WarehouseCode = data.WarehouseCode;
        //             //produceCommand.UpdateDescription += _commonServices.UpdateDescription(_userName, data.UpdateDescription);
        //
        //             produceCommand.ModDateTime = DateTime.Now;
        //             produceCommand.UpdateBy = _userName;
        //             produceCommand.UpdVesionNo += 1;
        //
        //             _dbContext.ProduceInstructions.Update(produceCommand);
        //
        //             //Nếu nhập kho thực tế sản xuất đã tồn tại thì update dữ liệu
        //             var listProduceIn = _dbContext.ProduceIns
        //                 .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //                 .Where(a => a.WoNo.Equals(data.WorkNo) && a.ProductCode.Equals(data.ProductCode)).ToList();
        //             if (listProduceIn != null && listProduceIn.Count > 0)
        //             {
        //                 decimal remaining = 0;
        //                 foreach (var produceIn in listProduceIn)
        //                 {
        //                     produceIn.NumOfPlan = data.NumOfPlan;
        //                     if (remaining > 0)
        //                     {
        //                         remaining -= produceIn.Quantity;
        //                         produceIn.Remaining = remaining;
        //                     }
        //                     else
        //                     {
        //                         produceIn.Remaining = produceIn.NumOfPlan - produceIn.Quantity;
        //                         remaining = produceIn.Remaining;
        //                     }
        //
        //                     produceIn.ModDateTime = DateTime.Now;
        //                     produceIn.UpdateBy = _userName;
        //                     produceIn.UpdVesionNo += 1;
        //
        //                     _dbContext.ProduceIns.Update(produceIn);
        //                 }
        //             }
        //             else
        //             {
        //                 //Phát sinh nhập kho thực tế từ sơ đồ công đoạn, nếu ko có thì chỉ phát sinh mã sản phẩm ban đầu của chỉ thị
        //                 var listProcess = _commonServices.GetListProcess(_dbContext, masterItem.ProductCode);
        //                 if (listProcess.Count == 0)
        //                 {
        //                     listProcess.Add(new MasterProductProcess());
        //                 }
        //
        //                 foreach (var process in listProcess)
        //                 {
        //                     ProduceIn produceIn = new();
        //                     produceIn.WoNo = data.WorkNo;
        //                     produceIn.So = data.ShipNo;
        //                     produceIn.BranchCode = data.BranchCode;
        //                     produceIn.ProductCode = data.ProductCode;
        //                     produceIn.NumOfPlan = data.NumOfPlan;
        //                     produceIn.Quantity = 0;
        //                     produceIn.WoDate = DateTime.Now;
        //                     produceIn.Remaining = produceIn.NumOfPlan - produceIn.Quantity;
        //                     //produceIn.MachineCode = data.MachineCode;
        //                     produceIn.WarehouseCode = data.WarehouseCode;
        //                     produceIn.Classification = "I";
        //                     produceIn.ProcessCode = process.ProcessCode;
        //                     produceIn.NumberProcess = process.NumberProcess;
        //                     produceIn.FactoryCode = _account.FactoryId;
        //                     produceIn.DepartmentCode = _account.DepartmentId;
        //                     produceIn.NumberInput = 0;
        //                     produceIn.FactoryCode = _account.FactoryId;
        //                     produceIn.DepartmentCode = _account.DepartmentId;
        //
        //                     produceIn.AddDateTime = DateTime.Now;
        //                     produceIn.CreateBy = _userName;
        //                     produceIn.UpdVesionNo = 0;
        //
        //                     await _dbContext.ProduceIns.AddAsync(produceIn);
        //                 }
        //
        //                 //else
        //                 //{
        //                 //    ProduceIn produceIn = new();
        //                 //    produceIn.Wono = data.WorkNo;
        //                 //    produceIn.So = data.ShipNo;
        //                 //    produceIn.BranchCode = data.BranchCode;
        //                 //    produceIn.ProductCode = data.ProductCode;
        //                 //    produceIn.ProductName = masterItem.ProductName;
        //                 //    produceIn.NumOfPlan = data.NumOfPlan;
        //                 //    produceIn.Quantity = 0;
        //                 //    produceIn.Wodate = DateTime.Now;
        //                 //    produceIn.Remaining = produceIn.NumOfPlan - produceIn.Quantity;
        //                 //    produceIn.MachineCode = data.MachineCode;
        //                 //    produceIn.WarehouseCode = data.WarehouseCode;
        //                 //    produceIn.Classification = "I";
        //                 //    produceIn.NumberInput = 0;
        //                 //    produceIn.AddDateTime = DateTime.Now;
        //                 //    produceIn.CreateBy = _userName;
        //                 //    produceIn.UpdVesionNo = 0;
        //
        //                 //    await _db.ProduceIns.AddAsync(produceIn);
        //                 //}
        //             }
        //
        //             var listProduceWithdrawal = _dbContext.ProduceWithdrawals
        //                 .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //                 .Where(a => a.Wo.Equals(data.WorkNo) && a.ProductParentCode.Equals(masterItem.ProductCode)).ToList();
        //             if (listProduceWithdrawal != null && listProduceWithdrawal.Count > 0)
        //             {
        //                 foreach (var withdrawal in listProduceWithdrawal)
        //                 {
        //                     withdrawal.NumOfPlan = data.NumOfPlan * withdrawal.UsageRate;
        //                     _dbContext.ProduceWithdrawals.Update(withdrawal);
        //                 }
        //             }
        //             else
        //             {
        //                 var listBom = _commonServices.GetBOM(_dbContext, masterItem.ProductCode);
        //                 if (listBom != null && listBom.Count > 0)
        //                 {
        //                     foreach (var itemBom in listBom)
        //                     {
        //                         var slc = data.NumOfPlan * itemBom.UsageRate;
        //                         var child = _commonServices.GetMasterItemByProductCode(_dbContext, itemBom.ProductChildCode);
        //
        //                         listProduceWithdrawal.Add(new ProduceWithdrawal()
        //                         {
        //                             Wo = data.WorkNo,
        //                             So = data.ShipNo,
        //                             BranchCode = data.BranchCode,
        //                             ProductParentCode = masterItem?.ProductCode,
        //                             ProductCode = child?.ProductCode,
        //                             NumOfPlan = slc,
        //                             UsageRate = itemBom.UsageRate,
        //                             WarehouseCode = child?.WarehouseCode,
        //                             DestinationCode = child?.WithdrawalCode,
        //                             WithdrawalDateTime = data.ReleasedDate.Date,
        //                             FactoryCode = _account.FactoryCode,
        //                             DepartmentCode = _account.DepartmentCode,
        //                             AddDateTime = DateTime.Now,
        //                             CreateBy = _userName,
        //                             UpdVesionNo = 0
        //                         });
        //                     }
        //
        //                     await _dbContext.ProduceWithdrawals.AddRangeAsync(listProduceWithdrawal);
        //                 }
        //             }
        //         }
        //         //Add new
        //         else
        //         {
        //             ProduceInstruction newProduceInstruction = new();
        //
        //             if (data.Type.Equals(InputTypeCode.InPlan))
        //             {
        //                 var produceCommand = await _dbContext.ProduceInstructions
        //                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //                     .FirstOrDefaultAsync(a => !a.So.Equals(data.ShipNo) && a.Wo.Equals(data.WorkNo));
        //                 if (produceCommand != null)
        //                 {
        //                     trans.Rollback();
        //                     //return res.OnException(message: $"Chỉ thị sản xuất {data.WorkNo} đã tồn tại. Vui lòng kiểm tra lại.");
        //                 }
        //
        //                 var item = await _dbContext.ProduceInstructions
        //                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //                     .FirstOrDefaultAsync(a => a.So.Equals(data.ShipNo) && a.Wo.Equals(data.WorkNo) && a.ProductCode.Equals(data.ProductCode));
        //                 if (item != null)
        //                 {
        //                     trans.Rollback();
        //                     //return res.OnException(message: $"Chỉ thị sản xuất {data.WorkNo} cho sản phẩm {data.ProductCode} đã tồn tại. Vui lòng kiểm tra lại.");
        //                 }
        //
        //                 newProduceInstruction.So = data.ShipNo;
        //                 newProduceInstruction.BranchCode = data.BranchCode;
        //                 newProduceInstruction.Wo = data.WorkNo;
        //                 newProduceInstruction.ProductCode = masterItem?.ProductCode;
        //                 newProduceInstruction.NumOfPlan = data.NumOfPlan;
        //                 newProduceInstruction.Quantity = data.Quantity;
        //                 newProduceInstruction.PlanDate = data.PlanDate;
        //                 newProduceInstruction.ReleasedDate = data.ReleasedDate;
        //                 newProduceInstruction.Status = data.Status;
        //                 newProduceInstruction.Qrcode = data.Qrcode;
        //                 newProduceInstruction.Type = data.Type;
        //                 //newProduceInstruction.MachineCode = data.MachineCode;
        //                 newProduceInstruction.WarehouseCode = data.WarehouseCode;
        //                 newProduceInstruction.FactoryCode = _account.FactoryId;
        //                 newProduceInstruction.DepartmentCode = _account.DepartmentId;
        //                 newProduceInstruction.AddDateTime = DateTime.Now;
        //                 newProduceInstruction.CreateBy = _userName;
        //                 newProduceInstruction.UpdVesionNo = 0;
        //
        //                 await _dbContext.ProduceInstructions.AddAsync(newProduceInstruction);
        //
        //                 //Phát sinh nhập kho thực tế từ sơ đồ công đoạn, nếu ko có thì chỉ phát sinh mã sản phẩm ban đầu của chỉ thị
        //                 var lstProcess = _commonServices.GetListProcess(_dbContext, masterItem.ProductCode);
        //                 if (lstProcess.Count == 0)
        //                 {
        //                     lstProcess.Add(new MasterProductProcess());
        //                 }
        //
        //                 foreach (var process in lstProcess)
        //                 {
        //                     ProduceIn produceIn = new();
        //                     produceIn.WoNo = data.WorkNo;
        //                     produceIn.So = data.ShipNo;
        //                     produceIn.BranchCode = data.BranchCode;
        //                     produceIn.ProductCode = masterItem.ProductCode;
        //                     produceIn.NumOfPlan = data.NumOfPlan;
        //                     produceIn.Quantity = 0;
        //                     produceIn.WoDate = DateTime.Now;
        //                     produceIn.Remaining = produceIn.NumOfPlan - produceIn.Quantity;
        //                     // produceIn.MachineCode = data.MachineCode;
        //                     produceIn.WarehouseCode = data.WarehouseCode;
        //                     produceIn.Classification = "I";
        //                     produceIn.ProcessCode = process.ProcessCode;
        //                     produceIn.NumberProcess = process.NumberProcess;
        //                     produceIn.FactoryCode = _account.FactoryId;
        //                     produceIn.DepartmentCode = _account.DepartmentId;
        //
        //                     produceIn.NumberInput = 0;
        //                     produceIn.AddDateTime = DateTime.Now;
        //                     produceIn.CreateBy = _userName;
        //                     produceIn.UpdVesionNo = 0;
        //                     produceIn.FactoryCode = _account.FactoryId;
        //                     produceIn.DepartmentCode = _account.DepartmentId;
        //                     await _dbContext.ProduceIns.AddAsync(produceIn);
        //                 }
        //                 //else
        //                 //{
        //                 //    ProduceIn produceIn = new();
        //                 //    produceIn.Wono = data.WorkNo;
        //                 //    produceIn.So = data.ShipNo;
        //                 //    produceIn.BranchCode = data.BranchCode;
        //                 //    produceIn.ProductCode = masterItem.InternalCode;
        //                 //    produceIn.ProductName = masterItem.ProductName;
        //                 //    produceIn.NumOfPlan = data.NumOfPlan;
        //                 //    produceIn.Quantity = 0;
        //                 //    produceIn.Wodate = DateTime.Now;
        //                 //    produceIn.Remaining = produceIn.NumOfPlan - produceIn.Quantity;
        //                 //    produceIn.Classification = "I";
        //                 //    produceIn.MachineCode = data.MachineCode;
        //                 //    produceIn.WarehouseCode = data.WarehouseCode;
        //
        //                 //    produceIn.NumberInput = 0;
        //                 //    produceIn.AddDateTime = DateTime.Now;
        //                 //    produceIn.CreateBy = _userName;
        //                 //    produceIn.UpdVesionNo = 0;
        //
        //                 //    await _db.ProduceIns.AddAsync(produceIn);
        //                 //}
        //
        //                 //Phát sinh trích rút nguyên liệu
        //                 var resultBOM = _commonServices.GetBOM(_dbContext, masterItem.ProductCode);
        //                 if (resultBOM != null && resultBOM.Count > 0)
        //                 {
        //                     List<ProduceWithdrawal> wdMaterial = new();
        //                     foreach (var itemBom in resultBOM)
        //                     {
        //                         var slc = data.NumOfPlan * itemBom.UsageRate;
        //                         var child = _commonServices.GetMasterItemByProductCode(_dbContext, itemBom.ProductChildCode);
        //
        //                         wdMaterial.Add(new ProduceWithdrawal()
        //                         {
        //                             Wo = data.WorkNo,
        //                             So = data.ShipNo,
        //                             BranchCode = data.BranchCode,
        //                             ProductParentCode = masterItem?.ProductCode,
        //                             ProductCode = child?.ProductCode,
        //                             NumOfPlan = slc,
        //                             UsageRate = itemBom.UsageRate,
        //                             WarehouseCode = child?.WarehouseCode,
        //                             DestinationCode = child?.WithdrawalCode,
        //                             WithdrawalDateTime = data.ReleasedDate.Date,
        //                             FactoryCode = _account.FactoryCode,
        //                             DepartmentCode = _account.DepartmentCode,
        //                             AddDateTime = DateTime.Now,
        //                             CreateBy = _userName,
        //                             UpdVesionNo = 0
        //                         });
        //                     }
        //
        //                     await _dbContext.ProduceWithdrawals.AddRangeAsync(wdMaterial);
        //                 }
        //             }
        //             else
        //             {
        //                 var checkProduceInstruction = await _dbContext.ProduceInstructions
        //                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //                     .FirstOrDefaultAsync(a => a.Wo.Equals(data.WorkNo) && a.ProductCode.Equals(data.ProductCode));
        //                 if (checkProduceInstruction != null)
        //                 {
        //                     trans.Rollback();
        //                     //return res.OnException(message: $"Chỉ thị sản xuất {data.WorkNo} cho sản phẩm {data.ProductCode}. Vui lòng kiểm tra lại.");
        //                 }
        //
        //                 //Tạo chỉ thị mới
        //                 newProduceInstruction.So = data.ShipNo;
        //                 newProduceInstruction.Wo = data.WorkNo;
        //                 newProduceInstruction.ProductCode = data.ProductCode;
        //                 newProduceInstruction.NumOfPlan = data.NumOfPlan;
        //                 newProduceInstruction.Quantity = data.Quantity;
        //                 newProduceInstruction.PlanDate = data.PlanDate;
        //                 newProduceInstruction.ReleasedDate = data.ReleasedDate;
        //                 newProduceInstruction.Status = data.Status;
        //                 newProduceInstruction.Qrcode = data.Qrcode;
        //                 newProduceInstruction.Type = data.Type;
        //                 //newProduceInstruction.MachineCode = data.MachineCode;
        //                 newProduceInstruction.WarehouseCode = data.WarehouseCode;
        //                 newProduceInstruction.FactoryCode = _account.FactoryId;
        //                 newProduceInstruction.DepartmentCode = _account.DepartmentId;
        //
        //                 newProduceInstruction.AddDateTime = DateTime.Now;
        //                 newProduceInstruction.CreateBy = _userName;
        //                 newProduceInstruction.UpdVesionNo = 0;
        //                 newProduceInstruction.FactoryCode = _account.FactoryId;
        //                 newProduceInstruction.DepartmentCode = _account.DepartmentId;
        //                 await _dbContext.ProduceInstructions.AddAsync(newProduceInstruction);
        //
        //                 //Phát sinh nhập kho thực tế từ sơ đồ công đoạn, nếu ko có thì chỉ phát sinh mã sản phẩm ban đầu của chỉ thị
        //                 var lstProcess = _commonServices.GetListProcess(_dbContext, masterItem.ProductCode);
        //                 if (lstProcess.Count == 0)
        //                 {
        //                     lstProcess.Add(new MasterProductProcess());
        //                 }
        //
        //                 foreach (var process in lstProcess)
        //                 {
        //                     ProduceIn produceIn = new();
        //                     produceIn.WoNo = data.WorkNo;
        //                     produceIn.So = data.ShipNo;
        //                     produceIn.BranchCode = data.BranchCode;
        //                     produceIn.ProductCode = data.ProductCode;
        //                     produceIn.NumOfPlan = data.NumOfPlan;
        //                     produceIn.Quantity = 0;
        //                     produceIn.WoDate = DateTime.Now;
        //                     produceIn.Remaining = produceIn.NumOfPlan - produceIn.Quantity;
        //
        //                     //produceIn.MachineCode = data.MachineCode;
        //                     produceIn.WarehouseCode = data.WarehouseCode;
        //                     produceIn.Classification = "E";
        //                     produceIn.ProcessCode = process.ProcessCode;
        //                     produceIn.NumberProcess = process.NumberProcess;
        //                     produceIn.FactoryCode = _account.FactoryId;
        //                     produceIn.DepartmentCode = _account.DepartmentId;
        //                     produceIn.NumberInput = 0;
        //
        //                     produceIn.AddDateTime = DateTime.Now;
        //                     produceIn.CreateBy = _userName;
        //                     produceIn.UpdVesionNo = 0;
        //                     produceIn.FactoryCode = _account.FactoryId;
        //                     produceIn.DepartmentCode = _account.DepartmentId;
        //                     await _dbContext.ProduceIns.AddAsync(produceIn);
        //                 }
        //
        //                 //else
        //                 //{
        //                 //    ProduceIn produceIn = new();
        //                 //    produceIn.Wono = data.WorkNo;
        //                 //    produceIn.So = data.ShipNo;
        //                 //    produceIn.BranchCode = data.BranchCode;
        //                 //    produceIn.ProductCode = data.ProductCode;
        //                 //    produceIn.ProductName = masterItem.ProductName;
        //                 //    produceIn.NumOfPlan = data.NumOfPlan;
        //                 //    produceIn.Quantity = 0;
        //                 //    produceIn.Wodate = DateTime.Now;
        //                 //    produceIn.Remaining = produceIn.NumOfPlan - produceIn.Quantity;
        //                 //    produceIn.Classification = "E";
        //                 //    produceIn.MachineCode = data.MachineCode;
        //                 //    produceIn.WarehouseCode = data.WarehouseCode;
        //
        //                 //    produceIn.AddDateTime = DateTime.Now;
        //                 //    produceIn.CreateBy = _userName;
        //                 //    produceIn.UpdVesionNo = 0;
        //
        //                 //    await _db.ProduceIns.AddAsync(produceIn);
        //                 //}
        //
        //                 var resultBOM = _commonServices.GetBOM(_dbContext, masterItem.ProductCode);
        //                 if (resultBOM != null && resultBOM.Count > 0)
        //                 {
        //                     List<ProduceWithdrawal> wdMaterial = new();
        //                     foreach (var itemBom in resultBOM)
        //                     {
        //                         var slc = data.NumOfPlan * itemBom.UsageRate;
        //                         var child = _commonServices.GetMasterItemByProductCode(_dbContext, itemBom.ProductChildCode);
        //
        //                         wdMaterial.Add(new ProduceWithdrawal()
        //                         {
        //                             Wo = data.WorkNo,
        //                             So = data.ShipNo,
        //                             BranchCode = data.BranchCode,
        //                             ProductParentCode = masterItem?.ProductCode,
        //                             ProductCode = child?.ProductCode,
        //                             NumOfPlan = slc,
        //                             UsageRate = itemBom.UsageRate,
        //                             WarehouseCode = child?.WarehouseCode,
        //                             DestinationCode = child?.WithdrawalCode,
        //                             WithdrawalDateTime = data.ReleasedDate.Date,
        //                             FactoryCode = _account.FactoryCode,
        //                             DepartmentCode = _account.DepartmentCode,
        //                             AddDateTime = DateTime.Now,
        //                             CreateBy = _userName,
        //                             UpdVesionNo = 0
        //                         });
        //                     }
        //
        //                     await _dbContext.ProduceWithdrawals.AddRangeAsync(wdMaterial);
        //                 }
        //             }
        //         }
        //
        //         await _dbContext.SaveChangesAsync();
        //
        //         trans.Commit();
        //         return data.Id;
        //     }
        // }
        //
        // /// <summary>
        // /// delete item
        // /// </summary>
        // /// <param name="id"></param>
        // /// <returns></returns>
        // public async Task Delete(int itemid)
        // {
        //     var issue = await _dbContext.ProduceInstructions.FirstOrDefaultAsync(a => a.Id == itemid);
        //     if (issue != null)
        //     {
        //         var input = await _dbContext.ProduceIns
        //             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //             .Where(a => a.WoNo.Equals(issue.Wo)).ToListAsync();
        //         if (input is { Count: > 0 })
        //         {
        //             if (input.Sum(a => a.Quantity) > 0)
        //             {
        //                 //return res.OnException(responseCode: 409, message: "Chỉ thị đã được nhập kho thực tế sản xuất.");
        //             }
        //
        //             _dbContext.ProduceIns.RemoveRange(input);
        //             var stockWithdrawalsList = new List<StockWithdrawal>();
        //             foreach (var produceIn in input)
        //             {
        //                 var stockWithdrawal = await _dbContext.StockWithdrawals.FindAsync(produceIn.Id);
        //                 if (stockWithdrawal != null)
        //                 {
        //                     stockWithdrawalsList.Add(stockWithdrawal);
        //                 }
        //             }
        //
        //             _dbContext.StockWithdrawals.RemoveRange(stockWithdrawalsList);
        //         }
        //
        //         var listWithdrawalDetail = await _dbContext.StockWithdrawals
        //             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //             .Where(w => w.Wo == issue.Wo).ToListAsync();
        //         if (listWithdrawalDetail is { Count: > 0 })
        //         {
        //             if (listWithdrawalDetail.Sum(l => l.Quantity) > 0)
        //             {
        //                 //return res.OnException(responseCode: 409, message: "Chỉ thị đã được nhập thực tế trích rút.");
        //             }
        //
        //             _dbContext.StockWithdrawals.RemoveRange(listWithdrawalDetail);
        //         }
        //
        //         var listWithdrawal = await _dbContext.ProduceWithdrawals
        //             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //             .Where(w => w.Wo == issue.Wo).ToListAsync();
        //         if (listWithdrawal is { Count: > 0 })
        //         {
        //             foreach (var withdrawal in listWithdrawal)
        //             {
        //                 var listTransferProduce = await _dbContext.ProduceTransfers
        //                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //                     .Where(t => t.ProductCode.Contains(withdrawal.ProductCode) && t.Wo.Contains(withdrawal.Wo) &&
        //                                 t.StockOutType.Contains(ProductStockOutType.ProduceInstruction))
        //                     .ToListAsync();
        //
        //                 if (listTransferProduce.Any(t => t.Quantity > 0))
        //                 {
        //                     //return res.OnException(responseCode: 409, message: "Không thể xóa vì số lượng thực tế đã được ghi nhận.");
        //                 }
        //
        //                 foreach (var transferProduce in listTransferProduce)
        //                 {
        //                     if (withdrawal.UsageRate * issue.NumOfPlan < transferProduce.Quantity)
        //                     {
        //                         transferProduce.NumOfPlan -= withdrawal.UsageRate * issue.NumOfPlan;
        //                         transferProduce.Quantity -= withdrawal.UsageRate * issue.NumOfPlan;
        //                         _dbContext.Entry(transferProduce).State = EntityState.Modified;
        //                     }
        //                     else
        //                     {
        //                         _dbContext.ProduceTransfers.Remove(transferProduce);
        //                     }
        //                 }
        //
        //                 var listTransferDate = await _dbContext.ProduceTransfers
        //                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
        //                     .Where(t => t.ProductCode == withdrawal.ProductCode && t.StockOutType == ProductStockOutType.Date && t.TransferDate == withdrawal.WithdrawalDateTime)
        //                     .ToListAsync();
        //                 foreach (var transferDate in listTransferDate)
        //                 {
        //                     if (withdrawal.UsageRate * issue.NumOfPlan < transferDate.Quantity)
        //                     {
        //                         transferDate.NumOfPlan -= withdrawal.UsageRate * issue.NumOfPlan;
        //                         transferDate.Quantity -= withdrawal.UsageRate * issue.NumOfPlan;
        //                         _dbContext.Entry(transferDate).State = EntityState.Modified;
        //                     }
        //                     else
        //                     {
        //                         _dbContext.ProduceTransfers.Remove(transferDate);
        //                     }
        //                 }
        //             }
        //
        //             _dbContext.ProduceWithdrawals.RemoveRange(listWithdrawal);
        //         }
        //
        //         _dbContext.ProduceInstructions.Remove(issue);
        //         await _dbContext.SaveChangesAsync();
        //     }
        // }
        //
        // public async Task<bool> UploadData(string base64String)
        // {
        //     string errorList = "";
        //
        //     string factoryCode;
        //     string departmentCode;
        //     byte[] buffer = Convert.FromBase64String(base64String);
        //     using (MemoryStream newStream = new MemoryStream(buffer))
        //     {
        //         using ExcelPackage excelPackage = new ExcelPackage(newStream);
        //         ExcelWorksheet excelWorksheet;
        //         excelWorksheet = excelPackage.Workbook.Worksheets[0];
        //
        //         factoryCode = (string)excelWorksheet.Cells["B1"].Value;
        //         if (_account.UserGroupCode.ToUpper() != WebApp.GROUP_ADMIN.ToUpper() && factoryCode != _account.FactoryCode)
        //         {
        //             errorList += $"Tài khoản không thuộc nhà máy {factoryCode}{Environment.NewLine}";
        //         }
        //
        //         departmentCode = (string)excelWorksheet.Cells["B2"].Value;
        //         if (_account.UserGroupCode.ToUpper() != WebApp.GROUP_ADMIN.ToUpper() && departmentCode != _account.DepartmentCode)
        //         {
        //             errorList += $"Tài khoản không thuộc bộ phận {departmentCode}{Environment.NewLine}";
        //         }
        //
        //         if (errorList != "")
        //         {
        //             //return res.OnException(message: "Phát sinh lỗi khi upload data. Vui lòng kiểm tra lại file log!", data: errorList);
        //         }
        //     }
        //
        //     var rowHeaderIndex = 3;
        //     var columnMaps = new ColumnMapDto();
        //     columnMaps.AddColumn(header: "Mã đơn hàng", name: "ShipNo", allowNull: false, dataType: EnumList.DataType.String);
        //     columnMaps.AddColumn(header: "Mã nhánh SO", name: "BranchCode", allowNull: true, dataType: EnumList.DataType.String);
        //     columnMaps.AddColumn(header: "WO/PO", name: "WorkNo", allowNull: true, dataType: EnumList.DataType.String);
        //     columnMaps.AddColumn(header: "Mã sản phẩm", name: "ProductCode", allowNull: false, dataType: EnumList.DataType.String);
        //     columnMaps.AddColumn(header: "Số lượng kế hoạch", name: "NumOfPlan", allowNull: false, dataType: EnumList.DataType.Interger);
        //     columnMaps.AddColumn(header: "Ngày dự định", name: "PlanDate", allowNull: true, dataType: EnumList.DataType.Date);
        //     columnMaps.AddColumn(header: "Ngày phát hành", name: "ReleasedDate", allowNull: true, dataType: EnumList.DataType.Date);
        //     columnMaps.AddColumn(header: "Trung tâm công việc", name: "WarehouseCode", allowNull: false, dataType: EnumList.DataType.String);
        //     //columnMaps.Add(columnHeader: "Máy sản xuất", columnName: "MachineCode");
        //     columnMaps.AddColumn(header: "Trạng thái", name: "StatusStr", allowNull: true, dataType: EnumList.DataType.String);
        //     //columnMaps.Add(columnHeader: "Loại", columnName: "Type", allowNull: false);
        //
        //     var excelResponse = ExcelHelper.GetDataFromExcel(base64String, WebApp.SYSTEM_CULTURE_INFO, columnMaps, headerRowIndex: rowHeaderIndex);
        //     errorList += excelResponse.ErrorContent;
        //     var listData = JsonConvert.DeserializeObject<List<ProduceInstructionUpsertModel>>(JsonConvert.SerializeObject(excelResponse.ListData));
        //
        //     List<string> listWorkCenterCode = new();
        //     List<string> listLocationCode = new();
        //
        //     List<string> listWorkNoDuplicate = new();
        //     List<string> listShipNoDuplicate = new();
        //     List<string> listProductNoDuplicate = new();
        //     List<string> listProductBomNoDuplicate = new();
        //     List<string> listProductNot = new();
        //     List<string> listParentBom = new();
        //     List<string> listParentbyChilBom = new();
        //
        //     List<ProduceInstruction> listNewProduceInstruction = new();
        //     List<ProduceIn> listNewProduceIn = new();
        //     List<List<ProduceWithdrawal>> listNewProduceWithdrawal = new();
        //     List<ProduceInstruction> list = new();
        //     List<MasterItem> listsp = new();
        //     List<MasterWorkCenter> listWC = new();
        //     List<MasterBom> listBom = new();
        //     List<MasterProductProcess> listProcess = new();
        //     List<SaleOrder> listSaleOrder = new();
        //     DateTime? currentDate = DateTime.Today;
        //
        //     list = await _dbContext.ProduceInstructions.Where(s => s.FactoryCode == factoryCode && s.DepartmentCode == departmentCode).ToListAsync();
        //     listSaleOrder = await _dbContext.SaleOrders.Where(s => s.FactoryCode == factoryCode && s.DepartmentCode == departmentCode).ToListAsync();
        //
        //     listWC = await _dbContext.MasterWorkCenters.Where(s => s.FactoryCode == factoryCode && s.DepartmentCode == departmentCode).ToListAsync();
        //     listsp = await _dbContext.MasterItems.Where(s => s.FactoryCode == factoryCode && s.DepartmentCode == departmentCode).ToListAsync();
        //     listBom = await _dbContext.MasterBoms.Where(s => s.FactoryCode == factoryCode && s.DepartmentCode == departmentCode).ToListAsync();
        //     listProcess = _dbContext.MasterProductProcesses.Where(s => s.FactoryCode == factoryCode && s.DepartmentCode == departmentCode).OrderBy(p => p.NumberProcess)
        //         .GroupBy(p => p.ProcessCode)
        //         .Select(g => g.First()).ToList();
        //
        //
        //     var rowIndex = rowHeaderIndex;
        //     foreach (var data in listData)
        //     {
        //         ProduceInstruction newProduceInstruction = new();
        //         rowIndex++;
        //         string errorItem = "";
        //         SaleOrder checkBom = new();
        //
        //         //Kiểm tra trùng trong file upload
        //         //var checkDuplicate = listData.Count(item => item.WorkNo == data.WorkNo && item.ShipNo == data.ShipNo);
        //         //if (checkDuplicate >= 2 && !listWorkNoDuplicate.Contains(data.WorkNo) && !listShipNoDuplicate.Contains(data.ShipNo))
        //         //{
        //         //    errorItem += $"Có {checkDuplicate} Chỉ thị sản xuất '{data.WorkNo}' bị trùng trong file upload! ";
        //         //    listWorkNoDuplicate.Add(data.WorkNo);
        //         //    listShipNoDuplicate.Add(data.ShipNo);
        //         //}
        //         var checkDuplicateProduct = listData.Count(item => (item.WorkNo == data.WorkNo && item.ShipNo == data.ShipNo) && item.ProductCode == data.ProductCode);
        //         if (checkDuplicateProduct >= 2 && !listShipNoDuplicate.Contains(data.ProductCode))
        //         {
        //             errorItem += $"Có {checkDuplicateProduct} Chỉ thị sản xuất '{data.WorkNo}' cho sản phẩm '{data.ProductCode}' bị trùng trong file upload! ";
        //             listProductNoDuplicate.Add(data.ProductCode);
        //         }
        //
        //         var listProductCode = listsp.Where(a => a.CustomerProductCode.ToUpper() == data.ProductCode.ToUpper()).FirstOrDefault();
        //         if (listProductCode == null)
        //         {
        //             errorItem += $"Mã sản phẩm '{data.ProductCode}' không tồn tại. Vui lòng kiểm tra lại file upload! ";
        //             listProductNot.Add(data.ProductCode);
        //         }
        //         else
        //         {
        //             //listParentBom = listBom.Where(a => a.ProductParentCode == listInternalCode.InternalCode).Select(b => b.ProductParentCode).ToList();
        //             listParentBom = listBom.Where(a => a.ProductChildCode == listProductCode.ProductCode || a.ProductParentCode == listProductCode.ProductCode)
        //                 .Select(b => b.ProductParentCode).ToList();
        //
        //             listParentbyChilBom = listBom.Where(a => listParentBom.Contains(a.ProductChildCode)).Select(a => a.ProductParentCode).ToList();
        //
        //             checkBom = listSaleOrder.Where(a => (listParentBom.Contains(a.ProductCode) || listParentbyChilBom.Contains(a.ProductCode)) && a.SoNo == data.ShipNo)
        //                 .FirstOrDefault();
        //         }
        //         //var listParentBom = listBom.Where(a => a.ProductChildCode == listInternalCode.InternalCode).Select(b => b.ProductParentCode).ToList();
        //         //var listParentbyChilBom = listBom.Where(a => listParentBom.Contains(a.ProductChildCode)).Select(a => a.ProductParentCode).ToList();
        //         //var checkBom = listSaleOrder.Where(a => (listParentBom.Contains(a.InternalCode) || listParentbyChilBom.Contains(a.InternalCode)) && a.Pono == data.ShipNo).FirstOrDefault();
        //
        //         if (checkBom == null)
        //         {
        //             errorItem += $"Mã sản phẩm '{data.ProductCode}' không thuộc BOM của mã đơn hàng '{data.ShipNo}'. Vui lòng kiểm tra lại file upload! ";
        //             listProductBomNoDuplicate.Add(data.ProductCode);
        //         }
        //
        //         if (data.Type == "")
        //         {
        //             errorItem += $"Loại không được để trống!";
        //         }
        //
        //         if (data.StatusStr == "")
        //         {
        //             errorItem += $"Loại không được để trống!";
        //         }
        //
        //         //string[] type = data.Type.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);
        //         //data.Type = type[0];
        //         if (data.StatusStr != string.Empty && data.StatusStr != null)
        //         {
        //             var statusType = ProduceInstructionTypeDictionary.FirstOrDefault(x => x.Value == data.StatusStr).Key;
        //             //data.Status = statusType != null ? Convert.ToInt32(statusType) : 0;
        //             data.Status = statusType;
        //         }
        //         //string[] status = data.StatusStr.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);
        //         //data.StatusStr = status[0];
        //
        //         var masterItem = listsp.FirstOrDefault(a => a.CustomerProductCode == data.ProductCode);
        //
        //         //if (data.Type.Equals(InputTypeCode.InPlan))
        //         //{
        //         var produceCommand = list.FirstOrDefault(a => !a.So.Equals(data.ShipNo) && a.Wo.Equals(data.WorkNo));
        //         if (produceCommand != null)
        //         {
        //             //trans.Rollback();
        //             errorItem += $"Chỉ thị sản xuất {data.WorkNo} đã tồn tại. Vui lòng kiểm tra lại.";
        //         }
        //
        //         var item = list.FirstOrDefault(a => a.So.Equals(data.ShipNo) && a.Wo.Equals(data.WorkNo) && a.ProductCode.Equals(data.ProductCode));
        //         if (item != null)
        //         {
        //             //trans.Rollback();
        //             errorItem += $"Chỉ thị sản xuất {data.WorkNo} cho sản phẩm {data.ProductCode} đã tồn tại. Vui lòng kiểm tra lại.";
        //         }
        //
        //         var whName = listWC.FirstOrDefault(a => a.WorkCode == data.WarehouseCode);
        //         if (whName == null)
        //         {
        //             errorItem += $"Trung tâm công việc {data.WarehouseCode} không tồn tại. Vui lòng kiểm tra lại file upload.";
        //         }
        //
        //         if (errorItem != "")
        //         {
        //             errorList += $"Dòng thứ {rowIndex}: {errorItem}{Environment.NewLine}";
        //         }
        //
        //         if (errorList != "")
        //         {
        //             continue;
        //         }
        //
        //         newProduceInstruction.So = data.ShipNo;
        //         newProduceInstruction.BranchCode = data.BranchCode;
        //         newProduceInstruction.Wo = data.WorkNo;
        //         newProduceInstruction.ProductCode = masterItem?.ProductCode;
        //         newProduceInstruction.NumOfPlan = data.NumOfPlan;
        //         newProduceInstruction.Quantity = data.Quantity;
        //         newProduceInstruction.PlanDate = data.PlanDate;
        //         newProduceInstruction.ReleasedDate = data.ReleasedDate;
        //         newProduceInstruction.Status = data.Status;
        //         newProduceInstruction.Qrcode = data.Qrcode;
        //         newProduceInstruction.Type = InputTypeCode.InPlan;
        //         //newProduceInstruction.MachineCode = data.MachineCode;
        //         newProduceInstruction.WarehouseCode = data.WarehouseCode;
        //         newProduceInstruction.FactoryCode = factoryCode;
        //         newProduceInstruction.DepartmentCode = departmentCode;
        //
        //         newProduceInstruction.AddDateTime = DateTime.Now;
        //         newProduceInstruction.CreateBy = _userName;
        //         newProduceInstruction.UpdVesionNo = 0;
        //         listNewProduceInstruction.Add(newProduceInstruction);
        //         var lstProcess = listProcess.Where(a => a.ProductCode == masterItem.ProductCode).ToList();
        //         if (lstProcess != null && lstProcess.Count > 0)
        //         {
        //             foreach (var pcs in lstProcess)
        //             {
        //                 //Nhập kho thực tế
        //                 ProduceIn produceIn = new();
        //                 produceIn.WoNo = data.WorkNo;
        //                 produceIn.So = data.ShipNo;
        //                 produceIn.BranchCode = data.BranchCode;
        //                 produceIn.ProductCode = masterItem.ProductCode;
        //                 produceIn.NumOfPlan = data.NumOfPlan;
        //                 produceIn.Quantity = 0;
        //                 produceIn.WoDate = DateTime.Today;
        //                 produceIn.Remaining = produceIn.NumOfPlan - produceIn.Quantity;
        //                 //produceIn.MachineCode = data.MachineCode;
        //                 produceIn.WarehouseCode = data.WarehouseCode;
        //                 produceIn.Classification = "I";
        //                 produceIn.ProcessCode = pcs.ProcessCode;
        //                 produceIn.NumberProcess = pcs.NumberProcess;
        //                 produceIn.FactoryCode = factoryCode;
        //                 ;
        //                 produceIn.DepartmentCode = departmentCode;
        //
        //                 produceIn.NumberInput = 0;
        //                 produceIn.AddDateTime = DateTime.Now;
        //                 produceIn.CreateBy = _userName;
        //                 produceIn.UpdVesionNo = 0;
        //                 listNewProduceIn.Add(produceIn);
        //             }
        //         }
        //         else
        //         {
        //             ProduceIn produceIn = new();
        //             produceIn.WoNo = data.WorkNo;
        //             produceIn.So = data.ShipNo;
        //             produceIn.BranchCode = data.BranchCode;
        //             produceIn.ProductCode = masterItem.ProductCode;
        //             produceIn.NumOfPlan = data.NumOfPlan;
        //             produceIn.Quantity = 0;
        //             produceIn.WoDate = DateTime.Now;
        //             produceIn.Remaining = produceIn.NumOfPlan - produceIn.Quantity;
        //             produceIn.Classification = "I";
        //             //produceIn.MachineCode = data.MachineCode;
        //             produceIn.WarehouseCode = data.WarehouseCode;
        //             produceIn.FactoryCode = factoryCode;
        //             ;
        //             produceIn.DepartmentCode = departmentCode;
        //
        //             produceIn.NumberInput = 0;
        //             produceIn.AddDateTime = DateTime.Now;
        //             produceIn.CreateBy = _userName;
        //             produceIn.UpdVesionNo = 0;
        //             listNewProduceIn.Add(produceIn);
        //         }
        //
        //         var resultBOM = listBom.Where(a => a.ProductParentCode == masterItem.ProductCode && (a.StartDate <= currentDate && a.EndDate >= currentDate)).ToList();
        //         if (resultBOM != null && resultBOM.Count > 0)
        //         {
        //             List<ProduceWithdrawal> wdMaterial = new();
        //             foreach (var itemBom in resultBOM)
        //             {
        //                 var slc = data.NumOfPlan * itemBom.UsageRate;
        //                 var child = listsp.FirstOrDefault(a => a.ProductCode == itemBom.ProductChildCode);
        //                 if (child == null)
        //                 {
        //                     errorItem += $"Trung tâm công việc {data.WarehouseCode} không tồn tại. Vui lòng kiểm tra lại file upload.";
        //                 }
        //
        //                 if (errorItem != "")
        //                 {
        //                     errorList += $"Dòng thứ {rowIndex}: {errorItem}{Environment.NewLine}";
        //                 }
        //
        //                 if (errorList != "")
        //                 {
        //                     continue;
        //                 }
        //
        //                 wdMaterial.Add(new ProduceWithdrawal()
        //                 {
        //                     Wo = data.WorkNo,
        //                     So = data.ShipNo,
        //                     BranchCode = data.BranchCode,
        //                     ProductParentCode = masterItem?.ProductCode,
        //                     ProductCode = child?.ProductCode,
        //                     NumOfPlan = slc,
        //                     UsageRate = itemBom.UsageRate,
        //                     WarehouseCode = child?.WarehouseCode,
        //                     DestinationCode = child?.WithdrawalCode,
        //                     WithdrawalDateTime = data.ReleasedDate.Date,
        //                     FactoryCode = factoryCode,
        //                     DepartmentCode = departmentCode,
        //                     AddDateTime = DateTime.Now,
        //                     CreateBy = _userName,
        //                     UpdVesionNo = 0,
        //                 });
        //             }
        //
        //             listNewProduceWithdrawal.Add(wdMaterial);
        //         }
        //     }
        //
        //     if (errorList == "")
        //     {
        //         try
        //         {
        //             List<ProduceWithdrawal> flattenedList = listNewProduceWithdrawal.SelectMany(list => list).ToList();
        //             await _dbContext.ProduceInstructions.AddRangeAsync(listNewProduceInstruction);
        //             await _dbContext.ProduceIns.AddRangeAsync(listNewProduceIn);
        //             await _dbContext.ProduceWithdrawals.AddRangeAsync(flattenedList);
        //             await _dbContext.SaveChangesAsync();
        //         }
        //         catch (Exception ex)
        //         {
        //             errorList += $"Phát sinh lỗi khi lưu dữ liệu. Message Exception: {ex.Message}, Inner Exception: {ex.InnerException}{Environment.NewLine}";
        //         }
        //     }
        //
        //     if (errorList != "")
        //     {
        //         //return res.OnException(message: "Phát sinh lỗi khi upload data. Vui lòng kiểm tra lại file log!", data: errorList);
        //     }
        //
        //     return true;
        // }

        public async Task<string> DownloadTemplate()
        {
            byte[] excelBytes;
            var templateFile = new FileInfo(templateFilePath);
            using (var templatePackage = new ExcelPackage(templateFile))
            {
                ExcelWorksheet worksheet = templatePackage.Workbook.Worksheets[0];

                worksheet.Cells["B1"].Value = _account.FactoryId;
                worksheet.Cells["B2"].Value = _account.DepartmentId;

                excelBytes = templatePackage.GetAsByteArray();
            }

            string base64String = Convert.ToBase64String(excelBytes);
            return base64String;
        }


        public async Task<string> ExportData(List<ProduceInstructionSearchModel> data)
        {
            byte[] excelBytes;
            List<ProduceInstruction> listdata;
            if (data.Count == 0)
            {
                listdata = await _dbContext.ProduceInstructions.Where(x => x.Status != ProduceInstructionType.Completed)
                    .Include(produceInstruction => produceInstruction.SaleOrder)
                    .Include(produceInstruction => produceInstruction.Product)
                    .ToListAsync();
            }
            else
            {
                listdata = await _dbContext.ProduceInstructions
                    .Where(s => data.Select(d => d.Id).Contains(s.Id))
                    .Include(produceInstruction => produceInstruction.SaleOrder)
                    .Include(produceInstruction => produceInstruction.Product)
                    .ToListAsync();
            }

            string templateData = FilePath.ProduceInstruction_TemplateExport;
            // Load the template file using ExcelPackage
            var templateFile = new FileInfo(templateData);
            using (var templatePackage = new ExcelPackage(templateFile))
            {
                // Get the first worksheet of the template
                ExcelWorksheet worksheet = templatePackage.Workbook.Worksheets[0];

                int rowIndex = 4;
                foreach (var item in listdata)
                {
                    //var produceCommand = listProduceInstruction.Where(a => a.So == item.ShipNo && a.Wo == item.WorkNo && a.ProductCode == item.ProductCode).FirstOrDefault();
                    //produceCommand.Status = ProduceInstructionType.Issued;
                    //listUpdate.Add(produceCommand);

                    worksheet.Cells[rowIndex, 1].Value = item.SaleOrder.SoNo;
                    worksheet.Cells[rowIndex, 2].Value = item.SaleOrder.BranchCode;
                    // worksheet.Cells[rowIndex, 3].Value = item.Wo;
                    worksheet.Cells[rowIndex, 4].Value = item.Product.ProductCode;
                    worksheet.Cells[rowIndex, 5].Value = item.QuantityPlan;
                    worksheet.Cells[rowIndex, 6].Value = item.PlanDate;
                    worksheet.Cells[rowIndex, 7].Value = item.ReleasedDate;
                    // worksheet.Cells[rowIndex, 8].Value = item.WarehouseDefault.;
                    //worksheet.Cells[rowIndex, 9].Value = item.MachineCode;
                    worksheet.Cells[rowIndex, 9].Value = _commonServices.GetDictionaryValue(ProduceInstructionTypeDictionary, item.Status);
                    //worksheet.Cells[rowIndex, 10].Value = item.Type;

                    rowIndex++;
                }

                excelBytes = templatePackage.GetAsByteArray();
            }
            //_dbContext.ProduceInstructions.UpdateRange(listUpdate);
            //await _dbContext.SaveChangesAsync();

            string base64String = Convert.ToBase64String(excelBytes);
            return base64String;
        }

        public async Task<string> PrintData(string wo)
        {
            string templatePrintData = FilePath.ProduceInstruction_TemplatePrint;
            byte[] excelBytes;
            var listUpdate = new List<ProduceInstruction>();
            var data = await _dbContext.ProduceInstructions.Where(a => a.WoNo == wo)
                .Include(produceInstruction => produceInstruction.SaleOrder).ToListAsync();
            var productDic = await _dbContext.MasterItems
                .Where(a => data.Select(d => d.Product.ProductCode).Contains(a.ProductCode))
                .ToDictionaryAsync(a => a.ProductCode, a => a.ProductName);

            var produceCommand = data.FirstOrDefault();
            if (produceCommand == null)
            {
                return string.Empty; // No data to print
            }

            var factory = await _dbContext.MasterFactories.FirstOrDefaultAsync(a => a.FactoryCode == _account.FactoryCode);
            // Load the template file using ExcelPackage
            var templateFile = new FileInfo(templatePrintData);
            using (var templatePackage = new ExcelPackage(templateFile))
            {
                // Get the first worksheet of the template
                ExcelWorksheet worksheet = templatePackage.Workbook.Worksheets[0];
                worksheet.Cells["A1"].Value = factory?.FactoryName;
                worksheet.Cells["B2"].Value = factory?.Address;

                worksheet.Cells["B4"].Value = produceCommand?.SaleOrder.SoNo;
                worksheet.Cells["B5"].Value = produceCommand?.SaleOrder.BranchCode;
                // worksheet.Cells["E4"].Value = produceCommand?.SaleOrder.Wo;
                worksheet.Cells["E5"].Value = produceCommand?.ReleasedDate;

                int StartRowIndex = 8; // Dòng đầu tiên của bảng giá trị
                int EndRowIndex = 17; // Dòng cuối dùng của bảng giá trị
                int numNewRows = data.Count - (EndRowIndex - StartRowIndex);

                //Insert các dòng còn thiếu
                ExcelRange sourceRange = worksheet.Cells[$"A{StartRowIndex}:G{StartRowIndex}"];
                for (int i = 0; i < numNewRows; i++)
                {
                    worksheet.InsertRow(EndRowIndex, 1);
                    worksheet.Row(EndRowIndex).Height = worksheet.Row(EndRowIndex - 1).Height;
                }

                int rowIndex = 8;
                int index = 1;
                foreach (var item in data)
                {
                    if (item.Status == ProduceInstructionType.NotIssue)
                    {
                        item.Status = ProduceInstructionType.Issued;
                    }
                    else if (item.Status == ProduceInstructionType.Issued)
                    {
                        item.Status = ProduceInstructionType.Reissue;
                    }

                    item.PrintCount = (item.PrintCount ?? 0) + 1;
                    listUpdate.Add(item);
                    worksheet.Cells[rowIndex, 1].Value = index;
                    worksheet.Cells[rowIndex, 2].Value = item.Product.ProductCode;
                    worksheet.Cells[rowIndex, 3].Value = productDic.GetValueOrDefault(item.Product.ProductCode, "");
                    worksheet.Cells[rowIndex, 4].Value = _commonServices.GetMasterItemByProductCode(_dbContext, item.Product.ProductCode).Unit;
                    worksheet.Cells[rowIndex, 5].Value = item.QuantityPlan;


                    rowIndex++;
                    index++;
                }

                excelBytes = templatePackage.GetAsByteArray();
            }

            _dbContext.ProduceInstructions.UpdateRange(listUpdate);
            await _dbContext.SaveChangesAsync();
            string base64String = Convert.ToBase64String(excelBytes);
            return base64String;
        }

        #endregion
    }
}