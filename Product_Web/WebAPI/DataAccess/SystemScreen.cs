using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class SystemScreen
    {
        public SystemScreen()
        {
            SystemMenus = new HashSet<SystemMenu>();
            SystemOperationDeletes = new HashSet<SystemOperationDelete>();
            SystemOperationExports = new HashSet<SystemOperationExport>();
            SystemOperationModals = new HashSet<SystemOperationModal>();
            SystemOperationSearchAreas = new HashSet<SystemOperationSearchArea>();
            SystemOperationSearchManuals = new HashSet<SystemOperationSearchManual>();
            SystemOperationUploadMappingItems = new HashSet<SystemOperationUploadMappingItem>();
            SystemOperationUpsertMappingItems = new HashSet<SystemOperationUpsertMappingItem>();
            SystemOperationUpsertMappings = new HashSet<SystemOperationUpsertMapping>();
            SystemOperationUpserts = new HashSet<SystemOperationUpsert>();
            SystemOperationViews = new HashSet<SystemOperationView>();
        }

        public Guid Id { get; set; }
        public string ScreenCode { get; set; }
        public string ScreenName { get; set; }
        public string TableName { get; set; }
        public string ViewApiPath { get; set; }
        public string ViewSelectCommand { get; set; }
        public string ViewOrderBy { get; set; }
        public string UpsertGetDetailApiPath { get; set; }
        public string DeleteApiPath { get; set; }
        public string UpsertApiPath { get; set; }
        public string DownloadApiPath { get; set; }
        public string DownloadTemplatePath { get; set; }
        public string UploadApiPath { get; set; }
        public int? UploadRowHeaderIndex { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string UpdatedBy { get; set; }
        public int? UpdatedVersionNo { get; set; }

        public virtual ICollection<SystemMenu> SystemMenus { get; set; }
        public virtual ICollection<SystemOperationDelete> SystemOperationDeletes { get; set; }
        public virtual ICollection<SystemOperationExport> SystemOperationExports { get; set; }
        public virtual ICollection<SystemOperationModal> SystemOperationModals { get; set; }
        public virtual ICollection<SystemOperationSearchArea> SystemOperationSearchAreas { get; set; }
        public virtual ICollection<SystemOperationSearchManual> SystemOperationSearchManuals { get; set; }
        public virtual ICollection<SystemOperationUploadMappingItem> SystemOperationUploadMappingItems { get; set; }
        public virtual ICollection<SystemOperationUpsertMappingItem> SystemOperationUpsertMappingItems { get; set; }
        public virtual ICollection<SystemOperationUpsertMapping> SystemOperationUpsertMappings { get; set; }
        public virtual ICollection<SystemOperationUpsert> SystemOperationUpserts { get; set; }
        public virtual ICollection<SystemOperationView> SystemOperationViews { get; set; }
    }
}