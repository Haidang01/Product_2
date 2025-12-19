using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class PurchaseOrder
    {
        public PurchaseOrder()
        {
            StockIns = new HashSet<StockIn>();
            StockOuts = new HashSet<StockOut>();
        }

        public Guid Id { get; set; }
        public string PoNo { get; set; }
        public Guid? VendorId { get; set; }
        public int? OrderDate { get; set; }
        public int? DeliveryDate { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? WarehouseDefaultId { get; set; }
        public decimal QuantityPlan { get; set; }
        public decimal QuantityReal { get; set; }
        public decimal QuantityRemain { get; set; }
        public decimal Price { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? FactoryId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string UpdatedBy { get; set; }
        public int? UpdatedVersionNo { get; set; }
        public string UpdatedDescription { get; set; }
        public int? QuantityPerCarton { get; set; }
        public decimal? QuantityCarton { get; set; }
        public int? QuantityPerPallet { get; set; }
        public decimal? QuantityPallet { get; set; }
        public decimal? QuantityPrinted { get; set; }
        public decimal? QuantityUnprinted { get; set; }
        public Guid? SaleOrderId { get; set; }

        public virtual MasterWorkCenter Department { get; set; }
        public virtual MasterFactory Factory { get; set; }
        public virtual MasterItem Product { get; set; }
        public virtual SaleOrder SaleOrder { get; set; }
        public virtual MasterItem Vendor { get; set; }
        public virtual MasterWorkCenter WarehouseDefault { get; set; }
        public virtual ICollection<StockIn> StockIns { get; set; }
        public virtual ICollection<StockOut> StockOuts { get; set; }
    }
}
