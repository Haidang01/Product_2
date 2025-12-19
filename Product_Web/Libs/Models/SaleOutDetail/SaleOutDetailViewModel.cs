using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.SaleOutDetail
{
    public class SaleOutDetailViewModel
    {
        public int Id { get; set; }

        public string SoNo { get; set; }

        public string BranchCode { get; set; }

        public string ProductCode { get; set; }

        public List<ComboboxModel> Products { get; set; }

        public string QuantityPlan { get; set; }

        public string Quantity { get; set; }

        public string Remaining { get; set; }

        public string DeliveryDate { get; set; }

        public string WarehouseCode { get; set; }

        public List<ComboboxModel> Warehouses { get; set; }

        public string CustomerCode { get; set; }

        public List<ComboboxModel> Customers { get; set; }

        public string DeliveryPlace { get; set; }

        public string LotNo { get; set; }

        public string Price { get; set; }

        public string Amount { get; set; }

        public string MinDate { get; set; }

        public string MaxDate { get; set; }
    }
}
