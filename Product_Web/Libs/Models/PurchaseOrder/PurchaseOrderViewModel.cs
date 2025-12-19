using System;
using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.PurchaseOrder
{
    public class PurchaseOrderViewModel
    {
        public int Id { get; set; }

        public string SoNo { get; set; }

        public List<ComboboxModel> SoNoLs { get; set; }

        public string BranchCode { get; set; }

        public List<ComboboxModel> BranchCodeLs { get; set; }

        public string PoNo { get; set; }

        public string ProductCode { get; set; }
        public string Product { get; set; }

        public List<ComboboxModel> Products { get; set; }
        public List<ComboboxModel> StatusLs { get; set; }

        public string QuantityPlan { get; set; }

        public string Type { get; set; }

        public string SupplierCode { get; set; }
        public string Supplier { get; set; }

        public List<ComboboxModel> Suppliers { get; set; }

        public List<ComboboxModel> Types { get; set; }
        public List<ComboboxModel> PoNos { get; set; }
        public string TypeView { get; set; }

        public string OrderDate { get; set; }

        public string DeliveryDate { get; set; }

        public string Price { get; set; }

        public string Amount { get; set; }
        public string Status { get; set; }
    }
}
