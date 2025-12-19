using System.Collections.Generic;
using System.Linq;
using System.Resources;
using HD_WebComponents.Models;
using Libs.Constants;
using Libs.Models.SystemPermission;
using static Libs.Constants.SCREENS;
using static Libs.Constants.ACTIONS;

namespace WebApplication.Helpers
{
    public class SystemPermission
    {

        public static string SYSTEM_ACCOUNT_GROUP ;

        public static List<SystemPermissionInsertModel> SYSTEM_GROUP_PERMISSIONS = new List<SystemPermissionInsertModel>();

        public static List<ScreenModel> NavBar()
        {
            var leftNav = new List<ScreenModel>();

            leftNav.Add(new ScreenModel(id: 1, controller: SaleOrder, visible: CheckScreen(SaleOrder), iconClass: "fa fa-cogs"));
            leftNav.Add(new ScreenModel(id: 3, controller: PurchaseOrder, visible: CheckScreen(PurchaseOrder), iconClass: "fa fa-cogs"));
            leftNav.Add(new ScreenModel(id: 4, controller: ProduceCommand, visible: CheckScreen(ProduceCommand), iconClass: "mdi mdi-clipboard-text"));
            leftNav.Add(new ScreenModel(id: 5, controller: ProduceWithdrawal, visible: CheckScreen(ProduceWithdrawal), iconClass: "mdi mdi-clipboard-text"));
            leftNav.Add(new ScreenModel(id: 6, controller: ProduceTransfer, visible: CheckScreen(ProduceTransfer), iconClass: "mdi mdi-clipboard-text"));
            leftNav.Add(new ScreenModel(id: 7, controller: PurchaseIn, visible: CheckScreen(PurchaseIn), iconClass: "mdi mdi-clipboard-text"));
            leftNav.Add(new ScreenModel(id: 10, controller: ProduceIn, visible: CheckScreen(ProduceIn), iconClass: "mdi mdi-clipboard-text"));
            leftNav.Add(new ScreenModel(id: 11, controller: StockWithdrawal, visible: CheckScreen(StockWithdrawal), iconClass: "mdi mdi-clipboard-text"));
            leftNav.Add(new ScreenModel(id: 12, controller: StockTransfer, visible: CheckScreen(StockTransfer), iconClass: "mdi mdi-clipboard-text"));
            leftNav.Add(new ScreenModel(id: 13, controller: SaleOut, visible: CheckScreen(SaleOut), iconClass: "mdi mdi-clipboard-text"));
            leftNav.Add(new ScreenModel(id: 14, controller: StockInventory, visible: CheckScreen(StockInventory), iconClass: "mdi mdi-clipboard-text"));
            leftNav.Add(new ScreenModel(id: 15, controller: StockReportInventory, visible: CheckScreen(StockReportInventory), iconClass: "mdi mdi-clipboard-text"));
            leftNav.Add(new ScreenModel(id: 16, controller: ProduceRetrieval, visible: CheckScreen(ProduceRetrieval), iconClass: "mdi mdi-clipboard-text"));

            // drop down Menu Master
            bool visibleMaster = CheckScreen(MasterItem) || CheckScreen(MasterBom) || CheckScreen(MasterProductProcess) || CheckScreen(MasterMachine) || CheckScreen(MasterWorkCenter) || CheckScreen(MasterCustomerVendor) || CheckScreen(MasterFactory) || CheckScreen(MasterDepartment);
            if (visibleMaster)
            {
                leftNav.Add(new ScreenModel(id: 21, controller: Master, action: "", visible: visibleMaster, iconClass: "fa fa-sitemap", isParent: true));
                leftNav.Add(new ScreenModel(id: 22, controller: MasterItem, visible: CheckScreen(MasterItem), iconClass: "fa fa-industry", parentId: 21));
                leftNav.Add(new ScreenModel(id: 24, controller: MasterBom, visible: CheckScreen(MasterBom), iconClass: "fa fa-building", parentId: 21));
                leftNav.Add(new ScreenModel(id: 25, controller: MasterProductProcess, visible: CheckScreen(MasterProductProcess), iconClass: "fa fa-cogs", parentId: 21));
                leftNav.Add(new ScreenModel(id: 26, controller: MasterMachine, visible: CheckScreen(MasterMachine), iconClass: "fa fa-cogs", parentId: 21));
                leftNav.Add(new ScreenModel(id: 27, controller: MasterWorkCenter, visible: CheckScreen(MasterWorkCenter), iconClass: "fa fa-cogs", parentId: 21));
                leftNav.Add(new ScreenModel(id: 28, controller: MasterCustomerVendor, visible: CheckScreen(MasterCustomerVendor), iconClass: "fa fa-cogs", parentId: 21));
                leftNav.Add(new ScreenModel(id: 29, controller: MasterFactory, visible: CheckScreen(MasterFactory), iconClass: "fa fa-cogs", parentId: 21));
                leftNav.Add(new ScreenModel(id: 30, controller: MasterDepartment, visible: CheckScreen(MasterDepartment), iconClass: "fa fa-cogs", parentId: 21));
            }

            // drop down Menu System
            bool visibleSystem = CheckScreen(SystemAccount) || CheckScreen(SystemGroup) || CheckScreen(SystemConfig);
            if (visibleSystem)
            {
                leftNav.Add(new ScreenModel(id: 31, controller: SCREENS.System, action: "", visible: visibleSystem, iconClass: "fa fa-sitemap", isParent: true));
                leftNav.Add(new ScreenModel(id: 32, controller: SystemAccount, visible: CheckScreen(SystemAccount), iconClass: "fa fa-user", parentId: 31));
                leftNav.Add(new ScreenModel(id: 33, controller: SystemGroup, visible: CheckScreen(SystemGroup), iconClass: "fa fa-users", parentId: 31));
                leftNav.Add(new ScreenModel(id: 34, controller: SystemConfig, visible: CheckScreen(SystemConfig), iconClass: "fas fa-server", parentId: 31));
            }

            return leftNav;
        }

        public static List<PermisionItem> FullPermissions()
        {
            var searchArea = new List<PermisionItem>();

            searchArea.AddRange(new List<PermisionItem> { 
                new PermisionItem(screen:SaleOrder, actions: new string[]{ View, Add, Edit, Delete,DownloadTemplate,UploadData}),
                new PermisionItem(screen:PurchaseOrder, actions: new string[]{ View, Add,Edit, Delete,DownloadTemplate,UploadData }),
                new PermisionItem(screen:ProduceCommand, actions: new string[]{ View, Add, Edit, Delete,DownloadTemplate,UploadData }),
                new PermisionItem(screen:ProduceWithdrawal, actions: new string[]{View}),
                new PermisionItem(screen:ProduceTransfer, actions: new string[]{ View, Edit, Delete}),
                new PermisionItem(screen:PurchaseIn, actions: new string[]{View, Add, Edit, Delete, DownloadTemplate, UploadData }),
                new PermisionItem(screen:ProduceIn, actions: new string[]{ View, Edit,Delete,DownloadTemplate,UploadData }),
                new PermisionItem(screen:StockWithdrawal, actions: new string[]{View, Add, Edit}),
                new PermisionItem(screen:StockTransfer, actions: new string[]{View, Add, Edit, Delete, DownloadTemplate, UploadData }),
                new PermisionItem(screen:SaleOut, actions: new string[]{View, Add, Edit, Delete, DownloadTemplate, UploadData }),
                new PermisionItem(screen:StockInventory, actions: new string[]{View, Delete }),
                new PermisionItem(screen:StockReportInventory, actions: new string[]{View, Delete}),
                new PermisionItem(screen:ProduceRetrieval, actions: new string[]{ View}),
                new PermisionItem(screen:MasterItem, actions: new string[]{View, Add, Edit, Delete, DownloadTemplate, UploadData }),
                new PermisionItem(screen:MasterBom, actions: new string[]{View, Add, Edit, Delete, DownloadTemplate, UploadData }),
                new PermisionItem(screen:MasterProductProcess, actions: new string[]{ View, Add, Edit, Delete,DownloadTemplate,UploadData }),
                new PermisionItem(screen:MasterProduceTime, actions: new string[]{ View, Add, Edit, Delete,DownloadTemplate,UploadData }),
                new PermisionItem(screen:MasterMachine, actions: new string[]{ View, Add, Edit, Delete,DownloadTemplate,UploadData }),
                new PermisionItem(screen:MasterWorkCenter, actions: new string[]{View, Add, Edit, Delete, DownloadTemplate, UploadData }),
                 new PermisionItem(screen:MasterProcess, actions: new string[]{ View, Add, Edit, Delete,DownloadTemplate,UploadData }),
                new PermisionItem(screen:MasterMold, actions: new string[]{View, Add, Edit, Delete, DownloadTemplate, UploadData }),
                new PermisionItem(screen:MasterCustomerVendor, actions: new string[]{ View, Add, Edit, Delete,DownloadTemplate,UploadData }),
                new PermisionItem(screen:PurchasePrice, actions: new string[]{View, Add, Edit, Delete, DownloadTemplate, UploadData }),
                new PermisionItem(screen:SalePrice, actions: new string[]{ View, Add, Edit, Delete,DownloadTemplate,UploadData }),
                new PermisionItem(screen:SystemAccount, actions: new string[]{ View, Add, Edit, Delete, DownloadTemplate, UploadData }),
                new PermisionItem(screen:SystemGroup, actions: new string[]{ View, Add, Edit, Delete, Permission,DownloadTemplate, UploadData }),
                new PermisionItem(screen:SystemConfig, actions: new string[]{ View, Edit  }) });

            return searchArea;
        }

        public class PermisionItem
        {
            public string Screen;
            public List<string> Actions = new List<string>();
            public PermisionItem(string screen, params string[] actions)
            {
                this.Screen = screen;
                foreach (var action in actions)
                {
                    this.Actions.Add(action);
                }
            }
        }

        public static bool CheckScreen(string screen)
        {
            var result = false;
            if(SYSTEM_ACCOUNT_GROUP.Contains(WebApp.GROUP_ADMIN))
            {
                result = true;
            }    
            else
            {
                var checkScreen = SYSTEM_GROUP_PERMISSIONS.Where(a => a.ScreenCode == screen).FirstOrDefault();
                result = checkScreen != null ? true : false;
            }    
            
            return result;
        }

        public static bool CheckAction(string screen, string action)
        {
            bool result = false;
            if (SYSTEM_ACCOUNT_GROUP.Contains(WebApp.GROUP_ADMIN))
            {
                result = true;
            }
            else
            {
                var screens = SYSTEM_GROUP_PERMISSIONS.Where(a => a.ScreenCode == screen);

                if (screens != null)
                {
                    foreach (var item in screens)
                    {
                        bool checkAction = item.Actions.Contains(action);
                        if (checkAction)
                        {
                            result = checkAction;
                            break;
                        }
                    }
                }
            }
                
            return result;
        }

        public static string ScreenText(string screenName)
        {
            ResourceManager resourceManager = new ResourceManager("WebApplication.Resources.Views.Shared.Screens.Screens", typeof(Resources.Views.Shared.Screens.Screens).Assembly);
            string screenText = resourceManager.GetString(screenName);
            return screenText;
        }
    }
}
