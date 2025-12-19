using Libs.Models.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.StockTransferDetail
{
    public class StockTransferDetailViewDto
    {
        public int Id { get; set; }

        public string DeliveryNo { get; set; }

        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string LotNo { get; set; }
        public string QuantityPlan { get; set; }

        public string Quantity { get; set; }

        public string RemainingQty { get; set; }
        public string NumberTransferred { get; set; }
        public string AddDate { get; set; }

        public string DeliveryDate { get; set; }

        public string WarehouseFrom { get; set; }
        public string WarehouseTo { get; set; }
        public string Factory { get; set; }
        public string Department { get; set; }
        public string LogCreate { get; set; }
        public string LogUpdate { get; set; }
        public string UpdateDescription { get; set; }
    }
}
