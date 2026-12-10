using Microsoft.EntityFrameworkCore;
using TechForgePC.Data;
using TechForgePC.Models;

namespace TechForgePC.Services
{
    public class UnpaidOrderCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<UnpaidOrderCleanupService> _logger;

        public UnpaidOrderCleanupService(IServiceProvider serviceProvider, ILogger<UnpaidOrderCleanupService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                    var cutoff = DateTime.UtcNow.AddHours(-24);
                    var expiredOrders = await db.Orders
                        .Include(o => o.OrderItems)
                        .Where(o => !o.IsPaid && o.Status == OrderStatus.Pending && o.CreatedAt < cutoff)
                        .ToListAsync(stoppingToken);

                    if (expiredOrders.Any())
                    {
                        foreach (var order in expiredOrders)
                        {
                            order.Status = OrderStatus.Cancelled;
                            foreach (var item in order.OrderItems)
                            {
                                var product = await db.Products.FindAsync(new object[] { item.ProductId }, stoppingToken);
                                if (product != null)
                                {
                                    product.StockQuantity += item.Quantity;
                                }
                            }
                        }
                        await db.SaveChangesAsync(stoppingToken);
                        _logger.LogInformation("Cancelled {Count} unpaid orders older than 24 hours and restored stock.", expiredOrders.Count);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in UnpaidOrderCleanupService");
                }

                await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
            }
        }
    }
}
