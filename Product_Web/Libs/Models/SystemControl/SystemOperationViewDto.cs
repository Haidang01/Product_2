using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.OperationAction
{
    public class SystemOperationViewDto
    {
        public int Id { get; set; }
        public string ScreenCode { get; set; }
        public object ScreenCodeLs { get; set; }
        public string ColumnCode { get; set; }
        public string ColumnName { get; set; }
        public string ColumnInputType { get; set; }
        public object ColumnInputTypeLs { get; set; }
        public string DataType { get; set; }
        public object DataTypeLs { get; set; }
        public string Style { get; set; }
        public object StyleLs { get; set; }
        public string ColumnLimit { get; set; }
        public string AllowNull { get; set; }
        public object AllowNullLs { get; set; }
        public string ColumnVisible { get; set; }
        public object ColumnVisibleLs { get; set; }
        public string SearchVisible { get; set; }
        public object SearchVisibleLs { get; set; }
        public string Hidden { get; set; }
        public object HiddenLs { get; set; }
        public string ReadOnly { get; set; }
        public object ReadOnlyLs { get; set; }
        public string ColumnAllowUpload { get; set; }
        public object ColumnAllowUploadLs { get; set; }
        public string ColumnDefaultValue { get; set; }
        public int? RowOrder { get; set; }
        public int? ColumnOrder { get; set; }
        public string ForeignKeyTable { get; set; }
        public string ForeignKeyCode { get; set; }
        public string ForeignKeyName { get; set; }
        public int? ColumnOrderTemplate { get; set; }
        public string ColumnKeyOfTable { get; set; }
        public object ColumnKeyOfTableLs { get; set; }
        public string ColumnAction { get; set; }
        public string ColumnFormula { get; set; }
        public string ColumnOfMiniTable {  get; set; }
        public object ColumnOfMiniTableLs {  get; set; }
    }
}
