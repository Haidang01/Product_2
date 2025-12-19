using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class MasterCustomerVendor
    {
        public Guid Id { get; set; }
        public string CustomerVendorCode { get; set; }
        public string CustomerVendorName { get; set; }
        public string Office { get; set; }
        public string Telephone { get; set; }
        /// <summary>
        /// 1: Customer 2: Vendor 3: Both
        /// </summary>
        public string CustomerVendorGroup { get; set; }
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
    }
}
