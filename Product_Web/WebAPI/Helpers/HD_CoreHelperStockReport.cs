using Dapper;
using Libs.Constants;
using Microsoft.CodeAnalysis;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using WebAPI.DataAccess;
using WebAPI.Exceptions;

namespace WebAPI.Helpers
{
    public partial class HD_CoreHelper
    {
        #region Update StockReportInventory
        public static string StockUpsertInventory(SqlConnection connection, string tableName, Dictionary<string, object> expandoDict, string stockInOutType, SqlTransaction transaction, string userName)
        {
            var errorList = string.Empty;
            dynamic stockReportInDict = new ExpandoObject();
            dynamic stockReportOutDict = new ExpandoObject();

            expandoDict = HD_CoreHelper.ConvertObjectToDictionary(expandoDict);
            expandoDict.TryGetValue("Quantity", out object qty);
            qty = FormatValueUpsert(string.IsNullOrEmpty(qty?.ToString()) ? 0 : qty);
            expandoDict.TryGetValue("quantityChange", out object qtyChange);
            qty = FormatValueUpsert(string.IsNullOrEmpty(qtyChange?.ToString()) ? qty : qtyChange);

            expandoDict.TryGetValue("QuantityNg", out object qtyNg);
            qtyNg = FormatValueUpsert(string.IsNullOrEmpty(qtyNg?.ToString()) ? 0 : qtyNg);

            switch (stockInOutType)
            {
                case "In":
                    ((IDictionary<string, object>)stockReportInDict)["ProductCode"] = expandoDict["ProductCode"];
                    ((IDictionary<string, object>)stockReportInDict)["WarehouseCode"] = expandoDict["WarehouseCode"];
                    ((IDictionary<string, object>)stockReportInDict)["LocationCode"] = expandoDict["LocationCode"];
                    ((IDictionary<string, object>)stockReportInDict)["LotNo"] = expandoDict["LotNo"];
                    ((IDictionary<string, object>)stockReportInDict)["QtyNg"] = qtyNg;
                    ((IDictionary<string, object>)stockReportInDict)["Qty"] = qty;
                    ((IDictionary<string, object>)stockReportInDict)["StockInDate"] = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                    ((IDictionary<string, object>)stockReportInDict)["StockType"] = tableName;
                    errorList += HD_CoreHelper.StockUpsertInventoryIn(connection, "StockReportInventory", stockReportInDict, transaction: transaction, user: userName);
                    break;
                case "Out":
                    ((IDictionary<string, object>)stockReportOutDict)["ProductCode"] = expandoDict["ProductCode"];
                    ((IDictionary<string, object>)stockReportOutDict)["WarehouseCode"] = expandoDict["WarehouseCode"];
                    ((IDictionary<string, object>)stockReportOutDict)["LocationCode"] = expandoDict["LocationCode"];
                    ((IDictionary<string, object>)stockReportOutDict)["LotNo"] = expandoDict["LotNo"];
                    ((IDictionary<string, object>)stockReportOutDict)["QtyNg"] = qtyNg;
                    ((IDictionary<string, object>)stockReportOutDict)["QtyShip"] = qty;
                    ((IDictionary<string, object>)stockReportOutDict)["StockType"] = tableName;
                    errorList += HD_CoreHelper.StockUpsertInventoryOut(connection, "StockReportInventory", stockReportOutDict, transaction: transaction, user: userName);
                    break;
                case "Transfer":
                    //Xuất
                    ((IDictionary<string, object>)stockReportOutDict)["ProductCode"] = expandoDict["ProductCode"];
                    ((IDictionary<string, object>)stockReportOutDict)["WarehouseCode"] = expandoDict["WarehouseCode"];
                    ((IDictionary<string, object>)stockReportOutDict)["LocationCode"] = expandoDict["FromLocationCode"];
                    ((IDictionary<string, object>)stockReportOutDict)["LotNo"] = expandoDict["LotNo"];
                    ((IDictionary<string, object>)stockReportOutDict)["QtyNg"] = qtyNg;
                    ((IDictionary<string, object>)stockReportOutDict)["QtyShip"] = qty;
                    ((IDictionary<string, object>)stockReportOutDict)["StockType"] = tableName;
                    errorList += HD_CoreHelper.StockUpsertInventoryOut(connection, "StockReportInventory", stockReportOutDict, transaction: transaction, user: userName);

                    //Nhập
                    ((IDictionary<string, object>)stockReportInDict)["ProductCode"] = expandoDict["ProductCode"];
                    ((IDictionary<string, object>)stockReportInDict)["WarehouseCode"] = expandoDict["DestinationCode"];
                    ((IDictionary<string, object>)stockReportInDict)["LocationCode"] = expandoDict["ToLocationCode"];
                    ((IDictionary<string, object>)stockReportInDict)["LotNo"] = expandoDict["LotNo"];
                    ((IDictionary<string, object>)stockReportInDict)["QtyNg"] = qtyNg;
                    ((IDictionary<string, object>)stockReportInDict)["Qty"] = qty;
                    ((IDictionary<string, object>)stockReportInDict)["StockInDate"] = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                    ((IDictionary<string, object>)stockReportInDict)["StockType"] = tableName;
                    errorList += HD_CoreHelper.StockUpsertInventoryIn(connection, "StockReportInventory", stockReportInDict, transaction: transaction, user: userName);
                    break;
            }

            return errorList;
        }

        public static string StockUpsertInventoryIn(SqlConnection connection, string tableName, IDictionary<string, object> expandoDict, SqlTransaction transaction = null, string user = null)
        {
            var errorList = string.Empty;
            var keyStr = string.Empty;
            var valueStr = string.Empty;
            var conditionSearchStr = string.Empty;
            var parameterSearch = new DynamicParameters();
            var ignoreCaseExpandoDict = new Dictionary<string, object>(expandoDict, StringComparer.OrdinalIgnoreCase);
            ignoreCaseExpandoDict.TryGetValue("Qty", out object qty);
            qty = FormatValueUpsert(string.IsNullOrEmpty(qty?.ToString()) ? "0" : qty);
            ignoreCaseExpandoDict.TryGetValue("QtyNg", out object qtyNg);
            qtyNg = FormatValueUpsert(string.IsNullOrEmpty(qtyNg?.ToString()) ? "0" : qtyNg);

            //Update StockReportInventory
            var sql = $"SELECT * FROM {SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
            var columns = connection
                        .Query<SystemOperationUpsert>(sql, new { ScreenCode = tableName }, transaction: transaction)
                        .ToList();
            foreach (var column in columns.Where(a => a.UniqueKey == true).ToList())
            {
                keyStr = column.ColumnCode;
                valueStr = string.Format("@{0}", column.ColumnCode);

                conditionSearchStr += string.IsNullOrEmpty(conditionSearchStr)
                    ? string.Format("[{0}]={1} ", keyStr, valueStr)
                    : string.Format(" AND [{0}]={1} ", keyStr, valueStr);

                ignoreCaseExpandoDict.TryGetValue(column.ColumnCode, out var value);
                parameterSearch.Add(column.ColumnCode, value);
            }

            sql = $"SELECT * FROM {tableName} WHERE {conditionSearchStr}";
            sql += SqlWithFactoryAndDepartment(connection, user, transaction, tableName);

            var stockReportInventory = connection.Query(sql, parameterSearch, transaction: transaction).FirstOrDefault();
            if (stockReportInventory == null)
            {
                dynamic stockReportDict = new ExpandoObject();
                ((IDictionary<string, object>)stockReportDict)["StockInDate"] = ignoreCaseExpandoDict["StockInDate"];
                ((IDictionary<string, object>)stockReportDict)["ProductCode"] = ignoreCaseExpandoDict["ProductCode"];
                var wh = GetDataByConditions(connection, "MasterWorkCenter", transaction, condition: $"[WorkCenterCode]=N'{ignoreCaseExpandoDict["WarehouseCode"]}'", user: user);
                ((IDictionary<string, object>)stockReportDict)["WarehouseCode"] = wh?.WorkCenterCode;
                ((IDictionary<string, object>)stockReportDict)["WarehouseType"] = wh?.Type;
                ((IDictionary<string, object>)stockReportDict)["LocationCode"] = ignoreCaseExpandoDict["LocationCode"];
                ((IDictionary<string, object>)stockReportDict)["LotNo"] = ignoreCaseExpandoDict["LotNo"];
                ((IDictionary<string, object>)stockReportDict)["Quantity"] = qty;
                ((IDictionary<string, object>)stockReportDict)["TotalIn"] = qty;
                ((IDictionary<string, object>)stockReportDict)["QuantityNg"] = qtyNg;
                ((IDictionary<string, object>)stockReportDict)["EndQty"] = qty;

                var product = GetDataByConditions(connection, "MasterItem", transaction, condition: $"[ProductCode]=N'{ignoreCaseExpandoDict["ProductCode"]}'", user: user);
                decimal qtyPallet = string.IsNullOrEmpty(product.CartonPerPallet?.ToString()) ? 1 : decimal.Parse(qty.ToString()) / decimal.Parse(product.CartonPerPallet.ToString());
                ((IDictionary<string, object>)stockReportDict)["QuantityPallet"] = (object)Math.Ceiling(qtyPallet);

                errorList += UpsertData_InsertData(connection, tableName, null, stockReportDict, string.Empty, string.Empty, user, transaction);
            }
            else
            {
                stockReportInventory.Quantity = string.IsNullOrEmpty(stockReportInventory.Quantity?.ToString()) ?
                    qty : decimal.Parse(stockReportInventory.Quantity.ToString()) + decimal.Parse(qty.ToString());
                stockReportInventory.QuantityNG = string.IsNullOrEmpty(stockReportInventory.QuantityNG?.ToString()) ?
                    qtyNg : decimal.Parse(stockReportInventory.QuantityNG.ToString()) + decimal.Parse(qtyNg.ToString());
                stockReportInventory.EndQty = string.IsNullOrEmpty(stockReportInventory.EndQty?.ToString()) ?
                    qty : decimal.Parse(stockReportInventory.EndQty.ToString()) + decimal.Parse(qty.ToString());
                stockReportInventory.TotalIn = string.IsNullOrEmpty(stockReportInventory.TotalIn?.ToString()) ?
                    qty : decimal.Parse(stockReportInventory.TotalIn.ToString()) + decimal.Parse(qty.ToString());

                var product = GetDataByConditions(connection, "MasterItem", transaction, condition: $"[ProductCode]=N'{stockReportInventory.ProductCode}'", user: user);
                decimal qtyPallet = string.IsNullOrEmpty(product.CartonPerPallet?.ToString()) ? 1 : decimal.Parse(stockReportInventory.EndQty.ToString()) / decimal.Parse(product.CartonPerPallet.ToString());
                //stockReportInventory.QuantityPallet = (int)Math.Ceiling(qtyPallet);
                stockReportInventory.QuantityPallet = (object)Math.Ceiling(qtyPallet);

                errorList += UpsertData_UpdateData(connection, tableName, columns, stockReportInventory, user, transaction);
            }
            if (!string.IsNullOrEmpty(errorList))
            {
                transaction.Rollback();
                throw new HdsException(new Message(400, errorList));
            }

            //Add StockReportDetail
            dynamic stockReportDetailDict = new ExpandoObject();
            ((IDictionary<string, object>)stockReportDetailDict)["StockType"] = ignoreCaseExpandoDict["StockType"];
            ((IDictionary<string, object>)stockReportDetailDict)["StockDate"] = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            ((IDictionary<string, object>)stockReportDetailDict)["ProductCode"] = ignoreCaseExpandoDict["ProductCode"];
            ((IDictionary<string, object>)stockReportDetailDict)["WarehouseCode"] = ignoreCaseExpandoDict["WarehouseCode"];
            ((IDictionary<string, object>)stockReportDetailDict)["LocationCode"] = ignoreCaseExpandoDict["LocationCode"];
            ((IDictionary<string, object>)stockReportDetailDict)["LotNo"] = ignoreCaseExpandoDict["LotNo"];
            ((IDictionary<string, object>)stockReportDetailDict)["QuantityIn"] = qty;
            ((IDictionary<string, object>)stockReportDetailDict)["QuantityOut"] = 0;
            ((IDictionary<string, object>)stockReportDetailDict)["QuantityNg"] = qtyNg;

            errorList += UpsertData_InsertData(connection, "StockReportDetail", null, stockReportDetailDict, string.Empty, string.Empty, user, transaction);
            if (!string.IsNullOrEmpty(errorList))
            {
                transaction.Rollback();
                throw new HdsException(new Message(400, errorList));
            }

            return errorList;
        }

        public static string StockUpsertInventoryOut(SqlConnection connection, string tableName, IDictionary<string, object> expandoDict, SqlTransaction transaction = null, string user = null)
        {
            var errorList = string.Empty;
            var keyStr = string.Empty;
            var valueStr = string.Empty;
            var conditionSearchStr = string.Empty;
            var parameterSearch = new DynamicParameters();
            var ignoreCaseExpandoDict = new Dictionary<string, object>(expandoDict, StringComparer.OrdinalIgnoreCase);
            ignoreCaseExpandoDict.TryGetValue("QtyNg", out object qtyNg);
            qtyNg = FormatValueUpsert(string.IsNullOrEmpty(qtyNg?.ToString()) ? "0" : qtyNg);
            ignoreCaseExpandoDict.TryGetValue("QtyShip", out object qtyShip);
            qtyShip = FormatValueUpsert(string.IsNullOrEmpty(qtyShip?.ToString()) ? "0" : qtyShip);

            //Update StockReportInventory
            var sql = $"SELECT * FROM {SCREENS.SystemOperationUpsert} WHERE [ScreenCode] = @ScreenCode";
            var columns = connection
                        .Query<SystemOperationUpsert>(sql, new { ScreenCode = tableName }, transaction: transaction)
                        .ToList();
            foreach (var column in columns.Where(a => a.UniqueKey == true).ToList())
            {
                keyStr = column.ColumnCode;
                valueStr = string.Format("@{0}", column.ColumnCode);

                conditionSearchStr += string.IsNullOrEmpty(conditionSearchStr)
                    ? string.Format("[{0}]={1} ", keyStr, valueStr)
                    : string.Format(" AND [{0}]={1} ", keyStr, valueStr);

                ignoreCaseExpandoDict.TryGetValue(column.ColumnCode, out var value);
                parameterSearch.Add(column.ColumnCode, value);
            }

            sql = $"SELECT * FROM {tableName} WHERE {conditionSearchStr}";
            sql += SqlWithFactoryAndDepartment(connection, user, transaction, tableName);

            var stockReportInventory = connection.Query(sql, parameterSearch, transaction: transaction).FirstOrDefault();
            if (stockReportInventory == null)
            {
                errorList += $"Sản phẩm '{ignoreCaseExpandoDict["ProductCode"]}' Lot '{ignoreCaseExpandoDict["LotNo"]}' không có tồn hàng trong kho '{ignoreCaseExpandoDict["WarehouseCode"]}'";

                transaction.Rollback();
                throw new HdsException(new Message(400, errorList));
            }

            var totalOutGoingQty = decimal.Parse(qtyNg.ToString()) + decimal.Parse(qtyShip.ToString());
            if (totalOutGoingQty > decimal.Parse(stockReportInventory.EndQty.ToString()))
            {
                errorList += $"Sản phẩm '{ignoreCaseExpandoDict["ProductCode"]}' không đủ tồn hàng trong kho '{ignoreCaseExpandoDict["WarehouseCode"]}'.";
                errorList += $"{Environment.NewLine}Số lượng tồn kho: {decimal.Parse(stockReportInventory.EndQty.ToString()):#,##0}, Số lượng xuất kho: {totalOutGoingQty:#,##0}";

                transaction.Rollback();
                throw new HdsException(new Message(400, errorList));
            }

            stockReportInventory.QuantityNG = string.IsNullOrEmpty(stockReportInventory.QuantityNG?.ToString()) ?
                qtyNg : decimal.Parse(stockReportInventory.QuantityNG.ToString()) + decimal.Parse(qtyNg.ToString());
            stockReportInventory.QuantityShip = string.IsNullOrEmpty(stockReportInventory.QuantityShip?.ToString()) ?
                qtyShip : decimal.Parse(stockReportInventory.QuantityShip.ToString()) + decimal.Parse(qtyShip.ToString());
            stockReportInventory.EndQty = string.IsNullOrEmpty(stockReportInventory.EndQty?.ToString()) ?
                totalOutGoingQty : decimal.Parse(stockReportInventory.EndQty.ToString()) - totalOutGoingQty;
            stockReportInventory.TotalOut = string.IsNullOrEmpty(stockReportInventory.TotalOut?.ToString()) ?
                totalOutGoingQty : decimal.Parse(stockReportInventory.TotalOut.ToString()) + totalOutGoingQty;

            var product = GetDataByConditions(connection, "MasterItem", transaction, condition: $"[ProductCode]=N'{stockReportInventory.ProductCode}'", user: user);
            decimal qtyPallet = string.IsNullOrEmpty(product.CartonPerPallet?.ToString()) ? 1 : decimal.Parse(stockReportInventory.EndQty.ToString()) / decimal.Parse(product.CartonPerPallet.ToString());
            //stockReportInventory.QuantityPallet = (int)Math.Ceiling(qtyPallet);
            stockReportInventory.QuantityPallet = (object)Math.Ceiling(qtyPallet);

            errorList += UpsertData_UpdateData(connection, tableName, columns, stockReportInventory, user, transaction);
            if (!string.IsNullOrEmpty(errorList))
            {
                transaction.Rollback();
                throw new HdsException(new Message(400, errorList));
            }

            //Add StockReportDetail
            dynamic stockReportDetailDict = new ExpandoObject();
            ((IDictionary<string, object>)stockReportDetailDict)["StockType"] = ignoreCaseExpandoDict["StockType"];
            ((IDictionary<string, object>)stockReportDetailDict)["StockDate"] = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            ((IDictionary<string, object>)stockReportDetailDict)["ProductCode"] = ignoreCaseExpandoDict["ProductCode"];
            ((IDictionary<string, object>)stockReportDetailDict)["WarehouseCode"] = ignoreCaseExpandoDict["WarehouseCode"];
            ((IDictionary<string, object>)stockReportDetailDict)["LocationCode"] = ignoreCaseExpandoDict["LocationCode"];
            ((IDictionary<string, object>)stockReportDetailDict)["LotNo"] = ignoreCaseExpandoDict["LotNo"];
            ((IDictionary<string, object>)stockReportDetailDict)["QuantityIn"] = 0;
            ((IDictionary<string, object>)stockReportDetailDict)["QuantityOut"] = totalOutGoingQty;
            ((IDictionary<string, object>)stockReportDetailDict)["QuantityNg"] = qtyNg;

            errorList += UpsertData_InsertData(connection, "StockReportDetail", null, stockReportDetailDict, string.Empty, string.Empty, user, transaction);
            if (!string.IsNullOrEmpty(errorList))
            {
                transaction.Rollback();
                throw new HdsException(new Message(400, errorList));
            }

            return errorList;
        }

        #endregion

    }
}