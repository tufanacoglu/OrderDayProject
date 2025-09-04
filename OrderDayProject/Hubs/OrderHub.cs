using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using OrderDayProject.Context;

namespace OrderDayProject.Hubs
{
    public class OrderHub : Hub
    {
        private readonly DemoContext _context;

        public OrderHub(DemoContext context)
        {
            _context = context;
        }
        public async Task GetOrders()
        {
            var values = await _context.Orders.ToListAsync();
            await Clients.Caller.SendAsync("ReceiveOrders", values);
        }
        public async Task GetOrderCount()
        {
            var ordercount = await _context.Orders.CountAsync();
            await Clients.All.SendAsync("ReceiveOrderCount", ordercount);
        }
    }
}
