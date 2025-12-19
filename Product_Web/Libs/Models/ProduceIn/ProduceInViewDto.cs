using Libs.Models.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.ProduceIn
{
    public class ProduceInViewDto
    {
        public int Id { get; set; }
        public string WoNo { get; set; }
        public string So { get; set; }
        public string BranchCode {  get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string MachineCode { get; set; }
        public string QuantityPlan { get; set; }
        public string Quantity { get; set; }
        public string QuantityNg { get; set; }
        public string RemainingQty { get; set; }
        public string NumberInputed { get; set; }
        public string LotNo { get; set; }
        public string ScanDate { get; set; }
        public string WoDate { get; set; }
        public string Warehouse { get; set; }
        public string ProcessCode { get; set; }
        public string Classification { get; set; }
        public string NumberProcess { get; set; }
        public string Status { get; set; }
        public string Factory { get; set; }
        public string Department { get; set; }
        public string LogCreate { get; set; }
        public string LogUpdate { get; set; }
        public double Percentage { get; set; }
    }
}
