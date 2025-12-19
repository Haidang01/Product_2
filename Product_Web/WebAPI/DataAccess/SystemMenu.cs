using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SystemMenu
    {
        public SystemMenu()
        {
            InverseMenuParent = new HashSet<SystemMenu>();
        }

        public Guid Id { get; set; }
        public string MenuOrder { get; set; }
        public string MenuItem { get; set; }
        public string MenuName { get; set; }
        public Guid? ScreenId { get; set; }
        public Guid? MenuParentId { get; set; }
        public string IconClass { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string UpdatedBy { get; set; }
        public int? UpdatedVersionNo { get; set; }

        public virtual SystemMenu MenuParent { get; set; }
        public virtual SystemScreen Screen { get; set; }
        public virtual ICollection<SystemMenu> InverseMenuParent { get; set; }
    }
}
