using System.Text;
using TechForgePC.Models;
using TechForgePC.Services;
using Xunit;

namespace TechForgePC.Tests
{
    public class PdfInvoiceServiceTests
    {
        [Fact]
        public void GenerateInvoice_ValidOrder_ReturnsValidPdfBytes()
        {
            var service = new PdfInvoiceService();
            var order = new Order
            {
                OrderNumber = "ORD-20261210-1234",
                CustomerName = "Yassine FIGL2",
                CustomerEmail = "student@isimg.tn",
                Phone = "+216 55 123 456",
                ShippingAddress = "Campus Universitaire ISIMG",
                City = "Gabes",
                PostalCode = "6002",
                IncludeAssembly = true,
                AssemblyFee = 50m,
                TotalAmount = 1549m,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem
                    {
                        ProductId = 1,
                        Quantity = 1,
                        UnitPrice = 1499m,
                        Product = new Product { Name = "AMD Ryzen 7 7800X3D" }
                    }
                }
            };

            byte[] pdfBytes = service.GenerateInvoice(order);

            Assert.NotNull(pdfBytes);
            Assert.True(pdfBytes.Length > 100);
            string header = Encoding.ASCII.GetString(pdfBytes.Take(5).ToArray());
            Assert.Equal("%PDF-", header);
        }
    }
}
