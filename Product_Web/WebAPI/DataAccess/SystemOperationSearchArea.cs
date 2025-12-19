using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SystemOperationSearchArea
    {
        public SystemOperationSearchArea()
        {
            InverseControlParentNavigation = new HashSet<SystemOperationSearchArea>();
        }

        public Guid Id { get; set; }
        public Guid? ScreenId { get; set; }
        public string ScreenCode { get; set; }
        public string ControlCode { get; set; }
        public string ControlName { get; set; }
        public string ControlType { get; set; }
        public string ControlAction { get; set; }
        public string ControlColor { get; set; }
        public string ControlIcon { get; set; }
        public Guid? ControlParentId { get; set; }
        public string ControlParent { get; set; }

        public virtual SystemOperationSearchArea ControlParentNavigation { get; set; }
        public virtual SystemScreen Screen { get; set; }
        public virtual ICollection<SystemOperationSearchArea> InverseControlParentNavigation { get; set; }
    }
}
