using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SystemOperationView
    {
        public Guid Id { get; set; }
        public Guid? ScreenId { get; set; }
        public string ScreenCode { get; set; }
        public int? ColumnOrder { get; set; }
        public string ColumnCode { get; set; }
        public string ColumnName { get; set; }
        public string InputType { get; set; }
        public string Style { get; set; }
        public bool? Hidden { get; set; }
        public string Width { get; set; }
        public bool? SearchVisible { get; set; }
        public string ForeignKeyTable { get; set; }
        public string ForeignKeyCode { get; set; }
        public string ForeignKeyName { get; set; }
        public string ForeignKeyDictionary { get; set; }

        public virtual SystemScreen Screen { get; set; }
    }
}
