using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class UserAccount
    {
        public UserAccount()
        {
            StockIns = new HashSet<StockIn>();
            StockOuts = new HashSet<StockOut>();
        }

        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public Guid? UserGroupId { get; set; }
        public DateTime? Dob { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Spice { get; set; }
        public DateTime? DeactivationDate { get; set; }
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
        public virtual MasterWorkCenter FactoryNavigation { get; set; }
        public virtual UserGroup UserGroup { get; set; }
        public virtual ICollection<StockIn> StockIns { get; set; }
        public virtual ICollection<StockOut> StockOuts { get; set; }
    }
}
