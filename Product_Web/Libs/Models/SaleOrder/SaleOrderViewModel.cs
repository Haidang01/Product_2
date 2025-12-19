using System;
using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.SaleOrder
{
    public class SaleOrderViewModel
    {
        public int Id { get; set; }

        public string PoNo { get; set; }

        public string BranchCode { get; set; }

        public string ProductCode { get; set; }

        public List<ComboboxModel> ProductCodeLs { get; set; }

        public string CustomerProductCode { get; set; }

        public string ProductName { get; set; }

        public string QuantityPlan { get; set; }

        public string SOWarehouse { get; set; }

        public List<ComboboxModel> SOWarehouseLs { get; set; }

        public string PoDate { get; set; }

        public string DeliveryDate { get; set; }

        public string CustomerCode { get; set; }

        public List<ComboboxModel> CustomerNameLs { get; set; }

        public string Status { get; set; }

        public List<ComboboxModel> StatusLs { get; set; }

        public string Price { get; set; }

        public string Amount { get; set; }
    }
}
