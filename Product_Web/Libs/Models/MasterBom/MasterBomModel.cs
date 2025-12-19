using System;
using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.MasterBom
{
    public class MasterBomModel
    {
        public Guid Id { get; set; }

        public string ProductParent { get; set; }

        public List<ComboboxModel> ProductParents { get; set; } = new List<ComboboxModel>();
        public List<ComboboxModel> ProductParentBoms { get; set; } = new List<ComboboxModel>();

        public string ProductChild { get; set; }

        public List<ComboboxModel> ProductChilds { get; set; } = new List<ComboboxModel>();

        public string Ratio { get; set; }

        public string UsageRate { get; set; }

        public string WorkCenterCode { get; set; }

        public List<ComboboxModel> WorkCenter { get; set; } = new List<ComboboxModel>();

        public string UnitCode { get; set; }

        public List<ComboboxModel> Unit { get; set; } = new List<ComboboxModel>();

        public string StartDate { get; set; }

        public string EndDate { get; set; }

        public string QuantityNG { get; set; }

        public string RatioNG { get; set; }
        public List<ComboboxModel> BomTypes { get; set; }
    }
}
