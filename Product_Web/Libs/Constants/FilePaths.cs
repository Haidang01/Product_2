using System.IO;

namespace Libs.Constants
{
    public class FilePaths
    {
        public static string UserAccount = $"{Directory.GetCurrentDirectory()}/Templates/User/Import/TaiKhoanHeThong.xlsx";
        public static string UserGroup = $"{Directory.GetCurrentDirectory()}/Templates/User/Import/NhomPhanQuyen.xlsx";
        public static string SearchArea = $"{Directory.GetCurrentDirectory()}/Templates/System/Import/SearchArea.xlsx";
        public static string View = $"{Directory.GetCurrentDirectory()}/Templates/System/Import/View.xlsx";
        public static string Upsert = $"{Directory.GetCurrentDirectory()}/Templates/System/Import/Upsert.xlsx";
        public static string Upload = $"{Directory.GetCurrentDirectory()}/Templates/System/Import/Upload.xlsx";
        public static string Export = $"{Directory.GetCurrentDirectory()}/Templates/System/Import/Export.xlsx";

        public static string MasterItem = "MasterItem.xlsx";
        public static string MasterProcess = "MasterProcess.xlsx";
        public static string MasterProductProcess = "MasterProductProcessTemplate.xlsx";
        public static string MasterProduceTime = "MasterProduceTime.xlsx";
        public static string MasterMachine = "MasterMachine.xlsx";
        public static string MasterWorkCenter = "MasterWorkCenter.xlsx";
        public static string MasterMold = "MasterMold.xlsx";
        public static string MasterCustomerVendor = "MasterCustomerVendor.xlsx";
        public static string SaleOrder = "SaleOrder.xlsx";
        public static string SaleOut = "SaleOut.xlsx";
        public static string MasterSalePrice = "MasterSalePrice.xlsx";
        public static string PurchaseOrder = "PurchaseOrder.xlsx";
        public static string PurchaseIn = "PurchaseIn.xlsx";
        public static string MasterPurchasePrice = "MasterPurchasePrice.xlsx";
        public static string ProduceInstruction = "ProduceInstruction.xlsx";
        public static string ProduceIn = "ProduceIn.xlsx";
        public static string StockTransfer = "StockTransfer.xlsx";
    }
}
