using System;

namespace Libs.Models.ProduceTransferDetail
{
    public class ProduceTranserDetailUpsertModel
    {
        public int Id { get; set; }
        public string Wo { get; set; }
        public string So { get; set; }
        public string BranchCode { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductParentCode { get; set; }
        public string ProductParentName { get; set; }
        public decimal QuantityPlan { get; set; }
        public string LotNo { get; set; }
        public decimal Quantity { get; set; }
        public decimal Remaining { get; set; }
        public int NumberOutput { get; set; }
        public DateTime TransferDate { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
        public string DestinationCode { get; set; }
        public string DestinationName { get; set; }
        public string StockOutType { get; set; }
        public int UpdVersionNo { get; set; }
        public string User { get; set; }
        public string UpdateDescription { get; set; }
    }
}
