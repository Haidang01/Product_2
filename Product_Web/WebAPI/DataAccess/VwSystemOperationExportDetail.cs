using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class VwSystemOperationExportDetail
    {
        public Guid Id { get; set; }
        public Guid? OperationExportId { get; set; }
        public string ScreenCode { get; set; }
        public string TableName { get; set; }
        public string ExportName { get; set; }
        public string SelectCommand { get; set; }
        public int? RowHeaderIndex { get; set; }
        public string ColumnCode { get; set; }
        public string ColumnHeader { get; set; }
        public string ColumnType { get; set; }
        public string DataType { get; set; }
        public string CellAddress { get; set; }
        public bool? AllowNull { get; set; }
    }
}
