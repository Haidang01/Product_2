using System.Collections.Generic;
using Libs.Models.Language;
using Libs.Models.MasterWorkCenter;

namespace Libs.Models.ProduceIn
{
    public class ProduceInControlModel
    {
        public List<LangControlModel> ListLangControl { get; set; }
        public List<MasterWorkCenterModel> ListWarehouse { get; set; }
    }
}
