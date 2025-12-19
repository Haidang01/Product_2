using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class StockInventory
    {
        public StockInventory()
        {
            StockReportDetails = new HashSet<StockReportDetail>();
            StockReportLogs = new HashSet<StockReportLog>();
        }

        public Guid Id { get; set; }
        public string InventoryPeriod { get; set; }
        public int? InventoryDate { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? WarehouseId { get; set; }
        public Guid? LocationId { get; set; }
        public string LotNo { get; set; }
        public decimal? QuantityCheck { get; set; }
        public decimal? QuantityStock { get; set; }
        public decimal? Quantity { get; set; }
        public int? QuantityPerCarton { get; set; }
        public int? QuantityCarton { get; set; }
        public int? QuantityPerPallet { get; set; }
        public int? QuantityPallet { get; set; }
        public string Status { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? FactoryId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string UpdatedBy { get; set; }
        public int? UpdatedVersionNo { get; set; }
        public string UpdatedDescription { get; set; }

        public virtual MasterWorkCenter Department { get; set; }
        public virtual MasterFactory Factory { get; set; }
        public virtual MasterLocation Location { get; set; }
        public virtual MasterItem Product { get; set; }
        public virtual MasterWorkCenter Warehouse { get; set; }
        public virtual ICollection<StockReportDetail> StockReportDetails { get; set; }
        public virtual ICollection<StockReportLog> StockReportLogs { get; set; }
    }
}
