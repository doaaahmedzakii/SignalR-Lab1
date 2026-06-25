using Lab_1.Data;
using Lab_1.Hubs;
using Lab_1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Lab_1.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<OrderHub> _hub;

        public OrdersController(
            ApplicationDbContext context,
            IHubContext<OrderHub> hub)
        {
            _context = context;
            _hub = hub;
        }

        public IActionResult Index()
        {
            var orders = _context.Orders.ToList();
            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Order order)
        {
            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            await _hub.Clients.All.SendAsync(
                "ReceiveOrder",
                order.Id,
                order.Name,
                order.ItemName,
                order.Count);

            return Ok();
        }
        public IActionResult Create()
        {
            return View();
        }

    }
}
