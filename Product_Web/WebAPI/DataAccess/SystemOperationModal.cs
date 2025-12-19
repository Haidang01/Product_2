using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SystemOperationModal
    {
        public SystemOperationModal()
        {
            SystemOperationModalDetails = new HashSet<SystemOperationModalDetail>();
        }

        public Guid Id { get; set; }
        public Guid? ScreenId { get; set; }
        public string ScreenCode { get; set; }
        public string ModalId { get; set; }
        public string ModalName { get; set; }
        public string SelectCommand { get; set; }

        public virtual SystemScreen Screen { get; set; }
        public virtual ICollection<SystemOperationModalDetail> SystemOperationModalDetails { get; set; }
    }
}
