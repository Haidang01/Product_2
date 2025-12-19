using HD_ExcelHelper;
using HD_Helpers.Models;
using HD_QRCodeHelper;
using Libs.Constants;
using Libs.Models.MasterItem;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Concurrent;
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

namespace WebAPI.Services
{
    public class ServerPublicService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly string tableName = SCREENS.PurchaseIn;
        private readonly string tableNameProduceIn = SCREENS.ProduceIn;
        public ServerPublicService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> Upsert(ExpandoObject data)
        {
            try
            {
                await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
                await connection.OpenAsync();
                await using var transaction = connection.BeginTransaction();
                var errorList = string.Empty;

                HD_CoreHelperUpsert_New.ValidateUpsert(connection, transaction, tableName, data, "Mã nhập kho", out Dictionary<string, object> dictResults, "Minh");
                if (dictResults != null)
                {
                    //Upsert bảng chính
                    dictResults.TryGetValue(tableName, out object value);
                    var purchaseIn = HD_CoreHelperUpsert_New.ConvertObjectToDictionary(value);
                    purchaseIn.TryGetValue("Status", out var purchaseInStatus);
                    bool saveStockReport = purchaseInStatus?.ToString() != PurchasingStatus.NhapTruocQA;
                    HD_CoreHelperUpsert_New.UpsertData(connection, transaction, tableName, purchaseIn, "Minh", saveStockReport: saveStockReport, stockInOutType: "In");

                    //Upsert bảng mapping
                    dictResults.TryGetValue(DefaultKeyDictionary.MappingTable, out object valueMapping);
                    var mappingData = HD_CoreHelperUpsert_New.ConvertObjectToDictionary(valueMapping);
                    bool isUpdate = purchaseIn.TryGetValue("id", out object Id) && !string.IsNullOrEmpty(Id?.ToString()) && int.Parse(Id.ToString()) > 0;
                    HD_CoreHelperUpsert_New.UpsertMappingData(connection, transaction, tableName, mappingData, "Minh", isUpdate);
                }

                //switch (expandoDict["Classification"])
                //{
                //    case InputTypeCode.InPlan:
                //        expandoDict.TryGetValue("Status", out var purchaseInStatus);
                //        bool saveStockReport = purchaseInStatus?.ToString() != PurchasingStatus.NhapTruocQA;

                //        HD_CoreHelper.UpsertDataDetail(connection, transaction, tableName, data, "Minh", stockInOutType: "In", saveStockReport: saveStockReport);
                //        break;
                //    case InputTypeCode.OutPlan:
                //        HD_CoreHelper.UpsertData(connection, transaction, tableName, data, "Minh");
                //        HD_CoreHelper.StockUpsertInventory(connection, "StockReportInventory", expandoDict, "In", transaction, "Minh");
                //        break;
                //}

                await transaction.CommitAsync();
                return 1;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<int> Upsert1(ExpandoObject data)
        {
            try
            {
                await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
                await connection.OpenAsync();
                await using var transaction = connection.BeginTransaction();
                var errorList = string.Empty;

                var expandoDict = new Dictionary<string, object>(data, StringComparer.OrdinalIgnoreCase);
                expandoDict.TryGetValue("Quantity", out object qty);
                qty = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(qty.ToString()) ? 0 : qty);
                expandoDict.TryGetValue("QuantityNg", out object qtyNg);
                qtyNg = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(qtyNg.ToString()) ? 0 : qtyNg);
                decimal qtyOK = decimal.Parse(qty.ToString()) - decimal.Parse(qtyNg.ToString());

                expandoDict.TryGetValue("Status", out object objectStatus);
                bool saveStockReport = objectStatus?.ToString() != ProduceInStatus.NhapTruocQA;


                //if (expandoDict["Classification"].Equals(InputTypeCode.InPlan) || expandoDict["Classification"].Equals(InputTypeCode.OutPlan) && !string.IsNullOrEmpty(expandoDict["ProcessCode"]?.ToString()))
                //{
                HD_CoreHelper.ValidateUpsert(connection, transaction, tableNameProduceIn, data, "Mã nhập");
                HD_CoreHelper.UpsertData(connection, transaction, tableNameProduceIn, data, "Minh", saveStockReport: saveStockReport, stockInOutType: StockType.ProduceIn);

                expandoDict.TryGetValue("ProcessCode", out object processCode);
                var condition = $"[WoNo]=N'{expandoDict["WoNo"]}' AND [ProductCode]=N'{expandoDict["ProductCode"]}' AND ([ProcessCode] IS NULL OR [ProcessCode]=N'{processCode}')";
                var produceIn = HD_CoreHelper.GetDataByConditions(connection, tableNameProduceIn, transaction, condition: condition, user: "Minh");
                var produceInDict = new Dictionary<string, object>(produceIn, StringComparer.OrdinalIgnoreCase);

                //3. Kiểm tra công đoạn trước đã nhập kho chưa
                condition = $"[ProductCode]=N'{expandoDict["ProductCode"]}'";
                var processLasts = HD_CoreHelper.GetListDataByConditions(connection, "MasterProductProcess", expandoDict, transaction, condition: condition, user: "Minh");
                if (processLasts != null && processLasts.Count > 0)
                {
                    var processLast = processLasts.OrderByDescending(a => a.NumberProcess).FirstOrDefault();
                    expandoDict.TryGetValue("NumberProcess", out object numProcess);
                    if (processLast == null || string.IsNullOrEmpty(numProcess?.ToString()) || processLast != null && int.Parse(numProcess.ToString()) == int.Parse(processLast.NumberProcess.ToString()))
                    {
                        //kiểm tra đã nhập cho công đoạn trước chưa
                        if (processLast != null && !string.IsNullOrEmpty(numProcess?.ToString()) && int.Parse(numProcess.ToString()) == int.Parse(processLast.NumberProcess.ToString()))
                        {
                            var numProcessBefore = int.Parse(numProcess.ToString()) - 1;
                            if (numProcessBefore > 0)
                            {
                                condition = $"[WoNo]=N'{expandoDict["WoNo"]}' AND [ProductCode]=N'{expandoDict["ProductCode"]}' AND [NumberProcess]=N'{numProcessBefore}'";
                                var processBeforeOfProduceIn = HD_CoreHelper.GetDataByConditions(connection, tableNameProduceIn, transaction, condition: condition, user: "Minh");
                                if (processBeforeOfProduceIn != null || decimal.Parse(processBeforeOfProduceIn.Quantity.ToString()) < decimal.Parse(produceIn.Quantity.ToString()))
                                {
                                    await transaction.RollbackAsync();
                                    throw new HdsException(new Message(400, "Công đoạn trước chưa hoàn thành"));
                                }
                            }
                        }
                    }
                    else
                    {
                        var numProcessBefore = int.Parse(numProcess.ToString()) - 1;
                        if (numProcessBefore > 0)
                        {
                            condition = $"[WoNo]=N'{expandoDict["WoNo"]}' AND [ProductCode]=N'{expandoDict["ProductCode"]}' AND [NumberProcess]=N'{numProcessBefore}'";
                            var processBeforeOfProduceIn = HD_CoreHelper.GetDataByConditions(connection, tableNameProduceIn, transaction, condition: condition, user: "Minh");
                            if (processBeforeOfProduceIn == null || decimal.Parse(processBeforeOfProduceIn.Quantity.ToString()) < decimal.Parse(produceIn.Quantity.ToString()))
                            {
                                await transaction.RollbackAsync();
                                throw new HdsException(new Message(400, "Công đoạn trước chưa hoàn thành"));
                            }
                        }
                    }
                }

                //4. Update trạng thái chỉ thị đã hoàn thành hay chưa
                //condition = $"[Wo]=N'{expandoDict["WoNo"]}' AND [ProductCode]=N'{expandoDict["ProductCode"]}'";
                //var produceCommand = HD_CoreHelper.GetDataByConditions(connection, "ProduceInstruction", transaction, condition: condition, user: "Minh");
                //produceInDict.TryGetValue("Remaining", out var remaining);
                //remaining = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(remaining?.ToString()) ? "0" : remaining);
                //if (decimal.Parse(remaining.ToString()) <= 0)
                //{
                //    if (produceCommand != null)
                //    {
                //        produceCommand.Status = ProduceInstructionType.Completed; // Chuyển trạng thái "Đã hoàn thành"

                //        errorList += HD_CoreHelper.UpdateData(connection, "ProduceInstruction", null, produceCommand, "Minh", transaction);
                //    }
                //}
                //else
                //{
                //    if (produceCommand != null)
                //    {
                //        produceCommand.Status = ProduceInstructionType.Importing;

                //        errorList += HD_CoreHelper.UpdateData(connection, "ProduceInstruction", null, produceCommand, "Minh", transaction);
                //    }
                //}

                //5. Tự động trừ trích rút nguyên liệu
                if (!expandoDict["Classification"].Equals(InputTypeCode.OutPlan))
                {
                    if (expandoDict["Status"] is ProduceInStatus.NhapKho or ProduceInStatus.NhapSauQA)
                    {
                        condition = $"[ProductParentCode]=N'{expandoDict["ProductCode"]}' AND [Wo]=N'{expandoDict["WoNo"]}'";
                        var withdrawals = HD_CoreHelper.GetListDataByConditions(connection, "ProduceWithdrawal", expandoDict, transaction, condition: condition, user: "Minh");
                        if (withdrawals == null || withdrawals.Count == 0)
                        {
                            await transaction.RollbackAsync();
                            throw new HdsException(new Message(400, "Không tìm thấy trích rút của sản phẩm"));
                        }

                        foreach (var itemWd in withdrawals)
                        {
                            var withdrawalDict = new Dictionary<string, object>(itemWd, StringComparer.OrdinalIgnoreCase);

                            withdrawalDict.TryGetValue("UsageRate", out var usageRate);
                            usageRate = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(usageRate?.ToString()) ? "1" : usageRate);
                            withdrawalDict.TryGetValue("NumOfPlan", out var numOfPlan);
                            numOfPlan = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(numOfPlan?.ToString()) ? "0" : numOfPlan);

                            var slc = qtyOK * decimal.Parse(usageRate.ToString()); //So luong nguyen lieu can dung
                            var material = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, condition: $"[ProductCode]=N'{withdrawalDict["ProductCode"]}'", user: "Minh");

                            condition = $"[ProductCode]=N'{withdrawalDict["ProductCode"]}' AND [WarehouseCode]=N'{withdrawalDict["DestinationCode"]}'";
                            var itemByLot = HD_CoreHelper.GetListDataByConditions(connection, "StockReportInventory", expandoDict, transaction, condition: condition, conditionOrderBy: "[LotNo]", user: "Minh");
                            decimal totalEndQty = itemByLot.Sum(a => (decimal)(a.EndQty ?? "0"));
                            if (slc > totalEndQty)
                            {
                                await transaction.RollbackAsync();
                                var message = $"Sản phẩm '{withdrawalDict["ProductCode"]}' không đủ tồn hàng trong kho '{withdrawalDict["DestinationCode"]}'.";
                                message += $"{Environment.NewLine}Số lượng tồn kho: {totalEndQty:#,##0}, Số lượng xuất kho: {slc:#,##0}";
                                throw new HdsException(new Message(400, message));
                            }
                            else
                            {
                                foreach (var i in itemByLot)
                                {
                                    decimal qtyLot = 0;
                                    if (slc >= decimal.Parse((i.EndQty ?? "0").ToString()))
                                    {
                                        qtyLot += decimal.Parse((i.EndQty ?? "0").ToString());
                                    }
                                    else
                                    {
                                        qtyLot += slc;
                                    }

                                    //Kiểm tra tồn của sp theo lot
                                    dynamic stockReportByLotDict = new ExpandoObject();
                                    ((IDictionary<string, object>)stockReportByLotDict)["ProductCode"] = withdrawalDict["ProductCode"];
                                    ((IDictionary<string, object>)stockReportByLotDict)["WarehouseCode"] = material?.WithdrawalCode;
                                    ((IDictionary<string, object>)stockReportByLotDict)["LocationCode"] = i.LocationCode;
                                    ((IDictionary<string, object>)stockReportByLotDict)["LotNo"] = i.LotNo;
                                    ((IDictionary<string, object>)stockReportByLotDict)["QtyNg"] = qtyNg;
                                    ((IDictionary<string, object>)stockReportByLotDict)["QtyShip"] = qtyLot;
                                    ((IDictionary<string, object>)stockReportByLotDict)["StockType"] = StockType.ProduceIn;
                                    errorList += HD_CoreHelper.StockUpsertInventoryOut(connection, "StockReportInventory", stockReportByLotDict, transaction: transaction, user: "Minh");

                                    //add trích rút thực tế
                                    condition = $"[ProductParentCode]=N'{withdrawalDict["ProductParentCode"]}' AND [ProductCode]=N'{withdrawalDict["ProductCode"]}' AND [WO]=N'{withdrawalDict["Wo"]}' AND [WarehouseCode]=N'{withdrawalDict["DestinationCode"]}' ";
                                    var resultWithdrawalDetail = HD_CoreHelper.GetDataByConditions(connection, "StockWithdrawal", transaction, condition: condition, conditionOrderBy: "NumberOutput desc", user: "Minh");
                                    if (resultWithdrawalDetail != null)
                                    {
                                        dynamic newObj = new ExpandoObject();
                                        ((IDictionary<string, object>)newObj)["So"] = withdrawalDict["So"];
                                        ((IDictionary<string, object>)newObj)["BranchCode"] = withdrawalDict["BranchCode"];
                                        ((IDictionary<string, object>)newObj)["Wo"] = itemWd.Wo;
                                        ((IDictionary<string, object>)newObj)["LotNo"] = !string.IsNullOrEmpty(i.LotNo) ? i.LotNo : expandoDict["LotNo"];
                                        ((IDictionary<string, object>)newObj)["ProductParentCode"] = withdrawalDict["ProductParentCode"];
                                        ((IDictionary<string, object>)newObj)["ProductCode"] = withdrawalDict["ProductCode"];
                                        ((IDictionary<string, object>)newObj)["NumOfPlan"] = withdrawalDict["NumOfPlan"];
                                        ((IDictionary<string, object>)newObj)["Quantity"] = qtyLot;
                                        ((IDictionary<string, object>)newObj)["Remaining"] = decimal.Parse(resultWithdrawalDetail.Remaining.ToString()) - qtyLot <= 0 ? 0 : decimal.Parse(resultWithdrawalDetail.Remaining.ToString()) - qtyLot;
                                        ((IDictionary<string, object>)newObj)["WarehouseCode"] = itemWd.WarehouseCode;
                                        ((IDictionary<string, object>)newObj)["LocationCode"] = i.LocationCode;
                                        ((IDictionary<string, object>)newObj)["WithdrawalDateTime"] = itemWd.WithdrawalDateTime;

                                        errorList += HD_CoreHelper.InsertData(connection, "StockWithdrawal", null, newObj, null, null, "Minh", transaction);
                                    }
                                    else
                                    {
                                        dynamic newObj = new ExpandoObject();
                                        ((IDictionary<string, object>)newObj)["So"] = withdrawalDict["So"];
                                        ((IDictionary<string, object>)newObj)["BranchCode"] = withdrawalDict["BranchCode"];
                                        ((IDictionary<string, object>)newObj)["Wo"] = itemWd.Wo;
                                        ((IDictionary<string, object>)newObj)["LotNo"] = !string.IsNullOrEmpty(i.LotNo) ? i.LotNo : expandoDict["LotNo"];
                                        ((IDictionary<string, object>)newObj)["ProductParentCode"] = withdrawalDict["ProductParentCode"];
                                        ((IDictionary<string, object>)newObj)["ProductCode"] = withdrawalDict["ProductCode"];
                                        ((IDictionary<string, object>)newObj)["NumOfPlan"] = withdrawalDict["NumOfPlan"];
                                        ((IDictionary<string, object>)newObj)["Quantity"] = qtyLot;
                                        ((IDictionary<string, object>)newObj)["Remaining"] = decimal.Parse(numOfPlan.ToString()) - qtyLot <= 0 ? 0 : decimal.Parse(numOfPlan.ToString()) - qtyLot;
                                        ((IDictionary<string, object>)newObj)["WarehouseCode"] = material?.WithdrawalCode;
                                        ((IDictionary<string, object>)newObj)["LocationCode"] = i.LocationCode;
                                        ((IDictionary<string, object>)newObj)["WithdrawalDateTime"] = withdrawalDict["WithdrawalDateTime"];

                                        errorList += HD_CoreHelper.InsertData(connection, "StockWithdrawal", null, newObj, null, null, "Minh", transaction);
                                    }
                                    if (!string.IsNullOrEmpty(errorList))
                                    {
                                        transaction.Rollback();
                                        throw new HdsException(new Message(400, errorList));
                                    }

                                    slc = decimal.Parse(slc.ToString()) - qtyLot;
                                }
                            }

                        }
                    }
                }
                else
                {
                    condition = $"[ProductParentCode]=@ProductCode AND [StartDate]=(";
                    condition += $"SELECT MAX([StartDate]) FROM MasterBom WHERE [ProductParentCode]=@ProductCode";
                    condition += ")";

                    var latestBoms = HD_CoreHelper.GetListDataByConditions(connection, "MasterBom", expandoDict, transaction, condition: condition, user: "Minh");
                    if (latestBoms != null && latestBoms.Count > 0)
                    {
                        foreach (var bom in latestBoms)
                        {
                            var bomDict = new Dictionary<string, object>(bom, StringComparer.OrdinalIgnoreCase);

                            bomDict.TryGetValue("UsageRate", out var usageRate);
                            usageRate = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(usageRate?.ToString()) ? "1" : usageRate);
                            var slc = qtyOK * decimal.Parse(usageRate.ToString()); //So luong nguyen lieu can dung
                            var material = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, condition: $"[ProductCode]=N'{bomDict["ProductChildCode"]}'", user: "Minh");

                            condition = $"[ProductCode]=N'{material.ProductCode}' AND [WarehouseCode]=N'{material.WithdrawalCode}'";
                            var itemByLot = HD_CoreHelper.GetListDataByConditions(connection, "StockReportInventory", expandoDict, transaction, condition: condition, conditionOrderBy: "[LotNo]", user: "Minh");
                            decimal totalEndQty = itemByLot.Sum(a => (decimal)(a.EndQty ?? "0"));
                            if (slc > totalEndQty)
                            {
                                await transaction.RollbackAsync();
                                var message = $"Sản phẩm '{material.ProductCode}' không đủ tồn hàng trong kho '{material.WithdrawalCode}'.";
                                message += $"{Environment.NewLine}Số lượng tồn kho: {totalEndQty:#,##0}, Số lượng xuất kho: {slc:#,##0}";
                                throw new HdsException(new Message(400, message));
                            }
                            else
                            {
                                foreach (var i in itemByLot)
                                {
                                    decimal qtyLot = 0;
                                    if (slc >= decimal.Parse((i.EndQty ?? "0").ToString()))
                                    {
                                        qtyLot += decimal.Parse((i.EndQty ?? "0").ToString());
                                    }
                                    else
                                    {
                                        qtyLot += slc;
                                    }

                                    //Kiểm tra tồn của sp theo lot
                                    dynamic stockReportByLotDict = new ExpandoObject();
                                    ((IDictionary<string, object>)stockReportByLotDict)["ProductCode"] = bomDict["ProductChildCode"];
                                    ((IDictionary<string, object>)stockReportByLotDict)["WarehouseCode"] = material?.WithdrawalCode;
                                    ((IDictionary<string, object>)stockReportByLotDict)["LocationCode"] = i.LocationCode;
                                    ((IDictionary<string, object>)stockReportByLotDict)["LotNo"] = i.LotNo;
                                    ((IDictionary<string, object>)stockReportByLotDict)["QtyNg"] = 0;
                                    ((IDictionary<string, object>)stockReportByLotDict)["QtyShip"] = slc;
                                    ((IDictionary<string, object>)stockReportByLotDict)["StockType"] = StockType.ProduceIn;
                                    errorList += HD_CoreHelper.StockUpsertInventoryOut(connection, "StockReportInventory", stockReportByLotDict, transaction: transaction, user: "Minh");

                                    dynamic newObj = new ExpandoObject();
                                    ((IDictionary<string, object>)newObj)["Wo"] = expandoDict["WoNo"];
                                    ((IDictionary<string, object>)newObj)["LotNo"] = !string.IsNullOrEmpty(i.LotNo) ? i.LotNo : expandoDict["LotNo"];
                                    ((IDictionary<string, object>)newObj)["ProductParentCode"] = bomDict["ProductParentCode"];
                                    ((IDictionary<string, object>)newObj)["ProductCode"] = bomDict["ProductChildCode"];
                                    ((IDictionary<string, object>)newObj)["NumOfPlan"] = qtyLot;
                                    ((IDictionary<string, object>)newObj)["Quantity"] = qtyLot;
                                    ((IDictionary<string, object>)newObj)["Remaining"] = 0;
                                    ((IDictionary<string, object>)newObj)["WarehouseCode"] = material?.WithdrawalCode;
                                    ((IDictionary<string, object>)newObj)["LocationCode"] = i.LocationCode;
                                    ((IDictionary<string, object>)newObj)["WithdrawalDateTime"] = DateTime.Now.ToString("yyyy/MM/dd");

                                    errorList += HD_CoreHelper.InsertData(connection, "StockWithdrawal", null, newObj, null, null, "Minh", transaction);
                                    if (!string.IsNullOrEmpty(errorList))
                                    {
                                        transaction.Rollback();
                                        throw new HdsException(new Message(400, errorList));
                                    }
                                }
                            }
                        }
                    }
                }

                //6. Cập nhật tồn kho
                dynamic stockReportDict = new ExpandoObject();
                switch (expandoDict["Status"])
                {
                    case ProduceInStatus.NhapBo:
                        ((IDictionary<string, object>)stockReportDict)["ProductCode"] = expandoDict["ProductCode"];
                        ((IDictionary<string, object>)stockReportDict)["WarehouseCode"] = expandoDict["WarehouseCode"];
                        ((IDictionary<string, object>)stockReportDict)["LocationCode"] = expandoDict["LocationCode"];
                        ((IDictionary<string, object>)stockReportDict)["LotNo"] = expandoDict["LotNo"];
                        ((IDictionary<string, object>)stockReportDict)["QtyNg"] = qtyNg;
                        ((IDictionary<string, object>)stockReportDict)["QtyShip"] = qty;
                        ((IDictionary<string, object>)stockReportDict)["StockType"] = StockType.ProduceIn;
                        errorList += HD_CoreHelper.StockUpsertInventoryOut(connection, "StockReportInventory", stockReportDict, transaction: transaction, user: "Minh");
                        break;
                    case ProduceInStatus.NhapTruocQA:
                        break;
                    case ProduceInStatus.NhapTrichRutBangTay:
                        break;
                    case ProduceInStatus.NhapKhoKhongRut:
                        break;
                    case ProduceInStatus.NhapTangThanhPham:
                        break;
                    case ProduceInStatus.NhapKhoKiemKe:
                        break;
                    default:
                        ((IDictionary<string, object>)stockReportDict)["ProductCode"] = expandoDict["ProductCode"];
                        ((IDictionary<string, object>)stockReportDict)["WarehouseCode"] = expandoDict["WarehouseCode"];
                        ((IDictionary<string, object>)stockReportDict)["LocationCode"] = expandoDict["LocationCode"];
                        ((IDictionary<string, object>)stockReportDict)["LotNo"] = expandoDict["LotNo"];
                        ((IDictionary<string, object>)stockReportDict)["QtyNg"] = qtyNg;
                        ((IDictionary<string, object>)stockReportDict)["Qty"] = qty;
                        ((IDictionary<string, object>)stockReportDict)["StockInDate"] = expandoDict["ScanDate"];
                        ((IDictionary<string, object>)stockReportDict)["StockType"] = StockType.ProduceIn;
                        errorList += HD_CoreHelper.StockUpsertInventoryIn(connection, "StockReportInventory", stockReportDict, transaction: transaction, user: "Minh");
                        break;
                }
                //}

                await transaction.CommitAsync();
                return 1;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<string> UploadPrintLabel1(string base64String)
        {
            string errorList = "";
            try
            {
                var rowHeaderIndex = 1;
                ColumnMapDto columnMaps = new();
                //columnMaps.AddColumn(header: "Mã đơn mua NVL", name: "PoNo", dataType: EnumList.DataType.String, allowNull: false);
                //columnMaps.AddColumn(header: "Mã chỉ thị sản xuất", name: "Wo", dataType: EnumList.DataType.String, allowNull: false);
                columnMaps.AddColumn(header: "Mã sản phẩm", name: "ProductCode", dataType: EnumList.DataType.String, allowNull: false);
                columnMaps.AddColumn(header: "LotNo", name: "LotNo", dataType: EnumList.DataType.String, allowNull: false);
                columnMaps.AddColumn(header: "Số lượng/thùng", name: "QuantityPerCarton", dataType: EnumList.DataType.Interger, allowNull: false);
                columnMaps.AddColumn(header: "Số lượng kế hoạch", name: "Quantity", dataType: EnumList.DataType.Interger, allowNull: false);

                var excelResponse = ExcelHelper.GetDataFromExcel(base64String, WebApp.SYSTEM_CULTURE_INFO, columnMaps, headerRowIndex: rowHeaderIndex);
                errorList += excelResponse.ErrorContent;
                if (!string.IsNullOrEmpty(errorList))
                {
                    throw new HdsException(new Message(400, errorList));
                }

                var listData = JsonConvert.DeserializeObject<List<MasterProductPrintLabelModel>>(JsonConvert.SerializeObject(excelResponse.ListData));

                var pdfBase64String = await PrintLabel(listData);

                return pdfBase64String;
            }
            catch (Exception ex)
            {
                throw new HdsException(new Message(400, ex.Message));
            }
        }

        private async Task<string> PrintLabel(List<MasterProductPrintLabelModel> listData)
        {
            var pdfBase64String = string.Empty;
            try
            {
                List<MasterProductPrintLabelModel> listLabel = new();
                var products = await _dbContext.MasterItems.AsNoTracking().ToListAsync();
                var stt = 1;
                var allProductCodes = products.Select(p => p.ProductCode).ToHashSet();

                bool isValid = listData.All(code => allProductCodes.Contains(code.ProductCode));

                if (!isValid)
                {
                    throw new HdsException(new Message(400, "Mã sản phẩm không tồn tại.Vui lòng kiểm tra lại"));
                }
                foreach (var item in listData)
                {
                    // Tạo danh sách nhãn cần in
                    var product = products.FirstOrDefault(a => a.ProductCode == item.ProductCode);

                    var quantity = decimal.Parse(item.Quantity, CultureInfo.InvariantCulture);
                    var quantityPerCarton = decimal.Parse(item.QuantityPerCarton, CultureInfo.InvariantCulture);

                    while (quantity > 0)
                    {
                        var quantityItem = quantity > quantityPerCarton ? quantityPerCarton : quantity;

                        var labelItem = new MasterProductPrintLabelModel
                        {
                            ProductCode = item.ProductCode,
                            ProductName = product?.ProductName!,
                            LotNo = item.LotNo,
                            Quantity = quantityItem.ToString(CultureInfo.InvariantCulture),
                            Stt = stt
                        };

                        listLabel.Add(labelItem);
                        quantity -= quantityItem;
                        stt++;

                    }
                }

                Parallel.ForEach(listLabel, item =>
                {
                    item.QrCode = GenerateQrCodeByteArray(item);
                });

                var pdfBytes = GenerateFilePdf(listLabel);

                pdfBase64String = Convert.ToBase64String(pdfBytes);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }

            return pdfBase64String;
        }
        private static byte[] GenerateFilePdf(List<MasterProductPrintLabelModel> labelModels)
        {
            var pageCount = (int)Math.Ceiling((double)labelModels.Count / 12);
            var pdfFiles = new ConcurrentDictionary<int, byte[]>();

            Parallel.For(0, pageCount, i =>
            {
                var pageLabelModels = labelModels.Skip(i * 12).Take(12).ToList();
                var pdfFile = GenerateSinglePagePdf(pageLabelModels);

                pdfFiles.TryAdd(i, pdfFile);
            });

            var orderedPdfFiles = pdfFiles.OrderBy(kv => kv.Key).Select(kv => kv.Value).ToList();
            return MergePdfFiles(orderedPdfFiles);
        }

        private static byte[] MergePdfFiles(IEnumerable<byte[]> pdfFiles)
        {
            using var outputDocument = new PdfDocument();
            foreach (var pdfFile in pdfFiles)
            {
                using var inputDocument = PdfReader.Open(new MemoryStream(pdfFile), PdfDocumentOpenMode.Import);
                var count = inputDocument.PageCount;
                for (var idx = 0; idx < count; idx++)
                {
                    var page = inputDocument.Pages[idx];
                    outputDocument.AddPage(page);
                }
            }

            using var outputStream = new MemoryStream();
            outputDocument.Save(outputStream, false);
            return outputStream.ToArray();
        }


        private static byte[] GenerateQrCodeByteArray(MasterProductPrintLabelModel printData)
        {
            var qrCodeString = $"{printData.ProductCode};{printData.LotNo};{printData.Quantity};{printData.Stt}";

            var qrCodeImage = QRCodeHelper.EncoderToImage(qrCodeString);

            using var stream = new MemoryStream();
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            return stream.ToArray();
        }

        private static byte[] GenerateSinglePagePdf(List<MasterProductPrintLabelModel> labelModels)
        {
            QuestPDF.Settings.License = LicenseType.Community;
            return Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(1, Unit.Millimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Height(1, Unit.Centimetre);
                    page.Content().Element(container =>
                    {
                        container.Element(ComposeContent);
                    });
                    void ComposeContent(IContainer container)
                    {
                        container.PaddingHorizontal(20).Grid(grid =>
                        {
                            foreach (var labelModel in labelModels)
                            {
                                grid.HorizontalSpacing(20);
                                grid.VerticalSpacing(15);
                                grid.Item(6).Background(Colors.White).Height(75).Row(row =>
                                {
                                    //Left
                                    row.AutoItem()
                                        .Height(75)
                                        .Column(columnLeft =>
                                        {
                                            columnLeft.Item().Height(15).Border(1f).Row(s =>
                                            {
                                                s.AutoItem().PaddingLeft(5).Text("Mã sản phẩm").Bold();
                                            });
                                            columnLeft.Item().Height(30).Border(1f).Row(s =>
                                            {
                                                s.AutoItem().PaddingLeft(4).PaddingTop(7).Text("Tên sản phẩm").Bold();
                                            });
                                            columnLeft.Item().Height(15).Border(1f).Row(s =>
                                            {
                                                s.AutoItem().PaddingLeft(5).Text("Lot No").Bold();
                                            });
                                            columnLeft.Item().Height(15).Border(1f).Row(s =>
                                            {
                                                s.AutoItem().PaddingLeft(5).Text("Số lượng").Bold();
                                            });
                                        });

                                    // Center
                                    row.RelativeItem(3)
                                        .Height(75)
                                        .Column(columnCenter =>
                                        {
                                            columnCenter.Item().Height(15).Border(1f).Row(s =>
                                            {
                                                s.AutoItem().PaddingLeft(5).Text(labelModel.ProductCode).Bold();
                                            });
                                            columnCenter.Item().Height(30).Border(1f).Row(s =>
                                            {
                                                s.AutoItem().PaddingLeft(4).PaddingTop(7).Text(labelModel.ProductName).Bold();
                                            });
                                            columnCenter.Item().Height(15).Border(1f).Row(s =>
                                            {
                                                s.AutoItem().PaddingLeft(5).Text(labelModel.LotNo).Bold();
                                            });
                                            columnCenter.Item().Height(15).Border(1f).Row(s =>
                                            {
                                                s.AutoItem().PaddingLeft(5).Text(labelModel.Quantity).Bold();
                                            });
                                        });

                                    //QR - right
                                    row.RelativeItem().Height(75).Width(75).Border(1f).Image(labelModel.QrCode);
                                });
                            }
                        });
                    }
                });
            }).GeneratePdf();
        }
    }
}
