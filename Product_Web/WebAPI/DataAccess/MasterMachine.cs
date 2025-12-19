using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class MasterMachine
    {
        public MasterMachine()
        {
            MasterProductProcessDetails = new HashSet<MasterProductProcessDetail>();
            ProduceIns = new HashSet<ProduceIn>();
            ProduceInstructionBatchNos = new HashSet<ProduceInstructionBatchNo>();
            ProduceInstructions = new HashSet<ProduceInstruction>();
        }

        public Guid Id { get; set; }
        public string MachineCode { get; set; }
        public string MachineName { get; set; }
        public string MachineStatusCode { get; set; }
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
        public virtual ICollection<MasterProductProcessDetail> MasterProductProcessDetails { get; set; }
        public virtual ICollection<ProduceIn> ProduceIns { get; set; }
        public virtual ICollection<ProduceInstructionBatchNo> ProduceInstructionBatchNos { get; set; }
        public virtual ICollection<ProduceInstruction> ProduceInstructions { get; set; }
    }
}
