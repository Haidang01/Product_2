using System.Collections.Generic;

namespace Libs.Constants
{
    public class ApiUrl
    {
        //Master Item
        public const string MasterItem_Search = "api/MasterItem/search";
        public const string MasterItem_Detail = "api/MasterItem/detail";
        public const string MasterItem_Upsert = "api/MasterItem/upsert";
        public const string MasterItem_Delete = "api/MasterItem/delete";
    }

    public class WebApi
    {
        public class ProduceInStatus
        {
            public const string NhapKho = "I3";
            public const string NhapTruocQA = "I1";
            public const string NhapSauQA = "I2";
            public const string NhapTangThanhPham = "E3";
            public const string NhapTrichRutBangTay = "E4";
            public const string NhapKhoKhongRut = "E2";
            public const string NhapBo = "E1";
            public const string NhapKhoKiemKe = "E5";
            public const string Block = "ProduceInBlock";
            public const string Waiting = "ProduceInWaiting";
        }

        public static Dictionary<string, string> DictionaryProduceStatus = new()
        {
            {ProduceInStatus.NhapKho, "Nhập kho" },
            {ProduceInStatus.NhapTruocQA, "Nhập trước QA" },
            {ProduceInStatus.NhapSauQA, "Nhập sau QA" },
            {ProduceInStatus.NhapTangThanhPham, "Nhập tăng thành phẩm" },
            //{ProduceInStatus.NhapTrichRutBangTay, "Nhập trích rút bằng tay" },
            {ProduceInStatus.NhapTrichRutBangTay, "Nhập kho" },
            {ProduceInStatus.NhapKhoKhongRut, "Nhập kho không rút" },
            {ProduceInStatus.NhapBo, "Nhập bỏ số lượng trong kho" },
            {ProduceInStatus.NhapKhoKiemKe, "Nhập kho liên quan đến kiểm kê" },
            {ProduceInStatus.Block, "ProduceInBlock" },
            {ProduceInStatus.Waiting, "ProduceInWaiting" },
        };
        public static Dictionary<string, string> DictionaryProduceStatusInPlan = new()
        {
            {ProduceInStatus.NhapKho, "Nhập kho" },
            {ProduceInStatus.NhapTruocQA, "Nhập trước QA" },
            {ProduceInStatus.NhapSauQA, "Nhập sau QA" },
            {ProduceInStatus.NhapTangThanhPham, "Nhập tăng thành phẩm" },
            {ProduceInStatus.NhapTrichRutBangTay, "Nhập trích rút bằng tay" },
            {ProduceInStatus.NhapKhoKhongRut, "Nhập kho không rút" },
            {ProduceInStatus.Block, "Block" },
        };
        public static Dictionary<string, string> DictionaryProduceStatusOutPlan = new()
        {
            {ProduceInStatus.NhapKho, "Nhập kho" },
            {ProduceInStatus.NhapKhoKhongRut, "Nhập kho không rút" },
            {ProduceInStatus.NhapBo, "Nhập bỏ số lượng trong kho" },
            {ProduceInStatus.NhapKhoKiemKe, "Nhập kho liên quan đến kiểm kê" },
            {ProduceInStatus.Block, "Block" },
        };
        public class StatusType
        {
            public const string New = "New";
            public const string Issued = "Issued";
            public const string Reissued = "Reissued";
            public const string Importing = "Importing";
            public const string Completed = "Completed";
        }
        public static Dictionary<string, string> StatusTypeDictionary = new()
        {
            {StatusType.New, "Mới" },
            {StatusType.Issued, "Đã phát hành" },
            { StatusType.Reissued, "Phát hành lại" },
            {StatusType.Importing, "Đang nhập hàng" },
            {StatusType.Completed, "Đã hoàn thành" },
        };
        
        public static Dictionary<string, string> ProduceInstructionTypeDictionary = new()
        {
            {ProduceInstructionType.NotIssue, "Chưa phát hành" },
            {ProduceInstructionType.Issued, "Đã phát hành" },
            {ProduceInstructionType.Reissue, "Phát hành lại" },
            {ProduceInstructionType.Importing, "Đang nhập hàng" },
            {ProduceInstructionType.Completed, "Đã hoàn thành" },
        };
        public static Dictionary<string, string> DictionaryStockType = new()
        {
            {StockType.PurchaseIn, "Nhập kho NVL" },
            {StockType.ProduceTransfer, "Chuyển kho theo chỉ thị" },
            {StockType.ProduceIn, "Nhập kho thực tế sản xuất" },
            {StockType.ProduceWithdrawalDetail, "Nhập thực tế trích rút" },
            {StockType.StockTransfer, "Chuyển kho" },
            {StockType.SaleOut, "Xuất hàng" },
            {StockType.StockInventory, "Kiểm kê" },
        };
        public class MachineStatus
        {
            public const string OK = "1";
            public const string NG = "2";
            public const string RUN = "3";
            public const string STOP = "4";
        }
        public static Dictionary<string, string> DictionaryMachineStatus = new()
        {
            {MachineStatus.OK, "Sẵn sàng (OK)" },
            {MachineStatus.NG, "Đang bị lỗi (NG)" },
            {MachineStatus.RUN, "Đang chạy" },
            {MachineStatus.STOP, " Tạm dừng" },
        };
        
        public class PurchasingStatus
        {
            public const string NhapTruocQA = "ApprovedBeforeQA";
            public const string NhapSauQA = "ApprovedAfterQA";
            public const string NhapKho = "Approved";
            public const string Block = "PurchasingBlock";
            public const string Waiting = "PurchasingWaiting";
        }
        public static Dictionary<string, string> DictionaryPurchasingStatus = new()
        {
            {PurchasingStatus.NhapKho, "Nhập kho" },
            {PurchasingStatus.NhapTruocQA, "Nhập trước QA" },
            {PurchasingStatus.NhapSauQA, "Nhập sau QA" },
            {PurchasingStatus.Block, "Block" },
            {PurchasingStatus.Waiting, "Chờ kiểm" },
        };
        public class StockStatus
        {
            public static string StockNotUpdate = "NotUpdate";
            public static string StockIsUpdate = "IsUpdate";
        }
        public static Dictionary<string, string> DictionaryStockStatus = new()
        {
            {StockStatus.StockNotUpdate, "Chưa cập nhật tồn kho" },
            {StockStatus.StockIsUpdate, "Đã cập nhật tồn kho" },
        };
        public const decimal MaxQuantity = 999999;

        public class WarehouseType
        {
            public const string Material = "Material";
            public const string Product = "Product";
            public const string Line = "Line";
            public const string MaterialAndLine = "MaterialAndLine";
            public const string MaterialAndProduct = "MaterialAndProduct";
        }
        public static Dictionary<string, string> WarehouseTypeDictionary = new()
        {
            {WarehouseType.Material, "Kho nguyên liệu" },
            {WarehouseType.Product, "Kho thành phẩm" },
            {WarehouseType.Line, "Kho sản xuất" },
        };

        public class WorkCenterGroup
        {
            public const string Warehouse = "Warehouse";
            public const string Center = "Center";
            public const string Other = "Other";
            public const string WarehouseAndCenter = "WarehouseAndCenter";
        }
        public static Dictionary<string, string> WorkCenterGroupDictionary = new()
        {
            {WorkCenterGroup.Warehouse, "Kho" },
            {WorkCenterGroup.Center, "Bộ phận" },
            {WorkCenterGroup.Other, "Máy" },
        };

        public class CustomVendorGroup
        {
            public const string Customer = "1";
            public const string Vendor = "2";
            public const string Other = "3";
        }
        public static Dictionary<string, string> CustomVendorGroupDictionary = new()
        {
            {CustomVendorGroup.Customer, "Khách hàng" },
            {CustomVendorGroup.Vendor, "Nhà cung cấp" },
            {CustomVendorGroup.Other, "Khách hàng/Nhà cung cấp" },
        };

        public class SGTIN96
        {
            public const string Header = "01100000";
            public const string FilterValues = "001";
            public const string PartitionValues = "101";
            public const string CompanyCode = "010010000100010001010011";
        }

        public class InputTypeCode
        {
            public const string InPlan = "I";
            public const string OutPlan = "E";
        }

        public static Dictionary<string, string> InputTypeCodeDictionary = new()
        {
            {InputTypeCode.InPlan, "Trong kế hoạch" },
            {InputTypeCode.OutPlan, "Ngoài kế hoạch" },
        };

        public static Dictionary<string, string> InputTypeOutPlanDictionary = new()
        {
            {InputTypeCode.OutPlan, "Ngoài kế hoạch" },
        };

        public class ClassifyType
        {
            public const string Internal = "1";
            public const string Outside = "2";
        }
        public static Dictionary<string, string> ClassifyTypeDictionary = new()
        {
            {ClassifyType.Internal, "Nội bộ" },
            {ClassifyType.Outside, "Bên ngoài" },
        };

        public class ProduceInstructionType
        {
            public const string NotIssue = "NotIssue";
            public const string Issued = "Issued";
            public const string Reissue = "Reissue";
            public const string Importing = "Importing";
            public const string Completed = "Completed";
        }
        public class MasterItemType
        {
            public const string All = "";
            public const string Fg = "FG";
            public const string Pack = "Pack";
            public const string SemiFg = "SemiFG";
            public const string Raw = "Raw";
            
        }
        //public class MasterItemClassification
        //{
        //    public const string All = "";
        //    public const string Material = "M";
        //    public const string Product = "P";
        //    public const string SemiProduct = "S";
        //    public const string MaterialAndSemiProduct = "MS";
        //    public const string SemiProductAndProduct = "SP";
        //}
        public static Dictionary<string, string> MasterItemTypeDictionary = new()
        {
            {MasterItemType.Raw, "Raw" },
            {MasterItemType.Fg, "Fg" },
            {MasterItemType.SemiFg, "SemiFg" },
            {MasterItemType.Pack, "Pack" },
        };

        public class TaxType
        {
            public const string NotTax = "0";
            public const string Tax = "1";
        }
        public static Dictionary<string, string> TaxTypeDictionary = new()
        {
            {TaxType.NotTax, "Không thuế" },
            {TaxType.Tax, "Có thuế" },
        };

        public class ConfirmTypeData
        {
            public const string NewData = "NewData";
            public const string UpdateData = "UpdateData";
        }
        public static Dictionary<string, string> ConfirmTypeDataDictionary = new()
        {
            {ConfirmTypeData.NewData, "Thêm mới" },
            {ConfirmTypeData.UpdateData, "Chỉnh sửa" },
        };
        public class ConfirmType
        {
            public const string WaitConfirm = "WaitConfirm";
            public const string Confirmed = "Confirmed";
            public const string Shipping = "Shipping";
            public const string Completed = "Completed";
        }
        public static Dictionary<string, string> ConfirmTypeDictionary = new()
        {
            {ConfirmType.WaitConfirm, "Chờ xác nhận" },
            {ConfirmType.Confirmed, "Đã xác nhận" },
            {ConfirmType.Shipping, "Đang xuất hàng" },
            {ConfirmType.Completed, "Đã hoàn thành" },
        };

        public class ProductStockOutType
        {
            public const string ProduceInstruction = "ProduceInstruction";
            public const string Date = "Date";
        }
        public static Dictionary<string, string> ProductStockOutTypeDictionary = new()
        {
            {ProductStockOutType.ProduceInstruction, "Theo chỉ thị" },
            {ProductStockOutType.Date, "Tính tổng" },
        };
        public static class StockType
        {
            public const string PurchaseIn = "PurchaseIn";
            public const string ProduceTransfer = "ProduceTransfer";
            public const string ProduceIn = "ProduceIn";
            public const string ProduceWithdrawalDetail = "ProduceWithdrawalDetail";
            public const string StockTransfer = "StockTransfer";
            public const string SaleOut = "SaleOut";
            public const string StockInventory = "StockInventory";
        }
        public static class SystemScreenType
        {
            public const string SearchArea = "SearchArea";
            public const string View = "View";
            public const string Upsert = "Upsert";
            public const string Upload = "Upload";
            public const string Delete = "Delete";
            public const string Export = "Export";
        }

        public static class UpdateActionType
        {
            public const string Accumulation = "Accumulation";
            public const string Formula = "Formula";
        }

        public class ConfirmOrderStatus
        {
            public const string New = "New";
            public const string Importing = "Importing";
            public const string Shipping = "Shipping";
            public const string Completed = "Completed";
        }
        public static Dictionary<string, string> ConfirmOrderStatusDictionary = new()
        {
            {ConfirmOrderStatus.New, "Mới" },
            {ConfirmOrderStatus.Importing, "Đang nhập hàng" },
            {ConfirmOrderStatus.Shipping, "Đang xuất hàng" },
            {ConfirmOrderStatus.Completed, "Đã hoàn thành" },
        };

        public static class DefaultColumnName
        {
            public const string CreateBy = "CreatedBy";
            public const string CreateDateTime = "CreatedDateTime";
            public const string UpdatedBy = "UpdatedBy";
            public const string UpdateDateTime = "UpdatedDateTime";
            public const string UpdateDescription = "UpdatedDescription";
            public const string UpdateVersion = "UpdatedVesionNo";
        }

        public static class DefaultKeyDictionary
        {
            public const string MappingTable = "MappingTable";
        }
    }
}
