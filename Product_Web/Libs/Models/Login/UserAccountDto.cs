using System;

namespace Libs.Models.Login
{
    public class UserAccountDto
    {
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Spice { get; set; }
        public string Password { get; set; }
        public string GroupCode { get; set; }
        public bool IsHdCore { get; set; }
        public string FactoryCode { get; set; }
        public string DepartmentCode { get; set; }
        public Guid? FactoryId { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? UserGroupId { get; set; }
    }
}

