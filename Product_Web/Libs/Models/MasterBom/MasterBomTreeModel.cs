using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;

namespace EPS.Service.Dtos.Common
{
    public class MasterBomTreeModel
    {
        public int Id { get; set; }
        public string ProductParentCode { get; set; }
        public string Product { get; set; }

        public string DofU { get; set; }

        public string Ratio { get; set; }
        public string BomType { get; set; }

        public string UsageRate { get; set; }
        public string Quantity { get; set; }
        public string QuantityPercent { get; set; }

        public string Manufactor { get; set; }

        public string Unit { get; set; }

        public string StartDate { get; set; }

        public string EndDate { get; set; }

        public string User { get; set; }

        public string QuantityNG { get; set; }

        public string RatioNG { get; set; }
        public string ImagePath { get; set; }

        public List<MasterBomTreeModel> Children { get; set; }
        public string Classification { get; set; }
        public string ProductGroup { get; set; }
    }
}