using Libs.Models.Commons;
using System.Collections.Generic;

namespace Libs.Models.UserAccount
{
	public class UserAccountViewModel
    {
        public int Id { get; set; }
        public string? UserName { get; set; }
        public string? Spice { get; set; }
        public string? FullName { get; set; }
        public string Dob { get; set; }
        public string? SystemGroupCode { get; set; }
        public List<ComboboxModel> Groups { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string DeactivationDate { get; set; }
        public string FactoryCode { get; set; }
        public object Factories { get; set; }
        public string DepartmentCode { get; set; }
        public object Departments { get; set; }
    }
}
