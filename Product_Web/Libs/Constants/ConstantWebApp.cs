using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;

namespace Libs.Constants
{
    public class WebApp
    {
        /// <summary>
        /// CultureInfo("vi-VN"): dd/MM/yyyy
        /// CultureInfo("en-US"): MM/dd/yyy
        /// CultureInfo("ja-JP"): yyyy/MM/dd
        /// </summary>
        public static readonly CultureInfo SYSTEM_CULTURE_INFO = new CultureInfo("vi-VN");

        public static CultureInfo CULTURE_INFO = CultureInfo.InvariantCulture;

        public static string DATE_FORMAT = "dd/MM/yyyy";
        public static string DATE_TIME_FORMAT = "dd/MM/yyyy HH:mm:ss";
        public static string NUMBER_FORMAT = "#,##0";

        //public static string WEB_API_URL;
        public static string PROJECT_NAME = "WebManagementSystems";
        public static string CONNECTION_STRING = "";
        //public static string CONNECTION_STRING_SERVER_PUBLIC = "";
        public static string LOGIN_PATH = $"/{SCREENS.SystemLogin}/";

        public static string COOKIE_USER_NAME = "USER_NAME";
        public static double COOKIE_EXPIRED_HOURS = 24 * 7;
        public static string USER_ADMIN = "Admin";
        public static string GROUP_ADMIN = "Admin";
        public static string SESSION_SYSTEM_GROUP = "SYSTEM_GROUP";
        public static string SESSION_SYSTEM_PERMISSION = "SYSTEM_PERMISSION";

        public static string SECRECT_KEY = "9NfqtPAWLqfWbKAEZZz19JXmnekflj2q";
        public static string EMPLOYEE_NAME = "";
        public static Dictionary<string, string> DICT_EMPLOYEE_NAME = new Dictionary<string, string>();

        public static int[] PAGE_LIST = new int[] { 10, 50, 100, 200, 500 };
        public static string PAGING_TYPE = "full_numbers";
    }

    public enum DateFormat
    {
        [Description("dd/MM/yyyy")] View,
        [Description("dd/MM/yyyy HH:mm")] Datetime,
        [Description("yyyy-MM-dd HH:mm")] DatetimeControl,
        [Description("yyyy/MM/dd")] General,

        [Description("yyyy-MM-dd")] Control
    }

    public class SCREENS
    {
        public static string SystemLogin = "SystemLogin";

        public static string SaleOrder = "SaleOrder";
        public static string PurchaseOrder = "PurchaseOrder";
        public static string ProduceInstruction = "ProduceInstruction";
        public static string ProduceWithdrawal = "ProduceWithdrawal";
        public static string ProduceTransfer = "ProduceTransfer";
        public static string ProduceInstructionProgress = "ProduceInstructionProgress";

        public static string ProduceTransferDetail = "ProduceTransferDetail";
        public static string LabelPrintHistory = "LabelPrintHistory";
        public static string PurchaseReturnDetail = "PurchaseReturnDetail";
        public static string PurchaseReturn = "PurchaseReturn";

        //public static string StockIn = "StockIn";
        public static string PurchaseIn = "PurchaseIn";
        public static string ProduceIn = "ProduceIn";
        public static string ProduceWithdrawalDetail = "ProduceWithdrawalDetail";
        public static string StockTransfer = "StockTransfer";
        public static string SaleOut = "SaleOut";
        public static string StockInventory = "StockInventory";
        public static string StockFirst = "StockFirst";
        public static string StockReportInventory = "StockReportInventory";
        public static string ProduceRetrieval = "ProduceRetrieval";
        public static string PurchaseInDetail = "PurchaseInDetail";
        public static string PurchaseInDetailQA = "PurchaseInQADetail";
        public static string ProduceInDetail = "ProduceInDetail";
        public static string ProduceInDetailQA = "ProduceInDetailQA";
        public static string PurchasingInDetail = "PurchasingInDetail";
        public static string SaleOutDetail = "SaleOutDetail";
        public static string StockTransferDetail = "StockTransferDetail";

        public static string StockReportDetail = "StockReportDetail";
        public static string PalletPrintHistoryDetail = "PalletPrintHistoryDetail";

        //Master Screens
        public static string Master = "Master";
        public static string MasterItem = "MasterItem";
        public static string MasterBom = "MasterBom";
        public static string MasterProcess = "MasterProcess";
        public static string MasterProductProcess = "MasterProductProcess";
        public static string MasterProductProcessDetail = "MasterProductProcessDetail";
        public static string MasterProduceTime = "MasterProduceTime";
        public static string MasterMachine = "MasterMachine";
        public static string MasterWorkCenter = "MasterWorkCenter";
        public static string MasterMold = "MasterMold";
        public static string MasterCustomerVendor = "MasterCustomerVendor";
        public static string MasterFactory = "MasterFactory";
        public static string MasterDepartment = "MasterDepartment";
        public static string MasterLocation = "MasterLocation";
        public static string MasterPurchasePrice = "MasterPurchasePrice";

        public static string MasterSalePrice = "MasterSalePrice";

        //System Screens
        public static string System = "System";
        public static string SystemTranslate = "SystemTranslate";
        public static string UserAccount = "UserAccount";
        public static string UserGroup = "UserGroup";
        public static string UserConfig = "UserConfig";
        public static string SystemOperation = "SystemOperation";
        public static string SystemOperationView = "SystemOperationView";
        public static string SystemOperationUpsert = "SystemOperationUpsert";
        public static string SystemOperationUpsertMapping = "SystemOperationUpsertMapping";
        public static string SystemOperationUpsertMappingItem = "SystemOperationUpsertMappingItem";
        public static string SystemOperationDelete = "SystemOperationDelete";
        public static string SystemOperationUpload = "SystemOperationUpload";
        public static string SystemOperationUploadMapping = "SystemOperationUploadMapping";
        public static string SystemOperationUploadMappingItem = "SystemOperationUploadMappingItem";
        public static string SystemDictionary = "SystemDictionary";
        public static string SystemScreen = "SystemScreen";
        public static string SystemMenu = "SystemMenu";
        public static string MasterProductType = "MasterProductType";
        public static string ProduceTraceability = "ProduceTraceability";
        public static string MasterProductGroup = "MasterProductGroup";
        public static string MasterError = "MasterError";
        public static string VStockReportDetail = "vStockReportDetail";
        public static string StockIn = "StockIn";
        public static string StockOut = "StockOut";
    }

    public class ACTIONS
    {
        public static string View = "View";
        public static string Add = "Add";
        public static string Edit = "Edit";
        public static string Delete = "Delete";
        public static string DownloadTemplate = "DownloadTemplate";
        public static string UploadData = "UploadData";
        public static string ViewDetail = "ViewDetail";
        public static string ExportData = "ExportData";
        public static string Print = "Print";
        public static string AssetTransfer = "AssetTransfer";
        public static string UpdateData = "UpdateData";
        public static string ViewFile = "ViewFile";
        public static string Group = "Group";
        public static string Permission = "Permission";
    }
}