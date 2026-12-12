using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;

namespace TechForgePC.Hubs
{
    public class StoreHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{userId}");
            }

            if (Context.User?.IsInRole("Admin") == true)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
            }

            await base.OnConnectedAsync();
        }

        public async Task JoinOrderGroup(string orderNumber)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"order-{orderNumber}");
        }
    }
}