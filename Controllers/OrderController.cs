using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.Models;
using ECommerceMarketplace.ViewModels.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceMarketplace.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrderController(IOrderService orderService, UserManager<ApplicationUser> userManager)
        {
            _orderService = orderService;
            _userManager = userManager;
        }

        // =====================================================================
        // GET: /Order — Customer/Seller buyer order history
        // =====================================================================
        [HttpGet]
        [Authorize(Roles = "Customer,Seller")]
        public async Task<IActionResult> Index()
        {
            var customerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(customerId)) return RedirectToAction("Login", "Account");

            var orders = await _orderService.GetCustomerOrdersAsync(customerId);
            return View(orders);
        }

        // =====================================================================
        // GET: /Order/Checkout — Show checkout form (pre-filled with profile data)
        // =====================================================================
        [HttpGet]
        [Authorize(Roles = "Customer,Seller")]
        public async Task<IActionResult> Checkout()
        {
            var customerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(customerId)) return RedirectToAction("Login", "Account");

            var model = await _orderService.PrepareCheckoutAsync(customerId);
            return View(model);
        }

        // =====================================================================
        // POST: /Order/Checkout — Process checkout and place order
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Customer,Seller")]
        public async Task<IActionResult> Checkout(CheckoutVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var customerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(customerId)) return RedirectToAction("Login", "Account");

            var (success, message, orderId) = await _orderService.PlaceOrderAsync(customerId, model);

            if (success && orderId.HasValue)
            {
                TempData["SuccessMessage"] = message;
                if (User.IsInRole("Customer") || User.IsInRole("Seller"))
                {
                    return RedirectToAction(nameof(Details), new { id = orderId.Value });
                }
                return RedirectToAction("Index", "Store");
            }

            TempData["ErrorMessage"] = message;
            return View(model);
        }

        // =====================================================================
        // GET: /Order/Details/{id} — Buyer order details (buyer-scoped)
        // =====================================================================
        [HttpGet]
        [Authorize(Roles = "Customer,Seller")]
        public async Task<IActionResult> Details(int id)
        {
            var customerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(customerId)) return RedirectToAction("Login", "Account");

            var order = await _orderService.GetCustomerOrderDetailsAsync(id, customerId);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // =====================================================================
        // POST: /Order/Cancel/{id} — Cancel pending buyer order
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Customer,Seller")]
        public async Task<IActionResult> Cancel(int id)
        {
            var customerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(customerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var (success, message) = await _orderService.CancelOrderAsync(id, customerId);
            if (success)
            {
                TempData["SuccessMessage"] = message;
            }
            else
            {
                TempData["ErrorMessage"] = message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
