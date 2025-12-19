using System;

namespace Libs.Models.ProduceInDetail
{
    public class ProduceInDetailUpsertModel
    {
        public int Id { get; set; }
        public string WONo { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string WarehouseCode { get; set; }
        public decimal QuantityPlan { get; set; }
        public decimal QuantityPallet { get; set; }
        public decimal CartonPerPallet { get; set; }
        public decimal Quantity { get; set; }
        public decimal QuantityNg { get; set; }
        public DateTime ScanDate { get; set; }
        public string WODate { get; set; }
        public string Status { get; set; }
        public string Classification { get; set; }
        public string LotNo { get; set; }
        public decimal Price { get; set; }
        public decimal Amount { get; set; }
        public string LocationCode { get; set; }
        public decimal QuantityPerCarton { get; set; }
        public string ErrorList { get; set; } = string.Empty;
        public string ErrorDescription { get; set; } = string.Empty;
    }
}
