using Libs.Models.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.StockInventory
{
    public class StockInventoryViewDto
    {
        public int Id { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal? QuantityStock { get; set; }
        public decimal? QuantityCheck { get; set; }
        public string InventoryDate { get; set; }
        public string Quantity { get; set; }
        public string LotNo { get; set; }
        public string WarehouseCode { get; set; }
        public string Warehouse { get; set; }
        public string Factory { get; set; }
        public string Department { get; set; }
        public string LogCreate { get; set; }
        public string LogUpdate { get; set; }
    }
}
