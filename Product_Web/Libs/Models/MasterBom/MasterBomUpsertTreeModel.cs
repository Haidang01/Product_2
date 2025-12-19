using Libs.Models.MasterProductProcess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.MasterBom
{
    public class MasterBomUpsertTreeModel
    {
        public int Id { get; set; }
        public string ProductParentCode { get; set; }
        public string Version { get; set; }
        public string Formula { get; set; }
        public string Classification { get; set; }

        public List<BomDetails> DataTable { get; set; }

        public List<int> ListDeletedId { get; set; } = new List<int>();
    }
    public class BomDetails
    {
        public Guid Id { get; set; }
        public string ProductChildCode { get; set; }
        public string BomType { get; set; }

        public string Ratio { get; set; }

        public decimal UsageRate { get; set; }

        public string Manufactor { get; set; }

        public string Unit { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int UpdVersionNo { get; set; }

        public string User { get; set; }

        public string QuantityNG { get; set; }

        public string RatioNG { get; set; }
        public string Remark { get; set; }
    }
}
