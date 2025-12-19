using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.MasterCustomerVendor
{
    public class MasterCustomerVendorModel
    {
        public int Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public string Office { get; set; }

        public string Tel { get; set; }

        public string Type { get; set; }

        public List<ComboboxModel> TypeLs { get; set; }
    }
}
