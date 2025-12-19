using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SystemOperationExportFilter
    {
        public Guid Id { get; set; }
        public Guid? OperationExportId { get; set; }
        public string ScreenCode { get; set; }
        public string ExportName { get; set; }
        public string ControlId { get; set; }
        public string ControlCode { get; set; }
        public string ControlName { get; set; }
        public string InputType { get; set; }
        public string DefaultValue { get; set; }
        public int? RowOrder { get; set; }
        public int? ColumnOrder { get; set; }
        public string SelectCommand { get; set; }
        public string OnInput { get; set; }
        public string OnChange { get; set; }

        public virtual SystemOperationExport OperationExport { get; set; }
    }
}
