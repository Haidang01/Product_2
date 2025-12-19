using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.ProduceWithdrawalDetail
{
    public class ProduceWithdrawalDetailViewModel
    {
        public string WO { get; set; }

        public List<ComboboxModel> WoCombobox { get; set; }

        public string ProductCode { get; set; }

        public List<ComboboxModel> ProductCombobox { get; set; }
    }
}
