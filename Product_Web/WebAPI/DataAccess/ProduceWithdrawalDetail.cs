using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class ProduceWithdrawalDetail
    {
        public Guid Id { get; set; }
        public Guid? ProduceInstructionId { get; set; }
        public Guid? SaleOrderId { get; set; }
        public Guid? ProductParentId { get; set; }
        public Guid? ProduceInId { get; set; }
        public int? WithdrawalDate { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? WarehouseId { get; set; }
        public Guid? LocationId { get; set; }
        public string LotNo { get; set; }
        public string BatchNoTotal { get; set; }
        public decimal QuantityPlan { get; set; }
        public decimal QuantityReal { get; set; }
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
        public virtual MasterLocation Location { get; set; }
        public virtual ProduceInstruction ProduceInstruction { get; set; }
        public virtual MasterItem Product { get; set; }
        public virtual MasterItem ProductParent { get; set; }
        public virtual SaleOrder SaleOrder { get; set; }
        public virtual MasterWorkCenter Warehouse { get; set; }
    }
}
