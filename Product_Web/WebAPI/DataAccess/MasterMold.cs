using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class MasterMold
    {
        public MasterMold()
        {
            MasterItems = new HashSet<MasterItem>();
            ProduceIns = new HashSet<ProduceIn>();
        }

        public Guid Id { get; set; }
        public string MoldCode { get; set; }
        public string MoldName { get; set; }
        public int? StartDate { get; set; }
        public int? EndDate { get; set; }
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
        public virtual ICollection<MasterItem> MasterItems { get; set; }
        public virtual ICollection<ProduceIn> ProduceIns { get; set; }
    }
}
