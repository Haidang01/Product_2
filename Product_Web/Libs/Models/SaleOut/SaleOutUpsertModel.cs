using System;

namespace Libs.Models.SaleOut
{
    public class SaleOutUpsertModel
    {
        public int Id { get; set; }
        public string SONo { get; set; }
        public string BranchCode { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string RfidCode { get; set; }
        public decimal QuantityPlan { get; set; }
        public decimal Quantity { get; set; }
        public string DeliveryDate { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
        public string LocationCode { get; set; }
        public string LocationName { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string DeliveryPlace { get; set; }
        public string LotNo { get; set; }
        public decimal Price { get; set; }
        public decimal Amount { get; set; }
        public string UpdateDescription { get; set; }
    }
}
