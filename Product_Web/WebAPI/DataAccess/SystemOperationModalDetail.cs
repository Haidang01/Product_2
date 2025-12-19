using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SystemOperationModalDetail
    {
        public Guid Id { get; set; }
        public Guid? OperationModalId { get; set; }
        public string ScreenCode { get; set; }
        public string ModalId { get; set; }
        public string ControlId { get; set; }
        public string ColumnCode { get; set; }
        public string ControlName { get; set; }
        public string InputType { get; set; }
        public int? RowOrder { get; set; }
        public int? ColumnOrder { get; set; }
        public int? RowSpan { get; set; }
        public int? ColumnSpan { get; set; }

        public virtual SystemOperationModal OperationModal { get; set; }
    }
}
