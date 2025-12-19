using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.ProduceWithdrawal
{
    public class ProduceWithdrawalViewDto
    {
        public int Id { get; set; }
        public string Wo { get; set; }
        public string So { get; set; }
        public string BranchCode { get; set; }
        public string ProductParentCode { get; set; }
        public string ProductParentName { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string QuantityPlan { get; set; }
        public string UsageRate { get; set; }
        public string WarehouseName { get; set; }
        public string DestinationName { get; set; }
        public string WithdrawalDateTime { get; set; }
        public string Factory { get; set; }
        public string Department { get; set; }
        public string LogCreate { get; set; }
        public string LogUpdate { get; set; }

    }
}
