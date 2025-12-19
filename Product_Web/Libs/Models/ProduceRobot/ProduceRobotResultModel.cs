using System;

namespace Libs.Models.ProduceRobot
{
    public class ProduceRobotResultModel
    {
        public string MachineCode { get; set; }
        public string MachineStatusCode { get; set; }
        public string WoNo { get; set; }
        public string WarehouseCode { get; set; }
        public decimal QuantityPlan { get; set; }
        public decimal Quantity { get; set; }
        public decimal QuantityNg { get; set; }
    }
}
