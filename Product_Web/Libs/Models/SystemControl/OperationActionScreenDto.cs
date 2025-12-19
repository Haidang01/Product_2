using System;

namespace Libs.Models.SystemControl
{
    public class OperationActionScreenDto
    {
        public Guid Id { get; set; }
        public string ScreenCode { get; set; }
        public string ScreenName { get; set; }
        public string TableName { get; set; }
        public string ViewApiPath { get; set; }
        public string ViewSelectCommand { get; set; }
        public string ViewOrderBy { get; set; }
        public string UpsertGetDetailApiPath { get; set; }
        public string UpsertApiPath { get; set; }
        public string DeleteApiPath { get; set; }
        public string DownloadApiPath { get; set; }
        public string DownloadTemplatePath { get; set; }
        public string UploadApiPath { get; set; }
        public int? UploadRowHeaderIndex { get; set; }
    }
}