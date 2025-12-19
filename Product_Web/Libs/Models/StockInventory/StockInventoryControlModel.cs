using System.Collections.Generic;
using Libs.Models.Language;
using Libs.Models.MasterItem;
using Libs.Models.MasterWorkCenter;

namespace Libs.Models.StockInventory
{
    public class StockInventoryControlModel
    {
        public List<MasterItemInventoryModel> ListItemMaster { get; set; }
        public List<MasterWorkCenterModel> ListWarehouse { get; set; }
    }
}
