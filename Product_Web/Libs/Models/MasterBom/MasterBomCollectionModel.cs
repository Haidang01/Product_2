using System;
using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.MasterBom
{
    public class MasterBomCollectionModel
    {
        public string ProductParentCode { get; set; }
        public string ProductParent { get; set; }
        public string ProductChildCode { get; set; }
        public string ProductChild { get; set; }
        public string UsageRate { get; set; }
        public string DofU { get; set; }
        public string WorkCenter { get; set; }
        public string Unit { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string RatioNg { get; set; }
        public string QuantityNg { get; set; }
        public string Classification { get; set; }
    }
}