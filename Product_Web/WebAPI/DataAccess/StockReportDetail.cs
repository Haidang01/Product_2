using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class StockReportDetail
    {
        public Guid Id { get; set; }
        public Guid? StockInId { get; set; }
        public Guid? StockOutId { get; set; }
        public Guid? ProduceTransferDetailId { get; set; }
        public Guid? StockTransferDetailId { get; set; }
        public Guid? StockInventoryId { get; set; }
        public string StockType { get; set; }
        public string StockNo { get; set; }
        public int? StockDate { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? WarehouseId { get; set; }
        public Guid? LocationId { get; set; }
        public string LotNo { get; set; }
        public decimal QuantityIn { get; set; }
        public decimal QuantityOut { get; set; }
        public int? QuantityPerCarton { get; set; }
        public int? QuantityCarton { get; set; }
        public int? QuantityPerPallet { get; set; }
        public int? QuantityPallet { get; set; }
        public decimal QuantityNg { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? FactoryId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string UpdatedBy { get; set; }
        public int? UpdatedVersionNo { get; set; }

        public virtual MasterWorkCenter Department { get; set; }
        public virtual MasterFactory Factory { get; set; }
        public virtual MasterLocation Location { get; set; }
        public virtual ProduceTransferDetail ProduceTransferDetail { get; set; }
        public virtual MasterItem Product { get; set; }
        public virtual StockIn StockIn { get; set; }
        public virtual StockInventory StockInventory { get; set; }
        public virtual StockOut StockOut { get; set; }
        public virtual StockTransferDetail StockTransferDetail { get; set; }
        public virtual MasterWorkCenter Warehouse { get; set; }
    }
}
