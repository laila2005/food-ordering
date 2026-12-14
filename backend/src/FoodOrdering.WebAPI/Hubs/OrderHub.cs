using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using FoodOrdering.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.WebAPI.Hubs
{
    [Authorize]
    public class OrderHub : Hub
    {
        private readonly ApplicationDbContext _context;

        public OrderHub(ApplicationDbContext context)
        {
            _context = context;
        }

        // Only the customer who placed the order (or an admin) may follow its updates
        public async Task JoinOrderGroup(string orderId)
        {
            if (!Guid.TryParse(orderId, out var id))
            {
                throw new HubException("Invalid order id");
            }

            var isAdmin = Context.User?.IsInRole("Admin") == true;
            var userIdStr = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var allowed = isAdmin;
            if (!allowed && Guid.TryParse(userIdStr, out var userId))
            {
                allowed = await _context.Orders.AnyAsync(o => o.Id == id && o.UserId == userId);
            }
            if (!allowed)
            {
                throw new HubException("Order not found");
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, $"Order_{id}");
        }

        public async Task LeaveOrderGroup(string orderId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Order_{orderId}");
        }

        [Authorize(Roles = "Admin")]
        public async Task JoinAdminDashboard()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "AdminGroup");
        }

        public async Task LeaveAdminDashboard()
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "AdminGroup");
        }
    }
}
