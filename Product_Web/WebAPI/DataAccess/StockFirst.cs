using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class StockFirst
    {
        public Guid Id { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? WarehouseId { get; set; }
        public Guid? LocationId { get; set; }
        public int? StockDate { get; set; }
        public string LotNo { get; set; }
        public decimal Quantity { get; set; }
        public int? StockInDate { get; set; }
        public int? ProduceDate { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? FactoryId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string UpdatedBy { get; set; }
        public int UpdatedVersionNo { get; set; }
        public string UpdatedDescription { get; set; }

        public virtual MasterWorkCenter Department { get; set; }
        public virtual MasterFactory Factory { get; set; }
        public virtual MasterLocation Location { get; set; }
        public virtual MasterItem Product { get; set; }
        public virtual MasterWorkCenter Warehouse { get; set; }
    }
}
