using System.Collections.Generic;
using WebApplication.Models.SystemPermission;

namespace WebApplication.Models.SystemPermission
{
	public class SystemPermissionAccountModel
	{
		public List<string> Groups { get; set; }
		public List<SystemPermissionInsertModel> Screens { get; set; }
	}
}
