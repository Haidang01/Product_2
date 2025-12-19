using System;
using System.Collections.Generic;

namespace Libs.Models.StockInventory
{
    public class StockInventoryUpsertModel
    {
        public string User { get; set; }
        public List<InventoryUpsertModelItem> ListDataInventory { get; set; } = new List<InventoryUpsertModelItem>();

    }
    public class InventoryUpsertModelItem
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public DateTime? InventoryDate { get; set; }
        public decimal? Quantity { get; set; }
        public string LotNo { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
        public string LocationCode { get; set; }
        public string LocationName { get; set; }
        public string UpdateDescription { get; set; }
    }
}
