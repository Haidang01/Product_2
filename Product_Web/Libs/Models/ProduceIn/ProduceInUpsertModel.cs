using System;

namespace Libs.Models.ProduceIn
{
    public class ProduceInUpsertModel
    {
        public int Id { get; set; }
        public string WoNo { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string WarehouseCode { get; set; }
        public string LocationCode { get; set; }
        public decimal QuantityPlan { get; set; }
        public decimal Quantity { get; set; }
        public decimal? QuantityNG { get; set; }
        public string ScanDate { get; set; }
        public string WODate { get; set; }
        public string Status { get; set; }
        public string Classification { get; set; }
        public string LotNo { get; set; }
        public decimal Price { get; set; }
        public decimal Amount { get; set; }
        public string ProcessCode { get; set; }
        public string NumberProcess { get; set; }
        public string MachineCode { get; set; }
        public string UpdateDescription { get; set; }
        public string SaleOrderCode { get; set; }
        public string BranchCode { get; set; }
    }
}
