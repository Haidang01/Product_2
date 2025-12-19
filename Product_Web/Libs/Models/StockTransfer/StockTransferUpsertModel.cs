namespace Libs.Models.StockTransfer
{
    public class StockTransferUpsertModel
    {
        public string DeliveryNo { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string RfidCode { get; set; }
        public decimal QuantityPlan { get; set; }
        public decimal Quantity { get; set; }
        public string DeliveryDate { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseFromName { get; set; }
        public string DestinationCode { get; set; }
        public string WarehouseToName { get; set; }
        public string FromLocationCode { get; set; }
        public string ToLocationCode { get; set; }
        public string LotNo { get; set; }
        public string UpdateDescription { get; set; }
    }
}
