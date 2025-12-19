using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SystemOperationUpload
    {
        public Guid Id { get; set; }
        public Guid? ScreenId { get; set; }
        public string ScreenCode { get; set; }
        public string ColumnCode { get; set; }
        public string ColumnHeader { get; set; }
        public bool? UniqueKey { get; set; }
        public string ColumnType { get; set; }
        public string DataType { get; set; }
        public string CellAddress { get; set; }
        public bool? AllowNull { get; set; }
        public string UpdateAction { get; set; }
        public string ForeignKeyTable { get; set; }
        public string ForeignKeyId { get; set; }
        public string ForeignKeyCode { get; set; }
        public string ForeignKeyDictionary { get; set; }
    }
}
