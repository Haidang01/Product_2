using System;

namespace Libs.Models.SystemControl
{
    public class OperationActionUpsertDto
    {
        public Guid Id { get; set; }
        public string ScreenCode { get; set; }
        public string ColumnCode { get; set; }
        public string ColumnName { get; set; }
        public bool? AllowNull { get; set; }
        public bool? ReadOnly { get; set; }
        public string ForeignKeyTable { get; set; }
        public string OnInput { get; set; }
        public string OnChange { get; set; }
        public bool? Hidden { get; set; }
        public string DataType { get; set; }
        public string InputType { get; set; }
        public string DefaultValue { get; set; }
        public string Formula { get; set; }
        public int? RowSpan { get; set; }
        public int? ColumnSpan { get; set; }
    }
}
