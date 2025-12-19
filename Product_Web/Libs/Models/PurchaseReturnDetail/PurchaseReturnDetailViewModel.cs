using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.PurchaseReturnDetail
{
    public class PurchaseReturnDetailViewModel
    {
        public int Id { get; set; }

        public string PoNo { get; set; }

        public string ProductCode { get; set; }

        public List<ComboboxModel> Products { get; set; }

        public string QuantityPlan { get; set; }

        public string Quantity { get; set; }

        public string QuantityNG { get; set; }

        public string Remaining { get; set; }

        public string ReturnDate { get; set; }

        public string Supplier { get; set; }

        public List<ComboboxModel> Suppliers { get; set; }

        public string Warehouse { get; set; }

        public string LotNo { get; set; }

        public List<ComboboxModel> Warehouses { get; set; }

        public string Classification { get; set; }

        public string Status { get; set; }

        public List<ComboboxModel> StatusLs { get; set; }

        public string Price { get; set; }

        public string Amount { get; set; }

        public string MinDate { get; set; }

        public string MaxDate { get; set; }
    }
}
