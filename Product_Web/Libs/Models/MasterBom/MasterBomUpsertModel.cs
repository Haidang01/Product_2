using System;

namespace Libs.Models.MasterBom
{
    public class MasterBomUpsertModel
    {
        public int Id { get; set; }
        public string ProductParentCode { get; set; }
        public string ProductChildCode { get; set; }

        public string Ratio { get; set; }

        public string UsageRate { get; set; }

        public string WorkCenter { get; set; }

        public string Unit { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int? UpdVersionNo { get; set; }

        public string User { get; set; }

        public string QuantityNG { get; set; }

        public string RatioNG { get; set; }
    }
}
