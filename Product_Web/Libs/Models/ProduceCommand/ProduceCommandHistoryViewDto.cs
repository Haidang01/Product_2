using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.ProduceInstruction
{
    public class ProduceInstructionHistoryViewDto
    {
        public int Id { get; set; }
        public string ShipNo { get; set; }
        public string BranchCode { get; set; }
        public string WorkNo { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string WarehouseName { get; set; }
        public string MachineCode { get;set; }
        public string QuantityPlan { get; set; }
        public string Quantity { get; set; }
        public string PlanDate { get; set; }
        public string ReleasedDate { get; set; }
        public string Status { get; set; }
        public string IsCreatedTransfer { get; set; }
        public string Factory { get; set; }
        public string Department { get; set; }
        public string LogCreate { get; set; }
        public string LogUpdate { get; set; }
    }
}
