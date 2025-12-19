using System;

namespace Libs.Models.PurchaseReturn
{
    public class PurchaseReturnUpsertModel
    {
        public int Id { get; set; }
        public string PoNo { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string WarehouseCode { get; set; }
        public string LocationCode { get; set; }
        public decimal QuantityPlan { get; set; }
        public decimal Quantity { get; set; }
        public decimal QuantityNG { get; set; }
        public Nullable<DateTime> ScanDate { get; set; }
        public string SupplierCode { get; set; }
        public string Status { get; set; }
        public string Classification { get; set; }
        public string LotNo { get; set; }
        public decimal Price { get; set; }
        public decimal Amount { get; set; }
        public string QrCode { get; set; }
    }
}
