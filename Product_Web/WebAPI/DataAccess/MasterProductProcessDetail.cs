using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class MasterProductProcessDetail
    {
        public Guid Id { get; set; }
        public Guid? ProductProcessId { get; set; }
        public Guid? MachineId { get; set; }
        public Guid? MaterialId { get; set; }
        public Guid? WorkCenterId { get; set; }
        public int? NumberProcess { get; set; }
        public string Note { get; set; }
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
        public virtual MasterMachine Machine { get; set; }
        public virtual MasterItem Material { get; set; }
        public virtual MasterProcess ProductProcess { get; set; }
        public virtual MasterWorkCenter WorkCenter { get; set; }
    }
}
