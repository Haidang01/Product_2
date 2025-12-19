using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class VwSystemOperationDelete
    {
        public Guid Id { get; set; }
        public Guid? ScreenId { get; set; }
        public string ScreenCode { get; set; }
        public string TableName { get; set; }
        public string TableType { get; set; }
        public string Condition { get; set; }
    }
}
