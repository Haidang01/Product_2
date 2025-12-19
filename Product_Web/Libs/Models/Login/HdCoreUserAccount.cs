using System;

namespace Libs.Models.Login
{
    public class HdCoreUserAccount
    {
        public int ID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public DateTime? Dob { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Spice { get; set; }
        public DateTime? DeactivationDate { get; set; }
        public string UserGroupCode { get; set; }
        public string UserGroupName { get; set; }
        public DateTime? AddDateTime { get; set; }
        public string CreateBy { get; set; }
        public DateTime? ModDateTime { get; set; }
        public string UpdateBy { get; set; }
        public int? UpdVesionNo { get; set; }
        public string FactoryCode { get; set; }
        public string DepartmentCode { get; set; }
        public string UpdateDescription { get; set; }
    }
}
