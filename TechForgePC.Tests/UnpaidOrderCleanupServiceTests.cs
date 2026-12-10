using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using TechForgePC.Data;
using TechForgePC.Models;
using TechForgePC.Services;
using Xunit;

namespace TechForgePC.Tests
{
    public class UnpaidOrderCleanupServiceTests
    {
        [Fact]
        public async Task CleanupExpiredUnpaidOrders_CancelsAndRestoresStock()
        {
            var services = new ServiceCollection();
            services.AddDbContext<ApplicationDbContext>(opt =>
                opt.UseInMemoryDatabase("CleanupTestDb_" + Guid.NewGuid()));
            var provider = services.BuildServiceProvider();

            using (var scope = provider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var product = new Product { Id = 1, Name = "RTX 4080 Super", Brand = "NVIDIA", Description = "GPU", Price = 3890m, StockQuantity = 2 };
                db.Products.Add(product);

                var expiredOrder = new Order
                {
                    OrderNumber = "ORD-20261201-9999",
                    CustomerName = "Test",
                    CustomerEmail = "test@isimg.tn",
                    Phone = "123",
                    ShippingAddress = "Gabes",
                    City = "Gabes",
                    PostalCode = "6000",
                    IsPaid = false,
                    Status = OrderStatus.Pending,
                    CreatedAt = DateTime.UtcNow.AddHours(-25),
                    OrderItems = new List<OrderItem> { new OrderItem { ProductId = 1, Quantity = 2, UnitPrice = 3890m } }
                };
                db.Orders.Add(expiredOrder);
                await db.SaveChangesAsync();
            }

            var worker = new UnpaidOrderCleanupService(provider, NullLogger<UnpaidOrderCleanupService>.Instance);
            using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(300));
            try
            {
                await worker.StartAsync(cts.Token);
                await Task.Delay(150);
                await worker.StopAsync(CancellationToken.None);
            }
            catch (OperationCanceledException) { }

            using (var scope = provider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var order = await db.Orders.FirstAsync();
                var product = await db.Products.FirstAsync();

                Assert.Equal(OrderStatus.Cancelled, order.Status);
                Assert.Equal(4, product.StockQuantity);
            }
        }
    }
}
