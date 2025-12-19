using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class StockOut
    {
        public StockOut()
        {
            StockReportDetails = new HashSet<StockReportDetail>();
            StockReportLogs = new HashSet<StockReportLog>();
        }

        public Guid Id { get; set; }
        public string StockOutNo { get; set; }
        public Guid? SaleOrderId { get; set; }
        public Guid? CustomerId { get; set; }
        public string SaleDeliveryPlace { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public Guid? VendorId { get; set; }
        public Guid? ProduceInstructionId { get; set; }
        public Guid? EmployeeId { get; set; }
        public int StockOutDate { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? WarehouseId { get; set; }
        public Guid? LocationId { get; set; }
        public decimal QuantityPlan { get; set; }
        public decimal QuantityReal { get; set; }
        public int? QuantityPerCarton { get; set; }
        public int? QuantityCarton { get; set; }
        public int? QuantityPerPallet { get; set; }
        public int? QuantityPallet { get; set; }
        public decimal QuantityRemaining { get; set; }
        public string LotNo { get; set; }
        public string BatchNo { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public int? NumberOutput { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? FactoryId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string UpdatedBy { get; set; }
        public int? UpdatedVersionNo { get; set; }
        public string UpdatedDescription { get; set; }

        public virtual MasterItem Customer { get; set; }
        public virtual MasterWorkCenter Department { get; set; }
        public virtual UserAccount Employee { get; set; }
        public virtual MasterFactory Factory { get; set; }
        public virtual MasterLocation Location { get; set; }
        public virtual ProduceInstruction ProduceInstruction { get; set; }
        public virtual MasterItem Product { get; set; }
        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual SaleOrder SaleOrder { get; set; }
        public virtual MasterItem Vendor { get; set; }
        public virtual MasterWorkCenter Warehouse { get; set; }
        public virtual ICollection<StockReportDetail> StockReportDetails { get; set; }
        public virtual ICollection<StockReportLog> StockReportLogs { get; set; }
    }
}
