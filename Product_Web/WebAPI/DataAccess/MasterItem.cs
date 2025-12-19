using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class MasterItem
    {
        public MasterItem()
        {
            LabelPrintHistories = new HashSet<LabelPrintHistory>();
            MasterBomProductChildren = new HashSet<MasterBom>();
            MasterBomProductFinals = new HashSet<MasterBom>();
            MasterBomProductParents = new HashSet<MasterBom>();
            MasterProduceTimes = new HashSet<MasterProduceTime>();
            MasterProductProcessDetails = new HashSet<MasterProductProcessDetail>();
            MasterProductProcesses = new HashSet<MasterProductProcess>();
            MasterPurchasePriceProducts = new HashSet<MasterPurchasePrice>();
            MasterPurchasePriceVendors = new HashSet<MasterPurchasePrice>();
            MasterSalePriceCustomers = new HashSet<MasterSalePrice>();
            MasterSalePriceProducts = new HashSet<MasterSalePrice>();
            ProduceInErrorProductErrors = new HashSet<ProduceInError>();
            ProduceInErrorProductNgs = new HashSet<ProduceInError>();
            ProduceIns = new HashSet<ProduceIn>();
            ProduceInstructions = new HashSet<ProduceInstruction>();
            ProduceTransferProductParents = new HashSet<ProduceTransfer>();
            ProduceTransferProducts = new HashSet<ProduceTransfer>();
            ProduceWithdrawalDetailProductParents = new HashSet<ProduceWithdrawalDetail>();
            ProduceWithdrawalDetailProducts = new HashSet<ProduceWithdrawalDetail>();
            ProduceWithdrawalProductParents = new HashSet<ProduceWithdrawal>();
            ProduceWithdrawalProducts = new HashSet<ProduceWithdrawal>();
            PurchaseOrderProducts = new HashSet<PurchaseOrder>();
            PurchaseOrderVendors = new HashSet<PurchaseOrder>();
            SaleOrderCustomers = new HashSet<SaleOrder>();
            SaleOrderProducts = new HashSet<SaleOrder>();
            StockFirsts = new HashSet<StockFirst>();
            StockInCustomers = new HashSet<StockIn>();
            StockInProducts = new HashSet<StockIn>();
            StockInVendors = new HashSet<StockIn>();
            StockInventories = new HashSet<StockInventory>();
            StockOutCustomers = new HashSet<StockOut>();
            StockOutProducts = new HashSet<StockOut>();
            StockOutVendors = new HashSet<StockOut>();
            StockReportDetails = new HashSet<StockReportDetail>();
            StockReportLogs = new HashSet<StockReportLog>();
            StockTransfers = new HashSet<StockTransfer>();
        }

        public Guid Id { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string CustomerProductCode { get; set; }
        public string Unit { get; set; }
        public string Specification { get; set; }
        public Guid? ProductGroupId { get; set; }
        public Guid? ProductTypeId { get; set; }
        public string StockOutType { get; set; }
        public Guid? WorkCenterId { get; set; }
        public Guid? WarehouseDefaultId { get; set; }
        public Guid? WarehouseWithdrawalId { get; set; }
        public int? QuantityPerCarton { get; set; }
        public int? CartonPerPallet { get; set; }
        public decimal? QuantityStockMin { get; set; }
        public decimal? QuantityStockMax { get; set; }
        public Guid? MoldId { get; set; }
        public int? ExpiryDays { get; set; }
        public bool? IsPrintedRfid { get; set; }
        public string RfidCode { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? FactoryId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string UpdatedBy { get; set; }
        public int? UpdatedVersionNo { get; set; }
        public string UpdatedDescription { get; set; }

        public virtual MasterWorkCenter Department { get; set; }
        public virtual MasterFactory Factory { get; set; }
        public virtual MasterMold Mold { get; set; }
        public virtual MasterProductGroup ProductGroup { get; set; }
        public virtual MasterProductType ProductType { get; set; }
        public virtual MasterWorkCenter WarehouseDefault { get; set; }
        public virtual MasterWorkCenter WarehouseWithdrawal { get; set; }
        public virtual MasterWorkCenter WorkCenter { get; set; }
        public virtual ICollection<LabelPrintHistory> LabelPrintHistories { get; set; }
        public virtual ICollection<MasterBom> MasterBomProductChildren { get; set; }
        public virtual ICollection<MasterBom> MasterBomProductFinals { get; set; }
        public virtual ICollection<MasterBom> MasterBomProductParents { get; set; }
        public virtual ICollection<MasterProduceTime> MasterProduceTimes { get; set; }
        public virtual ICollection<MasterProductProcessDetail> MasterProductProcessDetails { get; set; }
        public virtual ICollection<MasterProductProcess> MasterProductProcesses { get; set; }
        public virtual ICollection<MasterPurchasePrice> MasterPurchasePriceProducts { get; set; }
        public virtual ICollection<MasterPurchasePrice> MasterPurchasePriceVendors { get; set; }
        public virtual ICollection<MasterSalePrice> MasterSalePriceCustomers { get; set; }
        public virtual ICollection<MasterSalePrice> MasterSalePriceProducts { get; set; }
        public virtual ICollection<ProduceInError> ProduceInErrorProductErrors { get; set; }
        public virtual ICollection<ProduceInError> ProduceInErrorProductNgs { get; set; }
        public virtual ICollection<ProduceIn> ProduceIns { get; set; }
        public virtual ICollection<ProduceInstruction> ProduceInstructions { get; set; }
        public virtual ICollection<ProduceTransfer> ProduceTransferProductParents { get; set; }
        public virtual ICollection<ProduceTransfer> ProduceTransferProducts { get; set; }
        public virtual ICollection<ProduceWithdrawalDetail> ProduceWithdrawalDetailProductParents { get; set; }
        public virtual ICollection<ProduceWithdrawalDetail> ProduceWithdrawalDetailProducts { get; set; }
        public virtual ICollection<ProduceWithdrawal> ProduceWithdrawalProductParents { get; set; }
        public virtual ICollection<ProduceWithdrawal> ProduceWithdrawalProducts { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrderProducts { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrderVendors { get; set; }
        public virtual ICollection<SaleOrder> SaleOrderCustomers { get; set; }
        public virtual ICollection<SaleOrder> SaleOrderProducts { get; set; }
        public virtual ICollection<StockFirst> StockFirsts { get; set; }
        public virtual ICollection<StockIn> StockInCustomers { get; set; }
        public virtual ICollection<StockIn> StockInProducts { get; set; }
        public virtual ICollection<StockIn> StockInVendors { get; set; }
        public virtual ICollection<StockInventory> StockInventories { get; set; }
        public virtual ICollection<StockOut> StockOutCustomers { get; set; }
        public virtual ICollection<StockOut> StockOutProducts { get; set; }
        public virtual ICollection<StockOut> StockOutVendors { get; set; }
        public virtual ICollection<StockReportDetail> StockReportDetails { get; set; }
        public virtual ICollection<StockReportLog> StockReportLogs { get; set; }
        public virtual ICollection<StockTransfer> StockTransfers { get; set; }
    }
}
