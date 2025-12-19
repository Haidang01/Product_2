using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libs.Constants
{
    public partial class FilePath
    {
        public static string StockIn_TemplateImport;
        public static string ProduceInstruction_TemplateImport = $"{Directory.GetCurrentDirectory()}/Templates/BusinessFunction/Import/ProduceInstruction.xlsx";
        public static string ProduceIn_TemplateImport = $"{Directory.GetCurrentDirectory()}/Templates/BusinessFunction/Import/ProduceIn.xlsx";
        public static string PurchaseOrder_TemplateImport = $"{Directory.GetCurrentDirectory()}/Templates/BusinessFunction/Import/PurchaseOrder.xlsx";
        public static string SaleOrder_TemplateImport = $"{Directory.GetCurrentDirectory()}/Templates/BusinessFunction/Import/SaleOrder.xlsx";
        public static string SaleOrder_TemplateExport = $"{Directory.GetCurrentDirectory()}/Templates/BusinessFunction/Export/SaleOrder.xlsx";
        public static string SaleOut_TemplateImport = $"{Directory.GetCurrentDirectory()}/Templates/BusinessFunction/Import/SaleOut.xlsx";
        public static string StockTransfer_TemplateImport = $"{Directory.GetCurrentDirectory()}/Templates/BusinessFunction/Import/StockTransfer.xlsx";
        public static string PurchaseIn_TemplateImport = $"{Directory.GetCurrentDirectory()}/Templates/BusinessFunction/Import/PurchaseIn.xlsx";

        public static string ProduceInstruction_TemplateExport = $"{Directory.GetCurrentDirectory()}/Templates/BusinessFunction/Export/ProduceInstruction.xlsx";
        public static string ProduceInstruction_TemplatePrint = $"{Directory.GetCurrentDirectory()}/Templates/BusinessFunction/Export/ProduceInstructionPrint.xlsx";
        public static string PurchaseOrder_TemplateExport = $"{Directory.GetCurrentDirectory()}/Templates/BusinessFunction/Export/PurchaseOrder.xlsx";
        public static string PurchaseOrder_TemplatePrint = $"{Directory.GetCurrentDirectory()}/Templates/BusinessFunction/Export/PurchaseOrderPrint.xlsx";
    }
}
