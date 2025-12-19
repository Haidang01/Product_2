using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SystemOperation
    {
        public int Id { get; set; }
        public Guid? ScreenId { get; set; }
        public string ScreenCode { get; set; }
        public string Operation { get; set; }
        public int? UploadHeaderIndex { get; set; }
        public string SelectCommand { get; set; }
        public string WhereCondition { get; set; }
        public string OrderBy { get; set; }

        public virtual SystemScreen Screen { get; set; }
    }
}
