using System;
using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.ProduceInstruction
{
    public class ProduceInstructionUpsertModel
    {
        public int Id { get; set; }

        public string ShipNo { get; set; }

        public string BranchCode { get; set; }

        public string WorkNo { get; set; }

        public string ProductCode { get; set; }

        public string ProductName { get; set; }

        public decimal QuantityPlan { get; set; }

        public decimal? Quantity { get; set; }

        public DateTime PlanDate { get; set; }

        public DateTime ReleasedDate { get; set; }

        public string Status { get; set; }

        public string Qrcode { get; set; }
        public string StatusStr { get; set; }

        public int UpdVersionNo { get; set; }

        public string User { get; set; }

        public string Type { get; set; }
        public string MachineCode { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
    }
}
