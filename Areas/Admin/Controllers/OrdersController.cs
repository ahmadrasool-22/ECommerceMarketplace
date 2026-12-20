using ECommerceMarketplace.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceMarketplace.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // =====================================================================
        // GET: /Admin/Orders
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var orders = await _orderService.GetAllOrdersForAdminAsync();
            return View(orders);
        }

        // =====================================================================
        // GET: /Admin/Orders/Details/5
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetOrderDetailsForAdminAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
    }
}
