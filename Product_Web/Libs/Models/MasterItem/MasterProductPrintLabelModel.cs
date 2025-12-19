using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.MasterItem
{
    public class MasterProductPrintLabelModel
    {
        public int Stt { get; set; }
        public string ProductCode = string.Empty;
        public string ProductName = string.Empty;
        public string LotNo = string.Empty;
        public string QuantityPerCarton = string.Empty;
        public string Quantity = string.Empty;
        public int LabelOrder;
        public byte[] QrCode;
    }
}
