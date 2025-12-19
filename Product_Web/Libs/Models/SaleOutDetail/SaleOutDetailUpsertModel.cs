namespace Libs.Models.SaleOutDetail
{
    public class SaleOutDetailUpsertModel
    {
        public int Id { get; set; }
        public string SONo { get; set; }
        public string BranchCode { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal QuantityPlan { get; set; }
        public decimal Quantity { get; set; }
        public string DeliveryDate { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
        public string DestinationCode { get; set; }
        public string DestinationName { get; set; }
        public string DeliveryPlace { get; set; }
        public string LotNo { get; set; }
        public decimal Price { get; set; }
        public decimal Amount { get; set; }
    }
}
