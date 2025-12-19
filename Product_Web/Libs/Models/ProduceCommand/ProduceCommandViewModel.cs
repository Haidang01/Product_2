using System;
using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.ProduceInstruction
{
    public class ProduceInstructionViewModel
    {
        public int Id { get; set; }

        public string ShipNo { get; set; }

        public List<ComboboxModel> ShipNoLs { get; set; }

        public string BranchCode { get; set; }

        public List<ComboboxModel> BranchCodeLs { get; set; }

        public string WorkNo { get; set; }

        public string ProductCode { get; set; }

        public List<ComboboxModel> Products { get; set; }

        public string QuantityPlan { get; set; }

        public string Quantity { get; set; }

        public string PlanDate { get; set; }

        public string ReleasedDate { get; set; }

        public string Status { get; set; }

        public List<ComboboxModel> StatusLs { get; set; }
        public List<ComboboxModel> Machines { get; set; }
        public List<ComboboxModel> Warehouses { get; set; }
        public List<ComboboxModel> WorkNos { get; set; }

        public string Type { get; set; }
        public List<ComboboxModel> Types { get; set; }
        public string MachineCode { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
    }
}
