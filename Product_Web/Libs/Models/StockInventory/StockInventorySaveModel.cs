using System.Collections.Generic;

namespace Libs.Models.StockInventory
{
    public class StockInventorySaveModel
    {
        //public string User { get; set; }
        public List<StockInventoryUpsertModel> ListDataInventory { get; set; } = new List<StockInventoryUpsertModel>();
    }
}
