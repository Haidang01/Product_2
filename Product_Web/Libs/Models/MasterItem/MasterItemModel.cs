namespace Libs.Models.MasterItem
{
    public class MasterItemModel
    {
        public int Id { get; set; }

        public string ProductCode { get; set; }

        public string CustomerProductCode { get; set; }

        public string ProductName { get; set; }

        public object WorkCenterLs { get; set; }

        public string WorkCenter { get; set; }

        public string Unit { get; set; }

        public string Classification { get; set; }

        public object ClassificationLs { get; set; }

        public object Molds { get; set; }

        public string Mold { get; set; }

        public string Specifications { get; set; }

        public string WarehouseCode { get; set; }

        public object WarehouseLs { get; set; }

        public string WithdrawalCode { get; set; }

        public object WithdrawalLs { get; set; }

        public string StockOutType { get; set; }

        public object StockOutTypeLs { get; set; }
    }
}
