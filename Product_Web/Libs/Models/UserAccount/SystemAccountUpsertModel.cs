using System;

namespace Libs.Models.UserAccount
{
	public class UserAccountUpsertModel
    {
        public int Id { get; set; }
        public string? UserName { get; set; }
        public string? PasswordNew { get; set; }
        public string? PasswordConfirm { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public DateTime? Dob { get; set; }
        public string SystemGroupCode { get; set; }
        public string SystemGroupName { get; set; }
        public string? Spice { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public DateTime? DeactivationDate { get; set; }
        public string FactoryCode { get; set; }
        public string DepartmentCode { get; set; }

        public DateTime? AddDateTime { get; set; }
        public string CreateBy { get; set; }
        public DateTime? ModDateTime { get; set; }
        public string UpdatedBy { get; set; }
        public int? UpdatedVesionNo { get; set; }
    }
}
