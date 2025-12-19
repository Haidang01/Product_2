using Libs.Models.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.MasterBom
{
    public class MasterBomTreeUpdateModel
    {
        public int Id { get; set; }
        public string ProductParentCode { get; set; }

        public List<BomUpdateDetails> BomUpdateDetails { get; set; }

        public List<ComboboxModel> ProductParents { get; set; } = new List<ComboboxModel>();

        public List<ComboboxModel> ProductChilds { get; set; } = new List<ComboboxModel>();

        public List<ComboboxModel> WorkCenters { get; set; } = new List<ComboboxModel>();

        public string UnitCode { get; set; }
        public string Classification {  get; set; }

        public List<ComboboxModel> Versions { get; set; } = new List<ComboboxModel>();

        public List<ComboboxModel> Unit { get; set; } = new List<ComboboxModel>();
        public string Version { get; set; }
        public string Formula { get; set; }
    }

    public class BomUpdateDetails
    {
        public int Id { get; set; }
        public string ProductChildCode { get; set; }

        public string Ratio { get; set; }

        public string UsageRate { get; set; }

        public string WorkCenter { get; set; }
        public string Manufactor { get; set; }

        public string Unit { get; set; }

        public string StartDate { get; set; }

        public string EndDate { get; set; }

        public int UpdVersionNo { get; set; }

        public string User { get; set; }

        public string QuantityNG { get; set; }

        public string RatioNG { get; set; }
        public string Classification { get; set; }
        public string Version { get; set; }
        public string BomType { get; set; }
    }
}
