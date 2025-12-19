using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SystemOperationExport
    {
        public SystemOperationExport()
        {
            SystemOperationExportDetails = new HashSet<SystemOperationExportDetail>();
            SystemOperationExportFilters = new HashSet<SystemOperationExportFilter>();
        }

        public Guid Id { get; set; }
        public Guid? ScreenId { get; set; }
        public string ScreenCode { get; set; }
        public string ExportName { get; set; }
        public string SelectCommand { get; set; }
        public int? RowHeaderIndex { get; set; }

        public virtual SystemScreen Screen { get; set; }
        public virtual ICollection<SystemOperationExportDetail> SystemOperationExportDetails { get; set; }
        public virtual ICollection<SystemOperationExportFilter> SystemOperationExportFilters { get; set; }
    }
}
