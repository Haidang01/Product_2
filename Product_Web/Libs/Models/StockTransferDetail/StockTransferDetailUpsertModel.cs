using System;

namespace Libs.Models.StockTransferDetail
{
    public class StockTransferDetailUpsertModel
    {
        public Guid Id { get; set; }
        public string DeliveryNo { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string RfidCode { get; set; }
        public decimal QuantityPlan { get; set; }
        public decimal Quantity { get; set; }
        public string DeliveryDate { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
        public string DestinationCode { get; set; }
        public string DestinationName { get; set; }
    }
}
