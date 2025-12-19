using System;

namespace Libs.Models.SystemControl
{
    public class OperationActionSearchDto
    {
        public Guid Id { get; set; }
        public string ScreenCode { get; set; }
        public string ColumnCode { get; set; }
        public string ColumnName { get; set; }
        public string Style { get; set; }
        public bool? SearchVisible { get; set; }
        public bool? Hidden { get; set; }
        public string ForeignKeyTable { get; set; }
        public string Width { get; set; }
        public int ColumnOrder { get; set; }
        public string InputType { get; set; }
    }
}
