using Libs.Constants;
using System.Collections.Generic;
using HD_WebComponents.Models;

namespace WebApplication.Helpers
{
    public class Constant
    {
        public class NAV_BAR
        {
            public static IEnumerable<ScreenModel> NavbarLeft()
            {
                var topNav = new List<ScreenModel>();
                topNav.Add(new ScreenModel(id: 1, action: "Index", controller: SCREENS.SaleOrder, visible: SystemPermission.CheckScreen(SCREENS.SaleOrder), iconClass: "fa fa-shopping-cart"));
                topNav.Add(new ScreenModel(id: 2, action: "Index", controller: SCREENS.PurchaseOrder, visible: SystemPermission.CheckScreen(SCREENS.PurchaseOrder), iconClass: "fa fa-print"));
                topNav.Add(new ScreenModel(id: 3, action: "Index", controller: SCREENS.ProduceCommand, visible: SystemPermission.CheckScreen(SCREENS.ProduceCommand), iconClass: "mdi mdi-clipboard-text"));
                topNav.Add(new ScreenModel(id: 4, action: "Index", controller: SCREENS.ProduceWithdrawal, visible: SystemPermission.CheckScreen(SCREENS.ProduceWithdrawal), iconClass: "fa fa-search"));
                topNav.Add(new ScreenModel(id: 5, action: "Index", controller: SCREENS.ProduceTransfer, visible: SystemPermission.CheckScreen(SCREENS.ProduceTransfer), iconClass: "fa fa-truck"));
                topNav.Add(new ScreenModel(id: 6, action: "Index", controller: SCREENS.PurchaseIn, visible: SystemPermission.CheckScreen(SCREENS.PurchaseIn), iconClass: "fa fa-download"));
                topNav.Add(new ScreenModel(id: 7, action: "Index", controller: SCREENS.ProduceIn, visible: SystemPermission.CheckScreen(SCREENS.ProduceIn), iconClass: "fa fa-download"));
                topNav.Add(new ScreenModel(id: 8, action: "Index", controller: SCREENS.StockWithdrawal, visible: SystemPermission.CheckScreen(SCREENS.StockWithdrawal), iconClass: "fa fa-search"));
                topNav.Add(new ScreenModel(id: 9, action: "Index", controller: SCREENS.StockTransfer, visible: SystemPermission.CheckScreen(SCREENS.StockTransfer), iconClass: "fa fa-industry"));
                topNav.Add(new ScreenModel(id: 10, action: "Index", controller: SCREENS.SaleOut, visible: SystemPermission.CheckScreen(SCREENS.SaleOut), iconClass: "fa fa-truck"));
                topNav.Add(new ScreenModel(id: 11, action: "Index", controller: SCREENS.StockInventory, visible: SystemPermission.CheckScreen(SCREENS.StockInventory), iconClass: "fa fa-industry"));
                topNav.Add(new ScreenModel(id: 12, action: "Index", controller: SCREENS.StockReportInventory, visible: SystemPermission.CheckScreen(SCREENS.StockReportInventory), iconClass: "fa fa-industry"));
                topNav.Add(new ScreenModel(id: 13, action: "Index", controller: SCREENS.ProduceRetrieval, visible: SystemPermission.CheckScreen(SCREENS.ProduceRetrieval), iconClass: "fa fa-search"));

                // drop down Menu 
                topNav.Add(new ScreenModel(id: 21, action: "", controller: "Master", visible: SystemPermission.CheckScreen(SCREENS.MasterItem) || SystemPermission.CheckScreen(SCREENS.MasterBom) || SystemPermission.CheckScreen(SCREENS.MasterProcess) || SystemPermission.CheckScreen(SCREENS.MasterProductProcess) || SystemPermission.CheckScreen(SCREENS.MasterProduceTime) || SystemPermission.CheckScreen(SCREENS.MasterMachine) || SystemPermission.CheckScreen(SCREENS.MasterWorkCenter) || SystemPermission.CheckScreen(SCREENS.MasterMold) || SystemPermission.CheckScreen(SCREENS.MasterCustomerVendor) || SystemPermission.CheckScreen(SCREENS.MasterFactory) || SystemPermission.CheckScreen(SCREENS.MasterDepartment) || SystemPermission.CheckScreen(SCREENS.PurchasePrice) || SystemPermission.CheckScreen(SCREENS.SalePrice), iconClass: "fa fa-sitemap", isParent: true));
                topNav.Add(new ScreenModel(id: 22, action: "Index", controller: SCREENS.MasterItem, iconClass: "fa fa-cogs", parentId: 21));
                topNav.Add(new ScreenModel(id: 23, action: "Index", controller: SCREENS.MasterBom, iconClass: "fa fa-cogs", parentId: 21));
                topNav.Add(new ScreenModel(id: 24, action: "Index", controller: SCREENS.MasterProcess, iconClass: "fa fa-cogs", parentId: 21));
                topNav.Add(new ScreenModel(id: 25, action: "Index", controller: SCREENS.MasterProductProcess, iconClass: "fa fa-cogs", parentId: 21));
                topNav.Add(new ScreenModel(id: 26, action: "Index", controller: SCREENS.MasterProduceTime, iconClass: "fa fa-cogs", parentId: 21));
                topNav.Add(new ScreenModel(id: 32, action: "Index", controller: SCREENS.MasterMachine, iconClass:"fa fa-cogs", parentId: 21));
                topNav.Add(new ScreenModel(id: 27, action: "Index", controller: SCREENS.MasterWorkCenter, iconClass: "fa fa-cogs", parentId: 21));
                topNav.Add(new ScreenModel(id: 28, action: "Index", controller: SCREENS.MasterMold, iconClass: "fa fa-cogs", parentId: 21));
                topNav.Add(new ScreenModel(id: 29, action: "Index", controller: SCREENS.MasterCustomerVendor, iconClass: "fa fa-cogs", parentId: 21));
                topNav.Add(new ScreenModel(id: 30, action: "Index", controller: SCREENS.MasterFactory, iconClass: "fa fa-cogs", parentId: 21));
                topNav.Add(new ScreenModel(id: 31, action: "Index", controller: SCREENS.MasterDepartment, iconClass: "fa fa-cogs", parentId: 21));
                topNav.Add(new ScreenModel(id: 32, action: "Index", controller: SCREENS.PurchasePrice, iconClass: "fa fa-cogs", parentId: 21));
                topNav.Add(new ScreenModel(id: 33, action: "Index", controller: SCREENS.SalePrice, iconClass: "fa fa-cogs", parentId: 21));

                topNav.Add(new ScreenModel(id: 41, action: "", controller: "System", visible: SystemPermission.CheckScreen(SCREENS.SystemAccount) || SystemPermission.CheckScreen(SCREENS.SystemGroup) || SystemPermission.CheckScreen(SCREENS.SystemConfig), iconClass: "fa fa-sitemap", isParent: true));
                topNav.Add(new ScreenModel(id: 42, action: "Index", controller: SCREENS.SystemAccount, iconClass: "fa fa-cogs", parentId: 41));
                topNav.Add(new ScreenModel(id: 43, action: "Index", controller: SCREENS.SystemGroup, iconClass: "fa fa-cogs", parentId: 41));
                topNav.Add(new ScreenModel(id: 44, action: "Index", controller: SCREENS.SystemConfig, iconClass: "fa fa-cogs", parentId: 41));
                // End drop down Menu
                return topNav;
            }
        }
        public static Dictionary<string, string> DictionaryActions = new Dictionary<string, string>()
        {
            {ACTIONS.View, "Xem" },
            {ACTIONS.Edit, "Sửa" },
            {ACTIONS.Delete, "Xóa" },
            {ACTIONS.Add, "Thêm mới" },
            {ACTIONS.DownloadTemplate, "Tải file mẫu" },
            {ACTIONS.UploadData, "Upload dữ liệu" },
            {ACTIONS.ExportData, "Xuất dữ liệu" },
            {ACTIONS.Print, "In" },
            {ACTIONS.AssetTransfer, "Điều chuyển tài sản" },
            //{ACTIONS.AssetWriteOff, "WriteOff tài sản" },
            {ACTIONS.ViewFile, "Xem ảnh/tài liệu" },
            {ACTIONS.Group, "Nhóm phân quyền" },
            {ACTIONS.Permission, "Phân quyền" }
        };
    }
}
