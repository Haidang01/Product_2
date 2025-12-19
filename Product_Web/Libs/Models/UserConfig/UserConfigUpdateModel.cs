using Libs.Models.Commons;
using System;
using System.Collections.Generic;

namespace Libraries.Models.UserConfig
{
    public class UserConfigUpdateModel
    {
        public int Id { get; set; }
        public string? ConfigKey { get; set; }
        public string? Description { get; set; }
        public string? ConfigValue { get; set; }
        public string? FactoryCode { get; set; }
        public string? DepartmentCode { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string? UpdatedBy { get; set; }
        public int UpdatedVesion { get; set; }

        public List<ComboboxModel> Factories { get; set; }
        public List<ComboboxModel> Departments { get; set; }
    }
}
