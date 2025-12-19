using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class MasterProcess
    {
        public MasterProcess()
        {
            MasterProductProcessDetails = new HashSet<MasterProductProcessDetail>();
            MasterProductProcesses = new HashSet<MasterProductProcess>();
            ProduceIns = new HashSet<ProduceIn>();
        }

        public Guid Id { get; set; }
        public string ProcessCode { get; set; }
        public string ProcessName { get; set; }
        public Guid? WorkCenterId { get; set; }
        public int? NumberProcess { get; set; }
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
        public virtual MasterWorkCenter WorkCenter { get; set; }
        public virtual ICollection<MasterProductProcessDetail> MasterProductProcessDetails { get; set; }
        public virtual ICollection<MasterProductProcess> MasterProductProcesses { get; set; }
        public virtual ICollection<ProduceIn> ProduceIns { get; set; }
    }
}
