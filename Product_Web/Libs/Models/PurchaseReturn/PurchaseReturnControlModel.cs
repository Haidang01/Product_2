using System.Collections.Generic;
using Libs.Models.Language;
using Libs.Models.MasterWorkCenter;

namespace Libs.Models.PurchaseReturn
{
    public class PurchaseReturnControlModel
    {
        public List<LangControlModel> ListLangControl { get; set; }
        public List<MasterWorkCenterModel> ListWarehouse { get; set; }
    }
}
