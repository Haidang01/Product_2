using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SystemOperationUploadMapping
    {
        public Guid Id { get; set; }
        public string ScreenCode { get; set; }
        public string TableMapping { get; set; }
        public string InsertAction { get; set; }
        public string UpdateAction { get; set; }
        public string MappingType { get; set; }
        public string ConditionMapping { get; set; }
        public string ListKeyMapping { get; set; }
        public Guid? ScreenId { get; set; }
    }
}
