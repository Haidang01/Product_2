using System.Collections.Generic;
using Libs.Models.Commons;

namespace Libs.Models.ProduceInDetail
{
    public class ProduceInDetailViewModel
    {
        public int Id { get; set; }

        public string WoCode { get; set; }

        public List<ComboboxModel> WoNo { get; set; }

        public string ProductCode { get; set; }

        public List<ComboboxModel> Products { get; set; }

        public string QuantityPlan { get; set; }

        public string Quantity { get; set; }

        public string QuantityNG { get; set; }

        public string Remaining { get; set; }

        public string ScanDate { get; set; }

        public string MinDate { get; set; }

        public string MaxDate { get; set; }

        public string WoDate { get; set; }

        public string WarehouseCode { get; set; }

        public string LotNo { get; set; }

        public List<ComboboxModel> Warehouses { get; set; }

        public string Classification { get; set; }

        public string Status { get; set; }

        public List<ComboboxModel> StatusLs { get; set; }

        public string ProcessCode { get; set; }

        public string NumberProcess { get; set; }
    }
}
