using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TechForgePC.Models;

namespace TechForgePC.Services
{
    public class PdfInvoiceService
    {
        public byte[] GenerateInvoice(Order order)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            // Generate QR Code PNG bytes
            using var qrGenerator = new QRCodeGenerator();
            using var qrData = qrGenerator.CreateQrCode($"TECHFORGE-ORDER:{order.OrderNumber}|TOTAL:{order.TotalAmount:F2}TND", QRCodeGenerator.ECCLevel.Q);
            var qrCode = new PngByteQRCode(qrData);
            byte[] qrBytes = qrCode.GetGraphic(6);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(36);
                    page.DefaultTextStyle(x => x.FontSize(10).FontColor(Colors.Grey.Darken3));

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("TECHFORGE PC").FontSize(22).Bold().FontColor(Colors.Indigo.Darken2);
                            col.Item().Text("ISIMG 2 FIGL — PC Hardware & Custom Builds").FontSize(10).FontColor(Colors.Grey.Medium);
                            col.Item().Text("Gabes, Tunisia | support@techforge.tn").FontSize(9).FontColor(Colors.Grey.Medium);
                        });

                        row.ConstantItem(90).Image(qrBytes);
                    });

                    page.Content().PaddingVertical(20).Column(col =>
                    {
                        col.Spacing(12);

                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("INVOICE / RECEIPT").FontSize(14).Bold();
                                c.Item().Text($"Order Number: {order.OrderNumber}").Bold();
                                c.Item().Text($"Date: {order.CreatedAt:yyyy-MM-dd HH:mm} UTC");
                                c.Item().Text($"Status: {order.Status}");
                            });
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("BILL TO / SHIP TO").FontSize(11).Bold();
                                c.Item().Text(order.CustomerName);
                                c.Item().Text(order.CustomerEmail);
                                c.Item().Text($"{order.ShippingAddress}, {order.City} {order.PostalCode}");
                                c.Item().Text($"Phone: {order.Phone}");
                            });
                        });

                        col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(4);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Indigo.Lighten5).Padding(6).Text("Component").Bold();
                                header.Cell().Background(Colors.Indigo.Lighten5).Padding(6).AlignCenter().Text("Qty").Bold();
                                header.Cell().Background(Colors.Indigo.Lighten5).Padding(6).AlignRight().Text("Unit Price").Bold();
                                header.Cell().Background(Colors.Indigo.Lighten5).Padding(6).AlignRight().Text("Subtotal").Bold();
                            });

                            foreach (var item in order.OrderItems)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(6).Text(item.Product?.Name ?? $"Product #{item.ProductId}");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(6).AlignCenter().Text(item.Quantity.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(6).AlignRight().Text($"{item.UnitPrice:N2} TND");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(6).AlignRight().Text($"{(item.UnitPrice * item.Quantity):N2} TND");
                            }
                        });

                        col.Item().AlignRight().Column(totals =>
                        {
                            if (order.IncludeAssembly)
                                totals.Item().Text($"PC Assembly & Stress-Test: +{order.AssemblyFee:N2} TND");
                            if (order.DiscountAmount > 0)
                                totals.Item().Text($"Promo ({order.PromoCodeUsed}): -{order.DiscountAmount:N2} TND").FontColor(Colors.Green.Darken2);
                            totals.Item().PaddingTop(4).Text($"TOTAL: {order.TotalAmount:N2} TND").FontSize(14).Bold().FontColor(Colors.Indigo.Darken2);
                        });
                    });

                    page.Footer().AlignCenter().Text("Thank you for building with TechForge PC! Scan QR code to verify order.").FontSize(9).FontColor(Colors.Grey.Medium);
                });
            });

            return document.GeneratePdf();
        }
    }
}
