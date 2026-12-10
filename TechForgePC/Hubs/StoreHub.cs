using Microsoft.AspNetCore.SignalR;

namespace TechForgePC.Hubs
{
    public class StoreHub : Hub
    {
        public async Task JoinOrderGroup(string orderNumber)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"order-{orderNumber}");
        }
    }
}
