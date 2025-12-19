using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SystemOperationSearchManual
    {
        public Guid Id { get; set; }
        public Guid? ScreenId { get; set; }
        public string ScreenCode { get; set; }
        public string ColumnId { get; set; }
        public string ColumnCode { get; set; }
        public string ColumnName { get; set; }
        public string InputType { get; set; }
        public string DefaultValue { get; set; }
        public int? RowOrder { get; set; }
        public int? ColumnOrder { get; set; }
        public string ForeignKeyTable { get; set; }
        public string ForeignKeyCode { get; set; }
        public string ForeignKeyName { get; set; }
        public string ForeignKeyCondition { get; set; }
        public string OnInput { get; set; }
        public string OnChange { get; set; }
        public bool? Hidden { get; set; }
        public string SelectCommand { get; set; }

        public virtual SystemScreen Screen { get; set; }
    }
}
