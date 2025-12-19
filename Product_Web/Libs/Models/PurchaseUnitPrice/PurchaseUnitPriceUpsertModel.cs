using System;

namespace Libs.Models.MasterPurchasePrice
{
    public class MasterPurchasePriceUpsertModel
    {
        public int Id { get; set; }

        public string Code { get; set; }

        public string Vendor { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public decimal? MinQty { get; set; }

        public decimal? SAmount { get; set; }

        //public string Warehouse { get; set; }

        public decimal? Amount { get; set; }

        public decimal? TaxRate { get; set; }

        public int TaxKbn { get; set; }
        public string TaxKbnStr { get; set; }
    }
}
