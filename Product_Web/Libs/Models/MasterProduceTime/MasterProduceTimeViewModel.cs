using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.MasterProduceTime
{
    public class MasterProduceTimeViewModel
    {
        public int Id { get; set; }

        public string ProductCode { get; set; }

        public List<ComboboxModel> Products { get; set; }

        public string SetupHour { get; set; }

        public string StandardProduceTimeHour { get; set; }
    }
}
