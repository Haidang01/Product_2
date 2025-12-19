using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class VwStockTransferDetail
    {
        public Guid Id { get; set; }
        public Guid? StockTransferId { get; set; }
        public string StockTransferNo { get; set; }
        public int? TransferDate { get; set; }
        public Guid? FromWarehouseId { get; set; }
        public Guid? FromLocationId { get; set; }
        public Guid? ToWarehouseId { get; set; }
        public Guid? ToLocationId { get; set; }
        public Guid? ProductId { get; set; }
        public string LotNo { get; set; }
        public decimal QuantityPlan { get; set; }
        public decimal QuantityReal { get; set; }
        public decimal QuantityRemaining { get; set; }
        public int? NumberTransfer { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? FactoryId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string UpdatedBy { get; set; }
        public int? UpdatedVesionNo { get; set; }
        public string UpdatedDescription { get; set; }
    }
}
