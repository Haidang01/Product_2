using Libs.Models.SplitLabel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;

namespace WebAPI.Templates.Documents
{
    public class SplitLabelDocument : DocumentBase
    {
        private readonly List<PrintTemModel> _model;
        private readonly string _codeName;

        public SplitLabelDocument(List<PrintTemModel> model, string codeName)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _codeName = codeName ?? throw new ArgumentNullException(nameof(codeName));
        }

        [Obsolete]
        public override void Compose(IDocumentContainer documentContainer)
        {
            documentContainer.Page(page =>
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
                        foreach (var labelModel in _model)
                        {
                            grid.HorizontalSpacing(20);
                            grid.VerticalSpacing(15);
                            grid.Item(6).Background(Colors.White).Height(76).Row(row =>
                            {
                                //Left
                                row.AutoItem()
                                    .Height(76)
                                    .Column(columnLeft =>
                                    {
                                        columnLeft.Item().Height(19).Border(1f).Row(s =>
                                        {
                                            s.AutoItem().Padding(3).Text("Mã sản phẩm").Bold();
                                        });
                                        columnLeft.Item().Height(19).Border(1f).Row(s =>
                                        {
                                            s.AutoItem().Padding(3).Text("Mã thùng").Bold();
                                        });
                                        columnLeft.Item().Height(19).Border(1f).Row(s =>
                                        {
                                            s.AutoItem().Padding(3).Text("Lot No").Bold();
                                        });
                                        columnLeft.Item().Height(19).Border(1f).Row(s =>
                                        {
                                            s.AutoItem().Padding(3).Text("Số lượng").Bold();
                                        });
                                    });

                                // Center
                                row.RelativeItem(3)
                                    .Height(76)
                                    .Column(columnCenter =>
                                    {
                                        columnCenter.Item().Height(19).Border(1f).Row(s =>
                                        {
                                            s.AutoItem().Padding(3).Text(labelModel.ProductCode).Bold();
                                        });
                                        columnCenter.Item().Height(19).Border(1f).Row(s =>
                                        {
                                            s.AutoItem().Padding(3).Text(labelModel.CartonNo).Bold();
                                        });
                                        columnCenter.Item().Height(19).Border(1f).Row(s =>
                                        {
                                            s.AutoItem().Padding(3).Text(labelModel.LotNo).Bold();
                                        });
                                        columnCenter.Item().Height(19).Border(1f).Row(s =>
                                        {
                                            s.AutoItem().Padding(3).Text(labelModel.Quantity).Bold();
                                        });
                                    });

                                //QR - right
                                row.RelativeItem().Height(76).Width(75).Border(1f).Image(labelModel.QRCode);
                            });
                        }
                    });
                }
            });
        }

        public override DocumentSettings GetSettings()
        {
            return new DocumentSettings
            {
                ImageRasterDpi = 300,
                ImageCompressionQuality = ImageCompressionQuality.High
            };
        }

    }
}
