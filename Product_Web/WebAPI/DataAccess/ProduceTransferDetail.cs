using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class ProduceTransferDetail
    {
        public ProduceTransferDetail()
        {
            StockReportDetails = new HashSet<StockReportDetail>();
            StockReportLogs = new HashSet<StockReportLog>();
        }

        public Guid Id { get; set; }
        public Guid? ProduceTransferId { get; set; }
        public int? TransferDate { get; set; }
        public string LotNo { get; set; }
        public decimal QuantityReal { get; set; }
        public int? QuantityCarton { get; set; }
        public int? QuantityPallet { get; set; }
        public decimal? QuantityRemaining { get; set; }
        public int? NumberTransfer { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string UpdatedBy { get; set; }
        public int? UpdatedVersionNo { get; set; }
        public string UpdatedDescription { get; set; }

        public virtual ProduceTransfer ProduceTransfer { get; set; }
        public virtual ICollection<StockReportDetail> StockReportDetails { get; set; }
        public virtual ICollection<StockReportLog> StockReportLogs { get; set; }
    }
}
