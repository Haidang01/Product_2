using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class VStockReportDetail
    {
        public string StockType { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string Unit { get; set; }
        public string FromWarehouseCode { get; set; }
        public string FromLocationCode { get; set; }
        public string WarehouseCode { get; set; }
        public string DestinationCode { get; set; }
        public string ToLocationCode { get; set; }
        public decimal Quantity { get; set; }
        public decimal QuantityNg { get; set; }
        public DateTime? StockDate { get; set; }
    }
}
