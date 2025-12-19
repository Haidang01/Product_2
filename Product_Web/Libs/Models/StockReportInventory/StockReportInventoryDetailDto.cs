using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.StockReportInventory
{
    public class StockReportInventoryDetailDto
    {
        public string Product {  get; set; }
        public string Warehouse { get; set; }
        public string Location { get; set; }
        public string LotNo { get; set; }
        public string QuantityStock { get; set; }
        public string StockInDate { get; set; }
    }
}
