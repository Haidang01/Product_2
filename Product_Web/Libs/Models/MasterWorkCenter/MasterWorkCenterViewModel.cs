using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.MasterWorkCenter
{
    public class MasterWorkCenterViewModel
    {
        public int Id { get; set; }

        public string WorkCenterCode { get; set; }

        public string WorkCenterName { get; set; }

        public string Group { get; set; }

        public List<ComboboxModel> GroupLs { get; set; }

        public string Type { get; set; }

        public List<ComboboxModel> TypeLs { get; set; }

        public string Class { get; set; }

        public List<ComboboxModel> ClassLs { get; set; }

        public string ProcessingFee { get; set; }
    }
}
