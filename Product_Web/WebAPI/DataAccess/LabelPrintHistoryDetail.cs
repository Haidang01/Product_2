using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class LabelPrintHistoryDetail
    {
        public Guid Id { get; set; }
        public Guid? LabelFinalId { get; set; }
        public Guid? LabelId { get; set; }
        public string LabelNo { get; set; }
        public DateTime? PrintDate { get; set; }
        public string LabelOldNo { get; set; }
        public string LabelNewNo { get; set; }
        public string Status { get; set; }
        public string FactoryCode { get; set; }
        public string DepartmentCode { get; set; }

        public virtual LabelPrintHistory Label { get; set; }
        public virtual LabelPrintHistory LabelFinal { get; set; }
    }
}
