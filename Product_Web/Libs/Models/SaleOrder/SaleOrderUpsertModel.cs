using System;

namespace Libs.Models.SaleOrder
{
    public class SaleOrderUpsertModel
    {
        public int Id { get; set; }

        public string PoNo { get; set; }

        public string BranchCode { get; set; }

        public string ProductCode { get; set; }

        public string CustomerProductCode { get; set; }

        public string ProductName { get; set; }

        public decimal QuantityPlan { get; set; }

        public string SOWarehouse { get; set; }

        public DateTime PoDate { get; set; }

        public DateTime DeliveryDate { get; set; }

        public string CustomerCode { get; set; }

        public string CustomerName { get; set; }

        public string Status { get; set; }
        public string StatusData { get; set; }

        public int UpdVersionNo { get; set; }

        public decimal Price { get; set; }

        public decimal Amount { get; set; }
        public decimal QuantityReal { get; set; }
        public decimal QuantityRemain { get; set; }
    }
}
