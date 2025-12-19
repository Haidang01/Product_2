using Libs.Models.InputType;
using System.Collections.Generic;

namespace Libs.Models.PurchaseReturn
{
    public class PurchaseReturnPoModel
    {
        public string PONo { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string RfidCode { get; set; }
        public decimal NumOfOrders { get; set; }
        public decimal Quantity { get; set; }
        public string SupplierCode { get; set; }
        public System.DateTime OrderDate { get; set; }
        public System.DateTime DeliveryDate { get; set; }
        public List<InputStatusModel> ListStatus { get; set; }
    }
}
