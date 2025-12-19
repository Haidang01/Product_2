using System.Resources;

namespace WebApplication.Helpers
{
    public class LanguageHelper
    {
        public static string ScreenText(string screenName)
        {
            try
            {
                ResourceManager resourceManager = new("WebApplication.Resources.Views.Shared.Screens.Screens", typeof(Resources.Views.Shared.Screens.Screens).Assembly);
                string screenText = resourceManager.GetString(screenName);
                return screenText;
            }
            catch
            {
                return screenName;
            }
        }

        public static ComponentModel GetLanguageComponents()
        {
            ResourceManager resourceManager = new ResourceManager("WebApplication.Resources.Views.Shared.MyShared.MyShared", typeof(Resources.Views.Shared.MyShared.MyShared).Assembly);

            ComponentModel model = new ComponentModel();
            #region Search
            model.equal = resourceManager.GetString("Equal");
            model.startWith = resourceManager.GetString("StartWith");
            model.endWith = resourceManager.GetString("EndWith");
            model.like = resourceManager.GetString("Like");
            model.greaterOrEqual = resourceManager.GetString("GreaterOrEqual");
            model.greater = resourceManager.GetString("Greater");
            model.lessOrEqual = resourceManager.GetString("LessOrEqual");
            model.less = resourceManager.GetString("Less");
            model.searchPlaceholder = resourceManager.GetString("SearchPlaceholder");
            model.quickSearch = resourceManager.GetString("QuickSearch");
            model.Search = resourceManager.GetString("Search");
            model.whereCondition = resourceManager.GetString("WhereCondition");
            model.item = resourceManager.GetString("Item");
            model.value = resourceManager.GetString("Value");
            model.negation = resourceManager.GetString("Negation");
            model.comparison = resourceManager.GetString("Comparison");
            #endregion

            #region Action
            model.Add = resourceManager.GetString("Add");
            model.UploadData = resourceManager.GetString("UploadData");
            model.FileUpload = resourceManager.GetString("FileUpload");
            model.Close = resourceManager.GetString("Close");
            model.Save = resourceManager.GetString("Save");
            model.Edit = resourceManager.GetString("Edit");
            model.ViewDetail = resourceManager.GetString("ViewDetail");
            model.ViewDetailQA = resourceManager.GetString("ViewDetailQA");
            model.Back = resourceManager.GetString("Back");
            model.SelectDate = resourceManager.GetString("SelectDate");
            model.Delete = resourceManager.GetString("Delete");
            model.DownloadTemplate = resourceManager.GetString("DownloadTemplate");
            model.ExportData = resourceManager.GetString("ExportData");
            model.UploadDataUpdate = resourceManager.GetString("UploadDataUpdate");
            
            #endregion

            #region Message
            model.required = resourceManager.GetString("Required");
            model.dt_lang_lengthMenu = resourceManager.GetString("dt.lang.lengthMenu");
            model.dt_lang_zeroRecords = resourceManager.GetString("dt.lang.zeroRecords");
            model.dt_lang_info = resourceManager.GetString("dt.lang.info");
            model.dt_lang_infoEmpty = resourceManager.GetString("dt.lang.infoEmpty");
            model.dt_lang_infoFiltered = resourceManager.GetString("dt.lang.infoFiltered");
            model.dt_lang_search = resourceManager.GetString("dt.lang.search");
            model.dt_lang_paginate_previous = resourceManager.GetString("dt.lang.paginate.previous");
            model.dt_lang_paginate_next = resourceManager.GetString("dt.lang.paginate.next");
            model.swal_msg_success_title = resourceManager.GetString("swal.msg.success.title");
            model.swal_msg_add_success_text = resourceManager.GetString("swal.msg.add.success.text");
            model.swal_msg_edit_success_text = resourceManager.GetString("swal.msg.edit.success.text");
            model.swal_msg_upload_success_text = resourceManager.GetString("swal.msg.upload.success.text");
            model.swal_msg_success_type = resourceManager.GetString("swal.msg.success.type");
            model.swal_msg_failure_title = resourceManager.GetString("swal.msg.failure.title");
            model.swal_msg_add_failure_text = resourceManager.GetString("swal.msg.add.failure.text");
            model.swal_msg_edit_failure_text = resourceManager.GetString("swal.msg.edit.failure.text");
            model.swal_exception_title = resourceManager.GetString("swal.exception.title");
            model.swal_exception_text = resourceManager.GetString("swal.exception.text");
            model.swal_exception_type = resourceManager.GetString("swal.exception.type");
            model.swal_msg_delete_confirm_title = resourceManager.GetString("swal.msg.delete.confirm.title");
            model.swal_msg_delete_confirm_text = resourceManager.GetString("swal.msg.delete.confirm.text");
            model.swal_msg_warning_type = resourceManager.GetString("swal.msg.warning.type");
            model.swal_msg_delete_confirm_cancelButtonText = resourceManager.GetString("swal.msg.delete.confirm.cancelButtonText");
            model.swal_msg_delete_confirm_confirmButtonText = resourceManager.GetString("swal.msg.delete.confirm.confirmButtonText");
            model.swal_msg_delete_success_title = resourceManager.GetString("swal.msg.delete.success.title");
            model.swal_msg_delete_success_text = resourceManager.GetString("swal.msg.delete.success.text");
            model.swal_msg_delete_failure_text = resourceManager.GetString("swal.msg.delete.failure.text");
            model.swal_msg_date_text = resourceManager.GetString("swal.msg.date.text");
            #endregion

            return model;
        }
    }

    public class ComponentModel
    {
        #region Search
        public string equal { get; set; }
        public string startWith { get; set; }
        public string endWith { get; set; }
        public string like { get; set; }
        public string greaterOrEqual { get; set; }
        public string greater { get; set; }
        public string lessOrEqual { get; set; }
        public string less { get; set; }
        public string searchPlaceholder { get; set; }
        public string quickSearch { get; set; }
        public string Search { get; set; }
        public string whereCondition { get; set; }
        public string item { get; set; }
        public string value { get; set; }
        public string negation { get; set; }
        public string comparison { get; set; }
        #endregion

        #region Action
        public string Add { get; set; }
        public string UploadData { get; set; }
        public string UploadDataUpdate { get; set; }
        public string FileUpload { get; set; }
        public string Close { get; set; }
        public string Save { get; set; }
        public string Edit { get; set; }
        public string Delete { get; set; }
        public string ViewDetail { get; set; }
        public string ViewDetailQA { get; set; }
        public string Back { get; set; }
        public string SelectDate { get; set; }
        public string DownloadTemplate { get; set; }
        public string ExportData { get; set; }
        #endregion

        #region Message
        public string required { get; set; }
        public string dt_lang_lengthMenu { get; set; }
        public string dt_lang_zeroRecords { get; set; }
        public string dt_lang_info { get; set; }
        public string dt_lang_infoEmpty { get; set; }
        public string dt_lang_infoFiltered { get; set; }
        public string dt_lang_search { get; set; }
        public string dt_lang_paginate_previous { get; set; }
        public string dt_lang_paginate_next { get; set; }

        public string swal_msg_success_title { get; set; }
        public string swal_msg_add_success_text { get; set; }
        public string swal_msg_edit_success_text { get; set; }
        public string swal_msg_upload_success_text { get; set; }
        public string swal_msg_success_type { get; set; }
        public string swal_msg_failure_title { get; set; }
        public string swal_msg_add_failure_text { get; set; }
        public string swal_msg_edit_failure_text { get; set; }
        public string swal_exception_text { get; set; }
        public string swal_exception_title { get; set; }
        public string swal_exception_type { get; set; }
        public string swal_msg_delete_confirm_title { get; set; }
        public string swal_msg_delete_confirm_text { get; set; }
        public string swal_msg_warning_type { get; set; }
        public string swal_msg_delete_confirm_cancelButtonText { get; set; }
        public string swal_msg_delete_confirm_confirmButtonText { get; set; }
        public string swal_msg_delete_success_title { get; set; }
        public string swal_msg_delete_success_text { get; set; }
        public string swal_msg_delete_failure_text { get; set; }
        public string swal_msg_create_info_title { get; set; }
        public string swal_msg_date_text { get; set; }
        #endregion
    }
}
