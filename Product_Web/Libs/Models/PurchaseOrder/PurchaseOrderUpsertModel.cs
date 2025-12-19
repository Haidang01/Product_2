using System;

namespace Libs.Models.PurchaseOrder
{
    public class PurchaseOrderUpsertModel
    {
        public int Id { get; set; }

        public string PoNo { get; set; }

        public string SoNo { get; set; }

        public string BranchCode { get; set; }

        public string ProductCode { get; set; }

        public string ProductName { get; set; }

        public decimal QuantityPlan { get; set; }

        public string SupplierCode { get; set; }

        public DateTime OrderDate { get; set; }

        public string Type { get; set; }

        public DateTime DeliveryDate { get; set; }

        public int UpdVersionNo { get; set; }

        public string User { get; set; }

        public decimal Price { get; set; }

        public decimal Amount { get; set; }
    }
}
