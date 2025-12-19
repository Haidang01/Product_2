// using HD_QRCodeHelper;
// using Libs.Constants;
// using Libs.Models.Commons;
// using Libs.Models.ProduceIn;
// using Libs.Models.SplitLabel;
// using Microsoft.AspNetCore.Http;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Configuration;
// using PdfSharp.Pdf;
// using PdfSharp.Pdf.IO;
// using QuestPDF.Fluent;
// using QuestPDF.Infrastructure;
// using System;
// using System.Collections.Concurrent;
// using System.Collections.Generic;
// using System.Globalization;
// using System.IO;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;
// using WebAPI.DataAccess;
// using WebAPI.Exceptions;
// using WebAPI.Templates.Documents;
//
// namespace WebAPI.Services
// {
//     public class SplitLabelService : BaseServices
//     {
//         private readonly ApplicationDbContext _dbContext;
//         private readonly CommonServices _commonServices;
//         private static readonly char[] chars =
//         "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789".ToCharArray();
//         private static readonly string ESC = "\x1B";
//
//         //private SystemAccount _account;
//         private readonly string templateFilePath = FilePath.SaleOrder_TemplateImport;
//         private readonly string tableName = SCREENS.SaleOrder;
//
//         public SplitLabelService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
//         {
//             _dbContext = dbContext;
//             _commonServices = commonServices;
//         }
//
//         //public async Task<ServiceResponseModel> GetListPalletHistory(string palletNo)
//         //{
//         //    ServiceResponseModel res = new();
//         //    try
//         //    {
//         //        var data = await _dbContext.PalletPrintHistoryDetails
//         //            .Where(x => x.PalletNo == palletNo)
//         //            .ToListAsync();
//         //        return res.OnSuccess(data);
//         //    }
//         //    catch (Exception ex)
//         //    {
//         //        return res.OnException(devMessage: ex.Message);
//         //    }
//         //}
//
//         public async Task<ServiceResponseModel> SaveSplitLabel(string typeLabel, List<PalletLabelPrintItem> dataPrint)
//         {
//             var res = new ServiceResponseModel();
//             await using var transaction = await _dbContext.Database.BeginTransactionAsync();
//             try
//             {
//                 if (dataPrint == null || !dataPrint.Any())
//                     throw new HdsException(new Message(400, "Dữ liệu in tem pallet không hợp lệ."));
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
//                 var result = new List<PalletLabelDto>();
//
//                 foreach (var item in dataPrint)
//                 {
//                     // Tạo PalletNo mới
//                     var product = _commonServices.GetMasterItemByProductCode(_dbContext, item.ProductCode);
//                     item.ProductName = product?.ProductName ?? "";
//                     item.QuantityPerCarton = product?.CartonPerPallet ?? 0;
//
//                     if (string.IsNullOrEmpty(item.PalletNo))
//                     {
//                         item.PalletNo = $"{prefix}{nextSeq:D7}";
//                         nextSeq++;
//                         var palletNo = typeLabel == "NG" ? $"{item.PalletNo} (NG)" : item.PalletNo;
//                         var labelItem = PalletLabelExtensions.CreateProductionLabel(
//                             palletNo,
//                             item.Wo,
//                             item.ProductCode,
//                             item.ProductName,
//                             item.Quantity.ToString(CultureInfo.CurrentCulture),
//                             item.LotNo,
//                             item.Location,
//                             item.ProduceDate,
//                             GenerateQrCodeByteArray(item)
//                         );
//
//                         result.Add(labelItem);
//                     }
//                     else
//                     {
//                         var labelItem = PalletLabelExtensions.CreateProductionLabel(
//                             item.PalletNo,
//                             item.Wo,
//                             item.ProductCode,
//                             item.ProductName,
//                             item.Quantity.ToString(CultureInfo.CurrentCulture),
//                             item.LotNo,
//                             item.Location,
//                             item.ProduceDate,
//                             GenerateQrCodeByteArray(item)
//                         );
//
//                         result.Add(labelItem);
//                     }
//
//                     var history = new PalletPrintHistory
//                     {
//                         PalletNo = item.PalletNo,
//                         PalletOldNo = null,
//                         So = item.So,
//                         BranchCode = item.Warehouse,
//                         WoNo = item.Wo,
//                         ProductCode = item.ProductCode,
//                         LotNo = item.LotNo,
//                         QuantityBox = item.QuantityPerCarton ?? 0,
//                         PrintDate = now,
//                         FactoryCode = _account.FactoryCode,
//                         DepartmentCode = _account.DepartmentCode,
//                         AddDateTime = now,
//                         CreateBy = _userName,
//                         PalletType = "ProduceIn"
//                     };
//                     await _dbContext.PalletPrintHistories.AddAsync(history);
//
//                     var stockReport = await _dbContext.StockReportInventories
//                         .FirstOrDefaultAsync(x => x.ProductCode == item.ProductCode && x.LotNo == item.LotNo && x.WarehouseCode == item.Warehouse && x.LocationCode == item.Location);
//                     if (stockReport != null)
//                     {
//
//                     }    
//                 }
//
//                 await _dbContext.SaveChangesAsync();
//                 await transaction.CommitAsync();
//
//                 var pdfBytes = GenerateFilePdf(result);
//
//                 // Đường dẫn lưu file
//                 var folderPath = @"D:\Shared\Labels\Split";
//                 var filePath = Path.Combine(folderPath, "SplitLabel.pdf");
//
//                 // Tạo thư mục nếu chưa có
//                 if (!Directory.Exists(folderPath))
//                     Directory.CreateDirectory(folderPath);
//
//                 // Ghi file
//                 File.WriteAllBytes(filePath, pdfBytes);
//                 return res.OnSuccess();
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"PrintLabel Error: {ex.Message}");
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
//             var qrCodeString = $"{item.PalletNo};{item.Wo};{item.ProductCode};{item.LotNo};{item.Quantity};{item.ProduceDate}";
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
