using System.Collections.Generic;

namespace WebApplication.Models.SystemPermission
{
    public class SystemPermissionUpsertModel
    {
        public string ScreenCode { get; set; }
        public string GroupCode { get; set; }
        public List<string> Actions { get; set; } = new List<string>();
    }
}
