using System;
using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.ProduceTransferDetail
{
    public class ProduceTranserDetailViewModel
    {
        public int Id { get; set; }
        public string Wo { get; set; }
        public string So { get; set; }
        public string BranchCode { get; set; }
        public string ProductParent { get; set; }
        public string ProductParentCode { get; set; }
        public string Remaining { get; set; }
        public string Product { get; set; }
        public string QuantityPlan { get; set; }
        public string Quantity { get; set; }
        public string NumberOutput { get; set; }
        public string LotNo {  get; set; }
        public string TransferDate { get; set; }
        public string Warehouse { get; set; }
        public string WarehouseCode { get; set; }
        public List<ComboboxModel> Warehouses { get; set; }
        public string Destination { get; set; }
        public string StockOutType { get; set; }
        public string Factory { get; set; }
        public string Department { get; set; }
        public string LogCreate { get; set; }
        public string LogUpdate { get; set; }
    }
}
