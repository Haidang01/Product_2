using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class ProduceInstruction
    {
        public ProduceInstruction()
        {
            LabelPrintHistories = new HashSet<LabelPrintHistory>();
            ProduceInErrors = new HashSet<ProduceInError>();
            ProduceIns = new HashSet<ProduceIn>();
            ProduceTransfers = new HashSet<ProduceTransfer>();
            ProduceWithdrawalDetails = new HashSet<ProduceWithdrawalDetail>();
            ProduceWithdrawals = new HashSet<ProduceWithdrawal>();
            StockIns = new HashSet<StockIn>();
            StockOuts = new HashSet<StockOut>();
        }

        public Guid Id { get; set; }
        public string WoNo { get; set; }
        public Guid? SaleOrderId { get; set; }
        public int? PlanDate { get; set; }
        public int? ReleasedDate { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? MachineId { get; set; }
        public Guid? WarehouseDefaultId { get; set; }
        public decimal QuantityPlan { get; set; }
        public decimal? QuantityReal { get; set; }
        public decimal QuantityRemain { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }
        public bool? IsCreatedTransfer { get; set; }
        public int? PrintCount { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? FactoryId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string UpdatedBy { get; set; }
        public int? UpdatedVersionNo { get; set; }
        public string UpdatedDescription { get; set; }
        public int? QuantityPerCarton { get; set; }
        public int? QuantityCarton { get; set; }
        public int? QuantityPerPallet { get; set; }
        public int? QuantityPallet { get; set; }
        public decimal? QuantityPrinted { get; set; }
        public decimal? QuantityUnprinted { get; set; }

        public virtual MasterWorkCenter Department { get; set; }
        public virtual MasterFactory Factory { get; set; }
        public virtual MasterMachine Machine { get; set; }
        public virtual MasterItem Product { get; set; }
        public virtual SaleOrder SaleOrder { get; set; }
        public virtual MasterWorkCenter WarehouseDefault { get; set; }
        public virtual ICollection<LabelPrintHistory> LabelPrintHistories { get; set; }
        public virtual ICollection<ProduceInError> ProduceInErrors { get; set; }
        public virtual ICollection<ProduceIn> ProduceIns { get; set; }
        public virtual ICollection<ProduceTransfer> ProduceTransfers { get; set; }
        public virtual ICollection<ProduceWithdrawalDetail> ProduceWithdrawalDetails { get; set; }
        public virtual ICollection<ProduceWithdrawal> ProduceWithdrawals { get; set; }
        public virtual ICollection<StockIn> StockIns { get; set; }
        public virtual ICollection<StockOut> StockOuts { get; set; }
    }
}
