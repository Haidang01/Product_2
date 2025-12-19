using System;

namespace Libs.Models.ProduceRobot
{
    public class ProduceRobotRequestModel
    {
        public string WoNo { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal QuantityPlan { get; set; }
        public decimal QuantityProduced { get; set; }
        public decimal QuantityRemain { get; set; }
    }
}
