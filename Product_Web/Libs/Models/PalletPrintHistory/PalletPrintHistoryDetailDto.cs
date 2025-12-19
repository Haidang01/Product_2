using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.PalletPrintHistory
{
    public class PalletPrintHistoryDetailDto
    {
        public string WoNo {  get; set; }
        public string PalletNo {  get; set; }
        public string ProductCode {  get; set; }
        public string ProductName {  get; set; }
        public string LotNo {  get; set; }
        public string LabelNo { get; set; }
        public string PrintDate { get; set; }
        public string QuantityCarton { get; set; }
        public string QuantityPerCarton { get; set; }
    }
}
