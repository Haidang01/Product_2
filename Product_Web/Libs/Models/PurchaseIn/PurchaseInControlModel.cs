using System.Collections.Generic;
using Libs.Models.Language;
using Libs.Models.MasterWorkCenter;

namespace Libs.Models.PurchaseIn
{
    public class PurchaseInControlModel
    {
        public List<LangControlModel> ListLangControl { get; set; }
        public List<MasterWorkCenterModel> ListWarehouse { get; set; }
    }
}
