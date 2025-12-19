using Libs.Models.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.SaleOutDetail
{
    public class SaleOutDetailModelDto
    {
        public int Id { get; set; }
        public string PoNo { get; set; }
        public string BranchCode { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string QuantityPlan { get; set; }
        public string Quantity { get; set; }
        public string Remaining { get; set; }
        public string NumberOutputed { get; set; }
        public DateTime AddDate { get; set; }
        public string DeliveryDate { get; set; }
        public string Warehouse { get; set; }
        public string Customer { get; set; }
        public string DeliveryPlace { get; set; }
        public string LotNo { get; set; }
        public string Price { get; set; }
        public string Amount { get; set; }
        public string Factory { get; set; }
        public string Department { get; set; }
        public string LogCreate { get; set; }
        public string LogUpdate { get; set; }
    }
}
