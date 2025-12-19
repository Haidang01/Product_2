using Libs.Models.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Models.SaleOrder
{
    public class SaleOrderSearchDto
    {
        public int Id { get; set; }
        public string SoNo { get; set; }

        public string BranchCode { get; set; }

        public string ProductCode { get; set; }

        public string CustomerProductCode { get; set; }

        public string ProductName { get; set; }

        public string QuantityPlan { get; set; }

        public string SOWarehouse { get; set; }

        public string SoDate { get; set; }

        public string DeliveryDate { get; set; }

        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string Status { get; set; }

        public string Price { get; set; }

        public string Amount { get; set; }
        public string QuantityReal { get; set; }
        public string QuantityRemain { get; set; }
        public string Factory { get; set; }
        public string Department { get; set; }
        public string LogCreate { get; set; }
        public string LogUpdate { get; set; }
    }
}
