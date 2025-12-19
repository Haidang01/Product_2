using Dapper;
using HD_ExcelHelper;
using HD_Helpers;
using HD_Helpers.Models;
using HD_QRCodeHelper;
using Libs.Constants;
using Libs.Models.Commons;
using Libs.Models.MasterItem;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using WebAPI.DataAccess;
using WebAPI.Exceptions;
using WebAPI.Helpers;

namespace WebAPI.Services;

public class MasterItemService : BaseServices
{
    private readonly ApplicationDbContext _dbContext;

    private readonly CommonServices _commonServices;

    //private SystemAccount _account;
    private readonly string templateFilePath = FilePath.MasterItem_TemplateImport;
    private readonly string _screenCode = SCREENS.MasterItem;

    public MasterItemService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonService,
        IConfiguration config) : base(accesor, config)
    {
        _dbContext = dbContext;
        _commonServices = commonService;

        //var connectionStrings = configuration.GetConnectionString("HD_Cores");
        //_account = HD_CoreHelper.GetAccount(connectionString, connectionStrings, _userName);
    }

    // public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize,
    //     int pageIndex)
    // {
    //     await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
    //
    //     var listSearch = dictionaryData.ConvertToListSearch();
    //     var dynamicList = HD_CoreHelper.GetDataSearch(connection, _screenCode, listSearch, pageSize: pageSize,
    //         pageIndex: pageIndex);
    //
    //     return dynamicList;
    // }
    //
    // public object GetDataById(Guid id)
    // {
    //     using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
    //     var model = HD_CoreHelper.GetDataDetail(connection, _screenCode, id);
    //     return model;
    // }
    //
    // public async Task<int> Upsert(ExpandoObject data)
    // {
    //     await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
    //     await connection.OpenAsync();
    //     await using var transaction = connection.BeginTransaction();
    //
    //     var expandoDict = (IDictionary<string, object>)data;
    //     expandoDict["RfidCode"] = HD_CoreHelper.GetNumberRandom(connection, SCREENS.MasterItem, transaction);
    //
    //     HD_CoreHelper.ValidateUpsert(connection, transaction, _screenCode, data, out var results, _userName);
    //     HD_CoreHelperOld.UpsertData(connection, transaction, _screenCode, data, _userName);
    //
    //     await transaction.CommitAsync();
    //     return 0;
    // }
    //
    // public async Task<bool> UploadData(string base64String)
    // {
    //     var errorList = "";
    //     await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
    //     await connection.OpenAsync();
    //     await using var transaction = connection.BeginTransaction();
    //     
    //     HD_CoreHelper.ValidateUpload(connection, _screenCode, base64String, transaction, out List<SystemOperationUpsert> columns, out List<ExpandoObject> listData, out int rowIndex);
    //     HD_CoreHelper.UploadData(connection, transaction, _screenCode, columns, listData, _userName);
    //
    //     await transaction.CommitAsync();
    //     return true;
    // }
    //
    // public async Task Delete(List<string> ids)
    // {
    //     await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
    //     await connection.OpenAsync();
    //     await using var transaction = connection.BeginTransaction();
    //     HD_CoreHelper.ValidateDelete(connection, transaction, _screenCode, ids);
    //     HD_CoreHelper.DeleteData(connection, _screenCode, ids, transaction);
    //     await transaction.CommitAsync();
    // }

    public async Task<string> UploadPrintLabel1(string base64String)
    {
        var errorList = "";
        try
        {
            var rowHeaderIndex = 1;
            ColumnMapDto columnMaps = new();
            //columnMaps.AddColumn(header: "Mã đơn mua NVL", name: "PoNo", dataType: EnumList.DataType.String, allowNull: false);
            //columnMaps.AddColumn(header: "Mã chỉ thị sản xuất", name: "Wo", dataType: EnumList.DataType.String, allowNull: false);
            columnMaps.AddColumn("Mã sản phẩm", "ProductCode", EnumList.DataType.String, false);
            columnMaps.AddColumn("LotNo", "LotNo", EnumList.DataType.String, false);
            columnMaps.AddColumn("Số lượng/thùng", "QuantityPerCarton", EnumList.DataType.Interger, false);
            columnMaps.AddColumn("Số lượng kế hoạch", "Quantity", EnumList.DataType.Interger, false);

            var excelResponse = ExcelHelper.GetDataFromExcel(base64String, WebApp.SYSTEM_CULTURE_INFO, columnMaps,
                headerRowIndex: rowHeaderIndex);
            errorList += excelResponse.ErrorContent;
            if (!string.IsNullOrEmpty(errorList)) throw new HdsException(new Message(400, errorList));

            var listData =
                JsonConvert.DeserializeObject<List<MasterProductPrintLabelModel>>(
                    JsonConvert.SerializeObject(excelResponse.ListData));

            var pdfBase64String = await PrintLabel(listData);

            return pdfBase64String;
        }
        catch (Exception ex)
        {
            throw new HdsException(new Message(400, ex.Message));
        }
    }

    // public Task<string> DownloadTemplate()
    // {
    //     byte[] excelBytes;
    //     var filemane = FilePath.MasterItem_TemplateImport;
    //     var templateFile = new FileInfo(filemane);
    //     using (var templatePackage = new ExcelPackage(templateFile))
    //     {
    //         var worksheet = templatePackage.Workbook.Worksheets[0];
    //
    //         worksheet.Cells["B1"].Value = _account.FactoryCode;
    //         worksheet.Cells["B2"].Value = _account.DepartmentCode;
    //
    //         excelBytes = templatePackage.GetAsByteArray();
    //     }
    //
    //     var base64String = Convert.ToBase64String(excelBytes);
    //     return Task.FromResult(base64String);
    // }

    public Task<string> DownloadTemplatePrintLabel()
    {
        byte[] excelBytes;
        var filemane = FilePath.MasterProductPrintLabel_TemplateImport;
        var templateFile = new FileInfo(filemane);
        using (var templatePackage = new ExcelPackage(templateFile))
        {
            var worksheet = templatePackage.Workbook.Worksheets[0];
            excelBytes = templatePackage.GetAsByteArray();
        }

        var base64String = Convert.ToBase64String(excelBytes);
        return Task.FromResult(base64String);
    }

    private async Task<string> PrintLabel(List<MasterProductPrintLabelModel> listData)
    {
        var pdfBase64String = string.Empty;
        try
        {
            List<MasterProductPrintLabelModel> listLabel = new();
            var products = await _dbContext.MasterItems.AsNoTracking().ToListAsync();
            var stt = 1;
            var allProductCodes = products.Select(p => p.ProductCode).ToHashSet();

            var isValid = listData.All(code => allProductCodes.Contains(code.ProductCode));

            if (!isValid) throw new HdsException(new Message(400, "Mã sản phẩm không tồn tại.Vui lòng kiểm tra lại"));
            foreach (var item in listData)
            {
                // Tạo danh sách nhãn cần in
                var product = products.FirstOrDefault(a => a.ProductCode == item.ProductCode);

                var quantity = decimal.Parse(item.Quantity, CultureInfo.InvariantCulture);
                var quantityPerCarton = decimal.Parse(item.QuantityPerCarton, CultureInfo.InvariantCulture);

                while (quantity > 0)
                {
                    var quantityItem = quantity > quantityPerCarton ? quantityPerCarton : quantity;

                    var labelItem = new MasterProductPrintLabelModel
                    {
                        ProductCode = item.ProductCode,
                        ProductName = product?.ProductName!,
                        LotNo = item.LotNo,
                        Quantity = quantityItem.ToString(CultureInfo.InvariantCulture),
                        Stt = stt
                    };

                    listLabel.Add(labelItem);
                    quantity -= quantityItem;
                    stt++;
                }
            }

            Parallel.ForEach(listLabel, item => { item.QrCode = GenerateQrCodeByteArray(item); });

            var pdfBytes = GenerateFilePdf(listLabel);

            pdfBase64String = Convert.ToBase64String(pdfBytes);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }

        return pdfBase64String;
    }

    private static byte[] GenerateFilePdf(List<MasterProductPrintLabelModel> labelModels)
    {
        var pageCount = (int)Math.Ceiling((double)labelModels.Count / 12);
        var pdfFiles = new ConcurrentDictionary<int, byte[]>();

        Parallel.For(0, pageCount, i =>
        {
            var pageLabelModels = labelModels.Skip(i * 12).Take(12).ToList();
            var pdfFile = GenerateSinglePagePdf(pageLabelModels);

            pdfFiles.TryAdd(i, pdfFile);
        });

        var orderedPdfFiles = pdfFiles.OrderBy(kv => kv.Key).Select(kv => kv.Value).ToList();
        return MergePdfFiles(orderedPdfFiles);
    }

    private static byte[] MergePdfFiles(IEnumerable<byte[]> pdfFiles)
    {
        using var outputDocument = new PdfDocument();
        foreach (var pdfFile in pdfFiles)
        {
            using var inputDocument = PdfReader.Open(new MemoryStream(pdfFile), PdfDocumentOpenMode.Import);
            var count = inputDocument.PageCount;
            for (var idx = 0; idx < count; idx++)
            {
                var page = inputDocument.Pages[idx];
                outputDocument.AddPage(page);
            }
        }

        using var outputStream = new MemoryStream();
        outputDocument.Save(outputStream, false);
        return outputStream.ToArray();
    }

    private static byte[] GenerateQrCodeByteArray(MasterProductPrintLabelModel printData)
    {
        var qrCodeString = $"{printData.ProductCode};{printData.LotNo};{printData.Quantity};{printData.Stt}";

        var qrCodeImage = QRCodeHelper.EncoderToImage(qrCodeString);

        using var stream = new MemoryStream();
        qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
        return stream.ToArray();
    }

    private static byte[] GenerateSinglePagePdf(List<MasterProductPrintLabelModel> labelModels)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1, Unit.Millimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Height(1, Unit.Centimetre);
                page.Content().Element(container => { container.Element(ComposeContent); });

                void ComposeContent(IContainer container)
                {
                    container.PaddingHorizontal(20).Grid(grid =>
                    {
                        foreach (var labelModel in labelModels)
                        {
                            grid.HorizontalSpacing(20);
                            grid.VerticalSpacing(15);
                            grid.Item(6).Background(Colors.White).Height(75).Row(row =>
                            {
                                //Left
                                row.AutoItem()
                                    .Height(75)
                                    .Column(columnLeft =>
                                    {
                                        columnLeft.Item().Height(15).Border(1f).Row(s =>
                                        {
                                            s.AutoItem().PaddingLeft(5).Text("Mã sản phẩm").Bold();
                                        });
                                        columnLeft.Item().Height(30).Border(1f).Row(s =>
                                        {
                                            s.AutoItem().PaddingLeft(4).PaddingTop(7).Text("Tên sản phẩm").Bold();
                                        });
                                        columnLeft.Item().Height(15).Border(1f).Row(s =>
                                        {
                                            s.AutoItem().PaddingLeft(5).Text("Lot No").Bold();
                                        });
                                        columnLeft.Item().Height(15).Border(1f).Row(s =>
                                        {
                                            s.AutoItem().PaddingLeft(5).Text("Số lượng").Bold();
                                        });
                                    });

                                // Center
                                row.RelativeItem(3)
                                    .Height(75)
                                    .Column(columnCenter =>
                                    {
                                        columnCenter.Item().Height(15).Border(1f).Row(s =>
                                        {
                                            s.AutoItem().PaddingLeft(5).Text(labelModel.ProductCode).Bold();
                                        });
                                        columnCenter.Item().Height(30).Border(1f).Row(s =>
                                        {
                                            s.AutoItem().PaddingLeft(4).PaddingTop(7).Text(labelModel.ProductName)
                                                .Bold();
                                        });
                                        columnCenter.Item().Height(15).Border(1f).Row(s =>
                                        {
                                            s.AutoItem().PaddingLeft(5).Text(labelModel.LotNo).Bold();
                                        });
                                        columnCenter.Item().Height(15).Border(1f).Row(s =>
                                        {
                                            s.AutoItem().PaddingLeft(5).Text(labelModel.Quantity).Bold();
                                        });
                                    });

                                //QR - right
                                row.RelativeItem().Height(75).Width(75).Border(1f).Image(labelModel.QrCode);
                            });
                        }
                    });
                }
            });
        }).GeneratePdf();
    }

    public async Task<List<MasterItem>> GetAllProduct()
    {
        var data = await _dbContext.MasterItems.ToListAsync();
        return data;
    }

    public async Task<bool> CheckCardStatus(string irfid)
    {
        // var item = await _dbContext.MasterItems.FirstOrDefaultAsync(x => x.Irfid == irfid);
        // if (item == null)
        // {
        //     return false;
        // }
        // if (item.IsPrintedRfid == true)
        // {
        //     return false;
        // }
        return true;
    }

    public async Task<bool> UpdateStatus(string irfid)
    {
        // var item = await _dbContext.MasterItems.FirstOrDefaultAsync(x => x.Irfid == irfid);
        // if (item == null)
        // {
        //     return false;
        // }
        // item.IsPrintedRfid = true;
        // _dbContext.SaveChanges();
        return true;
    }

    public async Task<object> PrintItemServerPublic()
    {
        var pdfBase64String = string.Empty;
        try
        {
            using var httpClient = new HttpClient();
            var url = "http://192.168.68.110:8100/api/ServerPublic/GetListData";
            var response = await httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ExpandoObject>(content);

            var ignoreCaseExpandoDict = HD_CoreHelper.ConvertObjectToDictionary(result);
            ignoreCaseExpandoDict.TryGetValue("data", out var value);

            var listLabel = new List<MasterProductPrintLabelModel>();
            foreach (var item in (IEnumerable<object>)value)
            {
                var dataMapping = HD_CoreHelper.ConvertObjectToDictionary((IDictionary<string, object>)item);
                var model = new MasterProductPrintLabelModel
                {
                    Stt = listLabel.Count + 1,
                    ProductCode = dataMapping["ProductCode"].ToString(),
                    ProductName = dataMapping["ProductName"].ToString(),
                    LotNo = DateTime.Now.ToString("yyyyMMdd"),
                    Quantity = "100",
                    QuantityPerCarton = "100"
                };
                listLabel.Add(model);
            }

            Parallel.ForEach(listLabel, item => { item.QrCode = GenerateQrCodeByteArray(item); });

            var pdfBytes = GenerateFilePdf(listLabel);

            pdfBase64String = Convert.ToBase64String(pdfBytes);
        }
        catch (Exception ex)
        {
            return null;
        }

        return pdfBase64String;
    }
}