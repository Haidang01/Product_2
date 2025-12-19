using System.Collections.Generic;

namespace Libs.Models.SystemPermission
{
    public class SystemPermissionInsertModel
    {
        public string ScreenCode { get; set; }
        public List<string> Actions { get; set; }
    }
}
