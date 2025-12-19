using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class ProduceIn
    {
        public ProduceIn()
        {
            ProduceInErrors = new HashSet<ProduceInError>();
        }

        public Guid Id { get; set; }
        public Guid? ProduceInstructionId { get; set; }
        public Guid? SaleOrderId { get; set; }
        public int? ProduceDate { get; set; }
        public Guid? WarehouseId { get; set; }
        public Guid? LocationId { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? ProcessId { get; set; }
        public Guid? MachineId { get; set; }
        public Guid? MoldId { get; set; }
        public int? NumberProcess { get; set; }
        public string BatchNo { get; set; }
        public string LotNo { get; set; }
        public string ListPalletNo { get; set; }
        public decimal? QuantityPlan { get; set; }
        public decimal? QuantityReal { get; set; }
        public decimal? QuantityRemain { get; set; }
        public decimal? QuantityNg { get; set; }
        public string ErrorDescription { get; set; }
        public string Status { get; set; }
        public int? NumberInput { get; set; }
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
        public virtual MasterMachine Machine { get; set; }
        public virtual MasterMold Mold { get; set; }
        public virtual MasterProcess Process { get; set; }
        public virtual ProduceInstruction ProduceInstruction { get; set; }
        public virtual MasterItem Product { get; set; }
        public virtual SaleOrder SaleOrder { get; set; }
        public virtual MasterWorkCenter Warehouse { get; set; }
        public virtual ICollection<ProduceInError> ProduceInErrors { get; set; }
    }
}
