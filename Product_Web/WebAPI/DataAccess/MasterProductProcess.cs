using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class MasterProductProcess
    {
        public Guid Id { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? ProcessId { get; set; }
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
        public virtual MasterProcess Process { get; set; }
        public virtual MasterItem Product { get; set; }
    }
}
