using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class MasterFactory
    {
        public MasterFactory()
        {
            LabelPrintHistories = new HashSet<LabelPrintHistory>();
            MasterBoms = new HashSet<MasterBom>();
            MasterCustomerVendors = new HashSet<MasterCustomerVendor>();
            MasterErrors = new HashSet<MasterError>();
            MasterItems = new HashSet<MasterItem>();
            MasterLocations = new HashSet<MasterLocation>();
            MasterMachines = new HashSet<MasterMachine>();
            MasterMolds = new HashSet<MasterMold>();
            MasterProcesses = new HashSet<MasterProcess>();
            MasterProduceTimes = new HashSet<MasterProduceTime>();
            MasterProductGroups = new HashSet<MasterProductGroup>();
            MasterProductProcessDetails = new HashSet<MasterProductProcessDetail>();
            MasterProductProcesses = new HashSet<MasterProductProcess>();
            MasterProductTypes = new HashSet<MasterProductType>();
            MasterPurchasePrices = new HashSet<MasterPurchasePrice>();
            MasterSalePrices = new HashSet<MasterSalePrice>();
            MasterWorkCenters = new HashSet<MasterWorkCenter>();
            ProduceIns = new HashSet<ProduceIn>();
            ProduceInstructionBatchNos = new HashSet<ProduceInstructionBatchNo>();
            ProduceInstructions = new HashSet<ProduceInstruction>();
            ProduceTransfers = new HashSet<ProduceTransfer>();
            ProduceWithdrawalDetails = new HashSet<ProduceWithdrawalDetail>();
            ProduceWithdrawals = new HashSet<ProduceWithdrawal>();
            PurchaseOrders = new HashSet<PurchaseOrder>();
            SaleOrders = new HashSet<SaleOrder>();
            StockFirsts = new HashSet<StockFirst>();
            StockIns = new HashSet<StockIn>();
            StockInventories = new HashSet<StockInventory>();
            StockOuts = new HashSet<StockOut>();
            StockReportDetails = new HashSet<StockReportDetail>();
            StockReportLogs = new HashSet<StockReportLog>();
            StockTransfers = new HashSet<StockTransfer>();
            UserAccounts = new HashSet<UserAccount>();
            UserConfigs = new HashSet<UserConfig>();
            UserGroupPermissions = new HashSet<UserGroupPermission>();
            UserGroups = new HashSet<UserGroup>();
        }

        public Guid Id { get; set; }
        public string FactoryCode { get; set; }
        public string FactoryName { get; set; }
        public string Telephone { get; set; }
        public string Address { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string UpdatedBy { get; set; }
        public int? UpdatedVersionNo { get; set; }
        public string UpdatedDescription { get; set; }

        public virtual ICollection<LabelPrintHistory> LabelPrintHistories { get; set; }
        public virtual ICollection<MasterBom> MasterBoms { get; set; }
        public virtual ICollection<MasterCustomerVendor> MasterCustomerVendors { get; set; }
        public virtual ICollection<MasterError> MasterErrors { get; set; }
        public virtual ICollection<MasterItem> MasterItems { get; set; }
        public virtual ICollection<MasterLocation> MasterLocations { get; set; }
        public virtual ICollection<MasterMachine> MasterMachines { get; set; }
        public virtual ICollection<MasterMold> MasterMolds { get; set; }
        public virtual ICollection<MasterProcess> MasterProcesses { get; set; }
        public virtual ICollection<MasterProduceTime> MasterProduceTimes { get; set; }
        public virtual ICollection<MasterProductGroup> MasterProductGroups { get; set; }
        public virtual ICollection<MasterProductProcessDetail> MasterProductProcessDetails { get; set; }
        public virtual ICollection<MasterProductProcess> MasterProductProcesses { get; set; }
        public virtual ICollection<MasterProductType> MasterProductTypes { get; set; }
        public virtual ICollection<MasterPurchasePrice> MasterPurchasePrices { get; set; }
        public virtual ICollection<MasterSalePrice> MasterSalePrices { get; set; }
        public virtual ICollection<MasterWorkCenter> MasterWorkCenters { get; set; }
        public virtual ICollection<ProduceIn> ProduceIns { get; set; }
        public virtual ICollection<ProduceInstructionBatchNo> ProduceInstructionBatchNos { get; set; }
        public virtual ICollection<ProduceInstruction> ProduceInstructions { get; set; }
        public virtual ICollection<ProduceTransfer> ProduceTransfers { get; set; }
        public virtual ICollection<ProduceWithdrawalDetail> ProduceWithdrawalDetails { get; set; }
        public virtual ICollection<ProduceWithdrawal> ProduceWithdrawals { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; }
        public virtual ICollection<SaleOrder> SaleOrders { get; set; }
        public virtual ICollection<StockFirst> StockFirsts { get; set; }
        public virtual ICollection<StockIn> StockIns { get; set; }
        public virtual ICollection<StockInventory> StockInventories { get; set; }
        public virtual ICollection<StockOut> StockOuts { get; set; }
        public virtual ICollection<StockReportDetail> StockReportDetails { get; set; }
        public virtual ICollection<StockReportLog> StockReportLogs { get; set; }
        public virtual ICollection<StockTransfer> StockTransfers { get; set; }
        public virtual ICollection<UserAccount> UserAccounts { get; set; }
        public virtual ICollection<UserConfig> UserConfigs { get; set; }
        public virtual ICollection<UserGroupPermission> UserGroupPermissions { get; set; }
        public virtual ICollection<UserGroup> UserGroups { get; set; }
    }
}
