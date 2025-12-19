using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class VwUserAccount
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public Guid? UserGroupId { get; set; }
        public string UserGroupCode { get; set; }
        public DateTime? Dob { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Spice { get; set; }
        public DateTime? DeactivationDate { get; set; }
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
