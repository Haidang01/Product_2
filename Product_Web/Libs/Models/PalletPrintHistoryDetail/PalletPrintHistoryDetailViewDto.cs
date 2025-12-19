using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.PalletPrintHistoryDetail
{
    public class PalletPrintHistoryDetailViewDto
    {
        public int Id { get; set; }
        public string StockType { get; set; }
        public string StockNo { get; set; }
        public string StockDate { get; set; }
        public string Product {  get; set; }
        public string Warehouse { get; set; }
        public string LotNo { get; set; }
        public string QuantityIn { get; set; }
        public string QuantityOut { get; set; }
        public string QuantityNg { get; set; }
    }
}
