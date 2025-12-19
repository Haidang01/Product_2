using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class MasterBom
    {
        public Guid Id { get; set; }
        public string Version { get; set; }
        public Guid? ProductFinalId { get; set; }
        public Guid? ProductParentId { get; set; }
        public Guid? ProductChildId { get; set; }
        public Guid? WorkCenterId { get; set; }
        public int? StartDate { get; set; }
        public int? EndDate { get; set; }
        public string BomType { get; set; }
        public decimal UsageRate { get; set; }
        public decimal? RatioNg { get; set; }
        public decimal? QuantityNg { get; set; }
        public string Remark { get; set; }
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
        public virtual MasterItem ProductChild { get; set; }
        public virtual MasterItem ProductFinal { get; set; }
        public virtual MasterItem ProductParent { get; set; }
        public virtual MasterWorkCenter WorkCenter { get; set; }
    }
}
