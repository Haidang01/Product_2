using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Libs.Models.Commons;

namespace Libs.Models.StockTransferDetail
{
    public class StockTransferDetailViewModel
    {
        public int Id { get; set; }

        public string DeliveryNo { get; set; }

        public string ProductCode { get; set; }

        public List<ComboboxModel> Products { get; set; }

        public string QuantityPlan { get; set; }

        public string Quantity { get; set; }

        public string Remaining { get; set; }

        public string DeliveryDate { get; set; }

        public string WarehouseFrom { get; set; }

        public List<ComboboxModel> WarehouseFromLs { get; set; }

        public string WarehouseTo { get; set; }

        public List<ComboboxModel> WarehouseToLs { get; set; }
        public string LotNo { get; set; }
    }
}
