// using Microsoft.AspNetCore.Http;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Configuration;
// using WebAPI.DataAccess;
// using System;
// using System.Collections.Concurrent;
// using System.Collections.Generic;
// using System.Globalization;
// using System.Linq;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.InputType;
// using Libs.Models.Language;
// using Libs.Models.ProduceIn;
// using static Libs.Constants.WebApi;
// using HD_Helpers;
// using Libs.Models.MasterWorkCenter;
// using Libs.Constants;
// using HD_Helpers.Models;
// using HD_ExcelHelper;
// using Newtonsoft.Json;
// using OfficeOpenXml;
// using System.IO;
// using WebAPI.Exceptions;
// using Microsoft.Data.SqlClient;
// using WebAPI.Helpers;
// using System.Dynamic;
// using HD_QRCodeHelper;
// using Libs.Models.MasterItem;
// using PdfSharp.Pdf;
// using PdfSharp.Pdf.IO;
// using QuestPDF.Fluent;
// using QuestPDF.Infrastructure;
// using WebAPI.Templates.Documents;
//
// namespace WebAPI.Services
// {
//     public class ProduceInService : BaseServices
//     {
//         private readonly ApplicationDbContext _dbContext;
//         private CommonServices _commonServices;
//         private readonly string templateFilePath = FilePath.ProduceIn_TemplateImport;
//         private readonly string tableName = SCREENS.ProduceIn;
//
//         public ProduceInService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, IConfiguration config, CommonServices commonServices) : base(accesor, config)
//         {
//             _dbContext = dbContext;
//             _commonServices = commonServices;
//         }
//
//         /// <summary>
//         /// Lay danh sach ngon ngu Control app va danh sach kho
//         /// </summary>
//         /// <param name="langCode"></param>
//         /// <param name="controlCode"></param>
//         /// <returns></returns>
//         public async Task<ProduceInControlModel> GetListWH(string langCode, string controlCode)
//         {
//             var result = GetLineInputControl(_dbContext, langCode, controlCode);
//             if (result == null)
//             {
//                 //return res.OnException(responseCode: 400, data: result);
//                 return null;
//             }
//
//             return result;
//         }
//
//         public async Task<object> GetDataPrintPallet(DateTime produceDate)
//         {
//             var dataPrint = new PalletLabelPrintData();
//             var masterItems = _dbContext.MasterItems
//                 .ToDictionary(x => x.ProductCode, x => x);
//             var rawData = await _dbContext.ProduceInDetails
//                 .Where(x => x.ScanDate.Value.Date == produceDate.Date)
//                 .ToListAsync();
//             if (rawData == null || rawData.Count <= 0)
//             {
//                 throw new HdsException(new Message(400, "Không có dữ liệu để in tem!!!"));
//             }
//
//             dataPrint.DataTable = rawData
//                 .Select((y, index) =>
//                 {
//                     var product = masterItems[y.ProductCode];
//
//                     if (y.CartonPerPallet is null || y.CartonPerPallet == 0)
//                     {
//                         throw new HdsException(new Message(400, $"Sản phẩm {y.ProductCode} chưa khai báo quy cách đóng thùng!!!"));
//                     }
//
//                     return new PalletLabelPrintItem
//                     {
//                         Id = y.Id,
//                         Stt = index,
//                         NumberOfBoxes = y.Quantity / (decimal)y.CartonPerPallet,
//                         QuantityPerCarton = y.CartonPerPallet,
//                         Checked = y.Quantity != 0,
//                         ProductCode = y.ProductCode,
//                         ProductName = product.ProductName,
//                         Location = y.LocationCode,
//                         Warehouse = y.WarehouseCode,
//                         ProduceDate = y.ScanDate.Value.ToString("dd/MM/yyyy"),
//                         LotNo = y.LotNo,
//                         BatchNo = y.BatchNoTotal,
//                         Quantity = y.Quantity,
//                         Wo = y.WoNo,
//                         So = y.So,
//                     };
//                 })
//                 .ToList();
//
//             return dataPrint;
//         }
//
//         private ProduceInControlModel GetLineInputControl(ApplicationDbContext db, string langCode, string controlCode)
//         {
//             ProduceInControlModel _lineInputControl = new ProduceInControlModel();
//             List<LangControlModel> lstLangControl = new List<LangControlModel>();
//
//             //Lay danh sach kho
//             List<MasterWorkCenterModel> lstWH = new List<MasterWorkCenterModel>();
//             var resultLang = _commonServices.GetListMasterWorkCenter(db, group: WorkCenterGroup.Warehouse, warehouseType: WarehouseType.Line);
//             if (resultLang != null && resultLang.Count > 0)
//             {
//                 foreach (var item in resultLang)
//                 {
//                     lstWH.Add(new MasterWorkCenterModel()
//                     {
//                         Code = item.WorkCenterCode,
//                         Name = item.WorkCenterName,
//                         Type = item.WarehouseType,
//                         Description = item.Description
//                     });
//                 }
//             }
//
//             _lineInputControl.ListWarehouse = lstWH;
//
//             return _lineInputControl;
//         }
//
//         public async Task<ServiceResponseModel> GetListWO(DateTime? fromDate, DateTime? toDate)
//         {
//             ServiceResponseModel res = new();
//
//             List<ProduceInWoModel> lstWO = new List<ProduceInWoModel>();
//             var result = SelectWO(_dbContext, fromDate, toDate);
//             if (result != null && result.Count > 0)
//             {
//                 foreach (var item in result.Select(a => a.Wo).Distinct().ToList())
//                 {
//                     var dataInputed = GetDataInputedByWO(_dbContext, item); //lay du lieu san xuat theo WO
//                     if (dataInputed == null || dataInputed.Count <= 0)
//                     {
//                         List<InputStatusModel> inputStatus = new List<InputStatusModel>();
//                         inputStatus.Add(new InputStatusModel()
//                         {
//                             Type = ProduceInStatus.NhapTruocQA,
//                             Name = "Nhập trước kiểm tra"
//                         });
//                         inputStatus.Add(new InputStatusModel()
//                         {
//                             Type = ProduceInStatus.NhapKho,
//                             Name = "Nhập kho"
//                         });
//                         inputStatus.Add(new InputStatusModel()
//                         {
//                             Type = ProduceInStatus.NhapBo,
//                             Name = "Nhập bỏ"
//                         });
//                         inputStatus.Add(new InputStatusModel()
//                         {
//                             Type = ProduceInStatus.NhapKhoKhongRut,
//                             Name = "Nhập rút nguyên liệu"
//                         });
//
//                         foreach (var itemW in result.Where(a => a.Wo.Equals(item)).ToList())
//                         {
//                             var i = _commonServices.GetMasterItemByProductCode(_dbContext, itemW.ProductCode);
//                             var qtyInputed = GetQuantityInputed(_dbContext, itemW.Wo, itemW.ProductCode); //lay so luong tong da nhap
//
//                             lstWO.Add(new ProduceInWoModel()
//                             {
//                                 WONo = itemW.Wo,
//                                 WODate = itemW.ReleasedDate.ToString("MM/dd/yyyy"),
//                                 ProductCode = i.ProductCode,
//                                 ProductName = i.ProductName,
//                                 // RfidCode = i.Irfid,
//                                 NumOfPlan = itemW.NumOfPlan,
//                                 Quantity = qtyInputed,
//                                 ListStatus = inputStatus
//                             });
//                         }
//                     }
//                     else
//                     {
//                         var type = dataInputed.FirstOrDefault();
//                         if (result.Where(a => a.Wo.Equals(item)).Sum(a => a.NumOfPlan) > dataInputed.Sum(a => a.Quantity))
//                         {
//                             List<InputStatusModel> inputStatus = new List<InputStatusModel>();
//                             //if (type.Classification.Equals("I"))
//                             //{
//                             //    switch (type.Status)
//                             //    {
//                             //        case ProduceInStatus.NhapTruocQA:
//                             //            inputStatus.Add(new InputStatusModel()
//                             //            {
//                             //                Type = ProduceInStatus.NhapTruocQA,
//                             //                Name = "Nhập trước kiểm tra"
//                             //            });
//                             //            break;
//                             //        case "I2":
//                             //            inputStatus.Add(new InputStatusModel()
//                             //            {
//                             //                Type = ProduceInStatus.NhapSauQA,
//                             //                Name = "Nhập sau kiểm tra"
//                             //            });
//                             //            break;
//                             //        case "I3":
//                             //            inputStatus.Add(new InputStatusModel()
//                             //            {
//                             //                Type = ProduceInStatus.NhapKho,
//                             //                Name = "Nhập kho"
//                             //            });
//                             //            break;
//                             //    }
//                             //}
//                             //else
//                             //{
//                             //    switch (type.Status)
//                             //    {
//                             //        case ProduceInStatus.NhapBo:
//                             //            inputStatus.Add(new InputStatusModel()
//                             //            {
//                             //                Type = ProduceInStatus.NhapBo,
//                             //                Name = "Nhập bỏ"
//                             //            });
//                             //   break;
//                             //  case ProduceInStatus.NhapKhoKhongRut:
//                             //   inputStatus.Add(new InputStatusModel()
//                             //   {
//                             //    Type = ProduceInStatus.NhapKhoKhongRut,
//                             //    Name = "Nhập rút nguyên liệu"
//                             //   });
//                             //   break;
//                             // }
//                             //}
//                             inputStatus.Add(new InputStatusModel()
//                             {
//                                 Type = type.Status,
//                                 Name = DictionaryProduceStatus.GetValueOrDefault(type.Status)
//                             });
//
//                             foreach (var itemW in result.Where(a => a.Wo.Equals(item)).ToList())
//                             {
//                                 var i = _commonServices.GetMasterItemByProductCode(_dbContext, itemW.ProductCode);
//                                 var qtyInputed = GetQuantityInputed(_dbContext, itemW.Wo, itemW.ProductCode);
//
//                                 if (itemW.NumOfPlan > qtyInputed)
//                                 {
//                                     lstWO.Add(new ProduceInWoModel()
//                                     {
//                                         WONo = itemW.Wo,
//                                         WODate = itemW.ReleasedDate.ToString("MM/dd/yyyy"),
//                                         ProductCode = i.ProductCode,
//                                         ProductName = i.ProductName,
//                                         RfidCode = i.Irfid,
//                                         NumOfPlan = itemW.NumOfPlan,
//                                         Quantity = qtyInputed,
//                                         ListStatus = inputStatus
//                                     });
//                                 }
//                             }
//                         }
//                         else
//                         {
//                             if (type.Status.Equals(ProduceInStatus.NhapTruocQA))
//                             {
//                                 List<InputStatusModel> inputStatus = new List<InputStatusModel>();
//                                 inputStatus.Add(new InputStatusModel()
//                                 {
//                                     Type = ProduceInStatus.NhapSauQA,
//                                     Name = DictionaryProduceStatus.GetValueOrDefault(ProduceInStatus.NhapSauQA)
//                                 });
//
//                                 foreach (var itemW in result.Where(a => a.Wo.Equals(item)).ToList())
//                                 {
//                                     var i = _commonServices.GetMasterItemByProductCode(_dbContext, itemW.ProductCode);
//                                     var qtyInputed = GetQuantityInputed(_dbContext, itemW.Wo, itemW.ProductCode);
//
//                                     lstWO.Add(new ProduceInWoModel()
//                                     {
//                                         WONo = itemW.Wo,
//                                         WODate = itemW.ReleasedDate.ToString("MM/dd/yyyy"),
//                                         ProductCode = i.ProductCode,
//                                         ProductName = i.ProductName,
//                                         RfidCode = i.Irfid,
//                                         NumOfPlan = itemW.NumOfPlan,
//                                         Quantity = qtyInputed,
//                                         ListStatus = inputStatus
//                                     });
//                                 }
//                             }
//                         }
//                     }
//                 }
//
//
//                 if (lstWO == null || lstWO.Count <= 0)
//                 {
//                     return res.OnException(responseCode: 400, data: lstWO);
//                 }
//
//                 return res.OnSuccess(data: lstWO);
//             }
//             else
//             {
//                 return res.OnException(responseCode: 400, data: lstWO);
//             }
//         }
//
//         private List<ProduceCommand> SelectWO(ApplicationDbContext db, DateTime? fromDate, DateTime? toDate)
//         {
//             string SQL = $"SELECT * FROM ProduceCommand A WHERE 1 = 1 AND A.[Completed] = 'N' ";
//             SQL += fromDate == null ? "" : $"AND A.[ReleasedDate] >= '{fromDate}' ";
//             SQL += toDate == null ? "" : $"AND A.[ReleasedDate] <= '{toDate}' ";
//             SQL += _commonServices.SqlWithFactoryAndDepartment(db);
//
//             var result = db.ProduceCommands.FromSqlRaw(SQL).AsNoTracking().ToList();
//             return result;
//         }
//
//         private decimal GetQuantityInputed(ApplicationDbContext db, string wo, string itemCode)
//         {
//             string SQL = $"SELECT * FROM ProduceIn A WHERE 1 = 1 ";
//             SQL += string.IsNullOrEmpty(wo) ? "" : $"AND A.[WONo] = '{wo}' ";
//             SQL += string.IsNullOrEmpty(itemCode) ? "" : $"AND A.[ProductCode] = '{itemCode}' ";
//             SQL += _commonServices.SqlWithFactoryAndDepartment(db);
//
//             var result = db.ProduceIns.FromSqlRaw(SQL).AsNoTracking().ToList().Sum(a => a.Quantity);
//             return result;
//         }
//
//         private List<ProduceIn> GetDataInputedByWO(ApplicationDbContext db, string wo)
//         {
//             string SQL = $"SELECT * FROM ProduceIn A WHERE 1 = 1 ";
//             SQL += string.IsNullOrEmpty(wo) ? "" : $"AND A.[WONo] = '{wo}' ";
//             SQL += $"AND A.[Quantity] > 0 ";
//             SQL += $"AND A.[Quantity] < A.[NumOfPlan] ";
//             SQL += _commonServices.SqlWithFactoryAndDepartment(db);
//
//             var result = db.ProduceIns.FromSqlRaw(SQL).AsNoTracking().ToList();
//             return result;
//         }
//
//         public async Task<List<ProduceInWoModel>> GetListWO2(DateTime? fromDate, DateTime? toDate)
//         {
//             List<ProduceInWoModel> lstWO = new List<ProduceInWoModel>();
//             var result = SelectWO(_dbContext, fromDate, toDate);
//             if (result != null && result.Count > 0)
//             {
//                 foreach (var item in result.Select(a => a.Wo).Distinct().ToList())
//                 {
//                     var dataInputed = _dbContext.ProduceIns
//                         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                         .Where(a => a.WoNo.Equals(item)).OrderBy(a => a.ProductCode).ThenBy(a => a.NumberProcess).ToList();
//                     if (dataInputed != null && dataInputed.Count > 0)
//                     {
//                         var type = dataInputed.FirstOrDefault();
//                         if (dataInputed.Sum(a => a.NumOfPlan) > dataInputed.Sum(a => a.Quantity))
//                         {
//                             List<InputStatusModel> inputStatus = new List<InputStatusModel>();
//                             if (type.Classification.Equals("I"))
//                             {
//                                 switch (type.Status)
//                                 {
//                                     case "I1":
//                                         inputStatus.Add(new InputStatusModel()
//                                         {
//                                             Type = ProduceInStatus.NhapTruocQA,
//                                             Name = "Nhập trước kiểm tra"
//                                         });
//                                         break;
//                                     case "I2":
//                                         inputStatus.Add(new InputStatusModel()
//                                         {
//                                             Type = ProduceInStatus.NhapSauQA,
//                                             Name = "Nhập sau kiểm tra"
//                                         });
//                                         break;
//                                     case "I3":
//                                         inputStatus.Add(new InputStatusModel()
//                                         {
//                                             Type = ProduceInStatus.NhapKho,
//                                             Name = "Nhập kho"
//                                         });
//                                         break;
//                                     default:
//                                         inputStatus.Add(new InputStatusModel()
//                                         {
//                                             Type = ProduceInStatus.NhapTruocQA,
//                                             Name = "Nhập trước kiểm tra"
//                                         });
//                                         inputStatus.Add(new InputStatusModel()
//                                         {
//                                             Type = ProduceInStatus.NhapKho,
//                                             Name = "Nhập kho"
//                                         });
//                                         break;
//                                 }
//                             }
//                             else
//                             {
//                                 switch (type.Status)
//                                 {
//                                     case ProduceInStatus.NhapBo:
//                                         inputStatus.Add(new InputStatusModel()
//                                         {
//                                             Type = ProduceInStatus.NhapBo,
//                                             Name = "Nhập bỏ"
//                                         });
//                                         break;
//                                     case ProduceInStatus.NhapKhoKhongRut:
//                                         inputStatus.Add(new InputStatusModel()
//                                         {
//                                             Type = ProduceInStatus.NhapKhoKhongRut,
//                                             Name = "Nhập rút nguyên liệu"
//                                         });
//                                         break;
//                                     default:
//                                         inputStatus.Add(new InputStatusModel()
//                                         {
//                                             Type = ProduceInStatus.NhapBo,
//                                             Name = "Nhập bỏ"
//                                         });
//                                         inputStatus.Add(new InputStatusModel()
//                                         {
//                                             Type = ProduceInStatus.NhapKhoKhongRut,
//                                             Name = "Nhập rút nguyên liệu"
//                                         });
//                                         break;
//                                 }
//                             }
//                             //inputStatus.Add(new InputStatusModel()
//                             //{
//                             //    Type = type.Status,
//                             //    Name = DictionaryProduceStatus.GetValueOrDefault(type.Status)
//                             //});
//
//                             List<ProduceInProcessModel> listProcess = new List<ProduceInProcessModel>();
//                             foreach (var itemP in dataInputed)
//                             {
//                                 if (!string.IsNullOrEmpty(itemP.ProcessCode))
//                                 {
//                                     listProcess.Add(new ProduceInProcessModel()
//                                     {
//                                         ProcessCode = itemP.ProcessCode,
//                                         ProductCode = itemP.ProductCode,
//                                         NumberProcess = itemP.NumberProcess.ToString()
//                                     });
//                                 }
//                             }
//
//                             //foreach (var itemW in dataInputed)
//                             //{
//                             //    var i = _dbContext.ItemMasters.FirstOrDefault(a => a.InternalCode.Equals(itemW.ProductCode));
//
//                             //    if (itemW.NumOfPlan > itemW.Quantity)
//                             //    {
//                             //        lstWO.Add(new WOModel()
//                             //        {
//                             //            WONo = itemW.Wono,
//                             //            WODate = itemW.Wodate.ToString("MM/dd/yyyy"),
//                             //            ProductCode = i.InternalCode,
//                             //            ProductName = i.ProductName,
//                             //            RfidCode = i.Irfid,
//                             //            NumOfPlan = itemW.NumOfPlan,
//                             //            Quantity = itemW.Quantity,
//                             //            ProcessCode = itemW.ProcessCode,
//                             //            NumberProcess = itemW.NumberProcess.ToString(),
//                             //            ListStatus = inputStatus,
//                             //            ListProcess = listProcess
//                             //        });
//                             //    }
//                             //}
//
//                             for (int i = 0; i < dataInputed.Count(); i++)
//                             {
//                                 var it = _commonServices.GetMasterItemByProductCode(_dbContext, dataInputed[i].ProductCode);
//                                 if (dataInputed[i].NumOfPlan > dataInputed[i].Quantity)
//                                 {
//                                     if (i == 0)
//                                     {
//                                         lstWO.Add(new ProduceInWoModel()
//                                         {
//                                             SaleOrderCode = dataInputed[i].So,
//                                             BranchCode = dataInputed[i].BranchCode,
//                                             WONo = dataInputed[i].WoNo,
//                                             WODate = dataInputed[i].WoDate.ToString("MM/dd/yyyy"),
//                                             ProductCode = it.ProductCode,
//                                             ProductName = it.ProductName,
//                                             RfidCode = it.Irfid,
//                                             NumOfPlan = dataInputed[i].NumOfPlan,
//                                             Quantity = dataInputed[i].Quantity,
//                                             Remaining = dataInputed[i].NumOfPlan, //công đoạn đầu tiên số lượng còn lại bằng số lượng kế hoạch
//                                             ProcessCode = dataInputed[i].ProcessCode,
//                                             NumberProcess = dataInputed[i].NumberProcess.ToString(),
//                                             ListStatus = inputStatus,
//                                             ListProcess = listProcess
//                                         });
//                                     }
//                                     else
//                                     {
//                                         var itemLastList = lstWO.LastOrDefault();
//                                         decimal remaining = dataInputed[i - 1].Quantity; //Số lượng còn lại của công đoạn sau bằng số lượng đã nhập của công đoạn trước
//                                         if (itemLastList?.ProductCode != dataInputed[i].ProductCode)
//                                         {
//                                             remaining = dataInputed[i].NumOfPlan;
//                                         }
//
//                                         lstWO.Add(new ProduceInWoModel()
//                                         {
//                                             SaleOrderCode = dataInputed[i].So,
//                                             BranchCode = dataInputed[i].BranchCode,
//                                             WONo = dataInputed[i].WoNo,
//                                             WODate = dataInputed[i].WoDate.ToString("MM/dd/yyyy"),
//                                             ProductCode = it.ProductCode,
//                                             ProductName = it.ProductName,
//                                             // RfidCode = it.Irfid,
//                                             NumOfPlan = dataInputed[i].NumOfPlan,
//                                             Quantity = dataInputed[i].Quantity,
//                                             Remaining = remaining,
//                                             ProcessCode = dataInputed[i].ProcessCode,
//                                             NumberProcess = dataInputed[i].NumberProcess.ToString(),
//                                             ListStatus = inputStatus,
//                                             ListProcess = listProcess
//                                         });
//                                     }
//                                 }
//                             }
//                         }
//                         else
//                         {
//                             if (type.Classification.Equals("I") && type.Status.Equals(ProduceInStatus.NhapTruocQA))
//                             {
//                                 List<InputStatusModel> inputStatus = new List<InputStatusModel>();
//                                 inputStatus.Add(new InputStatusModel()
//                                 {
//                                     Type = ProduceInStatus.NhapSauQA,
//                                     Name = DictionaryProduceStatus.GetValueOrDefault(ProduceInStatus.NhapSauQA)
//                                 });
//
//                                 List<ProduceInProcessModel> listProcess = new List<ProduceInProcessModel>();
//                                 foreach (var itemP in dataInputed)
//                                 {
//                                     listProcess.Add(new ProduceInProcessModel()
//                                     {
//                                         ProcessCode = itemP.ProcessCode,
//                                         ProductCode = itemP.ProductCode,
//                                         NumberProcess = itemP.NumberProcess.ToString()
//                                     });
//                                 }
//
//                                 //foreach (var itemW in dataInputed)
//                                 //{
//                                 //    var i = _dbContext.ItemMasters.FirstOrDefault(a => a.InternalCode.Equals(itemW.ProductCode));
//
//                                 //    lstWO.Add(new WOModel()
//                                 //    {
//                                 //        WONo = itemW.Wono,
//                                 //        WODate = itemW.Wodate.ToString("MM/dd/yyyy"),
//                                 //        ProductCode = i.InternalCode,
//                                 //        ProductName = i.ProductName,
//                                 //        RfidCode = i.Irfid,
//                                 //        NumOfPlan = itemW.NumOfPlan,
//                                 //        Quantity = itemW.Quantity,
//                                 //        ProcessCode = itemW.ProcessCode,
//                                 //        NumberProcess = itemW.NumberProcess.ToString(),
//                                 //        ListStatus = inputStatus,
//                                 //        ListProcess = listProcess
//                                 //    });
//                                 //}
//
//                                 for (int i = 0; i < dataInputed.Count(); i++)
//                                 {
//                                     var it = _commonServices.GetMasterItemByProductCode(_dbContext, dataInputed[i].ProductCode);
//
//                                     if (i == 0)
//                                     {
//                                         lstWO.Add(new ProduceInWoModel()
//                                         {
//                                             SaleOrderCode = dataInputed[i].So,
//                                             BranchCode = dataInputed[i].BranchCode,
//                                             WONo = dataInputed[i].WoNo,
//                                             WODate = dataInputed[i].WoDate.ToString("MM/dd/yyyy"),
//                                             ProductCode = it.ProductCode,
//                                             ProductName = it.ProductName,
//                                             RfidCode = it.Irfid,
//                                             NumOfPlan = dataInputed[i].NumOfPlan,
//                                             Quantity = dataInputed[i].Quantity,
//                                             Remaining = dataInputed[i].NumOfPlan,
//                                             ProcessCode = dataInputed[i].ProcessCode,
//                                             NumberProcess = dataInputed[i].NumberProcess.ToString(),
//                                             ListStatus = inputStatus,
//                                             ListProcess = listProcess
//                                         });
//                                     }
//                                     else
//                                     {
//                                         var itemLastList = lstWO.LastOrDefault();
//                                         decimal remaining = dataInputed[i - 1].Quantity; //Số lượng còn lại của công đoạn sau bằng số lượng đã nhập của công đoạn trước
//                                         if (itemLastList?.ProductCode != dataInputed[i].ProductCode)
//                                         {
//                                             remaining = dataInputed[i].NumOfPlan;
//                                         }
//
//                                         lstWO.Add(new ProduceInWoModel()
//                                         {
//                                             SaleOrderCode = dataInputed[i].So,
//                                             BranchCode = dataInputed[i].BranchCode,
//                                             WONo = dataInputed[i].WoNo,
//                                             WODate = dataInputed[i].WoDate.ToString("MM/dd/yyyy"),
//                                             ProductCode = it.ProductCode,
//                                             ProductName = it.ProductName,
//                                             RfidCode = it.Irfid,
//                                             NumOfPlan = dataInputed[i].NumOfPlan,
//                                             Quantity = dataInputed[i].Quantity,
//                                             Remaining = remaining,
//                                             ProcessCode = dataInputed[i].ProcessCode,
//                                             NumberProcess = dataInputed[i].NumberProcess.ToString(),
//                                             ListStatus = inputStatus,
//                                             ListProcess = listProcess
//                                         });
//                                     }
//                                 }
//                             }
//                         }
//                     }
//                 }
//
//
//                 if (lstWO == null || lstWO.Count <= 0)
//                 {
//                     //return res.OnException(responseCode: 400, data: lstWO);
//                     return lstWO;
//                 }
//
//                 return lstWO;
//             }
//             else
//             {
//                 //return res.OnException(responseCode: 400, data: lstWO);
//                 return lstWO;
//             }
//         }
//
//         public async Task<int> SaveLine(List<ProduceInUpsertModel> data, string user)
//         {
//             var result = await SaveData(_dbContext, data);
//             if (result.ResponseCode != 0)
//             {
//                 //return res.OnException(responseCode: 400, data: result.ResponseCode, message: result.Message);
//             }
//
//             return 1;
//         }
//
//         private async Task<ServiceResponseModel> SaveData(ApplicationDbContext db, List<ProduceInUpsertModel> data)
//         {
//             ServiceResponseModel res = new();
//             string errorList = "";
//             using (var trans = db.Database.BeginTransaction())
//             {
//                 try
//                 {
//                     var rowIndex = 0;
//                     foreach (var input in data)
//                     {
//                         rowIndex++;
//                         string errorItem = "";
//                         DateTime scanDate = string.IsNullOrEmpty(input.ScanDate) ? DateTime.Now : Convert.ToDateTime(input.ScanDate);
//                         DateTime woDate = string.IsNullOrEmpty(input.WODate) ? DateTime.Now : Convert.ToDateTime(input.WODate);
//
//                         var product = _commonServices.GetMasterItemByProductCode(db, input.ProductCode);
//                         if (product == null)
//                         {
//                             errorItem += $"Trung tâm công việc {input.WarehouseCode} không tồn tại trên hệ thống. Vui lòng kiểm tra lại!";
//                         }
//
//                         var warehouse = _commonServices.GetMasterWorkCenterByCode(db, input.WarehouseCode);
//                         if (warehouse == null)
//                         {
//                             errorItem += $"Trung tâm công việc {input.WarehouseCode} không tồn tại trên hệ thống. Vui lòng kiểm tra lại!";
//                         }
//
//                         if (errorItem != "")
//                         {
//                             errorList += $"Dòng thứ {rowIndex}: {errorItem}{Environment.NewLine}";
//                         }
//
//                         if (errorList != "")
//                         {
//                             continue;
//                         }
//
//                         decimal remaining = 0;
//                         decimal qtyOK = input.Quantity - (input.QuantityNG ?? 0);
//                         int num = 0;
//                         decimal qtyTotal = 0;
//                         int inputID = 0;
//                         ProduceIn currentProduceIn = new();
//
//                         //1. ProduceIn
//                         var produceIn = db.ProduceIns
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .FirstOrDefault(a =>
//                                 a.WoNo.Equals(input.WoNo) && a.ProductCode.Equals(input.ProductCode) &&
//                                 (a.ProcessCode.Equals(input.ProcessCode) || string.IsNullOrEmpty(a.ProcessCode)));
//                         if (produceIn != null) //lấy chỉ thị theo công đoạn hoặc chỉ thị ko có công đoạn
//                         {
//                             inputID = produceIn.Id;
//                             currentProduceIn = produceIn;
//
//                             qtyTotal = produceIn.Quantity += qtyOK;
//                             produceIn.QuantityNg += input.QuantityNG ?? 0;
//                             remaining = produceIn.Remaining = produceIn.NumOfPlan - (produceIn.Quantity + produceIn.QuantityNg);
//                             produceIn.WarehouseCode = input.WarehouseCode;
//                             produceIn.LocationCode = input.LocationCode;
//                             produceIn.ScanDate = scanDate;
//                             produceIn.LotNo = input.LotNo;
//                             produceIn.Status = input.Status;
//                             produceIn.Classification = input.Classification;
//                             produceIn.UpdateDescription += _commonServices.UpdateDescription(_userName, input.UpdateDescription);
//                             produceIn.So = input.SaleOrderCode;
//                             produceIn.BranchCode = input.BranchCode;
//                             produceIn.Price = produceIn.Quantity * produceIn.UnitPrice;
//
//                             produceIn.NumberInput = produceIn.NumberInput == null ? 1 : produceIn.NumberInput.Value + 1;
//                             produceIn.ModDateTime = DateTime.Now;
//                             produceIn.UpdateBy = _userName;
//                             produceIn.UpdVesionNo += 1;
//
//                             db.Entry(produceIn).State = EntityState.Modified;
//                         }
//                         //Chỉ thị mới tạo
//                         else
//                         {
//                             ProduceIn newProduceIn = new();
//                             newProduceIn.So = input.SaleOrderCode;
//                             newProduceIn.BranchCode = input.BranchCode;
//                             newProduceIn.WoNo = input.WoNo;
//                             newProduceIn.WoDate = woDate;
//                             newProduceIn.ProductCode = product?.ProductCode;
//                             newProduceIn.WarehouseCode = input.WarehouseCode;
//                             newProduceIn.LocationCode = input.LocationCode;
//                             newProduceIn.NumOfPlan = input.NumOfPlan;
//                             qtyTotal = newProduceIn.Quantity = qtyOK;
//                             newProduceIn.QuantityNg = input.QuantityNG ?? 0;
//                             remaining = newProduceIn.Remaining = newProduceIn.NumOfPlan - (newProduceIn.Quantity + newProduceIn.QuantityNg);
//                             newProduceIn.Price = input.Price;
//                             newProduceIn.UnitPrice = input.UnitPrice;
//                             newProduceIn.NumberInput = 1;
//                             newProduceIn.ScanDate = scanDate;
//                             newProduceIn.LotNo = input.LotNo;
//                             newProduceIn.Status = input.Status;
//                             newProduceIn.Classification = input.Classification;
//                             newProduceIn.ProcessCode = input.ProcessCode;
//                             newProduceIn.NumberProcess = string.IsNullOrEmpty(input.NumberProcess) ? null : int.Parse(input.NumberProcess);
//                             newProduceIn.AddDateTime = DateTime.Now;
//                             newProduceIn.CreateBy = _userName;
//                             newProduceIn.UpdVesionNo = 0;
//                             newProduceIn.FactoryCode = _account.FactoryId;
//                             newProduceIn.DepartmentCode = _account.DepartmentId;
//                             db.ProduceIns.Add(newProduceIn);
//                             db.SaveChanges();
//
//                             currentProduceIn = newProduceIn;
//
//                             //Sau khi lưu ProduceIns, lấy Id
//                             inputID = newProduceIn.Id;
//                         }
//
//                         //2. ProduceInDetail
//                         ProduceInDetail newDetail = new();
//                         newDetail.WoNo = input.WoNo;
//                         newDetail.WoDate = woDate;
//                         newDetail.So = produceIn?.So;
//                         newDetail.BranchCode = produceIn?.BranchCode;
//                         newDetail.ProductCode = product?.ProductCode;
//                         newDetail.WarehouseCode = input.WarehouseCode;
//                         newDetail.LocationCode = input.LocationCode;
//                         newDetail.NumOfPlan = input.NumOfPlan;
//                         newDetail.Quantity = qtyOK;
//                         newDetail.QuantityNg = input.QuantityNG ?? 0;
//                         newDetail.Remaining = remaining;
//                         newDetail.UnitPrice = input.UnitPrice;
//                         newDetail.Price = newDetail.Quantity * newDetail.UnitPrice;
//                         newDetail.ScanDate = scanDate;
//                         newDetail.LotNo = input.LotNo;
//                         newDetail.Status = input.Status;
//                         newDetail.Classification = input.Classification;
//                         newDetail.ProcessCode = input.ProcessCode;
//                         newDetail.NumberProcess = string.IsNullOrEmpty(input.NumberProcess) ? null : int.Parse(input.NumberProcess);
//                         num = (newDetail.NumberInput = 1).Value;
//
//                         newDetail.AddDateTime = DateTime.Now;
//                         newDetail.CreateBy = _userName;
//                         newDetail.UpdVesionNo = 0;
//                         newDetail.InputId = inputID;
//                         newDetail.FactoryCode = _account.FactoryId;
//                         newDetail.DepartmentCode = _account.DepartmentId;
//                         db.ProduceInDetails.Add(newDetail);
//
//                         //3. Kiểm tra công đoạn trước đã nhập kho chưa
//                         var processLast = db.MasterProductProcesses
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .Where(a => a.ProductCode.Equals(input.ProductCode)).OrderByDescending(a => a.NumberProcess).FirstOrDefault();
//                         if (processLast == null || string.IsNullOrEmpty(input.NumberProcess) ||
//                             processLast != null &&
//                             input.NumberProcess.Equals(processLast.NumberProcess.Value.ToString())) //chi thay đổi tồn kho khi sp không có công đoạn hoặc là công đoạn cuối cùng
//                         {
//                             //kiểm tra đã nhập cho công đoạn trước chưa
//                             if (processLast != null && !string.IsNullOrEmpty(input.NumberProcess) && input.NumberProcess.Equals(processLast.NumberProcess.Value.ToString()))
//                             {
//                                 var numProcessBefore = int.Parse(input.NumberProcess) - 1;
//                                 if (numProcessBefore > 0)
//                                 {
//                                     var processBefore = db.ProduceIns
//                                         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN ||
//                                                     (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                                         .FirstOrDefault(a => a.WoNo.Equals(input.WoNo) && a.ProductCode.Equals(input.ProductCode) && a.NumberProcess == numProcessBefore);
//                                     if (processBefore != null || processBefore.Quantity < qtyTotal)
//                                     {
//                                         trans.Rollback();
//                                         res.Message = "Công đoạn trước chưa nhập đủ";
//                                         res.ResponseCode = 1;
//                                         return res;
//                                     }
//                                 }
//                             }
//                         }
//                         else
//                         {
//                             //kiểm tra đã nhập cho công đoạn trước chưa
//                             var numProcessBefore = int.Parse(input.NumberProcess) - 1;
//                             if (numProcessBefore > 0)
//                             {
//                                 var processBefore = db.ProduceIns
//                                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN ||
//                                                 (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                                     .FirstOrDefault(a => a.WoNo.Equals(input.WoNo) && a.ProductCode.Equals(input.ProductCode) && a.NumberProcess == numProcessBefore);
//                                 if (processBefore == null || processBefore.Quantity < qtyTotal)
//                                 {
//                                     trans.Rollback();
//                                     res.Message = "Công đoạn trước chưa nhập đủ";
//                                     res.ResponseCode = 1;
//                                     return res;
//                                 }
//                             }
//                         }
//
//                         //4. Update trạng thái chỉ thị đã hoàn thành hay chưa
//                         var produceCommand = db.ProduceCommands
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .FirstOrDefault(a => a.Wo.Equals(input.WoNo) && a.ProductCode.Equals(input.ProductCode));
//
//                         if (remaining <= 0)
//                         {
//                             if (produceCommand != null)
//                             {
//                                 produceCommand.Status = ProduceCommandType.Completed; // Chuyển trạng thái "Đã hoàn thành"
//                                 db.Entry(produceCommand).State = EntityState.Modified;
//                             }
//                         }
//                         else if (remaining > 0 && remaining < produceIn?.NumOfPlan)
//                         {
//                             if (produceCommand != null)
//                             {
//                                 produceCommand.Status = ProduceCommandType.Importing;
//                                 db.Entry(produceCommand).State = EntityState.Modified;
//                             }
//                         }
//
//                         //5. Tự động trừ trích rút nguyên liệu
//                         if (input.Classification != InputTypeCode.OutPlan)
//                         {
//                             if (input.Status is ProduceInStatus.NhapKho or ProduceInStatus.NhapSauQA)
//                             {
//                                 var resultWithdrawal = SelectWithdrawal(db, input.ProductCode, input.WoNo); //lấy danh sách trích rút
//                                 if (resultWithdrawal == null || resultWithdrawal.Count == 0)
//                                 {
//                                     trans.Rollback();
//                                     res.Message = "Không tìm thấy trích rút của sản phẩm";
//                                     res.ResponseCode = 1;
//                                     return res;
//                                 }
//
//                                 foreach (var itemWd in resultWithdrawal)
//                                 {
//                                     var slc = qtyOK * itemWd.UsageRate; //So luong nguyen lieu can dung
//
//                                     var material = await db.MasterItems
//                                         .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN ||
//                                                     (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                                         .FirstOrDefaultAsync(a => a.CustomerProductCode == itemWd.ProductCode);
//
//                                     var itemByLot = db.StockReportInventories.Where(a => a.ProductCode == itemWd.ProductCode && a.WarehouseCode == itemWd.DestinationCode)
//                                         .OrderBy(a => a.LotNo).ToList();
//                                     if (slc > itemByLot.Sum(a => a.EndQty))
//                                     {
//                                         trans.Rollback();
//
//                                         var message = $"Sản phẩm '{itemWd.ProductCode}' không đủ tồn hàng trong kho '{itemWd.DestinationCode}'.";
//                                         message += $"{Environment.NewLine}Số lượng tồn kho: {itemByLot.Sum(a => a.EndQty):#,##0}, Số lượng xuất kho: {slc:#,##0}";
//
//                                         res.Message = message;
//                                         res.ResponseCode = 1;
//                                         return res;
//                                     }
//                                     else
//                                     {
//                                         foreach (var i in itemByLot)
//                                         {
//                                             //lấy lot cũ nhất
//                                             //var lotNoFromInventory = GetOldestLotNoWithStock(db, itemWd.ProductCode, itemWd.DestinationCode);
//
//                                             decimal qtyLot = 0;
//                                             if (slc >= i.EndQty)
//                                             {
//                                                 qtyLot += i.EndQty;
//                                             }
//                                             else
//                                             {
//                                                 qtyLot += slc;
//                                             }
//
//                                             //Kiểm tra tồn của sp theo lot
//                                             var responseModel = await _commonServices.StockUpsertInventoryOut(db, itemWd.ProductCode
//                                                 , itemWd.DestinationCode, i.LocationCode,
//                                                 quantityShip: qtyLot, lotNo: i.LotNo, stockType: StockType.ProduceIn);
//                                             if (responseModel.ResponseCode != 200)
//                                             {
//                                                 return responseModel;
//                                             }
//
//                                             //add trích rút thực tế
//                                             var resultWithdrawalDetail =
//                                                 SelectWithdrawalDetail(db, itemWd.ProductParentCode, itemWd.ProductCode, itemWd.Wo, itemWd.DestinationCode);
//                                             if (resultWithdrawalDetail != null)
//                                             {
//                                                 StockWithdrawal withdrawalDetail = new()
//                                                 {
//                                                     So = itemWd.So,
//                                                     BranchCode = itemWd.BranchCode,
//                                                     Wo = itemWd.Wo,
//                                                     LotNo = !string.IsNullOrEmpty(i.LotNo) ? i.LotNo : input.LotNo,
//                                                     ProductParentCode = itemWd.ProductParentCode,
//                                                     ProductCode = itemWd.ProductCode,
//                                                     NumOfPlan = itemWd.NumOfPlan,
//                                                     Quantity = qtyLot,
//                                                     Remaining = resultWithdrawalDetail.Remaining - qtyLot <= 0 ? 0 : resultWithdrawalDetail.Remaining - qtyLot,
//                                                     NumberOutput = num,
//                                                     WarehouseCode = itemWd.DestinationCode,
//                                                     LocationCode = i.LocationCode,
//                                                     WithdrawalDateTime = itemWd.WithdrawalDateTime,
//                                                     LineInputId = inputID,
//                                                     AddDateTime = DateTime.Now,
//                                                     CreateBy = _userName,
//                                                     UpdVesionNo = 0,
//                                                     FactoryCode = _account.FactoryCode,
//                                                     DepartmentCode = _account.DepartmentCode
//                                                 };
//                                                 db.StockWithdrawals.Add(withdrawalDetail);
//                                             }
//                                             else
//                                             {
//                                                 StockWithdrawal newSockWithdrawal = new()
//                                                 {
//                                                     So = itemWd.So,
//                                                     BranchCode = itemWd.BranchCode,
//                                                     Wo = itemWd.Wo,
//                                                     LotNo = !string.IsNullOrEmpty(i.LotNo) ? i.LotNo : input.LotNo,
//                                                     //LotNo = input.LotNo,
//                                                     ProductParentCode = itemWd.ProductParentCode,
//                                                     ProductCode = itemWd.ProductCode,
//                                                     NumOfPlan = itemWd.NumOfPlan,
//                                                     Quantity = qtyLot,
//                                                     Remaining = itemWd.NumOfPlan - qtyLot <= 0 ? 0 : itemWd.NumOfPlan - qtyLot,
//                                                     NumberOutput = num,
//                                                     WarehouseCode = itemWd.DestinationCode,
//                                                     LocationCode = i.LocationCode,
//                                                     WithdrawalDateTime = itemWd.WithdrawalDateTime,
//                                                     LineInputId = inputID,
//                                                     AddDateTime = DateTime.Now,
//                                                     CreateBy = _userName,
//                                                     UpdVesionNo = 0,
//                                                     FactoryCode = _account.FactoryCode,
//                                                     DepartmentCode = _account.DepartmentCode
//                                                 };
//                                                 db.StockWithdrawals.Add(newSockWithdrawal);
//                                             }
//
//                                             slc -= qtyLot;
//                                         }
//                                     }
//                                 }
//                             }
//                         }
//                         else
//                         {
//                             // Lấy BOM mới nhất cho ProductParentCode
//                             var latestStartDate = db.MasterBoms
//                                 .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                                 .Where(a => a.ProductParentCode == input.ProductCode)
//                                 .Max(a => a.StartDate);
//                             var latestBoms = db.MasterBoms
//                                 .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                                 .Where(a => a.ProductParentCode == input.ProductCode && a.StartDate == latestStartDate)
//                                 .ToList();
//
//                             if (latestBoms == null || latestBoms.Count == 0)
//                             {
//                                 trans.Rollback();
//                                 res.Message = "Không tìm thấy BOM của sản phẩm";
//                                 res.ResponseCode = 1;
//                                 return res;
//                             }
//
//                             foreach (var bom in latestBoms)
//                             {
//                                 // Tính toán lượng nguyên liệu cần sử dụng dựa trên BOM
//                                 var slc = qtyOK * bom.UsageRate;
//
//                                 var material = db.MasterItems
//                                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN ||
//                                                 (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                                     .FirstOrDefault(a => a.ProductCode == bom.ProductChildCode);
//                                 var responseModel = await _commonServices.StockUpsertInventoryOut(
//                                     db,
//                                     bom.ProductChildCode,
//                                     bom.ProductChildName,
//                                     material?.WithdrawalCode,
//                                     quantityShip: slc,
//                                     lotNo: input.LotNo, stockType: StockType.ProduceIn
//                                 );
//
//                                 if (responseModel.ResponseCode != 200)
//                                 {
//                                     return responseModel;
//                                 }
//
//                                 // Cập nhật thông tin nguyên liệu trong kho
//                                 StockWithdrawal newSockWithdrawal = new()
//                                 {
//                                     Wo = input.WoNo,
//                                     ProductParentCode = bom.ProductParentCode,
//                                     ProductCode = bom.ProductChildCode,
//                                     NumOfPlan = slc,
//                                     Quantity = slc,
//                                     Remaining = 0,
//                                     NumberOutput = num,
//                                     WarehouseCode = material?.WithdrawalCode,
//                                     WithdrawalDateTime = DateTime.Now,
//                                     LineInputId = inputID,
//                                     AddDateTime = DateTime.Now,
//                                     FactoryCode = _account.FactoryCode,
//                                     DepartmentCode = _account.DepartmentCode,
//                                     CreateBy = _userName,
//                                     UpdVesionNo = 0
//                                 };
//
//                                 db.StockWithdrawals.Add(newSockWithdrawal);
//                             }
//                         }
//
//                         //6. Cập nhật tồn kho
//                         var itemWH = _commonServices.GetMasterWorkCenterByCode(db, input.WarehouseCode);
//                         var itemLocation = _commonServices.GetMasterLocationByCode(db, input.LocationCode);
//                         switch (input.Status)
//                         {
//                             case ProduceInStatus.NhapBo:
//                                 await _commonServices.StockUpsertInventoryOut(db, input.ProductCode, input.WarehouseCode, input.LocationCode, quantityShip: input.Quantity,
//                                     lotNo: input.LotNo, stockType: StockType.ProduceIn);
//                                 break;
//
//                             case ProduceInStatus.NhapTruocQA:
//                                 break;
//
//                             default:
//                                 await _commonServices.StockUpsertInventoryIn(db, input.ProductCode, input.WarehouseCode, input.LocationCode, quantity: input.Quantity,
//                                     quantityNg: input.QuantityNG ?? 0, lotNo: input.LotNo, stockInDate: Convert.ToDateTime(input.ScanDate), stockType: StockType.ProduceIn);
//                                 break;
//                         }
//
//                         db.SaveChanges();
//                     }
//
//                     if (!string.IsNullOrEmpty(errorList))
//                     {
//                         trans.Rollback();
//                         res.Message = errorList;
//                         res.ResponseCode = -1;
//                         return res;
//                     }
//
//                     trans.Commit();
//                     res.Message = string.Empty;
//                     res.ResponseCode = 0;
//                     return res;
//                 }
//                 catch (Exception ex)
//                 {
//                     trans.Rollback();
//                     res.Message = ex.Message;
//                     res.ResponseCode = -1;
//                     return res;
//                 }
//             }
//         }
//
//         //Add 2023.06.15
//         //private int SaveData(ApplicationDbContext db, List<ProduceInUpsertModel> data, out string errMsg)
//         //{
//         //    string errorList = "";
//         //    using (var trans = db.Database.BeginTransaction())
//         //    {
//         //        try
//         //        {
//         //            var rowIndex = 0;
//         //            foreach (var input in data)
//         //            {
//         //                rowIndex++;
//         //                string errorItem = "";
//         //                DateTime scanDate = string.IsNullOrEmpty(input.ScanDate) ? DateTime.Now : Convert.ToDateTime(input.ScanDate);
//         //                DateTime woDate = string.IsNullOrEmpty(input.WODate) ? DateTime.Now : Convert.ToDateTime(input.WODate);
//
//         //                var product = _commonServices.GetMasterItemByInternalCode(db, input.ProductCode);
//         //                if (product == null)
//         //                {
//         //                    errorItem += $"Trung tâm công việc {input.WarehouseCode} không tồn tại trên hệ thống. Vui lòng kiểm tra lại!";
//         //                }
//
//         //                var warehouse = _commonServices.GetMasterWorkCenterByCode(db, input.WarehouseCode);
//         //                if (warehouse == null)
//         //                {
//         //                    errorItem += $"Trung tâm công việc {input.WarehouseCode} không tồn tại trên hệ thống. Vui lòng kiểm tra lại!";
//         //                }
//
//         //                if (errorItem != "") { errorList += $"Dòng thứ {rowIndex}: {errorItem}{Environment.NewLine}"; }
//         //                if (errorList != "") { continue; }
//
//         //                decimal remaining = 0;
//         //                decimal qtyOK = input.Quantity - input.QuantityNG;
//         //                int num = 0;
//         //                int inputID = 0;
//         //                decimal qtyTotal = 0;
//         //                var produceIn = db.ProduceIns.FirstOrDefault(a => a.Wono.Equals(input.WONo) && a.ProductCode.Equals(input.ProductCode) && (a.ProcessCode.Equals(input.ProcessCode) || string.IsNullOrEmpty(a.ProcessCode)));
//         //                if (produceIn != null)   //lấy chỉ thị theo công đoạn hoặc chỉ thị ko có công đoạn
//         //                {
//         //                    if (!string.IsNullOrEmpty(produceIn.Status) && produceIn.Status.Equals(ProduceInStatus.Nhaptruocktra))
//         //                    {
//         //                        if (input.Status.Equals(ProduceInStatus.Nhaptruocktra))
//         //                        {
//         //                            var produceInDetail = db.ProduceInDetails.FirstOrDefault(a => a.Wono.Equals(input.WONo) && a.ProductCode.Equals(input.ProductCode) && (a.NumberInput ?? 1) == 1 && a.Quantity == 0);
//         //                            if (produceInDetail != null)
//         //                            {
//         //                                produceInDetail.Wono = input.WONo;
//         //                                produceInDetail.Wodate = woDate;
//         //                                produceInDetail.So = produceIn.So;
//         //                                produceInDetail.BranchCode = produceIn.BranchCode;
//         //                                produceInDetail.ProductCode = product?.InternalCode;
//         //                                produceInDetail.ProductName = product?.ProductName;
//         //                                produceInDetail.WarehouseCode = input.WarehouseCode;
//         //                                produceInDetail.NumOfPlan = input.NumOfPlan;
//         //                                produceInDetail.Quantity = qtyOK;
//         //                                produceInDetail.QuantityNg = input.QuantityNG;
//         //                                produceInDetail.Remaining = produceIn.Remaining - (produceInDetail.Quantity + produceInDetail.QuantityNg) <= 0 ? 0 : produceIn.Remaining - (produceInDetail.Quantity + produceInDetail.QuantityNg);
//         //                                produceInDetail.UnitPrice = input.UnitPrice;
//         //                                produceInDetail.Price = produceInDetail.Quantity * produceInDetail.UnitPrice;
//         //                                produceInDetail.ScanDate = scanDate;
//         //                                produceInDetail.LotNo = input.LotNo;
//         //                                produceInDetail.Status = input.Status;
//         //                                produceInDetail.Classification = input.Classification;
//         //                                produceInDetail.ProcessCode = input.ProcessCode;
//         //                                produceInDetail.NumberProcess = string.IsNullOrEmpty(input.NumberProcess) ? null : int.Parse(input.NumberProcess);
//         //                                produceInDetail.AddDateTime = DateTime.Now;
//         //                                produceInDetail.CreateBy = _userName;
//         //                                produceInDetail.UpdVesionNo += 1;
//         //                                inputID = produceInDetail.InputId = produceIn.Id;
//
//         //                                db.Entry(produceInDetail).State = EntityState.Modified;
//
//         //                                qtyTotal = produceIn.Quantity += qtyOK;
//         //                                produceIn.QuantityNg += input.QuantityNG;
//         //                                remaining = produceIn.Remaining = produceIn.NumOfPlan - (produceIn.Quantity + produceIn.QuantityNg);
//         //                                produceIn.WarehouseCode = input.WarehouseCode;
//         //                                produceIn.ScanDate = scanDate;
//         //                                produceIn.LotNo = input.LotNo;
//         //                                produceIn.Status = input.Status;
//         //                                produceIn.Classification = input.Classification;
//         //                                produceIn.ModDateTime = DateTime.Now;
//         //                                produceIn.UpdateBy = _userName;
//         //                                produceIn.UpdVesionNo += 1;
//
//         //                                db.Entry(produceIn).State = EntityState.Modified;
//         //                            }
//         //                            else
//         //                            {
//         //                                ProduceInDetail newDetail = new();
//         //                                newDetail.Wono = input.WONo;
//         //                                newDetail.Wodate = woDate;
//         //                                newDetail.So = produceIn.So;
//         //                                newDetail.BranchCode = produceIn.BranchCode;
//         //                                newDetail.ProductCode = product?.InternalCode;
//         //                                newDetail.ProductName = product?.ProductName;
//         //                                newDetail.WarehouseCode = input.WarehouseCode;
//         //                                newDetail.NumOfPlan = input.NumOfPlan;
//         //                                newDetail.Quantity = qtyOK;
//         //                                newDetail.QuantityNg = input.QuantityNG;
//         //                                newDetail.Remaining = produceIn.Remaining - (newDetail.Quantity + newDetail.QuantityNg) <= 0 ? 0 : produceIn.Remaining - (newDetail.Quantity + newDetail.QuantityNg);
//         //                                newDetail.UnitPrice = input.UnitPrice;
//         //                                newDetail.Price = newDetail.Quantity * newDetail.UnitPrice;
//         //                                newDetail.ScanDate = scanDate;
//         //                                newDetail.LotNo = input.LotNo;
//         //                                newDetail.Status = input.Status;
//         //                                newDetail.Classification = input.Classification;
//         //                                num = (newDetail.NumberInput = produceIn.NumberInput == null ? 1 : produceIn.NumberInput.Value + 1).Value;
//         //                                newDetail.ProcessCode = input.ProcessCode;
//         //                                newDetail.NumberProcess = string.IsNullOrEmpty(input.NumberProcess) ? null : int.Parse(input.NumberProcess);
//         //                                newDetail.AddDateTime = DateTime.Now;
//         //                                newDetail.CreateBy = _userName;
//         //                                newDetail.UpdVesionNo = 0;
//         //                                inputID = newDetail.InputId = produceIn.Id;
//
//         //                                db.ProduceInDetails.Add(newDetail);
//
//         //                                qtyTotal = produceIn.Quantity += qtyOK;
//         //                                produceIn.QuantityNg += input.QuantityNG;
//         //                                remaining = produceIn.Remaining = produceIn.NumOfPlan - (produceIn.Quantity + produceIn.QuantityNg);
//         //                                produceIn.WarehouseCode = input.WarehouseCode;
//         //                                produceIn.ScanDate = scanDate;
//         //                                produceIn.LotNo = input.LotNo;
//         //                                produceIn.Status = input.Status;
//         //                                produceIn.Classification = input.Classification;
//         //                                produceIn.NumberInput = produceIn.NumberInput == null ? 1 : produceIn.NumberInput.Value + 1;
//         //                                produceIn.ModDateTime = DateTime.Now;
//         //                                produceIn.UpdateBy = _userName;
//         //                                produceIn.UpdVesionNo += 1;
//
//         //                                db.Entry(produceIn).State = EntityState.Modified;
//         //                            }
//         //                        }
//         //                        else //Update lại trạng thái nhập kho sau "nhập trước kiểm tra"
//         //                        {
//         //                            var lstItem = db.ProduceInDetails.Where(a => a.Wono.Equals(input.WONo) && a.ProductCode.Equals(input.ProductCode) && (a.ProcessCode.Equals(input.ProcessCode) || string.IsNullOrEmpty(a.ProcessCode))).ToList();
//         //                            if (lstItem != null && lstItem.Count > 0)
//         //                            {
//         //                                foreach (var i in lstItem)
//         //                                {
//         //                                    i.Status = input.Status;
//         //                                    i.Classification = input.Classification;
//         //                                    i.ModDateTime = DateTime.Now;
//         //                                    i.UpdateBy = _userName;
//         //                                    i.UpdVesionNo += 1;
//
//         //                                    db.Entry(i).State = EntityState.Modified;
//         //                                }
//
//         //                                produceIn.Status = input.Status;
//         //                                produceIn.Classification = input.Classification;
//         //                                produceIn.ModDateTime = DateTime.Now;
//         //                                produceIn.UpdateBy = _userName;
//         //                                produceIn.UpdVesionNo += 1;
//
//         //                                db.Entry(produceIn).State = EntityState.Modified;
//         //                            }
//         //                        }
//         //                    }
//         //                    else
//         //                    {
//         //                        var detail = db.ProduceInDetails.FirstOrDefault(a => a.Wono.Equals(input.WONo) && a.ProductCode.Equals(input.ProductCode) && (a.NumberInput ?? 1) == 1 && a.Quantity == 0);
//         //                        if (detail != null)
//         //                        {
//         //                            detail.Wono = input.WONo;
//         //                            detail.Wodate = woDate;
//         //                            detail.So = produceIn.So;
//         //                            detail.BranchCode = produceIn.BranchCode;
//         //                            detail.ProductCode = product?.InternalCode;
//         //                            detail.ProductName = product?.ProductName;
//         //                            detail.WarehouseCode = input.WarehouseCode;
//         //                            detail.NumOfPlan = input.NumOfPlan;
//         //                            detail.Quantity = qtyOK;
//         //                            detail.QuantityNg = input.QuantityNG;
//         //                            detail.Remaining = produceIn.Remaining - (detail.Quantity + detail.QuantityNg) <= 0 ? 0 : produceIn.Remaining - (detail.Quantity + detail.QuantityNg);
//         //                            detail.UnitPrice = input.UnitPrice;
//         //                            detail.Price = detail.Quantity * detail.UnitPrice;
//         //                            detail.ScanDate = scanDate;
//         //                            detail.LotNo = input.LotNo;
//         //                            detail.Status = input.Status;
//         //                            detail.Classification = input.Classification;
//         //                            detail.ProcessCode = input.ProcessCode;
//         //                            detail.NumberProcess = string.IsNullOrEmpty(input.NumberProcess) ? null : int.Parse(input.NumberProcess);
//         //                            detail.AddDateTime = DateTime.Now;
//         //                            detail.CreateBy = _userName;
//         //                            detail.UpdVesionNo += 1;
//         //                            inputID = detail.InputId = produceIn.Id;
//
//         //                            db.Entry(detail).State = EntityState.Modified;
//
//         //                            qtyTotal = produceIn.Quantity += qtyOK;
//         //                            produceIn.QuantityNg += input.QuantityNG;
//         //                            remaining = produceIn.Remaining = produceIn.NumOfPlan - (produceIn.Quantity + produceIn.QuantityNg);
//         //                            produceIn.WarehouseCode = input.WarehouseCode;
//         //                            produceIn.ScanDate = scanDate;
//         //                            produceIn.LotNo = input.LotNo;
//         //                            produceIn.Status = input.Status;
//         //                            produceIn.Classification = input.Classification;
//         //                            produceIn.ModDateTime = DateTime.Now;
//         //                            produceIn.UpdateBy = _userName;
//         //                            produceIn.UpdVesionNo += 1;
//
//         //                            db.Entry(produceIn).State = EntityState.Modified;
//         //                        }
//         //                        else
//         //                        {
//         //                            ProduceInDetail newDetail = new();
//         //                            newDetail.Wono = input.WONo;
//         //                            newDetail.Wodate = woDate;
//         //                            newDetail.So = produceIn.So;
//         //                            newDetail.BranchCode = produceIn.BranchCode;
//         //                            newDetail.ProductCode = product?.InternalCode;
//         //                            newDetail.ProductName = product?.ProductName;
//         //                            newDetail.WarehouseCode = input.WarehouseCode;
//         //                            newDetail.NumOfPlan = input.NumOfPlan;
//         //                            newDetail.Quantity = qtyOK;
//         //                            newDetail.QuantityNg = input.QuantityNG;
//         //                            newDetail.Remaining = produceIn.Remaining - (newDetail.Quantity + newDetail.QuantityNg) <= 0 ? 0 : produceIn.Remaining - (newDetail.Quantity + newDetail.QuantityNg);
//         //                            newDetail.UnitPrice = input.UnitPrice;
//         //                            newDetail.Price = newDetail.Quantity * newDetail.UnitPrice;
//         //                            newDetail.ScanDate = scanDate;
//         //                            newDetail.LotNo = input.LotNo;
//         //                            newDetail.Status = input.Status;
//         //                            newDetail.Classification = input.Classification;
//         //                            num = (newDetail.NumberInput = produceIn.NumberInput == null ? 1 : produceIn.NumberInput.Value + 1).Value;
//         //                            newDetail.ProcessCode = input.ProcessCode;
//         //                            newDetail.NumberProcess = string.IsNullOrEmpty(input.NumberProcess) ? null : int.Parse(input.NumberProcess);
//         //                            newDetail.AddDateTime = DateTime.Now;
//         //                            newDetail.CreateBy = _userName;
//         //                            newDetail.UpdVesionNo = 0;
//         //                            inputID = newDetail.InputId = produceIn.Id;
//
//         //                            db.ProduceInDetails.Add(newDetail);
//
//         //                            qtyTotal = produceIn.Quantity += qtyOK;
//         //                            produceIn.QuantityNg += input.QuantityNG;
//         //                            remaining = produceIn.Remaining = produceIn.NumOfPlan - (produceIn.Quantity + produceIn.QuantityNg);
//         //                            produceIn.WarehouseCode = input.WarehouseCode;
//         //                            produceIn.ScanDate = scanDate;
//         //                            produceIn.LotNo = input.LotNo;
//         //                            produceIn.Status = input.Status;
//         //                            produceIn.Classification = input.Classification;
//         //                            produceIn.NumberInput = produceIn.NumberInput == null ? 1 : produceIn.NumberInput.Value + 1;
//         //                            produceIn.ModDateTime = DateTime.Now;
//         //                            produceIn.UpdateBy = _userName;
//         //                            produceIn.UpdVesionNo += 1;
//
//         //                            db.Entry(produceIn).State = EntityState.Modified;
//         //                        }
//         //                    }
//         //                }
//         //                //Chỉ thị mới tạo
//         //                else
//         //                {
//         //                    ProduceIn newProduceIn = new();
//         //                    newProduceIn.Wono = input.WONo;
//         //                    newProduceIn.Wodate = woDate;
//         //                    newProduceIn.ProductCode = product?.InternalCode;
//         //                    newProduceIn.ProductName = product?.ProductName;
//         //                    newProduceIn.WarehouseCode = input.WarehouseCode;
//         //                    newProduceIn.NumOfPlan = input.NumOfPlan;
//         //                    qtyTotal = newProduceIn.Quantity = qtyOK;
//         //                    newProduceIn.QuantityNg = input.QuantityNG;
//         //                    remaining = newProduceIn.Remaining = newProduceIn.NumOfPlan - (newProduceIn.Quantity + newProduceIn.QuantityNg);
//         //                    newProduceIn.Price = input.Price;
//         //                    newProduceIn.UnitPrice = input.UnitPrice;
//         //                    newProduceIn.NumberInput = 1;
//         //                    newProduceIn.ScanDate = scanDate;
//         //                    newProduceIn.LotNo = input.LotNo;
//         //                    newProduceIn.Status = input.Status;
//         //                    newProduceIn.Classification = input.Classification;
//         //                    newProduceIn.ProcessCode = input.ProcessCode;
//         //                    newProduceIn.NumberProcess = string.IsNullOrEmpty(input.NumberProcess) ? null : int.Parse(input.NumberProcess);
//         //                    newProduceIn.AddDateTime = DateTime.Now;
//         //                    newProduceIn.CreateBy = _userName;
//         //                    newProduceIn.UpdVesionNo = 0;
//
//         //                    db.ProduceIns.Add(newProduceIn);
//         //                    db.SaveChanges();
//
//         //                    ProduceInDetail newDetail = new();
//         //                    newDetail.Wono = input.WONo;
//         //                    newDetail.Wodate = woDate;
//         //                    newDetail.ProductCode = product?.InternalCode;
//         //                    newDetail.ProductName = product?.ProductName;
//         //                    newDetail.WarehouseCode = input.WarehouseCode;
//         //                    newDetail.NumOfPlan = input.NumOfPlan;
//         //                    newDetail.Quantity = qtyOK;
//         //                    newDetail.QuantityNg = input.QuantityNG;
//         //                    newDetail.Remaining = newDetail.NumOfPlan - (newDetail.Quantity + newDetail.QuantityNg);
//         //                    newDetail.UnitPrice = input.UnitPrice;
//         //                    newDetail.Price = input.Price;
//         //                    newDetail.ScanDate = scanDate;
//         //                    newDetail.LotNo = input.LotNo;
//         //                    newDetail.Status = input.Status;
//         //                    newDetail.Classification = input.Classification;
//         //                    newDetail.ProcessCode = input.ProcessCode;
//         //                    newDetail.NumberProcess = string.IsNullOrEmpty(input.NumberProcess) ? null : int.Parse(input.NumberProcess);
//         //                    num = (newDetail.NumberInput = 1).Value;
//         //                    newDetail.AddDateTime = DateTime.Now;
//         //                    newDetail.CreateBy = _userName;
//         //                    newDetail.UpdVesionNo = 0;
//         //                    inputID = newDetail.InputId = newProduceIn.Id;
//
//         //                    db.ProduceInDetails.Add(newDetail);
//         //                }
//
//         //                var processLast = db.MasterProductProcesses.Where(a => a.ProductCode.Equals(input.ProductCode)).OrderByDescending(a => a.NumberProcess).FirstOrDefault();
//         //                if (processLast == null || string.IsNullOrEmpty(input.NumberProcess) || processLast != null && input.NumberProcess.Equals(processLast.NumberProcess.Value.ToString()))    //chi thay đổi tồn kho khi sp không có công đoạn hoặc là công đoạn cuối cùng
//         //                {
//         //                    //kiểm tra đã nhập cho công đoạn trước chưa
//         //                    if (processLast != null && !string.IsNullOrEmpty(input.NumberProcess) && input.NumberProcess.Equals(processLast.NumberProcess.Value.ToString()))
//         //                    {
//         //                        var numProcessBefore = int.Parse(input.NumberProcess) - 1;
//         //                        if (numProcessBefore > 0)
//         //                        {
//         //                            var processBefore = db.ProduceIns.FirstOrDefault(a => a.Wono.Equals(input.WONo) && a.ProductCode.Equals(input.ProductCode) && a.NumberProcess == numProcessBefore);
//         //                            if (processBefore == null || processBefore.Quantity < qtyTotal)
//         //                            {
//         //                                trans.Rollback();
//         //                                errMsg = "Công đoạn trước chưa nhập đủ";
//         //                                return 1;
//         //                            }
//         //                        }
//         //                    }
//
//         //                    //Thay đổi tồn kho
//         //                    if (!input.Status.Equals(ProduceInStatus.Nhaptruocktra))
//         //                    {
//         //                        if (remaining <= 0) //Update trạng thái đơn mua nvl đã hoàn thành hay chưa
//         //                        {
//         //                            var ilp = db.ProduceCommands.FirstOrDefault(a => a.Wo.Equals(input.WONo) && a.ProductCode.Equals(input.ProductCode));
//         //                            if (ilp != null)
//         //                            {
//         //                                ilp.Completed = "Y";
//
//         //                                db.Entry(ilp).State = EntityState.Modified;
//         //                            }
//         //                        }
//
//         //                        var itemInventory = db.StockReportInventories.AsNoTracking().FirstOrDefault(a => a.ProductCode.Equals(input.ProductCode) && a.WarehouseCode.Equals(input.WarehouseCode));
//         //                        if (itemInventory != null)  //sp có tồn kho
//         //                        {
//         //                            decimal endQty = 0;
//         //                            switch (input.Status)
//         //                            {
//         //                                case ProduceInStatus.Nhapbo:
//         //                                    itemInventory.QuantityShip += input.Quantity;
//         //                                    endQty = itemInventory.StartQty + itemInventory.Quantity - itemInventory.QuantityNg - itemInventory.QuantityShip;
//         //                                    itemInventory.EndQty = endQty <= 0 ? 0 : endQty;
//         //                                    itemInventory.TotalOut += input.Quantity;
//         //                                    break;
//         //                                case ProduceInStatus.Nhaptrichrutbangtay:
//         //                                    break;
//         //                                case ProduceInStatus.Nhaptangtp:
//         //                                    itemInventory.Quantity += qtyOK;
//         //                                    itemInventory.QuantityNg += input.QuantityNG;
//         //                                    endQty = itemInventory.StartQty + itemInventory.Quantity - itemInventory.QuantityNg - itemInventory.QuantityShip;
//         //                                    itemInventory.EndQty = endQty <= 0 ? 0 : endQty;
//         //                                    itemInventory.TotalIn += input.Quantity;
//         //                                    break;
//         //                                default:
//         //                                    var resultWithdrawal = SelectWithdrawal(db, input.ProductCode, input.WONo);    //lấy danh sách trích rút
//         //                                    if (resultWithdrawal != null && resultWithdrawal.Count > 0)
//         //                                    {
//         //                                        foreach (var itemWd in resultWithdrawal)
//         //                                        {
//         //                                            var slc = qtyOK * itemWd.UsageRate;   //So luong nguyen lieu can dung
//
//         //                                            //tru ton kho
//         //                                            var itemInventoryM = db.StockReportInventories.AsNoTracking().FirstOrDefault(a => a.ProductCode.Equals(itemWd.ProductCode) && a.WarehouseType.Equals(WarehouseType.Line));
//         //                                            if ((itemInventoryM?.Quantity ?? 0) >= slc)
//         //                                            {
//         //                                                itemInventoryM.QuantityShip += slc;
//         //                                                var endQtyM = itemInventoryM.StartQty + itemInventoryM.Quantity - itemInventoryM.QuantityNg - itemInventoryM.QuantityShip;
//         //                                                itemInventoryM.EndQty = endQtyM <= 0 ? 0 : endQtyM;
//         //                                                itemInventoryM.TotalOut += slc;
//         //                                                itemInventoryM.ModDateTime = DateTime.Now;
//         //                                                itemInventoryM.UpdateBy = _userName;
//         //                                                itemInventoryM.UpdVesionNo += 1;
//
//         //                                                db.Entry(itemInventoryM).State = EntityState.Modified;
//
//         //                                                //add trích rút thực tế
//         //                                                var resultWithdrawalDetail = SelectWithdrawalDetail(db, itemWd.ProductParentCode, itemWd.ProductCode, itemWd.Wo, itemWd.WarehouseCode);
//         //                                                if (resultWithdrawalDetail != null)
//         //                                                {
//         //                                                    StockWithdrawal withdrawalDetail = new();
//         //                                                    withdrawalDetail.So = itemWd.So;
//         //                                                    withdrawalDetail.BranchCode = itemWd.BranchCode;
//         //                                                    withdrawalDetail.Wo = itemWd.Wo;
//         //                                                    withdrawalDetail.ProductParentCode = itemWd.ProductParentCode;
//         //                                                    withdrawalDetail.ProductParentName = itemWd.ProductParentName;
//         //                                                    withdrawalDetail.ProductCode = itemWd.ProductCode;
//         //                                                    withdrawalDetail.ProductName = itemWd.ProductName;
//         //                                                    withdrawalDetail.NumOfPlan = itemWd.NumOfPlan;
//         //                                                    withdrawalDetail.Quantity = slc;
//         //                                                    withdrawalDetail.Remaining = resultWithdrawalDetail.Remaining - slc <= 0 ? 0 : resultWithdrawalDetail.Remaining - slc;
//         //                                                    withdrawalDetail.NumberOutput = num;
//         //                                                    withdrawalDetail.WarehouseCode = itemWd.DestinationCode;
//         //                                                    withdrawalDetail.WarehouseName = itemWd.DestinationName;
//         //                                                    withdrawalDetail.WithdrawalDateTime = itemWd.WithdrawalDateTime;
//         //                                                    withdrawalDetail.LineInputId = inputID;
//         //                                                    withdrawalDetail.AddDateTime = DateTime.Now;
//         //                                                    withdrawalDetail.CreateBy = _userName;
//         //                                                    withdrawalDetail.UpdVesionNo = 0;
//
//         //                                                    db.StockWithdrawals.Add(withdrawalDetail);
//         //                                                }
//         //                                                else
//         //                                                {
//         //                                                    StockWithdrawal withdrawalDetail = new();
//         //                                                    withdrawalDetail.So = itemWd.So;
//         //                                                    withdrawalDetail.BranchCode = itemWd.BranchCode;
//         //                                                    withdrawalDetail.Wo = itemWd.Wo;
//         //                                                    withdrawalDetail.ProductParentCode = itemWd.ProductParentCode;
//         //                                                    withdrawalDetail.ProductParentName = itemWd.ProductParentName;
//         //                                                    withdrawalDetail.ProductCode = itemWd.ProductCode;
//         //                                                    withdrawalDetail.ProductName = itemWd.ProductName;
//         //                                                    withdrawalDetail.NumOfPlan = itemWd.NumOfPlan;
//         //                                                    withdrawalDetail.Quantity = slc;
//         //                                                    withdrawalDetail.Remaining = itemWd.NumOfPlan - slc <= 0 ? 0 : itemWd.NumOfPlan - slc;
//         //                                                    withdrawalDetail.NumberOutput = num;
//         //                                                    withdrawalDetail.WarehouseCode = itemWd.DestinationCode;
//         //                                                    withdrawalDetail.WarehouseName = itemWd.DestinationName;
//         //                                                    withdrawalDetail.WithdrawalDateTime = itemWd.WithdrawalDateTime;
//         //                                                    withdrawalDetail.LineInputId = inputID;
//         //                                                    withdrawalDetail.AddDateTime = DateTime.Now;
//         //                                                    withdrawalDetail.CreateBy = _userName;
//         //                                                    withdrawalDetail.UpdVesionNo = 0;
//
//         //                                                    db.StockWithdrawals.Add(withdrawalDetail);
//         //                                                }
//         //                                            }
//         //                                        }
//         //                                    }
//
//         //                                    itemInventory.Quantity += qtyOK;
//         //                                    itemInventory.QuantityNg += input.QuantityNG;
//         //                                    endQty = itemInventory.StartQty + itemInventory.Quantity - itemInventory.QuantityNg - itemInventory.QuantityShip;
//         //                                    itemInventory.EndQty = endQty <= 0 ? 0 : endQty;
//         //                                    itemInventory.TotalIn += input.Quantity;
//         //                                    break;
//         //                            }
//
//         //                            itemInventory.ModDateTime = DateTime.Now;
//         //                            itemInventory.UpdateBy = _userName;
//         //                            itemInventory.UpdVesionNo += 1;
//
//         //                            db.Entry(itemInventory).State = EntityState.Modified;
//         //                        }
//         //                        else
//         //                        {
//         //                            switch (input.Status)
//         //                            {
//         //                                case ProduceInStatus.Nhapbo:
//         //                                    break;
//         //                                case ProduceInStatus.Nhaptrichrutbangtay:
//         //                                    break;
//         //                                case ProduceInStatus.Nhaptangtp:
//         //                                    StockReportInventory inventory2 = new();
//         //                                    inventory2.ProductCode = product?.InternalCode;
//         //                                    inventory2.ProductName = product?.ProductName;
//         //                                    inventory2.StartQty = 0;
//         //                                    inventory2.Quantity = qtyOK;
//         //                                    inventory2.QuantityNg = input.QuantityNG;
//         //                                    inventory2.QuantityShip = 0;
//         //                                    var endQty2 = inventory2.StartQty + inventory2.Quantity - inventory2.QuantityNg - inventory2.QuantityShip;
//         //                                    inventory2.EndQty = endQty2 <= 0 ? 0 : endQty2;
//         //                                    var itemWH2 = _commonServices.GetMasterWorkCenterByCode(db, input.WarehouseCode);
//         //                                    inventory2.WarehouseCode = itemWH2?.WorkCode;
//         //                                    inventory2.WarehouseName = itemWH2?.WorkName;
//         //                                    inventory2.WarehouseType = itemWH2?.Type;
//         //                                    inventory2.TotalIn = input.Quantity;
//         //                                    inventory2.TotalOut = 0;
//         //                                    inventory2.AddDateTime = DateTime.Now;
//         //                                    inventory2.CreateBy = _userName;
//         //                                    inventory2.UpdVesionNo = 0;
//
//         //                                    db.StockReportInventories.Add(inventory2);
//         //                                    break;
//         //                                default:
//         //                                    var resultWithdrawal = SelectWithdrawal(db, input.ProductCode, input.WONo);
//         //                                    if (resultWithdrawal != null && resultWithdrawal.Count > 0)
//         //                                    {
//         //                                        foreach (var itemWd in resultWithdrawal)
//         //                                        {
//         //                                            var slc = qtyOK * itemWd.UsageRate;   //So luong nguyen lieu can dung
//
//         //                                            //tru ton kho
//         //                                            var itemInventoryM = db.StockReportInventories.AsNoTracking().FirstOrDefault(a => a.ProductCode.Equals(itemWd.ProductCode) && a.WarehouseType.Equals(WarehouseType.Line));
//         //                                            if ((itemInventoryM?.Quantity ?? 0) >= slc)
//         //                                            {
//         //                                                itemInventoryM.QuantityShip += slc;
//         //                                                var endQtyM = itemInventoryM.StartQty + itemInventoryM.Quantity - itemInventoryM.QuantityNg - itemInventoryM.QuantityShip;
//         //                                                itemInventoryM.EndQty = endQtyM <= 0 ? 0 : endQtyM;
//         //                                                itemInventoryM.TotalOut += slc;
//         //                                                itemInventoryM.ModDateTime = DateTime.Now;
//         //                                                itemInventoryM.UpdateBy = _userName;
//         //                                                itemInventoryM.UpdVesionNo += 1;
//
//         //                                                db.Entry(itemInventoryM).State = EntityState.Modified;
//
//         //                                                //add trích rút thực tế
//         //                                                var resultWithdrawalDetail = SelectWithdrawalDetail(db, itemWd.ProductParentCode, itemWd.ProductCode, itemWd.Wo, itemWd.WarehouseCode);
//         //                                                if (resultWithdrawalDetail != null)
//         //                                                {
//         //                                                    StockWithdrawal withdrawalDetail = new();
//         //                                                    withdrawalDetail.So = itemWd.So;
//         //                                                    withdrawalDetail.BranchCode = itemWd.BranchCode;
//         //                                                    withdrawalDetail.Wo = itemWd.Wo;
//         //                                                    withdrawalDetail.ProductParentCode = itemWd.ProductParentCode;
//         //                                                    withdrawalDetail.ProductParentName = itemWd.ProductParentName;
//         //                                                    withdrawalDetail.ProductCode = itemWd.ProductCode;
//         //                                                    withdrawalDetail.ProductName = itemWd.ProductName;
//         //                                                    withdrawalDetail.NumOfPlan = itemWd.NumOfPlan;
//         //                                                    withdrawalDetail.Quantity = slc;
//         //                                                    withdrawalDetail.Remaining = resultWithdrawalDetail.Remaining - slc <= 0 ? 0 : resultWithdrawalDetail.Remaining - slc;
//         //                                                    withdrawalDetail.NumberOutput = num;
//         //                                                    withdrawalDetail.WarehouseCode = itemWd.DestinationCode;
//         //                                                    withdrawalDetail.WarehouseName = itemWd.DestinationName;
//         //                                                    withdrawalDetail.WithdrawalDateTime = itemWd.WithdrawalDateTime;
//         //                                                    withdrawalDetail.LineInputId = inputID;
//         //                                                    withdrawalDetail.AddDateTime = DateTime.Now;
//         //                                                    withdrawalDetail.CreateBy = _userName;
//         //                                                    withdrawalDetail.UpdVesionNo = 0;
//
//         //                                                    db.StockWithdrawals.Add(withdrawalDetail);
//         //                                                }
//         //                                                else
//         //                                                {
//         //                                                    StockWithdrawal withdrawalDetail = new();
//         //                                                    withdrawalDetail.So = itemWd.So;
//         //                                                    withdrawalDetail.BranchCode = itemWd.BranchCode;
//         //                                                    withdrawalDetail.Wo = itemWd.Wo;
//         //                                                    withdrawalDetail.ProductParentCode = itemWd.ProductParentCode;
//         //                                                    withdrawalDetail.ProductParentName = itemWd.ProductParentName;
//         //                                                    withdrawalDetail.ProductCode = itemWd.ProductCode;
//         //                                                    withdrawalDetail.ProductName = itemWd.ProductName;
//         //                                                    withdrawalDetail.NumOfPlan = itemWd.NumOfPlan;
//         //                                                    withdrawalDetail.Quantity = slc;
//         //                                                    withdrawalDetail.Remaining = itemWd.NumOfPlan - slc <= 0 ? 0 : itemWd.NumOfPlan - slc;
//         //                                                    withdrawalDetail.NumberOutput = num;
//         //                                                    withdrawalDetail.WarehouseCode = itemWd.DestinationCode;
//         //                                                    withdrawalDetail.WarehouseName = itemWd.DestinationName;
//         //                                                    withdrawalDetail.WithdrawalDateTime = itemWd.WithdrawalDateTime;
//         //                                                    withdrawalDetail.LineInputId = inputID;
//         //                                                    withdrawalDetail.AddDateTime = DateTime.Now;
//         //                                                    withdrawalDetail.CreateBy = _userName;
//         //                                                    withdrawalDetail.UpdVesionNo = 0;
//
//         //                                                    db.StockWithdrawals.Add(withdrawalDetail);
//         //                                                }
//         //                                            }
//         //                                        }
//         //                                    }
//
//         //                                    StockReportInventory inventory = new();
//         //                                    inventory.ProductCode = product?.InternalCode;
//         //                                    inventory.ProductName = product?.ProductName;
//         //                                    inventory.StartQty = 0;
//         //                                    inventory.Quantity = qtyOK;
//         //                                    inventory.QuantityNg = input.QuantityNG;
//         //                                    inventory.QuantityShip = 0;
//         //                                    var endQty = inventory.StartQty + inventory.Quantity - inventory.QuantityNg - inventory.QuantityShip;
//         //                                    inventory.EndQty = endQty <= 0 ? 0 : endQty;
//         //                                    //var itemWH = _commonServices.GetMasterWorkCenterByCode(db, input.WarehouseCode);
//         //                                    inventory.WarehouseCode = warehouse?.WorkCode;
//         //                                    inventory.WarehouseName = warehouse?.WorkName;
//         //                                    inventory.WarehouseType = warehouse?.Type;
//         //                                    inventory.TotalIn = input.Quantity;
//         //                                    inventory.TotalOut = 0;
//         //                                    inventory.AddDateTime = DateTime.Now;
//         //                                    inventory.CreateBy = _userName;
//         //                                    inventory.UpdVesionNo = 0;
//
//         //                                    db.StockReportInventories.Add(inventory);
//         //                                    break;
//         //                            }
//         //                        }
//         //                    }
//         //                }
//         //                else
//         //                {
//         //                    //kiểm tra đã nhập cho công đoạn trước chưa
//         //                    var numProcessBefore = int.Parse(input.NumberProcess) - 1;
//         //                    if (numProcessBefore > 0)
//         //                    {
//         //                        var processBefore = db.ProduceIns.FirstOrDefault(a => a.Wono.Equals(input.WONo) && a.ProductCode.Equals(input.ProductCode) && a.NumberProcess == numProcessBefore);
//         //                        if (processBefore == null || processBefore.Quantity < qtyTotal)
//         //                        {
//         //                            trans.Rollback();
//         //                            errMsg = "Công đoạn trước chưa nhập đủ";
//         //                            return 1;
//         //                        }
//         //                    }
//         //                }
//
//         //                db.SaveChanges();
//         //            }
//         //            if (!string.IsNullOrEmpty(errorList))
//         //            {
//         //                trans.Rollback();
//         //                errMsg = errorList;
//         //                return -1;
//         //            }
//         //            trans.Commit();
//         //            errMsg = string.Empty;
//         //            return 0;
//         //        }
//         //        catch (Exception ex)
//         //        {
//         //            trans.Rollback();
//         //            errMsg = ex.Message;
//         //            return -1;
//         //        }
//         //    }
//         //}
//
//         /// <summary>
//         /// Check so luong thuc theo BOM
//         /// </summary>
//         /// <param name="data"></param>
//         /// <param name="user"></param>
//         /// <returns></returns>
//         public async Task<decimal> CheckQuantity(ProduceInWoModel data, string user)
//         {
//             var resultBOM = _commonServices.GetBOM(_dbContext, data.ProductCode);
//             if (resultBOM != null && resultBOM.Count > 0)
//             {
//                 decimal numOfPlan = data.NumOfPlan == 0 ? MaxQuantity : data.NumOfPlan;
//                 decimal qtytt = numOfPlan;
//                 foreach (var item in resultBOM)
//                 {
//                     //var slc = numOfPlan * (item?.DofU ?? 1);   //So luong nguyen lieu can thuc te theo chi thi
//
//                     //var sumQty = _dbContext.StockReportInventories.AsNoTracking().Where(s => s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode).FirstOrDefault(a => a.ProductCode.Equals(item.ProductChildCode) && a.WarehouseType.Equals("1"))?.Quantity ?? 0;  //tong so luong ton kho cua nguyen lieu
//                     //if (sumQty < slc)
//                     //{
//                     //    var x = sumQty / (item?.DofU ?? 1);    //So luong sp thuc te co the san xuat ra theo so luong ton cua nguyen lieu
//                     //    if (x < qtytt)
//                     //    {
//                     //        qtytt = x;
//                     //    }
//                     //}
//                 }
//
//                 return qtytt;
//             }
//             else
//             {
//                 //return res.OnException(responseCode: 400, data: 0.0);
//                 return 0;
//             }
//         }
//
//         private List<ProduceWithdrawal> SelectWithdrawal(ApplicationDbContext db, string productParentCode, string wo)
//         {
//             string SQL = $"SELECT * FROM ProduceWithdrawal A WHERE 1 = 1 ";
//             SQL += string.IsNullOrEmpty(productParentCode) ? "" : $"AND A.[ProductParentCode] = '{productParentCode}' ";
//             SQL += string.IsNullOrEmpty(wo) ? "" : $"AND A.[WO] = '{wo}' ";
//             SQL += _commonServices.SqlWithFactoryAndDepartment(db);
//
//             var result = db.ProduceWithdrawals.FromSqlRaw(SQL).AsNoTracking().ToList();
//             return result;
//         }
//
//         private StockWithdrawal SelectWithdrawalDetail(ApplicationDbContext db, string productParentCode, string productCode, string wo, string warehouse)
//         {
//             string SQL = $"SELECT * FROM StockWithdrawal A WHERE 1 = 1 ";
//             SQL += string.IsNullOrEmpty(productParentCode) ? "" : $"AND A.[ProductParentCode] = '{productParentCode}' ";
//             SQL += string.IsNullOrEmpty(productCode) ? "" : $"AND A.[ProductCode] = '{productCode}' ";
//             SQL += string.IsNullOrEmpty(wo) ? "" : $"AND A.[WO] = '{wo}' ";
//             SQL += string.IsNullOrEmpty(warehouse) ? "" : $"AND A.[WarehouseCode] = '{warehouse}' ";
//             SQL += _commonServices.SqlWithFactoryAndDepartment(db);
//
//             var result = db.StockWithdrawals.FromSqlRaw(SQL).AsNoTracking().OrderByDescending(a => a.NumberOutput).FirstOrDefault();
//             return result;
//         }
//
//         public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize,
//             int pageIndex)
//         {
//             using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             var conditions = $"[Remaining] > 0";
//             var listSearch = dictionaryData.ConvertToListSearch();
//             foreach (var searchItem in listSearch)
//             {
//                 switch (searchItem.ItemCode)
//                 {
//                     case "WarehouseCode":
//                         var wcSearch = _dbContext.MasterWorkCenters
//                             .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                             .FirstOrDefault(a => a.Group.Equals(WorkCenterGroup.Warehouse) && a.Type.Equals(WarehouseType.Line) && a.WorkName.Contains(searchItem.ItemValue));
//                         searchItem.ItemValue = wcSearch?.WorkCode ?? searchItem.ItemValue;
//                         break;
//                     case "Status":
//                         searchItem.ItemValue = DictionaryProduceStatus.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue)).Key;
//                         break;
//                     case "Classification":
//                         searchItem.ItemValue = InputTypeCodeDictionary.FirstOrDefault(a => a.Value.Contains(searchItem.ItemValue)).Key;
//                         break;
//                 }
//             }
//
//             var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, tableName, listSearch, conditions, pageSize: pageSize, pageIndex: pageIndex);
//             dynamicList.Data.ForEach(x =>
//             {
//                 var dictionary = (IDictionary<string, object>)x;
//
//                 if (dictionary.ContainsKey("scanDate") && dictionary["scanDate"] is string scanDateString)
//                 {
//                     if (!string.IsNullOrEmpty(scanDateString) &&
//                         DateTime.TryParseExact(scanDateString, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
//                     {
//                         dictionary["stockInTime"] = parsedDate.ToString("HH:mm:ss");
//                         dictionary["scanDate"] = parsedDate.ToString("yyyy-MM-dd");
//                     }
//                 }
//             });
//             return dynamicList;
//         }
//
//         public async Task<object> GetDataById(int id)
//         {
//             await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             dynamic model = HD_CoreHelper.GetDataDetail(connection, tableName, id);
//             model.Quantity = model.Remaining;
//             var woNo = (string)model.WoNo;
//             var productCode = (string)model.ProductCode;
//             var listBatchNo = _dbContext.ProduceCommandListBatchNos.Where(a => a.WoNo == woNo && a.ProductCode == productCode).Select(a => a.BatchNo).ToList();
//             List<ComboboxModel> ls = new();
//             foreach (var item in listBatchNo)
//             {
//                 ComboboxModel cbb = new();
//                 cbb.Value = item;
//                 cbb.Label = item;
//                 cbb.Description = "";
//                 ls.Add(cbb);
//             }
//             model.ListBatchNoLs = ls;
//
//             var product = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", null, condition: $"[ProductCode] = N'{model.ProductCode?.ToString()}'");
//             model.CartonPerPallet = product?.CartonPerPallet ?? 0;
//             if (model.CartonPerPallet > 0)
//             {
//                 model.QuantityPallet = HD_CoreHelper.PalletNumber(model.Quantity, model.CartonPerPallet);
//             }
//             else
//             {
//                 model.QuantityPallet = 0;
//             }
//
//             return model;
//         }
//
//         public async Task Delete(int id)
//         {
//             var item = await _dbContext.ProduceIns.FirstOrDefaultAsync(a => a.Id == id);
//             if (item != null)
//             {
//                 var inputDetail = await _dbContext.ProduceInDetails.Where(a => a.InputId == id).ToListAsync();
//                 if (inputDetail != null && inputDetail.Count > 0)
//                 {
//                     if (inputDetail.Sum(a => a.Quantity) > 0)
//                     {
//                         //return res.OnException(responseCode: 409, message: "Chỉ thị đã được nhập.");
//                     }
//                     else
//                     {
//                         _dbContext.ProduceInDetails.RemoveRange(inputDetail);
//                     }
//                 }
//
//                 var itemInventory = await _dbContext.StockReportInventories
//                     .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                     .FirstOrDefaultAsync(a => a.ProductCode.Equals(item.ProductCode) && a.WarehouseCode.Equals(item.WarehouseCode));
//                 if (itemInventory != null)
//                 {
//                     itemInventory.Quantity -= item.Quantity;
//                     var endQty = itemInventory.StartQty + itemInventory.Quantity - itemInventory.QuantityNg - itemInventory.QuantityShip;
//                     itemInventory.EndQty = endQty <= 0 ? 0 : endQty;
//                     itemInventory.TotalIn -= item.Quantity;
//                     itemInventory.ModDateTime = DateTime.Now;
//                     itemInventory.UpdateBy = _userName;
//                     itemInventory.UpdVesionNo += 1;
//
//                     _dbContext.Entry(itemInventory).State = EntityState.Modified;
//                 }
//
//                 _dbContext.ProduceIns.Remove(item);
//                 var stockWithdrawals = await _dbContext.StockWithdrawals.FindAsync(item.Id);
//                 if (stockWithdrawals != null)
//                 {
//                     _dbContext.StockWithdrawals.Remove(stockWithdrawals);
//                 }
//
//                 await _dbContext.SaveChangesAsync();
//             }
//             else
//             {
//                 //return res.OnException(responseCode: 409, message: "Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại.");
//             }
//         }
//
//         public async Task<int> Upsert1(ProduceInUpsertModel model)
//         {
//             ServiceResponseModel res = new();
//             List<ProduceInUpsertModel> data = new List<ProduceInUpsertModel>();
//
//             if (model.Classification.Equals(InputTypeCode.InPlan) || model.Classification.Equals(InputTypeCode.OutPlan) && !string.IsNullOrEmpty(model.ProcessCode))
//             {
//                 data.Add(model);
//             }
//             else
//             {
//                 var listFullStage = ListDataFullStage(_dbContext, model);
//                 data.AddRange(listFullStage);
//             }
//
//             ServiceResponseModel result = await SaveData(_dbContext, data);
//             if (result.ResponseCode != 0)
//             {
//                 throw new HdsException(new Message(400, result.Message));
//             }
//
//             return 1;
//         }
//
//         public async Task<int> Upsert(ExpandoObject data)
//         {
//             try
//             {
//                 await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//                 await connection.OpenAsync();
//                 await using var transaction = connection.BeginTransaction();
//                 var errorList = string.Empty;
//                 IDictionary<string, object> dataDict = data;
//
//                 var expandoDict = new Dictionary<string, object>(data, StringComparer.OrdinalIgnoreCase);
//                 expandoDict.TryGetValue("Quantity", out object qty);
//                 qty = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(qty.ToString()) ? 0 : qty);
//                 expandoDict.TryGetValue("QuantityNg", out object qtyNg);
//                 qtyNg = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(qtyNg?.ToString()) ? 0 : qtyNg);
//                 decimal qtyOK = decimal.Parse(qty?.ToString()) - decimal.Parse(qtyNg?.ToString());
//
//                 expandoDict.TryGetValue("Status", out object objectStatus);
//                 //if(string.IsNullOrEmpty(objectStatus?.ToString()))
//                 //{
//                 //    expandoDict["Status"] = ProduceInStatus.NhapTruocQA;
//                 //}
//                 bool saveStockReport = string.IsNullOrEmpty(objectStatus?.ToString()) ? false : objectStatus?.ToString() != ProduceInStatus.NhapTruocQA;
//
//
//                 //if (expandoDict["Classification"].Equals(InputTypeCode.InPlan) || expandoDict["Classification"].Equals(InputTypeCode.OutPlan) && !string.IsNullOrEmpty(expandoDict["ProcessCode"]?.ToString()))
//                 //{
//                 HD_CoreHelper.ValidateUpsert(connection, transaction, tableName, data, "Mã nhập");
//                 HD_CoreHelper.UpsertData(connection, transaction, tableName, data, _userName, saveStockReport: saveStockReport, stockInOutType: StockType.ProduceIn);
//
//                 expandoDict.TryGetValue("ProcessCode", out object processCode);
//                 var condition = $"[WoNo]=N'{expandoDict["WoNo"]}' AND [ProductCode]=N'{expandoDict["ProductCode"]}' AND ([ProcessCode] IS NULL OR [ProcessCode]=N'{processCode}')";
//                 var produceIn = HD_CoreHelper.GetDataByConditions(connection, tableName, transaction, condition: condition, user: _userName);
//                 var produceInDict = new Dictionary<string, object>(produceIn, StringComparer.OrdinalIgnoreCase);
//
//                 //3. Kiểm tra công đoạn trước đã nhập kho chưa
//                 condition = $"[ProductCode]=N'{expandoDict["ProductCode"]}'";
//                 var processLasts = HD_CoreHelper.GetListDataByConditions(connection, "MasterProductProcess", expandoDict, transaction, condition: condition, user: _userName);
//                 if (processLasts != null && processLasts.Count > 0)
//                 {
//                     var processLast = processLasts.OrderByDescending(a => a.NumberProcess).FirstOrDefault();
//                     expandoDict.TryGetValue("NumberProcess", out object numProcess);
//                     if (processLast == null || string.IsNullOrEmpty(numProcess?.ToString()) ||
//                         int.Parse(numProcess.ToString()) == int.Parse(processLast.NumberProcess.ToString()))
//                     {
//                         //kiểm tra đã nhập cho công đoạn trước chưa
//                         if (processLast != null && !string.IsNullOrEmpty(numProcess?.ToString()) &&
//                             int.Parse(numProcess.ToString()) == int.Parse(processLast.NumberProcess.ToString()))
//                         {
//                             var numProcessBefore = int.Parse(numProcess.ToString()) - 1;
//                             if (numProcessBefore > 0)
//                             {
//                                 condition = $"[WoNo]=N'{expandoDict["WoNo"]}' AND [ProductCode]=N'{expandoDict["ProductCode"]}' AND [NumberProcess]=N'{numProcessBefore}'";
//                                 var processBeforeOfProduceIn = HD_CoreHelper.GetDataByConditions(connection, tableName, transaction, condition: condition, user: _userName);
//                                 if (processBeforeOfProduceIn != null || decimal.Parse(processBeforeOfProduceIn.Quantity.ToString()) < decimal.Parse(produceIn.Quantity.ToString()))
//                                 {
//                                     await transaction.RollbackAsync();
//                                     throw new HdsException(new Message(400, "Công đoạn trước chưa hoàn thành"));
//                                 }
//                             }
//                         }
//                     }
//                     else
//                     {
//                         var numProcessBefore = int.Parse(numProcess.ToString()) - 1;
//                         if (numProcessBefore > 0)
//                         {
//                             condition = $"[WoNo]=N'{expandoDict["WoNo"]}' AND [ProductCode]=N'{expandoDict["ProductCode"]}' AND [NumberProcess]=N'{numProcessBefore}'";
//                             var processBeforeOfProduceIn = HD_CoreHelper.GetDataByConditions(connection, tableName, transaction, condition: condition, user: _userName);
//                             if (processBeforeOfProduceIn == null || decimal.Parse(processBeforeOfProduceIn.Quantity.ToString()) < decimal.Parse(produceIn.Quantity.ToString()))
//                             {
//                                 await transaction.RollbackAsync();
//                                 throw new HdsException(new Message(400, "Công đoạn trước chưa hoàn thành"));
//                             }
//                         }
//                     }
//                 }
//
//                 //4. Update trạng thái chỉ thị đã hoàn thành hay chưa
//                 //condition = $"[Wo]=N'{expandoDict["WoNo"]}' AND [ProductCode]=N'{expandoDict["ProductCode"]}'";
//                 //var produceCommand = HD_CoreHelper.GetDataByConditions(connection, "ProduceCommand", transaction, condition: condition, user: _userName);
//                 //produceInDict.TryGetValue("Remaining", out var remaining);
//                 //remaining = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(remaining?.ToString()) ? "0" : remaining);
//                 //if (decimal.Parse(remaining.ToString()) <= 0)
//                 //{
//                 //    if (produceCommand != null)
//                 //    {
//                 //        produceCommand.Status = ProduceCommandType.Completed; // Chuyển trạng thái "Đã hoàn thành"
//
//                 //        errorList += HD_CoreHelper.UpdateData(connection, "ProduceCommand", null, produceCommand, _userName, transaction);
//                 //    }
//                 //}
//                 //else
//                 //{
//                 //    if (produceCommand != null)
//                 //    {
//                 //        produceCommand.Status = ProduceCommandType.Importing;
//
//                 //        errorList += HD_CoreHelper.UpdateData(connection, "ProduceCommand", null, produceCommand, _userName, transaction);
//                 //    }
//                 //}
//
//                 //5. Tự động trừ trích rút nguyên liệu
//                 if (!expandoDict["Classification"].Equals(InputTypeCode.OutPlan))
//                 {
//                     if (expandoDict["Status"] is ProduceInStatus.NhapKho or ProduceInStatus.NhapSauQA)
//                     {
//                         condition = $"[ProductParentCode]=N'{expandoDict["ProductCode"]}' AND [Wo]=N'{expandoDict["WoNo"]}'";
//                         var withdrawals = HD_CoreHelper.GetListDataByConditions(connection, "ProduceWithdrawal", expandoDict, transaction, condition: condition, user: _userName);
//                         if (withdrawals == null || withdrawals.Count == 0)
//                         {
//                             await transaction.RollbackAsync();
//                             throw new HdsException(new Message(400, "Không tìm thấy trích rút của sản phẩm"));
//                         }
//
//                         foreach (var itemWd in withdrawals)
//                         {
//                             var withdrawalDict = new Dictionary<string, object>(itemWd, StringComparer.OrdinalIgnoreCase);
//
//                             withdrawalDict.TryGetValue("UsageRate", out var usageRate);
//                             usageRate = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(usageRate?.ToString()) ? "1" : usageRate);
//                             withdrawalDict.TryGetValue("NumOfPlan", out var numOfPlan);
//                             numOfPlan = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(numOfPlan?.ToString()) ? "0" : numOfPlan);
//
//                             var slc = qtyOK * decimal.Parse(usageRate.ToString()); //So luong nguyen lieu can dung
//                             var material = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, condition: $"[ProductCode]=N'{withdrawalDict["ProductCode"]}'",
//                                 user: _userName);
//
//                             condition = $"[ProductCode]=N'{withdrawalDict["ProductCode"]}' AND [WarehouseCode]=N'{withdrawalDict["DestinationCode"]}'";
//                             var itemByLot = HD_CoreHelper.GetListDataByConditions(connection, "StockReportInventory", expandoDict, transaction, condition: condition,
//                                 conditionOrderBy: "[LotNo]", user: _userName);
//                             decimal totalEndQty = itemByLot.Sum(a => (decimal)(a.EndQty ?? "0"));
//                             if (slc > totalEndQty)
//                             {
//                                 await transaction.RollbackAsync();
//                                 var message = $"Sản phẩm '{withdrawalDict["ProductCode"]}' không đủ tồn hàng trong kho '{withdrawalDict["DestinationCode"]}'.";
//                                 message += $"{Environment.NewLine}Số lượng tồn kho: {totalEndQty:#,##0}, Số lượng xuất kho: {slc:#,##0}";
//                                 throw new HdsException(new Message(400, message));
//                             }
//                             else
//                             {
//                                 foreach (var i in itemByLot)
//                                 {
//                                     decimal qtyLot = 0;
//                                     if (slc >= decimal.Parse((i.EndQty ?? "0").ToString()))
//                                     {
//                                         qtyLot += decimal.Parse((i.EndQty ?? "0").ToString());
//                                     }
//                                     else
//                                     {
//                                         qtyLot += slc;
//                                     }
//
//                                     //Kiểm tra tồn của sp theo lot
//                                     dynamic stockReportByLotDict = new ExpandoObject();
//                                     ((IDictionary<string, object>)stockReportByLotDict)["ProductCode"] = withdrawalDict["ProductCode"];
//                                     ((IDictionary<string, object>)stockReportByLotDict)["WarehouseCode"] = material?.WithdrawalCode;
//                                     ((IDictionary<string, object>)stockReportByLotDict)["LocationCode"] = i.LocationCode;
//                                     ((IDictionary<string, object>)stockReportByLotDict)["LotNo"] = i.LotNo;
//                                     ((IDictionary<string, object>)stockReportByLotDict)["QtyNg"] = qtyNg;
//                                     ((IDictionary<string, object>)stockReportByLotDict)["QtyShip"] = qtyLot;
//                                     ((IDictionary<string, object>)stockReportByLotDict)["StockType"] = StockType.ProduceIn;
//                                     errorList += HD_CoreHelper.StockUpsertInventoryOut(connection, "StockReportInventory", stockReportByLotDict, transaction: transaction,
//                                         user: _userName);
//
//                                     //add trích rút thực tế
//                                     condition =
//                                         $"[ProductParentCode]=N'{withdrawalDict["ProductParentCode"]}' AND [ProductCode]=N'{withdrawalDict["ProductCode"]}' AND [WO]=N'{withdrawalDict["Wo"]}' AND [WarehouseCode]=N'{withdrawalDict["DestinationCode"]}' ";
//                                     var resultWithdrawalDetail = HD_CoreHelper.GetDataByConditions(connection, "StockWithdrawal", transaction, condition: condition,
//                                         conditionOrderBy: "NumberOutput desc", user: _userName);
//                                     if (resultWithdrawalDetail != null)
//                                     {
//                                         dynamic newObj = new ExpandoObject();
//                                         ((IDictionary<string, object>)newObj)["So"] = withdrawalDict["So"];
//                                         ((IDictionary<string, object>)newObj)["BranchCode"] = withdrawalDict["BranchCode"];
//                                         ((IDictionary<string, object>)newObj)["Wo"] = itemWd.Wo;
//                                         ((IDictionary<string, object>)newObj)["LotNo"] = !string.IsNullOrEmpty(i.LotNo) ? i.LotNo : expandoDict["LotNo"];
//                                         ((IDictionary<string, object>)newObj)["ProductParentCode"] = withdrawalDict["ProductParentCode"];
//                                         ((IDictionary<string, object>)newObj)["ProductCode"] = withdrawalDict["ProductCode"];
//                                         ((IDictionary<string, object>)newObj)["NumOfPlan"] = withdrawalDict["NumOfPlan"];
//                                         ((IDictionary<string, object>)newObj)["Quantity"] = qtyLot;
//                                         ((IDictionary<string, object>)newObj)["Remaining"] = decimal.Parse(resultWithdrawalDetail.Remaining.ToString()) - qtyLot <= 0
//                                             ? 0
//                                             : decimal.Parse(resultWithdrawalDetail.Remaining.ToString()) - qtyLot;
//                                         ((IDictionary<string, object>)newObj)["WarehouseCode"] = itemWd.WarehouseCode;
//                                         ((IDictionary<string, object>)newObj)["LocationCode"] = i.LocationCode;
//                                         ((IDictionary<string, object>)newObj)["WithdrawalDateTime"] = itemWd.WithdrawalDateTime;
//
//                                         errorList += HD_CoreHelper.InsertData(connection, "StockWithdrawal", null, newObj, null, null, _userName, transaction);
//                                     }
//                                     else
//                                     {
//                                         dynamic newObj = new ExpandoObject();
//                                         ((IDictionary<string, object>)newObj)["So"] = withdrawalDict["So"];
//                                         ((IDictionary<string, object>)newObj)["BranchCode"] = withdrawalDict["BranchCode"];
//                                         ((IDictionary<string, object>)newObj)["Wo"] = itemWd.Wo;
//                                         ((IDictionary<string, object>)newObj)["LotNo"] = !string.IsNullOrEmpty(i.LotNo) ? i.LotNo : expandoDict["LotNo"];
//                                         ((IDictionary<string, object>)newObj)["ProductParentCode"] = withdrawalDict["ProductParentCode"];
//                                         ((IDictionary<string, object>)newObj)["ProductCode"] = withdrawalDict["ProductCode"];
//                                         ((IDictionary<string, object>)newObj)["NumOfPlan"] = withdrawalDict["NumOfPlan"];
//                                         ((IDictionary<string, object>)newObj)["Quantity"] = qtyLot;
//                                         ((IDictionary<string, object>)newObj)["Remaining"] =
//                                             decimal.Parse(numOfPlan.ToString()) - qtyLot <= 0 ? 0 : decimal.Parse(numOfPlan.ToString()) - qtyLot;
//                                         ((IDictionary<string, object>)newObj)["WarehouseCode"] = material?.WithdrawalCode;
//                                         ((IDictionary<string, object>)newObj)["LocationCode"] = i.LocationCode;
//                                         ((IDictionary<string, object>)newObj)["WithdrawalDateTime"] = withdrawalDict["WithdrawalDateTime"];
//
//                                         errorList += HD_CoreHelper.InsertData(connection, "StockWithdrawal", null, newObj, null, null, _userName, transaction);
//                                     }
//
//                                     if (!string.IsNullOrEmpty(errorList))
//                                     {
//                                         transaction.Rollback();
//                                         throw new HdsException(new Message(400, errorList));
//                                     }
//
//                                     slc = decimal.Parse(slc.ToString()) - qtyLot;
//                                 }
//                             }
//                         }
//                     }
//                 }
//                 else
//                 {
//                     condition = $"[ProductParentCode]=@ProductCode AND [StartDate]=(";
//                     condition += $"SELECT MAX([StartDate]) FROM MasterBom WHERE [ProductParentCode]=@ProductCode";
//                     condition += ")";
//
//                     var latestBoms = HD_CoreHelper.GetListDataByConditions(connection, "MasterBom", expandoDict, transaction, condition: condition, user: _userName);
//                     if (latestBoms != null && latestBoms.Count > 0)
//                     {
//                         foreach (var bom in latestBoms)
//                         {
//                             var bomDict = new Dictionary<string, object>(bom, StringComparer.OrdinalIgnoreCase);
//
//                             bomDict.TryGetValue("UsageRate", out var usageRate);
//                             usageRate = HD_CoreHelper.FormatValueUpsert(string.IsNullOrEmpty(usageRate?.ToString()) ? "1" : usageRate);
//                             var slc = qtyOK * decimal.Parse(usageRate.ToString()); //So luong nguyen lieu can dung
//                             var material = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", transaction, condition: $"[ProductCode]=N'{bomDict["ProductChildCode"]}'",
//                                 user: _userName);
//
//                             condition = $"[ProductCode]=N'{material.ProductCode}' AND [WarehouseCode]=N'{material.WithdrawalCode}'";
//                             var itemByLot = HD_CoreHelper.GetListDataByConditions(connection, "StockReportInventory", expandoDict, transaction, condition: condition,
//                                 conditionOrderBy: "[LotNo]", user: _userName);
//                             decimal totalEndQty = itemByLot.Sum(a => (decimal)(a.EndQty ?? "0"));
//                             if (slc > totalEndQty)
//                             {
//                                 await transaction.RollbackAsync();
//                                 var message = $"Sản phẩm '{material.ProductCode}' không đủ tồn hàng trong kho '{material.WithdrawalCode}'.";
//                                 message += $"{Environment.NewLine}Số lượng tồn kho: {totalEndQty:#,##0}, Số lượng xuất kho: {slc:#,##0}";
//                                 throw new HdsException(new Message(400, message));
//                             }
//                             else
//                             {
//                                 foreach (var i in itemByLot)
//                                 {
//                                     decimal qtyLot = 0;
//                                     if (slc >= decimal.Parse((i.EndQty ?? "0").ToString()))
//                                     {
//                                         qtyLot += decimal.Parse((i.EndQty ?? "0").ToString());
//                                     }
//                                     else
//                                     {
//                                         qtyLot += slc;
//                                     }
//
//                                     //Kiểm tra tồn của sp theo lot
//                                     dynamic stockReportByLotDict = new ExpandoObject();
//                                     ((IDictionary<string, object>)stockReportByLotDict)["ProductCode"] = bomDict["ProductChildCode"];
//                                     ((IDictionary<string, object>)stockReportByLotDict)["WarehouseCode"] = material?.WithdrawalCode;
//                                     ((IDictionary<string, object>)stockReportByLotDict)["LocationCode"] = i.LocationCode;
//                                     ((IDictionary<string, object>)stockReportByLotDict)["LotNo"] = i.LotNo;
//                                     ((IDictionary<string, object>)stockReportByLotDict)["QtyNg"] = 0;
//                                     ((IDictionary<string, object>)stockReportByLotDict)["QtyShip"] = slc;
//                                     ((IDictionary<string, object>)stockReportByLotDict)["StockType"] = StockType.ProduceIn;
//                                     errorList += HD_CoreHelper.StockUpsertInventoryOut(connection, "StockReportInventory", stockReportByLotDict, transaction: transaction,
//                                         user: _userName);
//
//                                     dynamic newObj = new ExpandoObject();
//                                     ((IDictionary<string, object>)newObj)["Wo"] = expandoDict["WoNo"];
//                                     ((IDictionary<string, object>)newObj)["LotNo"] = !string.IsNullOrEmpty(i.LotNo) ? i.LotNo : expandoDict["LotNo"];
//                                     ((IDictionary<string, object>)newObj)["ProductParentCode"] = bomDict["ProductParentCode"];
//                                     ((IDictionary<string, object>)newObj)["ProductCode"] = bomDict["ProductChildCode"];
//                                     ((IDictionary<string, object>)newObj)["NumOfPlan"] = qtyLot;
//                                     ((IDictionary<string, object>)newObj)["Quantity"] = qtyLot;
//                                     ((IDictionary<string, object>)newObj)["Remaining"] = 0;
//                                     ((IDictionary<string, object>)newObj)["WarehouseCode"] = material?.WithdrawalCode;
//                                     ((IDictionary<string, object>)newObj)["LocationCode"] = i.LocationCode;
//                                     ((IDictionary<string, object>)newObj)["WithdrawalDateTime"] = DateTime.Now.ToString("yyyy/MM/dd");
//
//                                     errorList += HD_CoreHelper.InsertData(connection, "StockWithdrawal", null, newObj, null, null, _userName, transaction);
//                                     if (!string.IsNullOrEmpty(errorList))
//                                     {
//                                         transaction.Rollback();
//                                         throw new HdsException(new Message(400, errorList));
//                                     }
//                                 }
//                             }
//                         }
//                     }
//                 }
//
//                 //6. Cập nhật tồn kho
//                 dynamic stockReportDict = new ExpandoObject();
//                 switch (expandoDict["Status"])
//                 {
//                     case ProduceInStatus.NhapBo:
//                         ((IDictionary<string, object>)stockReportDict)["ProductCode"] = expandoDict["ProductCode"];
//                         ((IDictionary<string, object>)stockReportDict)["WarehouseCode"] = expandoDict["WarehouseCode"];
//                         ((IDictionary<string, object>)stockReportDict)["LocationCode"] = expandoDict["LocationCode"];
//                         ((IDictionary<string, object>)stockReportDict)["LotNo"] = expandoDict["LotNo"];
//                         ((IDictionary<string, object>)stockReportDict)["QtyNg"] = qtyNg;
//                         ((IDictionary<string, object>)stockReportDict)["QtyShip"] = qty;
//                         ((IDictionary<string, object>)stockReportDict)["StockType"] = StockType.ProduceIn;
//                         errorList += HD_CoreHelper.StockUpsertInventoryOut(connection, "StockReportInventory", stockReportDict, transaction: transaction, user: _userName);
//                         break;
//                     //case ProduceInStatus.NhapTruocQA:
//                     //    break;
//                     //case ProduceInStatus.NhapTrichRutBangTay:
//                     //    break;
//                     //case ProduceInStatus.NhapKhoKhongRut:
//                     //    break;
//                     //case ProduceInStatus.NhapTangThanhPham:
//                     //    break;
//                     //case ProduceInStatus.NhapKhoKiemKe:
//                     //    break;
//                     default:
//                         ((IDictionary<string, object>)stockReportDict)["ProductCode"] = expandoDict["ProductCode"];
//                         ((IDictionary<string, object>)stockReportDict)["WarehouseCode"] = expandoDict["WarehouseCode"];
//                         ((IDictionary<string, object>)stockReportDict)["LocationCode"] = expandoDict["LocationCode"];
//                         ((IDictionary<string, object>)stockReportDict)["LotNo"] = expandoDict["LotNo"];
//                         ((IDictionary<string, object>)stockReportDict)["QtyNg"] = qtyNg;
//                         ((IDictionary<string, object>)stockReportDict)["Qty"] = qty;
//                         ((IDictionary<string, object>)stockReportDict)["StockInDate"] = expandoDict["ScanDate"];
//                         ((IDictionary<string, object>)stockReportDict)["StockType"] = StockType.ProduceIn;
//                         errorList += HD_CoreHelper.StockUpsertInventoryIn(connection, "StockReportInventory", stockReportDict, transaction: transaction, user: _userName);
//                         break;
//                 }
//                 //}
//
//                 //Trạng thái nhập trước QA hoặc trích rút bằng tay (Demo AmGer)
//                 if ((expandoDict["Status"] ?? string.Empty) == ProduceInStatus.NhapTruocQA || (expandoDict["Status"] ?? string.Empty) == ProduceInStatus.NhapTrichRutBangTay)
//                 {
//                     //Trừ Kho sản xuất nếu nhập Kho thành phẩm trung gian
//                     if ((expandoDict["WarehouseCode"] ?? string.Empty) == "G3")
//                     {
//                         var stockProduce = new Dictionary<string, object>(stockReportDict as Dictionary<string, object>);
//
//                         stockProduce.Remove("WarehouseCode");
//                         stockProduce.Add("WarehouseCode", "G2");
//
//                         stockProduce.Remove("LocationCode");
//                         stockProduce.Add("LocationCode", "VT012");
//
//                         errorList += HD_CoreHelper.StockUpsertInventoryOut(connection, "StockReportInventory", stockProduce, transaction: transaction, user: _userName);
//                     }
//                 }
//
//                 await transaction.CommitAsync();
//                 return 1;
//             }
//             catch (Exception ex)
//             {
//                 throw;
//             }
//         }
//
//         /// <summary>
//         /// lấy danh sách sp theo Wo
//         /// </summary>
//         /// <param name="pono"></param>
//         /// <returns></returns>
//         public async Task<ServiceResponseModel> GetListItem(string wo)
//         {
//             ServiceResponseModel res = new();
//             List<ComboboxModel> viewres = new List<ComboboxModel>();
//
//             List<ComboboxModel> ls = new();
//             var lstItemWoNo = await _dbContext.ProduceCommands
//                 .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                 .Where(x => x.Wo == wo).ToListAsync();
//             foreach (var item in lstItemWoNo.GroupBy(x => x.ProductCode).Select(g => g.FirstOrDefault()).ToList())
//             {
//                 ComboboxModel cbb = new();
//                 cbb.Value = item.ProductCode;
//                 cbb.Label = item.ProductCode;
//                 cbb.Description = item.NumOfPlan.ToString("#,##0", new CultureInfo("en-US"));
//                 ls.Add(cbb);
//             }
//
//             viewres = ls;
//
//             return res.OnSuccess(data: viewres);
//         }
//
//         /// <summary>
//         /// lấy full công đoạn cho sp
//         /// </summary>
//         /// <param name="db"></param>
//         /// <param name="model"></param>
//         /// <returns></returns>
//         private List<ProduceInUpsertModel> ListDataFullStage(ApplicationDbContext db, ProduceInUpsertModel model)
//         {
//             var prod = _commonServices.GetMasterItemByProductCode(db, model.ProductCode);
//             List<MasterProductProcess> lstProcess = new();
//             List<ProduceInUpsertModel> lstLine = new();
//             var lstitem = db.MasterProductProcesses
//                 .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
//                 .Where(a => a.ProductCode.Equals(model.ProductCode)).OrderBy(a => a.NumberProcess).ToList();
//             if (lstitem != null && lstitem.Count > 0)
//             {
//                 foreach (var pcs in lstitem)
//                 {
//                     //Nhập kho thực tế
//                     ProduceInUpsertModel lineInput = new();
//                     lineInput.WoNo = model.WoNo;
//                     lineInput.WODate = model.WODate;
//                     lineInput.ProductCode = prod.ProductCode;
//                     lineInput.ProductName = prod.ProductName;
//                     lineInput.NumOfPlan = model.NumOfPlan;
//                     lineInput.Quantity = model.Quantity;
//                     lineInput.Classification = model.Classification;
//                     lineInput.Status = model.Status;
//                     lineInput.ProcessCode = pcs.ProcessCode;
//                     lineInput.NumberProcess = pcs.NumberProcess?.ToString();
//                     lineInput.ScanDate = DateTime.Now.ToString();
//                     lineInput.WarehouseCode = model.WarehouseCode;
//                     lineInput.QuantityNG = model.QuantityNG;
//                     lineInput.LotNo = model.LotNo;
//                     lineInput.MachineCode = model.MachineCode;
//
//                     lstLine.Add(lineInput);
//                 }
//             }
//             else
//             {
//                 ProduceInUpsertModel lineInput = new();
//                 lineInput.WoNo = model.WoNo;
//                 lineInput.WODate = model.WODate;
//                 lineInput.ProductCode = prod.ProductCode;
//                 lineInput.ProductName = prod.ProductName;
//                 lineInput.NumOfPlan = model.NumOfPlan;
//                 lineInput.Quantity = model.Quantity;
//                 lineInput.Classification = model.Classification;
//                 lineInput.Status = model.Status;
//                 lineInput.ScanDate = DateTime.Now.ToString();
//                 lineInput.WarehouseCode = model.WarehouseCode;
//                 lineInput.QuantityNG = model.QuantityNG;
//                 lineInput.LotNo = model.LotNo;
//                 lineInput.MachineCode = model.MachineCode;
//
//                 lstLine.Add(lineInput);
//             }
//
//             return lstLine;
//         }
//         //private async List<ProduceInUpsertModel> ListDataFullStage(SqlConnection connection, string tableName, Dictionary<string, object> expandoDict, SqlTransaction transaction)
//         //{
//         //    var errorList = string.Empty;
//
//         //    var condition = $"[ProductCode]=N'{expandoDict["ProductCode"]}'";
//         //    var processLasts = HD_CoreHelper.GetListDataByConditions(connection, "MasterProductProcess", expandoDict, transaction, condition: condition, user: _userName);
//         //    if (processLasts != null && processLasts.Count > 0)
//         //    {
//         //        foreach (var processLast in processLasts)
//         //        {
//         //        }
//         //    }
//         //    //var prod = _commonServices.GetMasterItemByProductCode(db, model.ProductCode);
//         //    //List<MasterProductProcess> lstProcess = new();
//         //    //List<ProduceInUpsertModel> lstLine = new();
//         //    //var lstitem = db.MasterProductProcesses.Where(s => s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode).Where(a => a.ProductCode.Equals(model.ProductCode)).OrderBy(a => a.NumberProcess).ToList();
//         //    //if (lstitem != null && lstitem.Count > 0)
//         //    //{
//         //    //    foreach (var pcs in lstitem)
//         //    //    {
//         //    //        //Nhập kho thực tế
//         //    //        ProduceInUpsertModel lineInput = new();
//         //    //        lineInput.WoNo = model.WoNo;
//         //    //        lineInput.WODate = model.WODate;
//         //    //        lineInput.ProductCode = prod.ProductCode;
//         //    //        lineInput.ProductName = prod.ProductName;
//         //    //        lineInput.NumOfPlan = model.NumOfPlan;
//         //    //        lineInput.Quantity = model.Quantity;
//         //    //        lineInput.Classification = model.Classification;
//         //    //        lineInput.Status = model.Status;
//         //    //        lineInput.ProcessCode = pcs.ProcessCode;
//         //    //        lineInput.NumberProcess = pcs.NumberProcess?.ToString();
//         //    //        lineInput.ScanDate = DateTime.Now.ToString();
//         //    //        lineInput.WarehouseCode = model.WarehouseCode;
//         //    //        lineInput.QuantityNG = model.QuantityNG;
//         //    //        lineInput.LotNo = model.LotNo;
//         //    //        lineInput.MachineCode = model.MachineCode;
//
//         //    //        lstLine.Add(lineInput);
//         //    //    }
//         //    //}
//         //    //else
//         //    //{
//         //    //    ProduceInUpsertModel lineInput = new();
//         //    //    lineInput.WoNo = model.WoNo;
//         //    //    lineInput.WODate = model.WODate;
//         //    //    lineInput.ProductCode = prod.ProductCode;
//         //    //    lineInput.ProductName = prod.ProductName;
//         //    //    lineInput.NumOfPlan = model.NumOfPlan;
//         //    //    lineInput.Quantity = model.Quantity;
//         //    //    lineInput.Classification = model.Classification;
//         //    //    lineInput.Status = model.Status;
//         //    //    lineInput.ScanDate = DateTime.Now.ToString();
//         //    //    lineInput.WarehouseCode = model.WarehouseCode;
//         //    //    lineInput.QuantityNG = model.QuantityNG;
//         //    //    lineInput.LotNo = model.LotNo;
//         //    //    lineInput.MachineCode = model.MachineCode;
//
//         //    //    lstLine.Add(lineInput);
//         //    //}
//         //    return lstLine;
//         //}
//
//         public async Task<bool> UploadData(string base64String)
//         {
//             ServiceResponseModel resultSaveData = new();
//             string errorList = "";
//             try
//             {
//                 string factoryCode;
//                 string departmentCode;
//                 byte[] buffer = Convert.FromBase64String(base64String);
//                 using (MemoryStream newStream = new MemoryStream(buffer))
//                 {
//                     using ExcelPackage excelPackage = new ExcelPackage(newStream);
//                     ExcelWorksheet excelWorksheet;
//                     excelWorksheet = excelPackage.Workbook.Worksheets[0];
//
//                     factoryCode = (string)excelWorksheet.Cells["B1"].Value;
//                     if (_account.UserGroupCode.ToUpper() != WebApp.GROUP_ADMIN.ToUpper() && factoryCode != _account.FactoryCode)
//                     {
//                         errorList += $"Tài khoản không thuộc nhà máy {factoryCode}{Environment.NewLine}";
//                     }
//
//                     departmentCode = (string)excelWorksheet.Cells["B2"].Value;
//                     if (_account.UserGroupCode.ToUpper() != WebApp.GROUP_ADMIN.ToUpper() && departmentCode != _account.DepartmentCode)
//                     {
//                         errorList += $"Tài khoản không thuộc bộ phận {departmentCode}{Environment.NewLine}";
//                     }
//
//                     if (errorList != "")
//                     {
//                         throw new HdsException(new Message(422, errorList));
//                     }
//                 }
//
//                 var rowHeaderIndex = 3;
//                 var columnMaps = new ColumnMapDto();
//                 columnMaps.AddColumn(header: "Mã chỉ thị sản xuất", name: "WoNo", allowNull: false, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "Mã sản phẩm", name: "ProductCode", allowNull: false, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "Số lượng kế hoạch", name: "NumOfPlan", allowNull: false, dataType: EnumList.DataType.Decimal);
//                 columnMaps.AddColumn(header: "Số lượng thực tế", name: "Quantity", allowNull: false, dataType: EnumList.DataType.Decimal);
//                 columnMaps.AddColumn(header: "Số lượng NG", name: "QuantityNG", allowNull: true, dataType: EnumList.DataType.Decimal);
//                 columnMaps.AddColumn(header: "Ngày chỉ thị", name: "WoDate", allowNull: false, dataType: EnumList.DataType.Date);
//                 columnMaps.AddColumn(header: "Ngày nhập kho", name: "ScanDate", allowNull: false, dataType: EnumList.DataType.Date);
//                 columnMaps.AddColumn(header: "Phân loại", name: "Classification", allowNull: false, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "Kho nhập", name: "WarehouseCode", allowNull: false, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "Lot No", name: "LotNo", allowNull: true, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "Trạng thái", name: "Status", allowNull: false, dataType: EnumList.DataType.String);
//                 columnMaps.AddColumn(header: "Thiết bị", name: "MachineCode", allowNull: true, dataType: EnumList.DataType.String);
//
//                 var excelResponse = ExcelHelper.GetDataFromExcel(base64String, WebApp.SYSTEM_CULTURE_INFO, columnMaps, headerRowIndex: rowHeaderIndex);
//                 errorList += excelResponse.ErrorContent;
//                 var listData = JsonConvert.DeserializeObject<List<ProduceInUpsertModel>>(JsonConvert.SerializeObject(excelResponse.ListData));
//
//                 List<string> listParentItemCode = new();
//                 List<string> listChildItemCode = new();
//                 List<string> listLocationCode = new();
//
//                 List<string> listItemPoNoDuplicate = new();
//                 List<string> listItemBranchCodeDuplicate = new();
//                 List<string> listItemProductCodeDuplicate = new();
//                 List<SaleOrder> listSaleOrder = new();
//                 List<SaleOut> listNewSaleOut = new();
//                 List<MasterItem> listsp = new();
//                 List<MasterCustomerVendor> listCustomer = new();
//                 List<MasterWorkCenter> listWorkCenter = new();
//                 List<SaleOut> listSaleOut = new();
//                 List<ProduceInUpsertModel> listUpload = new();
//                 foreach (var item in listData)
//                 {
//                     if (item.Status != "")
//                     {
//                         string[] type = item.Status.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);
//                         item.Status = type[0];
//                     }
//
//                     if (item.Classification != "")
//                     {
//                         string[] type = item.Classification.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);
//                         item.Classification = type[0];
//                     }
//
//                     listUpload.Add(item);
//                 }
//
//                 resultSaveData = await SaveData(_dbContext, listUpload);
//                 if (resultSaveData.ResponseCode != 0)
//                 {
//                     errorList += $"{resultSaveData.Message}";
//                 }
//             }
//             catch (Exception ex)
//             {
//                 errorList += $"Message Exception: {ex.Message}, Inner Exception: {ex.InnerException}";
//             }
//
//             if (errorList != "")
//             {
//                 throw new HdsException(new Message(422, errorList));
//             }
//
//             return true;
//         }
//
//         public async Task<string> DownloadTemplate()
//         {
//             byte[] excelBytes;
//             // Load the template file using ExcelPackage
//             var templateFile = new FileInfo(templateFilePath);
//             using (var templatePackage = new ExcelPackage(templateFile))
//             {
//                 ExcelWorksheet worksheet = templatePackage.Workbook.Worksheets[0];
//
//                 worksheet.Cells["B1"].Value = _account.FactoryId;
//                 worksheet.Cells["B2"].Value = _account.DepartmentId;
//
//                 excelBytes = templatePackage.GetAsByteArray();
//             }
//
//             string base64String = Convert.ToBase64String(excelBytes);
//             return base64String;
//         }
//
//         public async Task<List<ComboboxModel>> GetListStatus(string type)
//         {
//             using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
//
//             var condition = type == $"{InputTypeCode.InPlan}"
//                 ? $"[DictionaryItemKey] IN ({string.Join(",", DictionaryProduceStatusInPlan.Keys.Select(x => $"'{x}'"))})"
//                 : $"[DictionaryItemKey] IN ({string.Join(",", DictionaryProduceStatusOutPlan.Keys.Select(x => $"'{x}'"))})";
//
//             var listStatus = HD_CoreHelper.GetDictionaryCombobox(connection, "SystemDictionary", "DictionaryItemKey", "DictionaryItemValue", condition: condition,
//                 "ProduceInStatus");
//
//             return listStatus;
//         }
//
//         public async Task<bool> CheckQrScanned(string productCode, string produceInStatus, string qr)
//         {
//             var isExist = false;
//             var lstQrScanned = await _dbContext.ProduceInDetails
//                 .Where(a => a.ProductCode == productCode && a.Status == produceInStatus)
//                 .Select(a => a.Qrcode).ToListAsync();
//             if (lstQrScanned != null && lstQrScanned.Count > 0) isExist = lstQrScanned.Contains(qr);
//
//             return isExist;
//         }
//
//
//         public async Task<string> GeneratePdf(List<PalletLabelPrintItem> dataPrint)
//         {
//             await using var transaction = await _dbContext.Database.BeginTransactionAsync();
//             try
//             {
//                 var result = new List<PalletLabelDto>();
//
//                 // 1. Lấy PalletNo lớn nhất trong tháng
//                 var now = DateTime.Now;
//                 string prefix = $"PLF{now:yyyyMM}";
//
//                 var maxSeq = await _dbContext.ProduceIns
//                     .Where(x => x.PalletNo.StartsWith(prefix))
//                     .Select(x => x.PalletNo)
//                     .OrderByDescending(x => x)
//                     .FirstOrDefaultAsync();
//
//                 int nextSeq = 1;
//                 if (!string.IsNullOrEmpty(maxSeq) && maxSeq.Length > prefix.Length)
//                 {
//                     var seqStr = maxSeq.Substring(prefix.Length);
//                     if (int.TryParse(seqStr, out int seq))
//                     {
//                         nextSeq = seq + 1;
//                     }
//                 }
//
//                 foreach (var item in dataPrint)
//                 {
//                     if (!item.QuantityPerCarton.HasValue || item.QuantityPerCarton.Value <= 0)
//                         throw new Exception($"Sản phẩm {item.ProductCode} chưa có định mức số thùng/pallet hợp lệ!");
//
//                     var totalPallet = (int)Math.Ceiling(item.Quantity / item.QuantityPerCarton.Value);
//                     var palletNumbers = new List<string>();
//
//                     for (int i = 0; i < totalPallet; i++)
//                     {
//                         decimal qtyForCurrentPallet;
//
//                         if (i == totalPallet - 1)
//                         {
//                             qtyForCurrentPallet = item.Quantity - item.QuantityPerCarton.Value * (totalPallet - 1);
//                         }
//                         else
//                         {
//                             qtyForCurrentPallet = item.QuantityPerCarton.Value;
//                         }
//                         var palletNo = $"{prefix}{nextSeq:D7}";
//                         nextSeq++;
//                         palletNumbers.Add(palletNo);
//                         item.PalletNo = palletNo;
//                         item.QuantityPerCarton = qtyForCurrentPallet;
//                         var labelItem = PalletLabelExtensions.CreateProductionLabel(
//                             palletNo,
//                             item.Wo,
//                             item.ProductCode,
//                             item.ProductName,
//                             qtyForCurrentPallet.ToString(CultureInfo.CurrentCulture),
//                             item.LotNo,
//                             item.Location,
//                             item.ProduceDate,
//                             GenerateQrCodeByteArray(item)
//                         );
//
//                         result.Add(labelItem);
//                         
//                         var history = new PalletPrintHistory
//                         {
//                             PalletNo = palletNo,
//                             PalletOldNo = null,
//                             So = item.So,
//                             BranchCode = item.BranchCode,
//                             WoNo = item.Wo,
//                             ProductCode = item.ProductCode,
//                             LotNo = item.LotNo,
//                             QuantityBox = item.QuantityPerCarton ?? 0,
//                             PrintDate = now,
//                             FactoryCode = _account.FactoryCode,
//                             DepartmentCode = _account.DepartmentCode,
//                             AddDateTime = now,
//                             CreateBy = _userName,
//                             PalletType = "ProduceIn"
//                         };
//
//                         await _dbContext.PalletPrintHistories.AddAsync(history);
//                     }
//
//                     var palletNoJoined = string.Join(";", palletNumbers);
//
//                     var produceDetail = await _dbContext.ProduceInDetails
//                         .FirstOrDefaultAsync(x => x.Id == item.Id);
//
//                     if (produceDetail != null)
//                     {
//                         produceDetail.PalletNo = palletNoJoined;
//                         produceDetail.ModDateTime = DateTime.Now;
//                         produceDetail.UpdateBy = _userName;
//                         _dbContext.ProduceInDetails.Update(produceDetail);
//                     }
//                     
//                 }
//
//                 await _dbContext.SaveChangesAsync();
//                 await transaction.CommitAsync();
//
//                 var pdfBytes = GenerateFilePdf(result);
//                 return Convert.ToBase64String(pdfBytes);
//             }
//             catch (Exception ex)
//             {
//                 await transaction.RollbackAsync();
//                 throw;
//             }
//         }
//
//         private static byte[] GenerateFilePdf(List<PalletLabelDto> labelModels)
//         {
//             var pageCount = (int)Math.Ceiling((double)labelModels.Count / 3);
//             var pdfFiles = new ConcurrentDictionary<int, byte[]>();
//
//             Parallel.For(0, pageCount, i =>
//             {
//                 var pageLabelModels = labelModels.Skip(i * 3).Take(3).ToList();
//                 var pdfFile = GenerateSinglePagePdf(pageLabelModels);
//
//                 pdfFiles.TryAdd(i, pdfFile);
//             });
//
//             var orderedPdfFiles = pdfFiles.OrderBy(kv => kv.Key).Select(kv => kv.Value).ToList();
//             return MergePdfFiles(orderedPdfFiles);
//         }
//
//         private static byte[] MergePdfFiles(IEnumerable<byte[]> pdfFiles)
//         {
//             using var outputDocument = new PdfDocument();
//             foreach (var pdfFile in pdfFiles)
//             {
//                 using var inputDocument = PdfReader.Open(new MemoryStream(pdfFile), PdfDocumentOpenMode.Import);
//                 var count = inputDocument.PageCount;
//                 for (var idx = 0; idx < count; idx++)
//                 {
//                     var page = inputDocument.Pages[idx];
//                     outputDocument.AddPage(page);
//                 }
//             }
//
//             using var outputStream = new MemoryStream();
//             outputDocument.Save(outputStream, false);
//             return outputStream.ToArray();
//         }
//
//         private static byte[] GenerateQrCodeByteArray(PalletLabelPrintItem item)
//         {
//             var qrCodeString = $"{item.PalletNo};{item.Wo};{item.ProductCode};{item.LotNo};{item.QuantityPerCarton};{item.ProduceDate};{item.BatchNo}";
//
//             var qrCodeImage = QRCodeHelper.EncoderToImage(qrCodeString);
//
//             using var stream = new MemoryStream();
//             qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
//             return stream.ToArray();
//         }
//
//         private static byte[] GenerateSinglePagePdf(List<PalletLabelDto> dataPrint)
//         {
//             QuestPDF.Settings.License = LicenseType.Community;
//             var document = new PalletLabelDocument(dataPrint);
//             return document.GeneratePdf();
//         }
//     }
// }