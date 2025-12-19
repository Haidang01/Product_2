using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.SystemOperation
{
    public class SystemOperationDto
    {
        public int Id { get; set; }
        public string ScreenCode { get; set; }
        public string ColumnCode { get; set; }
        public string ColumnName { get; set; }
        public string ColumnInputType { get; set; }
        public string Style { get; set; }
        public string DataType { get; set; }
        public string ColumnLimit { get; set; }
        public bool? AllowNull { get; set; }
        public string ColumnDefaultValue { get; set; }
        public bool? ColumnVisible { get; set; }
        public bool? SearchVisible { get; set; }
        public bool? Hidden { get; set; }
        public bool? ReadOnly { get; set; }
        public bool? ColumnAllowUpload { get; set; }
        public int? RowOrder { get; set; }
        public int? ColumnOrder { get; set; }
        public string ForeignKeyTable { get; set; }
        public string ForeignKeyCode { get; set; }
        public string ForeignKeyName { get; set; }
        public int? ColumnOrderTemplate { get; set; }
        public bool? ColumnKeyOfTable { get; set; }
        public string ColumnFormula { get; set; }
        public string ColumnAction { get; set; }
        public bool? ColumnOfMiniTable { get; set; }
        public string Width { get; set; }
    }
}
