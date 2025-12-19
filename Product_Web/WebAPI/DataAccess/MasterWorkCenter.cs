using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class MasterWorkCenter
    {
        public MasterWorkCenter()
        {
            InverseDepartment = new HashSet<MasterWorkCenter>();
            LabelPrintHistories = new HashSet<LabelPrintHistory>();
            MasterBomDepartments = new HashSet<MasterBom>();
            MasterBomWorkCenters = new HashSet<MasterBom>();
            MasterCustomerVendors = new HashSet<MasterCustomerVendor>();
            MasterErrors = new HashSet<MasterError>();
            MasterItemDepartments = new HashSet<MasterItem>();
            MasterItemWarehouseDefaults = new HashSet<MasterItem>();
            MasterItemWarehouseWithdrawals = new HashSet<MasterItem>();
            MasterItemWorkCenters = new HashSet<MasterItem>();
            MasterLocationDepartments = new HashSet<MasterLocation>();
            MasterLocationWarehouses = new HashSet<MasterLocation>();
            MasterMachines = new HashSet<MasterMachine>();
            MasterMolds = new HashSet<MasterMold>();
            MasterProcessDepartments = new HashSet<MasterProcess>();
            MasterProcessWorkCenters = new HashSet<MasterProcess>();
            MasterProduceTimes = new HashSet<MasterProduceTime>();
            MasterProductGroups = new HashSet<MasterProductGroup>();
            MasterProductProcessDetailDepartments = new HashSet<MasterProductProcessDetail>();
            MasterProductProcessDetailWorkCenters = new HashSet<MasterProductProcessDetail>();
            MasterProductProcesses = new HashSet<MasterProductProcess>();
            MasterProductTypes = new HashSet<MasterProductType>();
            MasterPurchasePriceDepartments = new HashSet<MasterPurchasePrice>();
            MasterPurchasePriceFactoryNavigations = new HashSet<MasterPurchasePrice>();
            MasterSalePriceDepartments = new HashSet<MasterSalePrice>();
            MasterSalePriceFactoryNavigations = new HashSet<MasterSalePrice>();
            ProduceInDepartments = new HashSet<ProduceIn>();
            ProduceInWarehouses = new HashSet<ProduceIn>();
            ProduceInstructionBatchNos = new HashSet<ProduceInstructionBatchNo>();
            ProduceInstructionDepartments = new HashSet<ProduceInstruction>();
            ProduceInstructionWarehouseDefaults = new HashSet<ProduceInstruction>();
            ProduceTransferDepartments = new HashSet<ProduceTransfer>();
            ProduceTransferFactoryNavigations = new HashSet<ProduceTransfer>();
            ProduceTransferFromWarehouses = new HashSet<ProduceTransfer>();
            ProduceTransferToWarehouses = new HashSet<ProduceTransfer>();
            ProduceWithdrawalDepartments = new HashSet<ProduceWithdrawal>();
            ProduceWithdrawalDetailDepartments = new HashSet<ProduceWithdrawalDetail>();
            ProduceWithdrawalDetailWarehouses = new HashSet<ProduceWithdrawalDetail>();
            ProduceWithdrawalFromWarehouses = new HashSet<ProduceWithdrawal>();
            ProduceWithdrawalToWarehouses = new HashSet<ProduceWithdrawal>();
            PurchaseOrderDepartments = new HashSet<PurchaseOrder>();
            PurchaseOrderWarehouseDefaults = new HashSet<PurchaseOrder>();
            SaleOrderDepartments = new HashSet<SaleOrder>();
            SaleOrderWarehouseDefaults = new HashSet<SaleOrder>();
            StockFirstDepartments = new HashSet<StockFirst>();
            StockFirstWarehouses = new HashSet<StockFirst>();
            StockInDepartments = new HashSet<StockIn>();
            StockInWarehouses = new HashSet<StockIn>();
            StockInventoryDepartments = new HashSet<StockInventory>();
            StockInventoryWarehouses = new HashSet<StockInventory>();
            StockOutDepartments = new HashSet<StockOut>();
            StockOutWarehouses = new HashSet<StockOut>();
            StockReportDetailDepartments = new HashSet<StockReportDetail>();
            StockReportDetailWarehouses = new HashSet<StockReportDetail>();
            StockReportLogDepartments = new HashSet<StockReportLog>();
            StockReportLogFromWarehouses = new HashSet<StockReportLog>();
            StockReportLogToWarehouses = new HashSet<StockReportLog>();
            StockTransferDepartments = new HashSet<StockTransfer>();
            StockTransferFromWarehouses = new HashSet<StockTransfer>();
            StockTransferToWarehouses = new HashSet<StockTransfer>();
            UserAccountDepartments = new HashSet<UserAccount>();
            UserAccountFactoryNavigations = new HashSet<UserAccount>();
            UserConfigs = new HashSet<UserConfig>();
            UserGroupPermissions = new HashSet<UserGroupPermission>();
            UserGroups = new HashSet<UserGroup>();
        }

        public Guid Id { get; set; }
        public string WorkCenterCode { get; set; }
        public string WorkCenterName { get; set; }
        public string Classification { get; set; }
        public string WorkCenterGroup { get; set; }
        public string WarehouseType { get; set; }
        public string Description { get; set; }
        public decimal? ProcessingFee { get; set; }
        public string Image { get; set; }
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
        public virtual ICollection<MasterWorkCenter> InverseDepartment { get; set; }
        public virtual ICollection<LabelPrintHistory> LabelPrintHistories { get; set; }
        public virtual ICollection<MasterBom> MasterBomDepartments { get; set; }
        public virtual ICollection<MasterBom> MasterBomWorkCenters { get; set; }
        public virtual ICollection<MasterCustomerVendor> MasterCustomerVendors { get; set; }
        public virtual ICollection<MasterError> MasterErrors { get; set; }
        public virtual ICollection<MasterItem> MasterItemDepartments { get; set; }
        public virtual ICollection<MasterItem> MasterItemWarehouseDefaults { get; set; }
        public virtual ICollection<MasterItem> MasterItemWarehouseWithdrawals { get; set; }
        public virtual ICollection<MasterItem> MasterItemWorkCenters { get; set; }
        public virtual ICollection<MasterLocation> MasterLocationDepartments { get; set; }
        public virtual ICollection<MasterLocation> MasterLocationWarehouses { get; set; }
        public virtual ICollection<MasterMachine> MasterMachines { get; set; }
        public virtual ICollection<MasterMold> MasterMolds { get; set; }
        public virtual ICollection<MasterProcess> MasterProcessDepartments { get; set; }
        public virtual ICollection<MasterProcess> MasterProcessWorkCenters { get; set; }
        public virtual ICollection<MasterProduceTime> MasterProduceTimes { get; set; }
        public virtual ICollection<MasterProductGroup> MasterProductGroups { get; set; }
        public virtual ICollection<MasterProductProcessDetail> MasterProductProcessDetailDepartments { get; set; }
        public virtual ICollection<MasterProductProcessDetail> MasterProductProcessDetailWorkCenters { get; set; }
        public virtual ICollection<MasterProductProcess> MasterProductProcesses { get; set; }
        public virtual ICollection<MasterProductType> MasterProductTypes { get; set; }
        public virtual ICollection<MasterPurchasePrice> MasterPurchasePriceDepartments { get; set; }
        public virtual ICollection<MasterPurchasePrice> MasterPurchasePriceFactoryNavigations { get; set; }
        public virtual ICollection<MasterSalePrice> MasterSalePriceDepartments { get; set; }
        public virtual ICollection<MasterSalePrice> MasterSalePriceFactoryNavigations { get; set; }
        public virtual ICollection<ProduceIn> ProduceInDepartments { get; set; }
        public virtual ICollection<ProduceIn> ProduceInWarehouses { get; set; }
        public virtual ICollection<ProduceInstructionBatchNo> ProduceInstructionBatchNos { get; set; }
        public virtual ICollection<ProduceInstruction> ProduceInstructionDepartments { get; set; }
        public virtual ICollection<ProduceInstruction> ProduceInstructionWarehouseDefaults { get; set; }
        public virtual ICollection<ProduceTransfer> ProduceTransferDepartments { get; set; }
        public virtual ICollection<ProduceTransfer> ProduceTransferFactoryNavigations { get; set; }
        public virtual ICollection<ProduceTransfer> ProduceTransferFromWarehouses { get; set; }
        public virtual ICollection<ProduceTransfer> ProduceTransferToWarehouses { get; set; }
        public virtual ICollection<ProduceWithdrawal> ProduceWithdrawalDepartments { get; set; }
        public virtual ICollection<ProduceWithdrawalDetail> ProduceWithdrawalDetailDepartments { get; set; }
        public virtual ICollection<ProduceWithdrawalDetail> ProduceWithdrawalDetailWarehouses { get; set; }
        public virtual ICollection<ProduceWithdrawal> ProduceWithdrawalFromWarehouses { get; set; }
        public virtual ICollection<ProduceWithdrawal> ProduceWithdrawalToWarehouses { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrderDepartments { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrderWarehouseDefaults { get; set; }
        public virtual ICollection<SaleOrder> SaleOrderDepartments { get; set; }
        public virtual ICollection<SaleOrder> SaleOrderWarehouseDefaults { get; set; }
        public virtual ICollection<StockFirst> StockFirstDepartments { get; set; }
        public virtual ICollection<StockFirst> StockFirstWarehouses { get; set; }
        public virtual ICollection<StockIn> StockInDepartments { get; set; }
        public virtual ICollection<StockIn> StockInWarehouses { get; set; }
        public virtual ICollection<StockInventory> StockInventoryDepartments { get; set; }
        public virtual ICollection<StockInventory> StockInventoryWarehouses { get; set; }
        public virtual ICollection<StockOut> StockOutDepartments { get; set; }
        public virtual ICollection<StockOut> StockOutWarehouses { get; set; }
        public virtual ICollection<StockReportDetail> StockReportDetailDepartments { get; set; }
        public virtual ICollection<StockReportDetail> StockReportDetailWarehouses { get; set; }
        public virtual ICollection<StockReportLog> StockReportLogDepartments { get; set; }
        public virtual ICollection<StockReportLog> StockReportLogFromWarehouses { get; set; }
        public virtual ICollection<StockReportLog> StockReportLogToWarehouses { get; set; }
        public virtual ICollection<StockTransfer> StockTransferDepartments { get; set; }
        public virtual ICollection<StockTransfer> StockTransferFromWarehouses { get; set; }
        public virtual ICollection<StockTransfer> StockTransferToWarehouses { get; set; }
        public virtual ICollection<UserAccount> UserAccountDepartments { get; set; }
        public virtual ICollection<UserAccount> UserAccountFactoryNavigations { get; set; }
        public virtual ICollection<UserConfig> UserConfigs { get; set; }
        public virtual ICollection<UserGroupPermission> UserGroupPermissions { get; set; }
        public virtual ICollection<UserGroup> UserGroups { get; set; }
    }
}
