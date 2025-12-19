using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.SplitLabel
{
    public class PrintTemModel
    {
        //public string PoNo { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductType { get; set; }
        public string LotNo { get; set; }
        public decimal Quantity { get; set; }
        public string CartonNo { get; set; }
        public string Supplier { get; set; }
        public string Description { get; set; }
        public byte[] QRCode { get; set; }
    }
}
