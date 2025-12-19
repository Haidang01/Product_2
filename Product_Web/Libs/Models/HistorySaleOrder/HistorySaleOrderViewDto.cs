using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.HistorySaleOrder
{
    public class HistorySaleOrderViewDto
    {
        public int Id { get; set; }
        public string PoNo { get; set; }
        public string BranchCode { get; set; }
        public string ProductCode { get; set; }
        public string CustomerProductCode { get; set; }
        public string ProductName { get; set; }
        public string Price { get; set; }
        public string Amount { get; set; }
        public string QuantityPlan { get; set; }
        public string QuantityReal { get; set; }
        public string QuantityRemain { get; set; }
        public string PoDate { get; set; }
        public string DeliveryDate { get; set; }
        public string CustomerName { get; set; }
        public string Status { get; set; }
    }
}
