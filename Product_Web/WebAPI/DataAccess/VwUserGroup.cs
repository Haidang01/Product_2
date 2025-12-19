using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class VwUserGroup
    {
        public Guid Id { get; set; }
        public string GroupCode { get; set; }
        public string GroupName { get; set; }
        public Guid? DepartmentId { get; set; }
        public string DepartmentCode { get; set; }
        public Guid? FactoryId { get; set; }
        public string FactoryCode { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string UpdatedBy { get; set; }
        public int? UpdatedVersionNo { get; set; }
        public string UpdatedDescription { get; set; }
    }
}
