using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class StockTransfer
    {
        public StockTransfer()
        {
            StockTransferDetails = new HashSet<StockTransferDetail>();
        }

        public Guid Id { get; set; }
        public string StockTransferNo { get; set; }
        public int? TransferDate { get; set; }
        public Guid? FromWarehouseId { get; set; }
        public Guid? FromLocationId { get; set; }
        public Guid? ToWarehouseId { get; set; }
        public Guid? ToLocationId { get; set; }
        public Guid? ProductId { get; set; }
        public string ListLotNo { get; set; }
        public decimal QuantityPlan { get; set; }
        public decimal QuantityReal { get; set; }
        public int? QuantityPerCarton { get; set; }
        public int? QuantityCarton { get; set; }
        public int? QuantityPerPallet { get; set; }
        public int? QuantityPallet { get; set; }
        public decimal QuantityRemaining { get; set; }
        public int? NumberTransfer { get; set; }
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
        public virtual MasterItem Product { get; set; }
        public virtual MasterLocation ToLocation { get; set; }
        public virtual MasterWorkCenter ToWarehouse { get; set; }
        public virtual ICollection<StockTransferDetail> StockTransferDetails { get; set; }
    }
}
