using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class ProduceWithdrawal
    {
        public Guid Id { get; set; }
        public Guid? ProduceInstructionId { get; set; }
        public Guid? SaleOrderId { get; set; }
        public Guid? ProductParentId { get; set; }
        public int? WithdrawalDate { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? FromWarehouseId { get; set; }
        public Guid? ToWarehouseId { get; set; }
        public decimal? QuantityParent { get; set; }
        public decimal UsageRate { get; set; }
        public decimal QuantityPlan { get; set; }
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
        public virtual MasterWorkCenter FromWarehouse { get; set; }
        public virtual ProduceInstruction ProduceInstruction { get; set; }
        public virtual MasterItem Product { get; set; }
        public virtual MasterItem ProductParent { get; set; }
        public virtual SaleOrder SaleOrder { get; set; }
        public virtual MasterWorkCenter ToWarehouse { get; set; }
    }
}
