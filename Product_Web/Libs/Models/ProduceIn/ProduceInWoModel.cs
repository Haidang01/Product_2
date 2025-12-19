using Libs.Models.InputType;
using System;
using System.Collections.Generic;

namespace Libs.Models.ProduceIn
{
    public class ProduceInWoModel
    {
        public string WONo { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string RfidCode { get; set; }
        public string WarehouseCode { get; set; }
        public decimal QuantityPlan { get; set; }
        public decimal Quantity { get; set; }
        public decimal Remaining { get; set; }
        public string ScanDate { get; set; }
        public string WODate { get; set; }
        public string Status { get; set; }
        public string Classification { get; set; }
        public string ProcessCode { get; set; }
        public string NumberProcess { get; set; }
        public List<InputStatusModel> ListStatus { get; set; }
        public List<ProduceInProcessModel> ListProcess { get; set; }
        public string MachineCode { get; set; }
        public string SaleOrderCode { get; set; }
        public string BranchCode { get; set; }
    }
}
