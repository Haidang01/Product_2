using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.MasterSalePrice
{
    public class SalePriceViewModel
    {
        public int Id { get; set; }

        public string ProductCode { get; set; }

        public List<ComboboxModel> ProductLs { get; set; } = new List<ComboboxModel>();

        public string CustomerCode { get; set; }

        public List<ComboboxModel> CustomerLs { get; set; } = new List<ComboboxModel>();

        public string StartDate { get; set; }

        public string EndDate { get; set; }

        public string MinQty { get; set; }

        public string AAmount { get; set; }

        //public string Warehouse { get; set; }

        //public List<ComboboxModel> Warehouses { get; set; } = new List<ComboboxModel>();

        public string Amount { get; set; }

        public decimal? TaxRate { get; set; }

        public string? TaxKbn { get; set; }

        public List<ComboboxModel> TaxKbnLs { get; set; } = new List<ComboboxModel>();
    }
}
