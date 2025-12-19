using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class UserGroup
    {
        public UserGroup()
        {
            UserAccounts = new HashSet<UserAccount>();
            UserGroupPermissions = new HashSet<UserGroupPermission>();
        }

        public Guid Id { get; set; }
        public string GroupCode { get; set; }
        public string GroupName { get; set; }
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
        public virtual ICollection<UserAccount> UserAccounts { get; set; }
        public virtual ICollection<UserGroupPermission> UserGroupPermissions { get; set; }
    }
}
