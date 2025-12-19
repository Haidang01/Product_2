using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SystemOperationUploadMappingItem
    {
        public Guid Id { get; set; }
        public Guid? ScreenId { get; set; }
        public string ScreenCode { get; set; }
        public string TableMapping { get; set; }
        public string ColumnUpload { get; set; }
        public string InputType { get; set; }
        public string ColumnMapping { get; set; }
        public string MappingTypeException { get; set; }
        public string Formula { get; set; }
        public string DefaultValue { get; set; }

        public virtual SystemScreen Screen { get; set; }
    }
}
