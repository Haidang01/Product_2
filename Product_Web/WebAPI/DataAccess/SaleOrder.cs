using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SaleOrder
    {
        public SaleOrder()
        {
            LabelPrintHistories = new HashSet<LabelPrintHistory>();
            ProduceIns = new HashSet<ProduceIn>();
            ProduceInstructions = new HashSet<ProduceInstruction>();
            ProduceTransfers = new HashSet<ProduceTransfer>();
            ProduceWithdrawalDetails = new HashSet<ProduceWithdrawalDetail>();
            ProduceWithdrawals = new HashSet<ProduceWithdrawal>();
            PurchaseOrders = new HashSet<PurchaseOrder>();
            StockIns = new HashSet<StockIn>();
            StockOuts = new HashSet<StockOut>();
        }

        public Guid Id { get; set; }
        public int? OrderDate { get; set; }
        public int? DeliveryDate { get; set; }
        public string SoNo { get; set; }
        public string BranchCode { get; set; }
        public string CustomerPoNo { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? WarehouseDefaultId { get; set; }
        public decimal QuantityPlan { get; set; }
        public decimal Price { get; set; }
        public decimal Amount { get; set; }
        public decimal? QuantityReal { get; set; }
        public decimal? QuantityRemain { get; set; }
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
        public int? QuantityCarton { get; set; }
        public int? QuantityPerPallet { get; set; }
        public int? QuantityPallet { get; set; }

        public virtual MasterItem Customer { get; set; }
        public virtual MasterWorkCenter Department { get; set; }
        public virtual MasterFactory Factory { get; set; }
        public virtual MasterItem Product { get; set; }
        public virtual MasterWorkCenter WarehouseDefault { get; set; }
        public virtual ICollection<LabelPrintHistory> LabelPrintHistories { get; set; }
        public virtual ICollection<ProduceIn> ProduceIns { get; set; }
        public virtual ICollection<ProduceInstruction> ProduceInstructions { get; set; }
        public virtual ICollection<ProduceTransfer> ProduceTransfers { get; set; }
        public virtual ICollection<ProduceWithdrawalDetail> ProduceWithdrawalDetails { get; set; }
        public virtual ICollection<ProduceWithdrawal> ProduceWithdrawals { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; }
        public virtual ICollection<StockIn> StockIns { get; set; }
        public virtual ICollection<StockOut> StockOuts { get; set; }
    }
}
