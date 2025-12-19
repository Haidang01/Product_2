using System;

namespace Libs.Models.UserGroup
{
	public class UserGroupUpsertModel
    {
        public int Id { get; set; }
		public string? GroupCode { get; set; }
		public string? GroupName { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string? UpdatedBy { get; set; }
        public int? UpdatedVesion { get; set; }
    }
}
