using System;

namespace Libs.Models.MasterSalePrice
{
    public class SalePriceUpsertModel
    {
        public int Id { get; set; }

        public string ProductCode { get; set; }

        public string CustomerCode { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public decimal? MinQty { get; set; }

        public decimal? AAmount { get; set; }

        //public string Warehouse { get; set; }

        public decimal? Amount { get; set; }

        public decimal? TaxRate { get; set; }

        public int  TaxKbn { get; set; }

        public string TaxKbnStr { get; set; }
    }
}
