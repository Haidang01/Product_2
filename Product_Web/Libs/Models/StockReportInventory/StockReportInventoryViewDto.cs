using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.StockReportInventory
{
    public class StockReportInventoryViewDto
    {
        public int Id { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string WarehouseCode { get; set; }
        public string Warehouse { get;set; }
        public string StartQty { get;set; }
        public string StockInQty { get;set; }
        public string QuantityNG { get; set; }
        public string StockOutQty { get; set; }
        public string EndQty { get; set; }
        public string Period {  get; set; }
        public string StockInDate { get; set; }
        public string Factory { get; set; }
        public string Department { get; set; }
        public string? QuantityStockMin { get; set; }
        public string? QuantityStockMax { get; set; }
        public string LogCreate { get; set; }
        public string LogUpdate { get; set; }
    }
}
