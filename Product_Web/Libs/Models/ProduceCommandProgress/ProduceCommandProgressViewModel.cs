using System;
using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.ProduceInstructionProgress
{
    public class ProduceInstructionProgressViewModel
    {
        public int Id { get; set; }

        public string ShipNo { get; set; }

        public string BranchCode { get; set; }
        public string WorkNo { get; set; }

        public string ProductCode { get; set; }


        public string QuantityPlan { get; set; }

        public string Quantity { get; set; }

        public string PlanDate { get; set; }

        public string ReleasedDate { get; set; }

        public string Status { get; set; }

        public string Type { get; set; }
        public string MachineCode { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
    }
}
