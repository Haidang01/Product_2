using Libs.Models.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.StockInventory
{
    public class StockInventoryViewModel
    {
        public int Id { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string InventoryDate { get; set; }
        public decimal? Quantity { get; set; }
        public string LotNo { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
        public List<ComboboxModel> InventoryDates { get; set; }
    }
}
