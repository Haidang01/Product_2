using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class MasterLocation
    {
        public MasterLocation()
        {
            ProduceIns = new HashSet<ProduceIn>();
            ProduceTransferFromLocations = new HashSet<ProduceTransfer>();
            ProduceTransferToLocations = new HashSet<ProduceTransfer>();
            ProduceWithdrawalDetails = new HashSet<ProduceWithdrawalDetail>();
            StockFirsts = new HashSet<StockFirst>();
            StockIns = new HashSet<StockIn>();
            StockInventories = new HashSet<StockInventory>();
            StockOuts = new HashSet<StockOut>();
            StockReportDetails = new HashSet<StockReportDetail>();
            StockReportLogFromLocations = new HashSet<StockReportLog>();
            StockReportLogToLocations = new HashSet<StockReportLog>();
            StockTransferFromLocations = new HashSet<StockTransfer>();
            StockTransferToLocations = new HashSet<StockTransfer>();
        }

        public Guid Id { get; set; }
        public string LocationCode { get; set; }
        public string LocationName { get; set; }
        public string Area { get; set; }
        public string Shelf { get; set; }
        public string Floor { get; set; }
        public string Cell { get; set; }
        public Guid? WarehouseId { get; set; }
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
        public virtual MasterWorkCenter Warehouse { get; set; }
        public virtual ICollection<ProduceIn> ProduceIns { get; set; }
        public virtual ICollection<ProduceTransfer> ProduceTransferFromLocations { get; set; }
        public virtual ICollection<ProduceTransfer> ProduceTransferToLocations { get; set; }
        public virtual ICollection<ProduceWithdrawalDetail> ProduceWithdrawalDetails { get; set; }
        public virtual ICollection<StockFirst> StockFirsts { get; set; }
        public virtual ICollection<StockIn> StockIns { get; set; }
        public virtual ICollection<StockInventory> StockInventories { get; set; }
        public virtual ICollection<StockOut> StockOuts { get; set; }
        public virtual ICollection<StockReportDetail> StockReportDetails { get; set; }
        public virtual ICollection<StockReportLog> StockReportLogFromLocations { get; set; }
        public virtual ICollection<StockReportLog> StockReportLogToLocations { get; set; }
        public virtual ICollection<StockTransfer> StockTransferFromLocations { get; set; }
        public virtual ICollection<StockTransfer> StockTransferToLocations { get; set; }
    }
}
