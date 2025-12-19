
using Libs.Models.Commons;
using System.Collections.Generic;

namespace Libs.Models.SystemPermission
{
	public class SystemPermissionViewModel
    {
        public string GroupCode { get; set; }
        public List<ComboboxModel> Groups { get; set; }
        public List<SystemPermissionUpsertModel> Permissions { get; set; }
    }
}
