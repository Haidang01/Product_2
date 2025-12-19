using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class StockReportLog
    {
        public Guid Id { get; set; }
        public Guid? StockInId { get; set; }
        public Guid? StockOutId { get; set; }
        public Guid? ProduceTransferDetailId { get; set; }
        public Guid? StockTransferDetailId { get; set; }
        public Guid? StockInventoryId { get; set; }
        public string StockType { get; set; }
        public int? StockNo { get; set; }
        public int? StockDate { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? FromWarehouseId { get; set; }
        public Guid? FromLocationId { get; set; }
        public Guid? ToWarehouseId { get; set; }
        public Guid? ToLocationId { get; set; }
        public decimal Quantity { get; set; }
        public decimal QuantityNg { get; set; }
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
        public virtual MasterLocation FromLocation { get; set; }
        public virtual MasterWorkCenter FromWarehouse { get; set; }
        public virtual ProduceTransferDetail ProduceTransferDetail { get; set; }
        public virtual MasterItem Product { get; set; }
        public virtual StockIn StockIn { get; set; }
        public virtual StockInventory StockInventory { get; set; }
        public virtual StockOut StockOut { get; set; }
        public virtual StockTransferDetail StockTransferDetail { get; set; }
        public virtual MasterLocation ToLocation { get; set; }
        public virtual MasterWorkCenter ToWarehouse { get; set; }
    }
}
