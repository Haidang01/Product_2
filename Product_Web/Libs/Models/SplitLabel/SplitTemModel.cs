using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.SplitLabel
{
    public class SplitTemModel
    {
        public string PO { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string CartonNo { get; set; }
        public decimal QuantityInitial { get; set; }
        public decimal Quantity { get; set; }
        public string LotNo { get; set; }
        public string Status { get; set; }
    }
}
