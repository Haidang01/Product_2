using System.Collections.Generic;

namespace Libs.Models.SystemPermission
{
	public class SystemPermissionAccountModel
	{
		public string GroupCode { get; set; }
		public List<SystemPermissionInsertModel> Screens { get; set; }
	}
}
