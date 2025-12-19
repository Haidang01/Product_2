using System;
using System.Collections.Generic;
using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace WebAPI.Templates.Documents;

public class PalletLabelDocument : DocumentBase
{
    public PalletLabelDocument(List<PalletLabelDto> labels)
    {
        Labels = labels ?? throw new ArgumentNullException(nameof(labels));
    }
    
    public static byte[] ImageToByteArray(string imagePath)
    {
        if (!File.Exists(imagePath))
            throw new FileNotFoundException("Không tìm thấy file ảnh", imagePath);

        return File.ReadAllBytes(imagePath);
    }
    
    private List<PalletLabelDto> Labels { get; }

    public new DocumentMetadata GetMetadata()
    {
        return DocumentMetadata.Default;
    }

    public override DocumentSettings GetSettings()
    {
        return DocumentSettings.Default;
    }

    public override void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(15);
            page.PageColor(Colors.White);
            page.DefaultTextStyle(textStyle => textStyle
                .FontFamily("Arial")
                .FontSize(10));

            page.Content().Element(ComposeContent);
        });
    }

    private void ComposeContent(IContainer container)
    {
        container.Column(column =>
        {
            for (int i = 0; i < Labels.Count; i++)
            {
                // First label of the pair
                column.Item().Height(255).Element(c => ComposeSingleLabel(c, Labels[i]));
                
                // Spacing between labels
                column.Item().Height(15);
            }
        });
    }

    private void ComposeSingleLabel(IContainer container, PalletLabelDto label)
    {
        container.Border(1).Padding(8).Column(column =>
        {
            // Title
            column.Item().AlignCenter().Text("PALLET LABEL")
                .FontSize(14)
                .Bold();

            column.Item().PaddingTop(5).Row(row =>
            {
                // Left side - Information table
                row.RelativeItem(3).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(90);  // Label column
                        columns.RelativeColumn();    // Value column
                    });

                    // Pallet No
                    table.Cell().Border(1).Padding(2)
                        .Background(Colors.Grey.Lighten3)
                        .Padding(3)
                        .AlignLeft().AlignMiddle()
                        .Text("Pallet No").Bold();
                    table.Cell().Border(1).Padding(5)
                        .AlignLeft().AlignMiddle()
                        .Text(label.PalletNumber);

                    // First field (Produce No / Purchase Order)
                    table.Cell().Border(1).Padding(2)
                        .Background(Colors.Grey.Lighten3)
                        .AlignLeft().AlignMiddle()
                        .Padding(3)
                        .Text(label.FirstFieldLabel).Bold();
                    table.Cell().Border(1).Padding(5)
                        .AlignLeft().AlignMiddle()
                        .Text(label.FirstFieldValue);

                    // Product Code
                    table.Cell().Border(1).Padding(2)
                        .Background(Colors.Grey.Lighten3)
                        .AlignLeft().AlignMiddle()
                        .Padding(3)
                        .Text("Product Code").Bold();
                    table.Cell().Border(1).Padding(5)
                        .AlignLeft().AlignMiddle()
                        .Text(label.ProductCode);

                    // Product Name
                    table.Cell().Border(1).Padding(2)
                        .Background(Colors.Grey.Lighten3)
                        .AlignLeft().AlignMiddle()
                        .Padding(3)
                        .Text("Product Name").Bold();
                    table.Cell().Border(1).Padding(5)
                        .AlignLeft().AlignMiddle()
                        .Text(label.ProductName);

                    // Number of box
                    table.Cell().Border(1).Padding(2)
                        .Background(Colors.Grey.Lighten3)
                        .AlignLeft().AlignMiddle()
                        .Padding(3)
                        .Text("Quantity").Bold();
                    table.Cell().Border(1).Padding(5)
                        .AlignLeft().AlignMiddle()
                        .Text(label.NumberOfBoxes);

                    // Lot No
                    table.Cell().Border(1).Padding(2)
                        .Background(Colors.Grey.Lighten3)
                        .AlignLeft().AlignMiddle()
                        .Padding(3)
                        .Text("Lot No").Bold();
                    table.Cell().Border(1).Padding(5)
                        .AlignLeft().AlignMiddle()
                        .Text(label.LotNo);

                    // Location
                    table.Cell().Border(1).Padding(2)
                        .Background(Colors.Grey.Lighten3)
                        .AlignLeft().AlignMiddle()
                        .Padding(3)
                        .Text("Location").Bold();
                    table.Cell().Border(1).Padding(5)
                        .AlignLeft().AlignMiddle()
                        .Text("");

                    // Date field (Produce Date / Purchase Date)
                    table.Cell().Border(1).Padding(2)
                        .Background(Colors.Grey.Lighten3)
                        .AlignLeft().AlignMiddle()
                        .Padding(3)
                        .Text(label.DateFieldLabel).Bold();
                    table.Cell().Border(1).Padding(5)
                        .AlignLeft().AlignMiddle()
                        .Padding(3)
                        .Text(label.DateFieldValue);

                    // Print Date
                    table.Cell().Border(1).Padding(2)
                        .Background(Colors.Grey.Lighten3)
                        .AlignLeft().AlignMiddle()
                        .Padding(3)
                        .Text("Print Date").Bold();
                    table.Cell().Border(1).Padding(5)
                        .AlignLeft().AlignMiddle()
                        .Padding(3)
                        .Text(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                });

                // Right side - QR Code
                row.RelativeItem(2).Border(1).PaddingLeft(7).Width(200).Height(200)
                    .AlignCenter().AlignMiddle()
                    .Image(label.QrCode);
            });
        });
    }
}

public enum BusinessType
{
    Production,  // Sản xuất
    Warehouse    // Nhập kho
}

// DTO dùng chung cho cả 2 màn hình
public class PalletLabelDto
{
    public string PalletNumber { get; set; } = "";
    public BusinessType BusinessType { get; set; } = BusinessType.Production;
    
    // Field đầu tiên - có thể là "Produce No" hoặc "Purchase Order"
    public string FirstFieldLabel { get; set; } = "";
    public string FirstFieldValue { get; set; } = "";
    
    // Các field chung
    public string ProductCode { get; set; } = "";
    public string ProductName { get; set; } = "";
    public string NumberOfBoxes { get; set; } = "";
    public string LotNo { get; set; } = "";
    public string Location { get; set; } = "";
    
    // Field ngày - có thể là "Produce Date" hoặc "Purchase Date"
    public string DateFieldLabel { get; set; } = "";
    public string DateFieldValue { get; set; } = "";
    
    // Mã QR Code (nếu cần)
    public byte[]? QrCode { get; set; }
    
}

public static class PalletLabelExtensions
{
    public static PalletLabelDto CreateProductionLabel(
        string palletNumber,
        string produceNo,
        string productCode,
        string productName,
        string numberOfBoxes,
        string lotNo,
        string location,
        string produceDate,
        byte[] qrCode
        )
    {
        return new PalletLabelDto
        {
            PalletNumber = palletNumber,
            BusinessType = BusinessType.Production,
            FirstFieldLabel = "Produce No",
            FirstFieldValue = produceNo,
            ProductCode = productCode,
            ProductName = productName,
            NumberOfBoxes = numberOfBoxes,
            LotNo = lotNo,
            Location = location,
            DateFieldLabel = "Produce Date",
            DateFieldValue = produceDate,
            QrCode = qrCode
        };
    }

    public static PalletLabelDto CreateWarehouseLabel(
        string palletNumber,
        string purchaseOrder,
        string productCode,
        string productName,
        string numberOfBoxes,
        string lotNo,
        string purchaseDate,
        byte[] qrCode
        )
    {
        return new PalletLabelDto
        {
            PalletNumber = palletNumber,
            BusinessType = BusinessType.Warehouse,
            FirstFieldLabel = "Purchase Order",
            FirstFieldValue = purchaseOrder,
            ProductCode = productCode,
            ProductName = productName,
            NumberOfBoxes = numberOfBoxes,
            LotNo = lotNo,
            DateFieldLabel = "Purchase Order Date",
            DateFieldValue = purchaseDate,
            QrCode = qrCode
        };
    }
}