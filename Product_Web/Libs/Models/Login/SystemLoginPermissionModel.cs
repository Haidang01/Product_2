using Libs.Models.SystemPermission;
using System.Collections.Generic;

namespace Libs.Models.Login
{
    public class SystemLoginPermissionModel
    {
        public string GroupCode { get; set; }
        public List<SystemPermissionUpsertModel> Screens { get; set; }

    }
}
