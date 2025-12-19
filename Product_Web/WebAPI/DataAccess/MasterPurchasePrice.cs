using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class MasterPurchasePrice
    {
        public Guid Id { get; set; }
        public Guid? VendorId { get; set; }
        public Guid? ProductId { get; set; }
        public int? StartDate { get; set; }
        public int? EndDate { get; set; }
        public decimal? Price { get; set; }
        public decimal? MinQuantity { get; set; }
        public decimal? Sprice { get; set; }
        public decimal? Aprice { get; set; }
        public decimal? TaxRate { get; set; }
        public string TaxKubu { get; set; }
        public string Note { get; set; }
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
        public virtual MasterWorkCenter FactoryNavigation { get; set; }
        public virtual MasterItem Product { get; set; }
        public virtual MasterItem Vendor { get; set; }
    }
}
