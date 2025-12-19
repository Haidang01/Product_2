using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace WebAPI.DataAccess
{
    public partial class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<DemoCccd> DemoCccds { get; set; }
        public virtual DbSet<LabelPrintHistory> LabelPrintHistories { get; set; }
        public virtual DbSet<LabelPrintHistoryDetail> LabelPrintHistoryDetails { get; set; }
        public virtual DbSet<MasterBom> MasterBoms { get; set; }
        public virtual DbSet<MasterCustomerVendor> MasterCustomerVendors { get; set; }
        public virtual DbSet<MasterError> MasterErrors { get; set; }
        public virtual DbSet<MasterFactory> MasterFactories { get; set; }
        public virtual DbSet<MasterItem> MasterItems { get; set; }
        public virtual DbSet<MasterLocation> MasterLocations { get; set; }
        public virtual DbSet<MasterMachine> MasterMachines { get; set; }
        public virtual DbSet<MasterMold> MasterMolds { get; set; }
        public virtual DbSet<MasterProcess> MasterProcesses { get; set; }
        public virtual DbSet<MasterProduceTime> MasterProduceTimes { get; set; }
        public virtual DbSet<MasterProductGroup> MasterProductGroups { get; set; }
        public virtual DbSet<MasterProductProcess> MasterProductProcesses { get; set; }
        public virtual DbSet<MasterProductProcessDetail> MasterProductProcessDetails { get; set; }
        public virtual DbSet<MasterProductType> MasterProductTypes { get; set; }
        public virtual DbSet<MasterPurchasePrice> MasterPurchasePrices { get; set; }
        public virtual DbSet<MasterSalePrice> MasterSalePrices { get; set; }
        public virtual DbSet<MasterWorkCenter> MasterWorkCenters { get; set; }
        public virtual DbSet<ProduceIn> ProduceIns { get; set; }
        public virtual DbSet<ProduceInError> ProduceInErrors { get; set; }
        public virtual DbSet<ProduceInstruction> ProduceInstructions { get; set; }
        public virtual DbSet<ProduceInstructionBatchNo> ProduceInstructionBatchNos { get; set; }
        public virtual DbSet<ProduceTransfer> ProduceTransfers { get; set; }
        public virtual DbSet<ProduceTransferDetail> ProduceTransferDetails { get; set; }
        public virtual DbSet<ProduceWithdrawal> ProduceWithdrawals { get; set; }
        public virtual DbSet<ProduceWithdrawalDetail> ProduceWithdrawalDetails { get; set; }
        public virtual DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public virtual DbSet<SaleOrder> SaleOrders { get; set; }
        public virtual DbSet<StockFirst> StockFirsts { get; set; }
        public virtual DbSet<StockIn> StockIns { get; set; }
        public virtual DbSet<StockInventory> StockInventories { get; set; }
        public virtual DbSet<StockOut> StockOuts { get; set; }
        public virtual DbSet<StockReportDetail> StockReportDetails { get; set; }
        public virtual DbSet<StockReportLog> StockReportLogs { get; set; }
        public virtual DbSet<StockTransfer> StockTransfers { get; set; }
        public virtual DbSet<StockTransferDetail> StockTransferDetails { get; set; }
        public virtual DbSet<SystemConstant> SystemConstants { get; set; }
        public virtual DbSet<SystemDictionary> SystemDictionaries { get; set; }
        public virtual DbSet<SystemMenu> SystemMenus { get; set; }
        public virtual DbSet<SystemOperationDelete> SystemOperationDeletes { get; set; }
        public virtual DbSet<SystemOperationExport> SystemOperationExports { get; set; }
        public virtual DbSet<SystemOperationExportDetail> SystemOperationExportDetails { get; set; }
        public virtual DbSet<SystemOperationExportFilter> SystemOperationExportFilters { get; set; }
        public virtual DbSet<SystemOperationModal> SystemOperationModals { get; set; }
        public virtual DbSet<SystemOperationModalDetail> SystemOperationModalDetails { get; set; }
        public virtual DbSet<SystemOperationSearchArea> SystemOperationSearchAreas { get; set; }
        public virtual DbSet<SystemOperationSearchManual> SystemOperationSearchManuals { get; set; }
        public virtual DbSet<SystemOperationUpload> SystemOperationUploads { get; set; }
        public virtual DbSet<SystemOperationUploadMapping> SystemOperationUploadMappings { get; set; }
        public virtual DbSet<SystemOperationUploadMappingItem> SystemOperationUploadMappingItems { get; set; }
        public virtual DbSet<SystemOperationUpsert> SystemOperationUpserts { get; set; }
        public virtual DbSet<SystemOperationUpsertMapping> SystemOperationUpsertMappings { get; set; }
        public virtual DbSet<SystemOperationUpsertMappingItem> SystemOperationUpsertMappingItems { get; set; }
        public virtual DbSet<SystemOperationView> SystemOperationViews { get; set; }
        public virtual DbSet<SystemScreen> SystemScreens { get; set; }
        public virtual DbSet<SystemTranslate> SystemTranslates { get; set; }
        public virtual DbSet<UserAccount> UserAccounts { get; set; }
        public virtual DbSet<UserConfig> UserConfigs { get; set; }
        public virtual DbSet<UserGroup> UserGroups { get; set; }
        public virtual DbSet<UserGroupPermission> UserGroupPermissions { get; set; }
        public virtual DbSet<VStockReportDetail> VStockReportDetails { get; set; }
        public virtual DbSet<VwProduceTransferDetail> VwProduceTransferDetails { get; set; }
        public virtual DbSet<VwStockTransferDetail> VwStockTransferDetails { get; set; }
        public virtual DbSet<VwSystemOperationDelete> VwSystemOperationDeletes { get; set; }
        public virtual DbSet<VwSystemOperationExportDetail> VwSystemOperationExportDetails { get; set; }
        public virtual DbSet<VwSystemOperationExportFilter> VwSystemOperationExportFilters { get; set; }
        public virtual DbSet<VwUserAccount> VwUserAccounts { get; set; }
        public virtual DbSet<VwUserGroup> VwUserGroups { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=192.168.1.188;Initial Catalog=Product_Refactor;User ID=sa;Password=hds123456@;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DemoCccd>(entity =>
            {
                entity.ToTable("DemoCCCD");

                entity.Property(e => e.ExamDateTime).HasColumnType("datetime");

                entity.Property(e => e.ExaminationRoom).HasMaxLength(200);

                entity.Property(e => e.IdentificationCard).HasMaxLength(50);

                entity.Property(e => e.StudentClass).HasMaxLength(200);

                entity.Property(e => e.StudentCode).HasMaxLength(50);

                entity.Property(e => e.StudentName).HasMaxLength(200);

                entity.Property(e => e.SubjectName).HasMaxLength(200);
            });

            modelBuilder.Entity<LabelPrintHistory>(entity =>
            {
                entity.ToTable("LabelPrintHistory");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.BatchNo).HasMaxLength(30);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.LabelNo)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.LotNo).HasMaxLength(30);

                entity.Property(e => e.Quantity).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityCarton).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Status).HasMaxLength(50);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.LabelPrintHistories)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_LabelPrintHistory_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.LabelPrintHistories)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_LabelPrintHistory_MasterFactory");

                entity.HasOne(d => d.ProduceInstruction)
                    .WithMany(p => p.LabelPrintHistories)
                    .HasForeignKey(d => d.ProduceInstructionId)
                    .HasConstraintName("FK_LabelPrintHistory_ProduceInstruction");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.LabelPrintHistories)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_LabelPrintHistory_MasterItem");

                entity.HasOne(d => d.SaleOrder)
                    .WithMany(p => p.LabelPrintHistories)
                    .HasForeignKey(d => d.SaleOrderId)
                    .HasConstraintName("FK_LabelPrintHistory_SaleOrder");
            });

            modelBuilder.Entity<LabelPrintHistoryDetail>(entity =>
            {
                entity.ToTable("LabelPrintHistoryDetail");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.DepartmentCode).HasMaxLength(100);

                entity.Property(e => e.FactoryCode).HasMaxLength(100);

                entity.Property(e => e.LabelNewNo).HasMaxLength(200);

                entity.Property(e => e.LabelNo).HasMaxLength(100);

                entity.Property(e => e.LabelOldNo).HasMaxLength(200);

                entity.Property(e => e.PrintDate).HasColumnType("datetime");

                entity.Property(e => e.Status).HasMaxLength(50);

                entity.HasOne(d => d.LabelFinal)
                    .WithMany(p => p.LabelPrintHistoryDetailLabelFinals)
                    .HasForeignKey(d => d.LabelFinalId)
                    .HasConstraintName("FK_LabelPrintHistoryDetail_LabelPrintHistory_PalletFinal");

                entity.HasOne(d => d.Label)
                    .WithMany(p => p.LabelPrintHistoryDetailLabels)
                    .HasForeignKey(d => d.LabelId)
                    .HasConstraintName("FK_LabelPrintHistoryDetail_LabelPrintHistory");
            });

            modelBuilder.Entity<MasterBom>(entity =>
            {
                entity.ToTable("MasterBom");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.BomType).HasMaxLength(50);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.QuantityNg).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.RatioNg).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Remark).HasMaxLength(1000);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.UsageRate).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.Version).HasMaxLength(50);

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.MasterBomDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_MasterBom_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.MasterBoms)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterBom_MasterFactory");

                entity.HasOne(d => d.ProductChild)
                    .WithMany(p => p.MasterBomProductChildren)
                    .HasForeignKey(d => d.ProductChildId)
                    .HasConstraintName("FK_MasterBom_MasterItem_ProductChild");

                entity.HasOne(d => d.ProductFinal)
                    .WithMany(p => p.MasterBomProductFinals)
                    .HasForeignKey(d => d.ProductFinalId)
                    .HasConstraintName("FK_MasterBom_MasterItem_ProductFinal");

                entity.HasOne(d => d.ProductParent)
                    .WithMany(p => p.MasterBomProductParents)
                    .HasForeignKey(d => d.ProductParentId)
                    .HasConstraintName("FK_MasterBom_MasterItem_ProductParent");

                entity.HasOne(d => d.WorkCenter)
                    .WithMany(p => p.MasterBomWorkCenters)
                    .HasForeignKey(d => d.WorkCenterId)
                    .HasConstraintName("FK_MasterBom_MasterWorkCenter");
            });

            modelBuilder.Entity<MasterCustomerVendor>(entity =>
            {
                entity.ToTable("MasterCustomerVendor");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.CustomerVendorCode).HasMaxLength(50);

                entity.Property(e => e.CustomerVendorGroup)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("1: Customer 2: Vendor 3: Both");

                entity.Property(e => e.CustomerVendorName).HasMaxLength(200);

                entity.Property(e => e.Office).HasMaxLength(500);

                entity.Property(e => e.Telephone).HasMaxLength(50);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.MasterCustomerVendors)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_MasterCustomerVendor_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.MasterCustomerVendors)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterCustomerVendor_MasterFactory");
            });

            modelBuilder.Entity<MasterError>(entity =>
            {
                entity.ToTable("MasterError");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.ErrorCode).HasMaxLength(50);

                entity.Property(e => e.ErrorName).HasMaxLength(200);

                entity.Property(e => e.ErrorType).HasMaxLength(50);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.MasterErrors)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_MasterError_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.MasterErrors)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterError_MasterFactory");
            });

            modelBuilder.Entity<MasterFactory>(entity =>
            {
                entity.ToTable("MasterFactory");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Address).HasMaxLength(500);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.FactoryCode).HasMaxLength(50);

                entity.Property(e => e.FactoryName).HasMaxLength(200);

                entity.Property(e => e.Telephone).HasMaxLength(50);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<MasterItem>(entity =>
            {
                entity.ToTable("MasterItem");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.CustomerProductCode).HasMaxLength(100);

                entity.Property(e => e.IsPrintedRfid).HasColumnName("IsPrintedRFID");

                entity.Property(e => e.ProductCode).HasMaxLength(50);

                entity.Property(e => e.ProductName).HasMaxLength(200);

                entity.Property(e => e.QuantityStockMax).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityStockMin).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.RfidCode).HasMaxLength(6);

                entity.Property(e => e.Specification).HasMaxLength(100);

                entity.Property(e => e.StockOutType).HasMaxLength(50);

                entity.Property(e => e.Unit).HasMaxLength(100);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.MasterItemDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_MasterItem_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.MasterItems)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterItem_MasterFactory");

                entity.HasOne(d => d.Mold)
                    .WithMany(p => p.MasterItems)
                    .HasForeignKey(d => d.MoldId)
                    .HasConstraintName("FK_MasterItem_MasterMold");

                entity.HasOne(d => d.ProductGroup)
                    .WithMany(p => p.MasterItems)
                    .HasForeignKey(d => d.ProductGroupId)
                    .HasConstraintName("FK_MasterItem_MasterProductGroup");

                entity.HasOne(d => d.ProductType)
                    .WithMany(p => p.MasterItems)
                    .HasForeignKey(d => d.ProductTypeId)
                    .HasConstraintName("FK_MasterItem_MasterProductType");

                entity.HasOne(d => d.WarehouseDefault)
                    .WithMany(p => p.MasterItemWarehouseDefaults)
                    .HasForeignKey(d => d.WarehouseDefaultId)
                    .HasConstraintName("FK_MasterItem_MasterWorkCenter_WarehouseDefault");

                entity.HasOne(d => d.WarehouseWithdrawal)
                    .WithMany(p => p.MasterItemWarehouseWithdrawals)
                    .HasForeignKey(d => d.WarehouseWithdrawalId)
                    .HasConstraintName("FK_MasterItem_MasterWorkCenter_WarehouseWithdrawal");

                entity.HasOne(d => d.WorkCenter)
                    .WithMany(p => p.MasterItemWorkCenters)
                    .HasForeignKey(d => d.WorkCenterId)
                    .HasConstraintName("FK_MasterItem_MasterWorkCenter");
            });

            modelBuilder.Entity<MasterLocation>(entity =>
            {
                entity.ToTable("MasterLocation");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Area).HasMaxLength(100);

                entity.Property(e => e.Cell).HasMaxLength(100);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.Floor).HasMaxLength(100);

                entity.Property(e => e.LocationCode).HasMaxLength(50);

                entity.Property(e => e.LocationName).HasMaxLength(200);

                entity.Property(e => e.Shelf).HasMaxLength(100);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.MasterLocationDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_MasterLocation_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.MasterLocations)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterLocation_MasterFactory");

                entity.HasOne(d => d.Warehouse)
                    .WithMany(p => p.MasterLocationWarehouses)
                    .HasForeignKey(d => d.WarehouseId)
                    .HasConstraintName("FK_MasterLocation_MasterWorkCenter_Warehouse");
            });

            modelBuilder.Entity<MasterMachine>(entity =>
            {
                entity.ToTable("MasterMachine");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.MachineCode).HasMaxLength(50);

                entity.Property(e => e.MachineName).HasMaxLength(200);

                entity.Property(e => e.MachineStatusCode).HasMaxLength(50);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.MasterMachines)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_MasterMachine_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.MasterMachines)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterMachine_MasterFactory");
            });

            modelBuilder.Entity<MasterMold>(entity =>
            {
                entity.ToTable("MasterMold");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.MoldCode).HasMaxLength(50);

                entity.Property(e => e.MoldName).HasMaxLength(200);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.MasterMolds)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_MasterMold_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.MasterMolds)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterMold_MasterFactory");
            });

            modelBuilder.Entity<MasterProcess>(entity =>
            {
                entity.ToTable("MasterProcess");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.ProcessCode).HasMaxLength(50);

                entity.Property(e => e.ProcessName).HasMaxLength(200);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.MasterProcessDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_MasterProcess_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.MasterProcesses)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterProcess_MasterFactory");

                entity.HasOne(d => d.WorkCenter)
                    .WithMany(p => p.MasterProcessWorkCenters)
                    .HasForeignKey(d => d.WorkCenterId)
                    .HasConstraintName("FK_MasterProcess_MasterWorkCenter_WorkCenter");
            });

            modelBuilder.Entity<MasterProduceTime>(entity =>
            {
                entity.ToTable("MasterProduceTime");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.SetupHour).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.StandardProduceTimeHour).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.MasterProduceTimes)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_MasterProduceTime_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.MasterProduceTimes)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterProduceTime_MasterFactory");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.MasterProduceTimes)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_MasterProduceTime_MasterItem");
            });

            modelBuilder.Entity<MasterProductGroup>(entity =>
            {
                entity.ToTable("MasterProductGroup");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.GroupCode).HasMaxLength(50);

                entity.Property(e => e.GroupName).HasMaxLength(200);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.MasterProductGroups)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_MasterProductGroup_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.MasterProductGroups)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterProductGroup_MasterFactory");
            });

            modelBuilder.Entity<MasterProductProcess>(entity =>
            {
                entity.ToTable("MasterProductProcess");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.MasterProductProcesses)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_MasterProductProcess_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.MasterProductProcesses)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterProductProcess_MasterFactory");

                entity.HasOne(d => d.Process)
                    .WithMany(p => p.MasterProductProcesses)
                    .HasForeignKey(d => d.ProcessId)
                    .HasConstraintName("FK_MasterProductProcess_MasterProcess");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.MasterProductProcesses)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_MasterProductProcess_MasterItem");
            });

            modelBuilder.Entity<MasterProductProcessDetail>(entity =>
            {
                entity.ToTable("MasterProductProcessDetail");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.Note).HasMaxLength(500);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.MasterProductProcessDetailDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_MasterProductProcessDetail_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.MasterProductProcessDetails)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterProductProcessDetail_MasterFactory");

                entity.HasOne(d => d.Machine)
                    .WithMany(p => p.MasterProductProcessDetails)
                    .HasForeignKey(d => d.MachineId)
                    .HasConstraintName("FK_MasterProductProcessDetail_MasterMachine");

                entity.HasOne(d => d.Material)
                    .WithMany(p => p.MasterProductProcessDetails)
                    .HasForeignKey(d => d.MaterialId)
                    .HasConstraintName("FK_MasterProductProcessDetail_MasterItem_Material");

                entity.HasOne(d => d.ProductProcess)
                    .WithMany(p => p.MasterProductProcessDetails)
                    .HasForeignKey(d => d.ProductProcessId)
                    .HasConstraintName("FK_MasterProductProcessDetail_MasterProductProcess");

                entity.HasOne(d => d.WorkCenter)
                    .WithMany(p => p.MasterProductProcessDetailWorkCenters)
                    .HasForeignKey(d => d.WorkCenterId)
                    .HasConstraintName("FK_MasterProductProcessDetail_MasterWorkCenter");
            });

            modelBuilder.Entity<MasterProductType>(entity =>
            {
                entity.ToTable("MasterProductType");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.TypeCode).HasMaxLength(50);

                entity.Property(e => e.TypeName).HasMaxLength(200);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.MasterProductTypes)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_MasterProductType_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.MasterProductTypes)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterProductType_MasterFactory");
            });

            modelBuilder.Entity<MasterPurchasePrice>(entity =>
            {
                entity.ToTable("MasterPurchasePrice");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Aprice)
                    .HasColumnType("decimal(18, 3)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.MinQuantity)
                    .HasColumnType("decimal(18, 3)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Price)
                    .HasColumnType("decimal(18, 3)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Sprice)
                    .HasColumnType("decimal(18, 3)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TaxKubu).HasMaxLength(50);

                entity.Property(e => e.TaxRate).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.MasterPurchasePriceDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_MasterPurchasePrice_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.MasterPurchasePrices)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterPurchasePrice_MasterFactory");

                entity.HasOne(d => d.FactoryNavigation)
                    .WithMany(p => p.MasterPurchasePriceFactoryNavigations)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterPurchasePrice_MasterWorkCenter_Factory");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.MasterPurchasePriceProducts)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_MasterPurchasePrice_MasterItem");

                entity.HasOne(d => d.Vendor)
                    .WithMany(p => p.MasterPurchasePriceVendors)
                    .HasForeignKey(d => d.VendorId)
                    .HasConstraintName("FK_MasterPurchasePrice_MasterCustomerVendor");
            });

            modelBuilder.Entity<MasterSalePrice>(entity =>
            {
                entity.ToTable("MasterSalePrice");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Aprice)
                    .HasColumnType("decimal(18, 3)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.Fdate).HasColumnName("FDate");

                entity.Property(e => e.MinQuantity)
                    .HasColumnType("decimal(18, 3)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Price)
                    .HasColumnType("decimal(18, 3)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TaxKubu).HasMaxLength(50);

                entity.Property(e => e.TaxRate).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.MasterSalePriceCustomers)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_MasterSalePrice_MasterCustomerVendor");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.MasterSalePriceDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_MasterSalePrice_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.MasterSalePrices)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterSalePrice_MasterFactory");

                entity.HasOne(d => d.FactoryNavigation)
                    .WithMany(p => p.MasterSalePriceFactoryNavigations)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterSalePrice_MasterWorkCenter_Factory");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.MasterSalePriceProducts)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_MasterSalePrice_MasterItem");
            });

            modelBuilder.Entity<MasterWorkCenter>(entity =>
            {
                entity.ToTable("MasterWorkCenter");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Classification)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.Description).HasMaxLength(100);

                entity.Property(e => e.Image).HasMaxLength(255);

                entity.Property(e => e.ProcessingFee).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.WarehouseType)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.WorkCenterCode)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.WorkCenterGroup)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.WorkCenterName)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.InverseDepartment)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_MasterWorkCenter_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.MasterWorkCenters)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_MasterWorkCenter_MasterFactory");
            });

            modelBuilder.Entity<ProduceIn>(entity =>
            {
                entity.ToTable("ProduceIn");

                entity.Property(e => e.Id)
                    .HasColumnName("ID")
                    .HasDefaultValueSql("(newid())");

                entity.Property(e => e.BatchNo).HasMaxLength(100);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.ErrorDescription).HasMaxLength(1000);

                entity.Property(e => e.LotNo).HasMaxLength(100);

                entity.Property(e => e.NumberInput).HasDefaultValueSql("((0))");

                entity.Property(e => e.QuantityNg)
                    .HasColumnType("decimal(18, 6)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.QuantityPlan)
                    .HasColumnType("decimal(18, 6)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.QuantityReal)
                    .HasColumnType("decimal(18, 6)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.QuantityRemain)
                    .HasColumnType("decimal(18, 6)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Status).HasMaxLength(50);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.ProduceInDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_ProduceIn_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.ProduceIns)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_ProduceIn_MasterFactory");

                entity.HasOne(d => d.Location)
                    .WithMany(p => p.ProduceIns)
                    .HasForeignKey(d => d.LocationId)
                    .HasConstraintName("FK_ProduceIn_Location");

                entity.HasOne(d => d.Machine)
                    .WithMany(p => p.ProduceIns)
                    .HasForeignKey(d => d.MachineId)
                    .HasConstraintName("FK_ProduceIn_MasterMachine");

                entity.HasOne(d => d.Mold)
                    .WithMany(p => p.ProduceIns)
                    .HasForeignKey(d => d.MoldId)
                    .HasConstraintName("FK_ProduceIn_MasterMold");

                entity.HasOne(d => d.Process)
                    .WithMany(p => p.ProduceIns)
                    .HasForeignKey(d => d.ProcessId)
                    .HasConstraintName("FK_ProduceIn_MasterProcess");

                entity.HasOne(d => d.ProduceInstruction)
                    .WithMany(p => p.ProduceIns)
                    .HasForeignKey(d => d.ProduceInstructionId)
                    .HasConstraintName("FK_ProduceIn_ProduceInstruction");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.ProduceIns)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_ProduceIn_MasterItem");

                entity.HasOne(d => d.SaleOrder)
                    .WithMany(p => p.ProduceIns)
                    .HasForeignKey(d => d.SaleOrderId)
                    .HasConstraintName("FK_ProduceIn_SaleOrder");

                entity.HasOne(d => d.Warehouse)
                    .WithMany(p => p.ProduceInWarehouses)
                    .HasForeignKey(d => d.WarehouseId)
                    .HasConstraintName("FK_ProduceIn_MasterWorkCenter_Warehouse");
            });

            modelBuilder.Entity<ProduceInError>(entity =>
            {
                entity.ToTable("ProduceInError");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Quantity)
                    .HasColumnType("decimal(18, 6)")
                    .HasDefaultValueSql("((0))");

                entity.HasOne(d => d.Error)
                    .WithMany(p => p.ProduceInErrors)
                    .HasForeignKey(d => d.ErrorId)
                    .HasConstraintName("FK_ProduceInError_MasterError");

                entity.HasOne(d => d.ProduceIn)
                    .WithMany(p => p.ProduceInErrors)
                    .HasForeignKey(d => d.ProduceInId)
                    .HasConstraintName("FK_ProduceInError_ProduceIn");

                entity.HasOne(d => d.ProduceInstruction)
                    .WithMany(p => p.ProduceInErrors)
                    .HasForeignKey(d => d.ProduceInstructionId)
                    .HasConstraintName("FK_ProduceInError_ProduceInstruction");

                entity.HasOne(d => d.ProductError)
                    .WithMany(p => p.ProduceInErrorProductErrors)
                    .HasForeignKey(d => d.ProductErrorId)
                    .HasConstraintName("FK_ProduceInError_MasterItem_ProductError");

                entity.HasOne(d => d.ProductNg)
                    .WithMany(p => p.ProduceInErrorProductNgs)
                    .HasForeignKey(d => d.ProductNgId)
                    .HasConstraintName("FK_ProduceInError_MasterItem_ProductNg");
            });

            modelBuilder.Entity<ProduceInstruction>(entity =>
            {
                entity.ToTable("ProduceInstruction");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.IsCreatedTransfer).HasDefaultValueSql("((0))");

                entity.Property(e => e.QuantityPlan).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityPrinted).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityReal)
                    .HasColumnType("decimal(18, 3)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.QuantityRemain).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityUnprinted).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Status).HasMaxLength(50);

                entity.Property(e => e.Type).HasMaxLength(10);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.WoNo)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.ProduceInstructionDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_ProduceInstruction_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.ProduceInstructions)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_ProduceInstruction_MasterFactory");

                entity.HasOne(d => d.Machine)
                    .WithMany(p => p.ProduceInstructions)
                    .HasForeignKey(d => d.MachineId)
                    .HasConstraintName("FK_ProduceInstruction_MasterMachine");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.ProduceInstructions)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_ProduceInstruction_MasterItem");

                entity.HasOne(d => d.SaleOrder)
                    .WithMany(p => p.ProduceInstructions)
                    .HasForeignKey(d => d.SaleOrderId)
                    .HasConstraintName("FK_ProduceInstruction_SaleOrder");

                entity.HasOne(d => d.WarehouseDefault)
                    .WithMany(p => p.ProduceInstructionWarehouseDefaults)
                    .HasForeignKey(d => d.WarehouseDefaultId)
                    .HasConstraintName("FK_ProduceInstruction_MasterWorkCenter_Warehouse");
            });

            modelBuilder.Entity<ProduceInstructionBatchNo>(entity =>
            {
                entity.ToTable("ProduceInstructionBatchNo");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.BatchNo).HasMaxLength(30);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.Quantity).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.ProduceInstructionBatchNos)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_ProduceInstructionBatchNo_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.ProduceInstructionBatchNos)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_ProduceInstructionBatchNo_MasterFactory");

                entity.HasOne(d => d.ProduceInstruction)
                    .WithMany(p => p.ProduceInstructionBatchNos)
                    .HasForeignKey(d => d.ProduceInstructionId)
                    .HasConstraintName("FK_ProduceInstructionBatchNo_MasterMachine");
            });

            modelBuilder.Entity<ProduceTransfer>(entity =>
            {
                entity.ToTable("ProduceTransfer");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.BatchNoTotal).HasMaxLength(30);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.ListLotNo).HasMaxLength(500);

                entity.Property(e => e.QuantityPlan).HasColumnType("numeric(18, 3)");

                entity.Property(e => e.QuantityReal).HasColumnType("numeric(18, 3)");

                entity.Property(e => e.QuantityRemaining).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.StockOutType).HasMaxLength(30);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.ProduceTransferDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_ProduceTransfer_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.ProduceTransfers)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_ProduceTransfer_MasterFactory");

                entity.HasOne(d => d.FactoryNavigation)
                    .WithMany(p => p.ProduceTransferFactoryNavigations)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_ProduceTransfer_MasterWorkCenter_Factory");

                entity.HasOne(d => d.FromLocation)
                    .WithMany(p => p.ProduceTransferFromLocations)
                    .HasForeignKey(d => d.FromLocationId)
                    .HasConstraintName("FK_ProduceTransfer_FromLocation");

                entity.HasOne(d => d.FromWarehouse)
                    .WithMany(p => p.ProduceTransferFromWarehouses)
                    .HasForeignKey(d => d.FromWarehouseId)
                    .HasConstraintName("FK_ProduceTransfer_FromWarehouse");

                entity.HasOne(d => d.ProduceInstruction)
                    .WithMany(p => p.ProduceTransfers)
                    .HasForeignKey(d => d.ProduceInstructionId)
                    .HasConstraintName("FK_ProduceTransfer_ProduceInstruction");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.ProduceTransferProducts)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_ProduceTransfer_MasterItem");

                entity.HasOne(d => d.ProductParent)
                    .WithMany(p => p.ProduceTransferProductParents)
                    .HasForeignKey(d => d.ProductParentId)
                    .HasConstraintName("FK_ProduceTransfer_MasterItem_Parent");

                entity.HasOne(d => d.SaleOrder)
                    .WithMany(p => p.ProduceTransfers)
                    .HasForeignKey(d => d.SaleOrderId)
                    .HasConstraintName("FK_ProduceTransfer_SaleOrder");

                entity.HasOne(d => d.ToLocation)
                    .WithMany(p => p.ProduceTransferToLocations)
                    .HasForeignKey(d => d.ToLocationId)
                    .HasConstraintName("FK_ProduceTransfer_ToLocation");

                entity.HasOne(d => d.ToWarehouse)
                    .WithMany(p => p.ProduceTransferToWarehouses)
                    .HasForeignKey(d => d.ToWarehouseId)
                    .HasConstraintName("FK_ProduceTransfer_ToWarehouse");
            });

            modelBuilder.Entity<ProduceTransferDetail>(entity =>
            {
                entity.ToTable("ProduceTransferDetail");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.LotNo).HasMaxLength(50);

                entity.Property(e => e.NumberTransfer).HasDefaultValueSql("((0))");

                entity.Property(e => e.QuantityReal).HasColumnType("numeric(18, 3)");

                entity.Property(e => e.QuantityRemaining)
                    .HasColumnType("decimal(18, 3)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.ProduceTransfer)
                    .WithMany(p => p.ProduceTransferDetails)
                    .HasForeignKey(d => d.ProduceTransferId)
                    .HasConstraintName("FK_ProduceTransferDetail_ProduceTransfer");
            });

            modelBuilder.Entity<ProduceWithdrawal>(entity =>
            {
                entity.ToTable("ProduceWithdrawal");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.QuantityParent).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityPlan).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.UsageRate).HasColumnType("decimal(18, 8)");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.ProduceWithdrawalDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_ProduceWithdrawal_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.ProduceWithdrawals)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_ProduceWithdrawal_MasterFactory");

                entity.HasOne(d => d.FromWarehouse)
                    .WithMany(p => p.ProduceWithdrawalFromWarehouses)
                    .HasForeignKey(d => d.FromWarehouseId)
                    .HasConstraintName("FK_ProduceWithdrawal_MasterWorkCenter_FromWarehouse");

                entity.HasOne(d => d.ProduceInstruction)
                    .WithMany(p => p.ProduceWithdrawals)
                    .HasForeignKey(d => d.ProduceInstructionId)
                    .HasConstraintName("FK_ProduceWithdrawal_ProduceInstruction");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.ProduceWithdrawalProducts)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_ProduceWithdrawal_MasterItem");

                entity.HasOne(d => d.ProductParent)
                    .WithMany(p => p.ProduceWithdrawalProductParents)
                    .HasForeignKey(d => d.ProductParentId)
                    .HasConstraintName("FK_ProduceWithdrawal_MasterItem_Parent");

                entity.HasOne(d => d.SaleOrder)
                    .WithMany(p => p.ProduceWithdrawals)
                    .HasForeignKey(d => d.SaleOrderId)
                    .HasConstraintName("FK_ProduceWithdrawal_SaleOrder");

                entity.HasOne(d => d.ToWarehouse)
                    .WithMany(p => p.ProduceWithdrawalToWarehouses)
                    .HasForeignKey(d => d.ToWarehouseId)
                    .HasConstraintName("FK_ProduceWithdrawal_MasterWorkCenter_ToWarehouse");
            });

            modelBuilder.Entity<ProduceWithdrawalDetail>(entity =>
            {
                entity.ToTable("ProduceWithdrawalDetail");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.BatchNoTotal).HasMaxLength(50);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.LotNo).HasMaxLength(50);

                entity.Property(e => e.QuantityPlan).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityReal).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityRemaining).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.ProduceWithdrawalDetailDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_ProduceWithdrawalDetail_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.ProduceWithdrawalDetails)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_ProduceWithdrawalDetail_MasterFactory");

                entity.HasOne(d => d.Location)
                    .WithMany(p => p.ProduceWithdrawalDetails)
                    .HasForeignKey(d => d.LocationId)
                    .HasConstraintName("FK_ProduceWithdrawalDetail_MasterLocation");

                entity.HasOne(d => d.ProduceInstruction)
                    .WithMany(p => p.ProduceWithdrawalDetails)
                    .HasForeignKey(d => d.ProduceInstructionId)
                    .HasConstraintName("FK_ProduceWithdrawalDetail_ProduceInstruction");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.ProduceWithdrawalDetailProducts)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_ProduceWithdrawalDetail_MasterItem");

                entity.HasOne(d => d.ProductParent)
                    .WithMany(p => p.ProduceWithdrawalDetailProductParents)
                    .HasForeignKey(d => d.ProductParentId)
                    .HasConstraintName("FK_ProduceWithdrawalDetail_MasterItem_Parent");

                entity.HasOne(d => d.SaleOrder)
                    .WithMany(p => p.ProduceWithdrawalDetails)
                    .HasForeignKey(d => d.SaleOrderId)
                    .HasConstraintName("FK_ProduceWithdrawalDetail_SaleOrder");

                entity.HasOne(d => d.Warehouse)
                    .WithMany(p => p.ProduceWithdrawalDetailWarehouses)
                    .HasForeignKey(d => d.WarehouseId)
                    .HasConstraintName("FK_ProduceWithdrawalDetail_MasterWorkCenter_Warehouse");
            });

            modelBuilder.Entity<PurchaseOrder>(entity =>
            {
                entity.ToTable("PurchaseOrder");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Amount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.PoNo)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Price).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityCarton).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityPallet).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityPlan).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityPrinted).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityReal).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityRemain).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityUnprinted).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Status).HasMaxLength(50);

                entity.Property(e => e.Type).HasMaxLength(50);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.PurchaseOrderDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_PurchaseOrder_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.PurchaseOrders)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_PurchaseOrder_MasterFactory");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.PurchaseOrderProducts)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_PurchaseOrder_MasterItem");

                entity.HasOne(d => d.SaleOrder)
                    .WithMany(p => p.PurchaseOrders)
                    .HasForeignKey(d => d.SaleOrderId)
                    .HasConstraintName("FK_PurchaseOrder_SaleOrder");

                entity.HasOne(d => d.Vendor)
                    .WithMany(p => p.PurchaseOrderVendors)
                    .HasForeignKey(d => d.VendorId)
                    .HasConstraintName("FK_PurchaseOrder_MasterCustomerVendor");

                entity.HasOne(d => d.WarehouseDefault)
                    .WithMany(p => p.PurchaseOrderWarehouseDefaults)
                    .HasForeignKey(d => d.WarehouseDefaultId)
                    .HasConstraintName("FK_PurchaseOrder_MasterWorkCenter_Warehouse");
            });

            modelBuilder.Entity<SaleOrder>(entity =>
            {
                entity.ToTable("SaleOrder");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Amount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.BranchCode).HasMaxLength(50);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.CustomerPoNo).HasMaxLength(50);

                entity.Property(e => e.Price).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityPlan).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityReal)
                    .HasColumnType("decimal(18, 3)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.QuantityRemain)
                    .HasColumnType("decimal(18, 3)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.SoNo).HasMaxLength(50);

                entity.Property(e => e.Status).HasMaxLength(50);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.SaleOrderCustomers)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_SaleOrder_MasterCustomerVendor");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.SaleOrderDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_SaleOrder_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.SaleOrders)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_SaleOrder_MasterFactory");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.SaleOrderProducts)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_SaleOrder_MasterItem");

                entity.HasOne(d => d.WarehouseDefault)
                    .WithMany(p => p.SaleOrderWarehouseDefaults)
                    .HasForeignKey(d => d.WarehouseDefaultId)
                    .HasConstraintName("FK_SaleOrder_MasterWorkCenter_Warehouse");
            });

            modelBuilder.Entity<StockFirst>(entity =>
            {
                entity.ToTable("StockFirst");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.LotNo).HasMaxLength(50);

                entity.Property(e => e.Quantity).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.StockFirstDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_StockFirst_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.StockFirsts)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_StockFirst_MasterFactory");

                entity.HasOne(d => d.Location)
                    .WithMany(p => p.StockFirsts)
                    .HasForeignKey(d => d.LocationId)
                    .HasConstraintName("FK_StockFirst_MasterLocation");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.StockFirsts)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_StockFirst_MasterItem");

                entity.HasOne(d => d.Warehouse)
                    .WithMany(p => p.StockFirstWarehouses)
                    .HasForeignKey(d => d.WarehouseId)
                    .HasConstraintName("FK_StockFirst_MasterWorkCenter");
            });

            modelBuilder.Entity<StockIn>(entity =>
            {
                entity.ToTable("StockIn");

                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.LotNo).HasMaxLength(50);

                entity.Property(e => e.QuantityPlan).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityReal).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityRemaining).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Status)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.StockInNo).HasMaxLength(50);

                entity.Property(e => e.Type)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.StockInCustomers)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_StockIn_MasterCustomerVendor_Customer");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.StockInDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_StockIn_MasterWorkCenter_Department");

                entity.HasOne(d => d.Employee)
                    .WithMany(p => p.StockIns)
                    .HasForeignKey(d => d.EmployeeId)
                    .HasConstraintName("FK_StockIn_UserAccount");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.StockIns)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_StockIn_MasterFactory");

                entity.HasOne(d => d.Location)
                    .WithMany(p => p.StockIns)
                    .HasForeignKey(d => d.LocationId)
                    .HasConstraintName("FK_StockIn_MasterLocation");

                entity.HasOne(d => d.ProduceInstruction)
                    .WithMany(p => p.StockIns)
                    .HasForeignKey(d => d.ProduceInstructionId)
                    .HasConstraintName("FK_StockIn_ProduceInstruction");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.StockInProducts)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_StockIn_MasterItem");

                entity.HasOne(d => d.PurchaseOrder)
                    .WithMany(p => p.StockIns)
                    .HasForeignKey(d => d.PurchaseOrderId)
                    .HasConstraintName("FK_StockIn_PurchaseOrder");

                entity.HasOne(d => d.SaleOrder)
                    .WithMany(p => p.StockIns)
                    .HasForeignKey(d => d.SaleOrderId)
                    .HasConstraintName("FK_StockIn_SaleOrder");

                entity.HasOne(d => d.Vendor)
                    .WithMany(p => p.StockInVendors)
                    .HasForeignKey(d => d.VendorId)
                    .HasConstraintName("FK_StockIn_MasterCustomerVendor_Vendor");

                entity.HasOne(d => d.Warehouse)
                    .WithMany(p => p.StockInWarehouses)
                    .HasForeignKey(d => d.WarehouseId)
                    .HasConstraintName("FK_StockIn_MasterWorkCenter_Warehouse");
            });

            modelBuilder.Entity<StockInventory>(entity =>
            {
                entity.ToTable("StockInventory");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.InventoryPeriod).HasMaxLength(50);

                entity.Property(e => e.LotNo).HasMaxLength(100);

                entity.Property(e => e.Quantity).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityCheck).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityStock).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Status).HasMaxLength(50);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.StockInventoryDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_StockInventory_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.StockInventories)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_StockInventory_MasterFactory");

                entity.HasOne(d => d.Location)
                    .WithMany(p => p.StockInventories)
                    .HasForeignKey(d => d.LocationId)
                    .HasConstraintName("FK_StockInventory_MasterLocation");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.StockInventories)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_StockInventory_MasterItem");

                entity.HasOne(d => d.Warehouse)
                    .WithMany(p => p.StockInventoryWarehouses)
                    .HasForeignKey(d => d.WarehouseId)
                    .HasConstraintName("FK_StockInventory_MasterWorkCenter_Warehouse");
            });

            modelBuilder.Entity<StockOut>(entity =>
            {
                entity.ToTable("StockOut");

                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.BatchNo).HasMaxLength(50);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.LotNo).HasMaxLength(50);

                entity.Property(e => e.QuantityPlan).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityReal).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityRemaining).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.SaleDeliveryPlace).HasMaxLength(500);

                entity.Property(e => e.Status)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.StockOutNo).HasMaxLength(50);

                entity.Property(e => e.Type)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.StockOutCustomers)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_StockOut_MasterCustomerVendor_Customer");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.StockOutDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_StockOut_MasterWorkCenter_Department");

                entity.HasOne(d => d.Employee)
                    .WithMany(p => p.StockOuts)
                    .HasForeignKey(d => d.EmployeeId)
                    .HasConstraintName("FK_StockOut_UserAccount");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.StockOuts)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_StockOut_MasterFactory");

                entity.HasOne(d => d.Location)
                    .WithMany(p => p.StockOuts)
                    .HasForeignKey(d => d.LocationId)
                    .HasConstraintName("FK_StockOut_MasterLocation");

                entity.HasOne(d => d.ProduceInstruction)
                    .WithMany(p => p.StockOuts)
                    .HasForeignKey(d => d.ProduceInstructionId)
                    .HasConstraintName("FK_StockOut_ProduceInstruction");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.StockOutProducts)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_StockOut_MasterItem");

                entity.HasOne(d => d.PurchaseOrder)
                    .WithMany(p => p.StockOuts)
                    .HasForeignKey(d => d.PurchaseOrderId)
                    .HasConstraintName("FK_StockOut_PurchaseOrder");

                entity.HasOne(d => d.SaleOrder)
                    .WithMany(p => p.StockOuts)
                    .HasForeignKey(d => d.SaleOrderId)
                    .HasConstraintName("FK_StockOut_SaleOrder");

                entity.HasOne(d => d.Vendor)
                    .WithMany(p => p.StockOutVendors)
                    .HasForeignKey(d => d.VendorId)
                    .HasConstraintName("FK_StockOut_MasterCustomerVendor_Vendor");

                entity.HasOne(d => d.Warehouse)
                    .WithMany(p => p.StockOutWarehouses)
                    .HasForeignKey(d => d.WarehouseId)
                    .HasConstraintName("FK_StockOut_MasterWorkCenter_Warehouse");
            });

            modelBuilder.Entity<StockReportDetail>(entity =>
            {
                entity.ToTable("StockReportDetail");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.LotNo).HasMaxLength(50);

                entity.Property(e => e.QuantityIn).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityNg).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityOut).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.StockNo).HasMaxLength(50);

                entity.Property(e => e.StockType).HasMaxLength(50);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.StockReportDetailDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_StockReportDetail_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.StockReportDetails)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_StockReportDetail_MasterFactory");

                entity.HasOne(d => d.Location)
                    .WithMany(p => p.StockReportDetails)
                    .HasForeignKey(d => d.LocationId)
                    .HasConstraintName("FK_StockReportDetail_MasterLocation");

                entity.HasOne(d => d.ProduceTransferDetail)
                    .WithMany(p => p.StockReportDetails)
                    .HasForeignKey(d => d.ProduceTransferDetailId)
                    .HasConstraintName("FK_StockReportDetail_ProduceTransferDetail");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.StockReportDetails)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_StockReportDetail_MasterItem");

                entity.HasOne(d => d.StockIn)
                    .WithMany(p => p.StockReportDetails)
                    .HasForeignKey(d => d.StockInId)
                    .HasConstraintName("FK_StockReportDetail_StockIn");

                entity.HasOne(d => d.StockInventory)
                    .WithMany(p => p.StockReportDetails)
                    .HasForeignKey(d => d.StockInventoryId)
                    .HasConstraintName("FK_StockReportDetail_StockInventory");

                entity.HasOne(d => d.StockOut)
                    .WithMany(p => p.StockReportDetails)
                    .HasForeignKey(d => d.StockOutId)
                    .HasConstraintName("FK_StockReportDetail_StockOut");

                entity.HasOne(d => d.StockTransferDetail)
                    .WithMany(p => p.StockReportDetails)
                    .HasForeignKey(d => d.StockTransferDetailId)
                    .HasConstraintName("FK_StockReportDetail_StockTransferDetail");

                entity.HasOne(d => d.Warehouse)
                    .WithMany(p => p.StockReportDetailWarehouses)
                    .HasForeignKey(d => d.WarehouseId)
                    .HasConstraintName("FK_StockReportDetail_MasterWorkCenter_Warehouse");
            });

            modelBuilder.Entity<StockReportLog>(entity =>
            {
                entity.ToTable("StockReportLog");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.Quantity).HasColumnType("decimal(18, 6)");

                entity.Property(e => e.QuantityNg).HasColumnType("decimal(18, 6)");

                entity.Property(e => e.StockType).HasMaxLength(50);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.StockReportLogDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_StockReportLog_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.StockReportLogs)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_StockReportLog_MasterFactory");

                entity.HasOne(d => d.FromLocation)
                    .WithMany(p => p.StockReportLogFromLocations)
                    .HasForeignKey(d => d.FromLocationId)
                    .HasConstraintName("FK_StockReportLog_MasterLocation_FromLocation");

                entity.HasOne(d => d.FromWarehouse)
                    .WithMany(p => p.StockReportLogFromWarehouses)
                    .HasForeignKey(d => d.FromWarehouseId)
                    .HasConstraintName("FK_StockReportLog_MasterWorkCenter_FromWarehouse");

                entity.HasOne(d => d.ProduceTransferDetail)
                    .WithMany(p => p.StockReportLogs)
                    .HasForeignKey(d => d.ProduceTransferDetailId)
                    .HasConstraintName("FK_StockReportLog_ProduceTransferDetail");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.StockReportLogs)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_StockReportLog_MasterItem");

                entity.HasOne(d => d.StockIn)
                    .WithMany(p => p.StockReportLogs)
                    .HasForeignKey(d => d.StockInId)
                    .HasConstraintName("FK_StockReportLog_StockIn");

                entity.HasOne(d => d.StockInventory)
                    .WithMany(p => p.StockReportLogs)
                    .HasForeignKey(d => d.StockInventoryId)
                    .HasConstraintName("FK_StockReportLog_StockInventory");

                entity.HasOne(d => d.StockOut)
                    .WithMany(p => p.StockReportLogs)
                    .HasForeignKey(d => d.StockOutId)
                    .HasConstraintName("FK_StockReportLog_StockOut");

                entity.HasOne(d => d.StockTransferDetail)
                    .WithMany(p => p.StockReportLogs)
                    .HasForeignKey(d => d.StockTransferDetailId)
                    .HasConstraintName("FK_StockReportLog_StockTransferDetail");

                entity.HasOne(d => d.ToLocation)
                    .WithMany(p => p.StockReportLogToLocations)
                    .HasForeignKey(d => d.ToLocationId)
                    .HasConstraintName("FK_StockReportLog_MasterLocation_ToLocation");

                entity.HasOne(d => d.ToWarehouse)
                    .WithMany(p => p.StockReportLogToWarehouses)
                    .HasForeignKey(d => d.ToWarehouseId)
                    .HasConstraintName("FK_StockReportLog_MasterWorkCenter_ToWarehouse");
            });

            modelBuilder.Entity<StockTransfer>(entity =>
            {
                entity.ToTable("StockTransfer");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.ListLotNo).HasMaxLength(1000);

                entity.Property(e => e.QuantityPlan).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityReal).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityRemaining).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.StockTransferNo).HasMaxLength(50);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.StockTransferDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_StockTransfer_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.StockTransfers)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_StockTransfer_MasterFactory");

                entity.HasOne(d => d.FromLocation)
                    .WithMany(p => p.StockTransferFromLocations)
                    .HasForeignKey(d => d.FromLocationId)
                    .HasConstraintName("FK_StockTransfer_MasterLocation_FromLocation");

                entity.HasOne(d => d.FromWarehouse)
                    .WithMany(p => p.StockTransferFromWarehouses)
                    .HasForeignKey(d => d.FromWarehouseId)
                    .HasConstraintName("FK_StockTransfer_MasterWorkCenter_FromWarehouse");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.StockTransfers)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_StockTransfer_MasterItem");

                entity.HasOne(d => d.ToLocation)
                    .WithMany(p => p.StockTransferToLocations)
                    .HasForeignKey(d => d.ToLocationId)
                    .HasConstraintName("FK_StockTransfer_MasterLocation_ToLocation");

                entity.HasOne(d => d.ToWarehouse)
                    .WithMany(p => p.StockTransferToWarehouses)
                    .HasForeignKey(d => d.ToWarehouseId)
                    .HasConstraintName("FK_StockTransfer_MasterWorkCenter_ToWarehouse");
            });

            modelBuilder.Entity<StockTransferDetail>(entity =>
            {
                entity.ToTable("StockTransferDetail");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.LotNo).HasMaxLength(50);

                entity.Property(e => e.QuantityReal).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityRemaining).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.StockTransfer)
                    .WithMany(p => p.StockTransferDetails)
                    .HasForeignKey(d => d.StockTransferId)
                    .HasConstraintName("FK_StockTransferDetail_StockTransfer");
            });

            modelBuilder.Entity<SystemConstant>(entity =>
            {
                entity.ToTable("SystemConstant");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.ConstantCode).HasMaxLength(50);

                entity.Property(e => e.ConstantName).HasMaxLength(200);

                entity.Property(e => e.ConstantValue).HasMaxLength(50);

                entity.Property(e => e.SelectCommand).HasMaxLength(1000);
            });

            modelBuilder.Entity<SystemDictionary>(entity =>
            {
                entity.ToTable("SystemDictionary");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.DictionaryCode).HasMaxLength(50);

                entity.Property(e => e.DictionaryItemKey).HasMaxLength(50);

                entity.Property(e => e.DictionaryItemValue).HasMaxLength(100);

                entity.Property(e => e.Note).HasMaxLength(500);

                entity.Property(e => e.Type).HasMaxLength(50);
            });

            modelBuilder.Entity<SystemMenu>(entity =>
            {
                entity.ToTable("SystemMenu");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.IconClass).HasMaxLength(100);

                entity.Property(e => e.MenuItem).HasMaxLength(50);

                entity.Property(e => e.MenuName).HasMaxLength(200);

                entity.Property(e => e.MenuOrder).HasMaxLength(30);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.MenuParent)
                    .WithMany(p => p.InverseMenuParent)
                    .HasForeignKey(d => d.MenuParentId)
                    .HasConstraintName("FK_SystemMenu_SystemMenu");

                entity.HasOne(d => d.Screen)
                    .WithMany(p => p.SystemMenus)
                    .HasForeignKey(d => d.ScreenId)
                    .HasConstraintName("FK_SystemMenu_SystemScreen");
            });

            modelBuilder.Entity<SystemOperationDelete>(entity =>
            {
                entity.ToTable("SystemOperationDelete");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Condition).HasMaxLength(1000);

                entity.Property(e => e.MessageException).HasMaxLength(200);

                entity.Property(e => e.MessageParams).HasMaxLength(200);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.Property(e => e.TableName).HasMaxLength(50);

                entity.Property(e => e.TableType).HasMaxLength(50);

                entity.HasOne(d => d.Screen)
                    .WithMany(p => p.SystemOperationDeletes)
                    .HasForeignKey(d => d.ScreenId)
                    .HasConstraintName("FK_SystemOperationDelete_SystemScreen");
            });

            modelBuilder.Entity<SystemOperationExport>(entity =>
            {
                entity.ToTable("SystemOperationExport");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.ExportName).HasMaxLength(100);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.Property(e => e.SelectCommand).HasMaxLength(1000);

                entity.HasOne(d => d.Screen)
                    .WithMany(p => p.SystemOperationExports)
                    .HasForeignKey(d => d.ScreenId)
                    .HasConstraintName("FK_SystemOperationExport_SystemScreen");
            });

            modelBuilder.Entity<SystemOperationExportDetail>(entity =>
            {
                entity.ToTable("SystemOperationExportDetail");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CellAddress).HasMaxLength(50);

                entity.Property(e => e.ColumnCode).HasMaxLength(50);

                entity.Property(e => e.ColumnHeader).HasMaxLength(50);

                entity.Property(e => e.ColumnType).HasMaxLength(50);

                entity.Property(e => e.DataType).HasMaxLength(50);

                entity.Property(e => e.ExportName).HasMaxLength(100);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.HasOne(d => d.OperationExport)
                    .WithMany(p => p.SystemOperationExportDetails)
                    .HasForeignKey(d => d.OperationExportId)
                    .HasConstraintName("FK_SystemOperationExportDetail_SystemOperationExport");
            });

            modelBuilder.Entity<SystemOperationExportFilter>(entity =>
            {
                entity.ToTable("SystemOperationExportFilter");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.ControlCode).HasMaxLength(50);

                entity.Property(e => e.ControlId).HasMaxLength(50);

                entity.Property(e => e.ControlName).HasMaxLength(200);

                entity.Property(e => e.DefaultValue).HasMaxLength(50);

                entity.Property(e => e.ExportName).HasMaxLength(100);

                entity.Property(e => e.InputType).HasMaxLength(50);

                entity.Property(e => e.OnChange).HasMaxLength(50);

                entity.Property(e => e.OnInput).HasMaxLength(50);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.Property(e => e.SelectCommand).HasMaxLength(1000);

                entity.HasOne(d => d.OperationExport)
                    .WithMany(p => p.SystemOperationExportFilters)
                    .HasForeignKey(d => d.OperationExportId)
                    .HasConstraintName("FK_SystemOperationExportFilter_SystemOperationExport");
            });

            modelBuilder.Entity<SystemOperationModal>(entity =>
            {
                entity.ToTable("SystemOperationModal");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.ModalId).HasMaxLength(50);

                entity.Property(e => e.ModalName).HasMaxLength(200);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.Property(e => e.SelectCommand).HasMaxLength(1000);

                entity.HasOne(d => d.Screen)
                    .WithMany(p => p.SystemOperationModals)
                    .HasForeignKey(d => d.ScreenId)
                    .HasConstraintName("FK_SystemOperationModal_SystemScreen");
            });

            modelBuilder.Entity<SystemOperationModalDetail>(entity =>
            {
                entity.ToTable("SystemOperationModalDetail");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.ColumnCode).HasMaxLength(50);

                entity.Property(e => e.ControlId).HasMaxLength(50);

                entity.Property(e => e.ControlName).HasMaxLength(200);

                entity.Property(e => e.InputType).HasMaxLength(50);

                entity.Property(e => e.ModalId).HasMaxLength(50);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.HasOne(d => d.OperationModal)
                    .WithMany(p => p.SystemOperationModalDetails)
                    .HasForeignKey(d => d.OperationModalId)
                    .HasConstraintName("FK_SystemOperationModalDetail_SystemOperationModal");
            });

            modelBuilder.Entity<SystemOperationSearchArea>(entity =>
            {
                entity.ToTable("SystemOperationSearchArea");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.ControlAction).HasMaxLength(50);

                entity.Property(e => e.ControlCode).HasMaxLength(50);

                entity.Property(e => e.ControlColor).HasMaxLength(50);

                entity.Property(e => e.ControlIcon).HasMaxLength(50);

                entity.Property(e => e.ControlName).HasMaxLength(100);

                entity.Property(e => e.ControlParent).HasMaxLength(50);

                entity.Property(e => e.ControlType).HasMaxLength(50);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.HasOne(d => d.ControlParentNavigation)
                    .WithMany(p => p.InverseControlParentNavigation)
                    .HasForeignKey(d => d.ControlParentId)
                    .HasConstraintName("FK_SystemOperationSearchArea_SystemOperationSearchArea");

                entity.HasOne(d => d.Screen)
                    .WithMany(p => p.SystemOperationSearchAreas)
                    .HasForeignKey(d => d.ScreenId)
                    .HasConstraintName("FK_SystemOperationSearchArea_SystemScreen");
            });

            modelBuilder.Entity<SystemOperationSearchManual>(entity =>
            {
                entity.ToTable("SystemOperationSearchManual");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.ColumnCode).HasMaxLength(50);

                entity.Property(e => e.ColumnId).HasMaxLength(50);

                entity.Property(e => e.ColumnName).HasMaxLength(100);

                entity.Property(e => e.DefaultValue).HasMaxLength(50);

                entity.Property(e => e.ForeignKeyCode).HasMaxLength(50);

                entity.Property(e => e.ForeignKeyName).HasMaxLength(100);

                entity.Property(e => e.ForeignKeyTable).HasMaxLength(50);

                entity.Property(e => e.InputType).HasMaxLength(50);

                entity.Property(e => e.OnChange).HasMaxLength(50);

                entity.Property(e => e.OnInput).HasMaxLength(50);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.Property(e => e.SelectCommand).HasMaxLength(4000);

                entity.HasOne(d => d.Screen)
                    .WithMany(p => p.SystemOperationSearchManuals)
                    .HasForeignKey(d => d.ScreenId)
                    .HasConstraintName("FK_SystemOperationSearchManual_SystemScreen");
            });

            modelBuilder.Entity<SystemOperationUpload>(entity =>
            {
                entity.ToTable("SystemOperationUpload");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CellAddress).HasMaxLength(50);

                entity.Property(e => e.ColumnCode).HasMaxLength(50);

                entity.Property(e => e.ColumnHeader).HasMaxLength(50);

                entity.Property(e => e.ColumnType).HasMaxLength(50);

                entity.Property(e => e.DataType).HasMaxLength(50);

                entity.Property(e => e.ForeignKeyCode).HasMaxLength(100);

                entity.Property(e => e.ForeignKeyDictionary).HasMaxLength(50);

                entity.Property(e => e.ForeignKeyId).HasMaxLength(100);

                entity.Property(e => e.ForeignKeyTable).HasMaxLength(100);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.Property(e => e.UpdateAction).HasMaxLength(50);
            });

            modelBuilder.Entity<SystemOperationUploadMapping>(entity =>
            {
                entity.ToTable("SystemOperationUploadMapping");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.ConditionMapping).HasMaxLength(500);

                entity.Property(e => e.InsertAction).HasMaxLength(50);

                entity.Property(e => e.ListKeyMapping).HasMaxLength(100);

                entity.Property(e => e.MappingType).HasMaxLength(50);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.Property(e => e.TableMapping).HasMaxLength(50);

                entity.Property(e => e.UpdateAction).HasMaxLength(50);
            });

            modelBuilder.Entity<SystemOperationUploadMappingItem>(entity =>
            {
                entity.ToTable("SystemOperationUploadMappingItem");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.ColumnMapping).HasMaxLength(50);

                entity.Property(e => e.ColumnUpload).HasMaxLength(50);

                entity.Property(e => e.DefaultValue).HasMaxLength(50);

                entity.Property(e => e.Formula).HasMaxLength(200);

                entity.Property(e => e.InputType).HasMaxLength(50);

                entity.Property(e => e.MappingTypeException).HasMaxLength(50);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.Property(e => e.TableMapping).HasMaxLength(50);

                entity.HasOne(d => d.Screen)
                    .WithMany(p => p.SystemOperationUploadMappingItems)
                    .HasForeignKey(d => d.ScreenId)
                    .HasConstraintName("FK_SystemOperationUploadMappingItem_SystemScreen");
            });

            modelBuilder.Entity<SystemOperationUpsert>(entity =>
            {
                entity.ToTable("SystemOperationUpsert");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.ColumnCode).HasMaxLength(50);

                entity.Property(e => e.ColumnLimit).HasMaxLength(10);

                entity.Property(e => e.ColumnName).HasMaxLength(100);

                entity.Property(e => e.DataType).HasMaxLength(50);

                entity.Property(e => e.DefaultValue).HasMaxLength(50);

                entity.Property(e => e.ForeignKeyCode).HasMaxLength(100);

                entity.Property(e => e.ForeignKeyDictionary).HasMaxLength(50);

                entity.Property(e => e.ForeignKeyId).HasMaxLength(100);

                entity.Property(e => e.ForeignKeyName).HasMaxLength(100);

                entity.Property(e => e.ForeignKeyTable).HasMaxLength(100);

                entity.Property(e => e.Formula).HasMaxLength(50);

                entity.Property(e => e.InputType).HasMaxLength(50);

                entity.Property(e => e.OnChange).HasMaxLength(50);

                entity.Property(e => e.OnInput).HasMaxLength(50);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.Property(e => e.SelectCommand).HasMaxLength(4000);

                entity.Property(e => e.TableName).HasMaxLength(100);

                entity.Property(e => e.UpdateAction).HasMaxLength(50);

                entity.HasOne(d => d.Screen)
                    .WithMany(p => p.SystemOperationUpserts)
                    .HasForeignKey(d => d.ScreenId)
                    .HasConstraintName("FK_SystemOperationUpsert_SystemScreen");
            });

            modelBuilder.Entity<SystemOperationUpsertMapping>(entity =>
            {
                entity.ToTable("SystemOperationUpsertMapping");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.ConditionData).HasMaxLength(500);

                entity.Property(e => e.ConditionMapping).HasMaxLength(500);

                entity.Property(e => e.InsertAction).HasMaxLength(50);

                entity.Property(e => e.ListKeyMapping).HasMaxLength(100);

                entity.Property(e => e.MappingType).HasMaxLength(50);

                entity.Property(e => e.QueryData).HasMaxLength(4000);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.Property(e => e.TableData).HasMaxLength(50);

                entity.Property(e => e.TableMapping).HasMaxLength(50);

                entity.Property(e => e.UpdateAction).HasMaxLength(50);

                entity.HasOne(d => d.Screen)
                    .WithMany(p => p.SystemOperationUpsertMappings)
                    .HasForeignKey(d => d.ScreenId)
                    .HasConstraintName("FK_SystemOperationUpsertMapping_SystemScreen");
            });

            modelBuilder.Entity<SystemOperationUpsertMappingItem>(entity =>
            {
                entity.ToTable("SystemOperationUpsertMappingItem");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.ColumnMapping).HasMaxLength(50);

                entity.Property(e => e.ColumnUpsert).HasMaxLength(50);

                entity.Property(e => e.DefaultValue).HasMaxLength(50);

                entity.Property(e => e.Formula).HasMaxLength(200);

                entity.Property(e => e.InputType).HasMaxLength(50);

                entity.Property(e => e.MappingTypeException).HasMaxLength(50);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.Property(e => e.TableMapping).HasMaxLength(50);

                entity.HasOne(d => d.Screen)
                    .WithMany(p => p.SystemOperationUpsertMappingItems)
                    .HasForeignKey(d => d.ScreenId)
                    .HasConstraintName("FK_SystemOperationUpsertMappingItem_SystemScreen");
            });

            modelBuilder.Entity<SystemOperationView>(entity =>
            {
                entity.ToTable("SystemOperationView");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.ColumnCode).HasMaxLength(50);

                entity.Property(e => e.ColumnName).HasMaxLength(100);

                entity.Property(e => e.ForeignKeyCode).HasMaxLength(50);

                entity.Property(e => e.ForeignKeyDictionary).HasMaxLength(50);

                entity.Property(e => e.ForeignKeyName).HasMaxLength(100);

                entity.Property(e => e.ForeignKeyTable).HasMaxLength(50);

                entity.Property(e => e.InputType).HasMaxLength(50);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.Property(e => e.Style).HasMaxLength(50);

                entity.Property(e => e.Width).HasMaxLength(50);

                entity.HasOne(d => d.Screen)
                    .WithMany(p => p.SystemOperationViews)
                    .HasForeignKey(d => d.ScreenId)
                    .HasConstraintName("FK_SystemOperationViewDetail_SystemScreen");
            });

            modelBuilder.Entity<SystemScreen>(entity =>
            {
                entity.ToTable("SystemScreen");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.DownloadApiPath).HasMaxLength(200);

                entity.Property(e => e.DownloadTemplatePath).HasMaxLength(200);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.Property(e => e.ScreenName).HasMaxLength(200);

                entity.Property(e => e.TableName).HasMaxLength(100);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.UploadApiPath).HasMaxLength(100);

                entity.Property(e => e.UpsertApiPath).HasMaxLength(200);

                entity.Property(e => e.ViewApiPath).HasMaxLength(200);

                entity.Property(e => e.ViewOrderBy).HasMaxLength(200);
            });

            modelBuilder.Entity<SystemTranslate>(entity =>
            {
                entity.ToTable("SystemTranslate");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Language1).HasMaxLength(200);

                entity.Property(e => e.Language2).HasMaxLength(200);

                entity.Property(e => e.Language3).HasMaxLength(200);

                entity.Property(e => e.Language4).HasMaxLength(200);

                entity.Property(e => e.Note).HasMaxLength(500);

                entity.Property(e => e.TranslateCode).HasMaxLength(50);
            });

            modelBuilder.Entity<UserAccount>(entity =>
            {
                entity.ToTable("UserAccount");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Address).HasMaxLength(100);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.DeactivationDate).HasColumnType("date");

                entity.Property(e => e.Dob).HasColumnType("datetime");

                entity.Property(e => e.Email).HasMaxLength(100);

                entity.Property(e => e.FullName).HasMaxLength(100);

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Spice).HasMaxLength(100);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.UserName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.UserAccountDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_UserAccount_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.UserAccounts)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_UserAccount_MasterFactory");

                entity.HasOne(d => d.FactoryNavigation)
                    .WithMany(p => p.UserAccountFactoryNavigations)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_UserAccount_MasterWorkCenter_Factory");

                entity.HasOne(d => d.UserGroup)
                    .WithMany(p => p.UserAccounts)
                    .HasForeignKey(d => d.UserGroupId)
                    .HasConstraintName("FK_UserAccount_UserGroup");
            });

            modelBuilder.Entity<UserConfig>(entity =>
            {
                entity.ToTable("UserConfig");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.ConfigKey)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.ConfigValue)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.UpdatedBy).HasMaxLength(50);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.UserConfigs)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_UserConfig_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.UserConfigs)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_UserConfig_MasterFactory");
            });

            modelBuilder.Entity<UserGroup>(entity =>
            {
                entity.ToTable("UserGroup");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.GroupCode).HasMaxLength(50);

                entity.Property(e => e.GroupName).HasMaxLength(200);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.UpdatedVersionNo).HasDefaultValueSql("((0))");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.UserGroups)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_UserGroup_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.UserGroups)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_UserGroup_MasterFactory");
            });

            modelBuilder.Entity<UserGroupPermission>(entity =>
            {
                entity.ToTable("UserGroupPermission");

                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

                entity.Property(e => e.ActionCode).HasMaxLength(50);

                entity.Property(e => e.ActionName).HasMaxLength(200);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.Property(e => e.ScreenName).HasMaxLength(200);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.UpdatedVersionNo).HasDefaultValueSql("((0))");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.UserGroupPermissions)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_UserGroupPermission_MasterWorkCenter_Department");

                entity.HasOne(d => d.Factory)
                    .WithMany(p => p.UserGroupPermissions)
                    .HasForeignKey(d => d.FactoryId)
                    .HasConstraintName("FK_UserGroupPermission_MasterFactory");

                entity.HasOne(d => d.UserGroup)
                    .WithMany(p => p.UserGroupPermissions)
                    .HasForeignKey(d => d.UserGroupId)
                    .HasConstraintName("FK_UserGroupPermission_UserGroup");
            });

            modelBuilder.Entity<VStockReportDetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vStockReportDetail");

                entity.Property(e => e.DestinationCode).HasMaxLength(100);

                entity.Property(e => e.FromLocationCode).HasMaxLength(50);

                entity.Property(e => e.FromWarehouseCode).HasMaxLength(100);

                entity.Property(e => e.ProductCode)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.ProductName).HasMaxLength(255);

                entity.Property(e => e.Quantity).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityNg).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.StockDate).HasColumnType("datetime");

                entity.Property(e => e.StockType).HasMaxLength(30);

                entity.Property(e => e.ToLocationCode).HasMaxLength(50);

                entity.Property(e => e.Unit).HasMaxLength(100);

                entity.Property(e => e.WarehouseCode).HasMaxLength(100);
            });

            modelBuilder.Entity<VwProduceTransferDetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwProduceTransferDetail");

                entity.Property(e => e.BatchNoTotal).HasMaxLength(30);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.ListLotNo).HasMaxLength(500);

                entity.Property(e => e.LotNo).HasMaxLength(50);

                entity.Property(e => e.QuantityPlan).HasColumnType("numeric(18, 3)");

                entity.Property(e => e.QuantityReal).HasColumnType("numeric(18, 3)");

                entity.Property(e => e.QuantityRemaining).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.StockOutType).HasMaxLength(30);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<VwStockTransferDetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwStockTransferDetail");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.LotNo).HasMaxLength(50);

                entity.Property(e => e.QuantityPlan).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityReal).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.QuantityRemaining).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.StockTransferNo).HasMaxLength(50);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<VwSystemOperationDelete>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwSystemOperationDelete");

                entity.Property(e => e.Condition).HasMaxLength(1000);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.Property(e => e.TableName).HasMaxLength(50);

                entity.Property(e => e.TableType).HasMaxLength(50);
            });

            modelBuilder.Entity<VwSystemOperationExportDetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwSystemOperationExportDetail");

                entity.Property(e => e.CellAddress).HasMaxLength(50);

                entity.Property(e => e.ColumnCode).HasMaxLength(50);

                entity.Property(e => e.ColumnHeader).HasMaxLength(50);

                entity.Property(e => e.ColumnType).HasMaxLength(50);

                entity.Property(e => e.DataType).HasMaxLength(50);

                entity.Property(e => e.ExportName).HasMaxLength(100);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.Property(e => e.SelectCommand).HasMaxLength(1000);

                entity.Property(e => e.TableName).HasMaxLength(100);
            });

            modelBuilder.Entity<VwSystemOperationExportFilter>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwSystemOperationExportFilter");

                entity.Property(e => e.ControlCode).HasMaxLength(50);

                entity.Property(e => e.ControlId).HasMaxLength(50);

                entity.Property(e => e.ControlName).HasMaxLength(200);

                entity.Property(e => e.DefaultValue).HasMaxLength(50);

                entity.Property(e => e.InputType).HasMaxLength(50);

                entity.Property(e => e.OnChange).HasMaxLength(50);

                entity.Property(e => e.OnInput).HasMaxLength(50);

                entity.Property(e => e.ScreenCode).HasMaxLength(50);

                entity.Property(e => e.SelectCommand).HasMaxLength(1000);

                entity.Property(e => e.TableName).HasMaxLength(100);
            });

            modelBuilder.Entity<VwUserAccount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwUserAccount");

                entity.Property(e => e.Address).HasMaxLength(100);

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.DeactivationDate).HasColumnType("date");

                entity.Property(e => e.DepartmentCode).HasMaxLength(50);

                entity.Property(e => e.Dob).HasColumnType("datetime");

                entity.Property(e => e.Email).HasMaxLength(100);

                entity.Property(e => e.FactoryCode).HasMaxLength(50);

                entity.Property(e => e.FullName).HasMaxLength(100);

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Spice).HasMaxLength(100);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.UserGroupCode).HasMaxLength(50);

                entity.Property(e => e.UserName)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<VwUserGroup>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwUserGroup");

                entity.Property(e => e.CreatedBy).HasMaxLength(100);

                entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");

                entity.Property(e => e.DepartmentCode).HasMaxLength(50);

                entity.Property(e => e.FactoryCode).HasMaxLength(50);

                entity.Property(e => e.GroupCode).HasMaxLength(50);

                entity.Property(e => e.GroupName).HasMaxLength(200);

                entity.Property(e => e.UpdatedBy).HasMaxLength(100);

                entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
