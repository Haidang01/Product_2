using System.Collections.Generic;
using Libs.Models.Language;
using Libs.Models.MasterWorkCenter;

namespace Libs.Models.SaleOut
{
    public class SaleOutControlModel
    {
        public List<LangControlModel> ListLangControl { get; set; }
        public List<MasterWorkCenterModel> ListWarehouse { get; set; }
    }
}
