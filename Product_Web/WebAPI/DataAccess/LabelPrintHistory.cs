using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class LabelPrintHistory
    {
        public LabelPrintHistory()
        {
            LabelPrintHistoryDetailLabelFinals = new HashSet<LabelPrintHistoryDetail>();
            LabelPrintHistoryDetailLabels = new HashSet<LabelPrintHistoryDetail>();
        }

        public Guid Id { get; set; }
        public string LabelNo { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? ProduceInstructionId { get; set; }
        public Guid? SaleOrderId { get; set; }
        public string Status { get; set; }
        public string LotNo { get; set; }
        public string BatchNo { get; set; }
        public int? PrintDate { get; set; }
        public decimal Quantity { get; set; }
        public int QuantityPerCarton { get; set; }
        public decimal QuantityCarton { get; set; }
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
        public virtual ProduceInstruction ProduceInstruction { get; set; }
        public virtual MasterItem Product { get; set; }
        public virtual SaleOrder SaleOrder { get; set; }
        public virtual ICollection<LabelPrintHistoryDetail> LabelPrintHistoryDetailLabelFinals { get; set; }
        public virtual ICollection<LabelPrintHistoryDetail> LabelPrintHistoryDetailLabels { get; set; }
    }
}
