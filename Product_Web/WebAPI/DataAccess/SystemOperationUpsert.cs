using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SystemOperationUpsert
    {
        public Guid Id { get; set; }
        public Guid? ScreenId { get; set; }
        public string ScreenCode { get; set; }
        public string TableName { get; set; }
        public bool? ModalAdd { get; set; }
        public bool? ModalEdit { get; set; }
        public string ColumnCode { get; set; }
        public bool? UniqueKey { get; set; }
        public string ColumnName { get; set; }
        public string InputType { get; set; }
        public string DataType { get; set; }
        public string ColumnLimit { get; set; }
        public bool? AllowNull { get; set; }
        public string DefaultValue { get; set; }
        public bool? ReadOnly { get; set; }
        public bool? Hidden { get; set; }
        public int? RowOrder { get; set; }
        public int? ColumnOrder { get; set; }
        public string Formula { get; set; }
        public string OnInput { get; set; }
        public string OnChange { get; set; }
        public int? TabIndex { get; set; }
        public int? RowSpan { get; set; }
        public int? ColumnSpan { get; set; }
        public string SelectCommand { get; set; }
        public string UpdateAction { get; set; }
        public string ForeignKeyTable { get; set; }
        public string ForeignKeyId { get; set; }
        public string ForeignKeyCode { get; set; }
        public string ForeignKeyName { get; set; }
        public string ForeignKeyCodition { get; set; }
        public string ForeignKeyDictionary { get; set; }

        public virtual SystemScreen Screen { get; set; }
    }
}
