using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.MasterPurchasePrice
{
    public class MasterPurchasePriceViewModel
    {
        public int Id { get; set; }

        public string Code { get; set; }

        public List<ComboboxModel> Products { get; set; } = new List<ComboboxModel>();

        public string Vendor { get; set; }

        public List<ComboboxModel> Vendors { get; set; } = new List<ComboboxModel>();

        public string StartDate { get; set; }

        public string EndDate { get; set; }

        public string MinQty { get; set; }

        public string SAmount { get; set; }

        //public string Warehouse { get; set; }

        public List<ComboboxModel> Warehouses { get; set; } = new List<ComboboxModel>();

        public string Amount { get; set; }

        public decimal? TaxRate { get; set; }

        public string? TaxKbn { get; set; }

        public List<ComboboxModel> TaxKbnLs { get; set; } = new List<ComboboxModel>();
    }
}
