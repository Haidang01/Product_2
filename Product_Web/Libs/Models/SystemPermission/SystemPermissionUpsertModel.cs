using System.Collections.Generic;

namespace Libs.Models.SystemPermission
{
    public class SystemPermissionUpsertModel
    {
        public string ScreenCode { get; set; } = string.Empty;
        public string GroupCode { get; set; } = string.Empty;
        public List<string> Actions { get; set; } = new();
    }
}
