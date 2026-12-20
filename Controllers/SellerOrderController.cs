using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.Models;
using ECommerceMarketplace.ViewModels.SellerOrder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceMarketplace.Controllers
{
    [Authorize(Roles = "Seller")]
    public class SellerOrderController : Controller
    {
        private readonly ISellerOrderService _sellerOrderService;
        private readonly UserManager<ApplicationUser> _userManager;

        public SellerOrderController(
            ISellerOrderService sellerOrderService,
            UserManager<ApplicationUser> userManager)
        {
            _sellerOrderService = sellerOrderService;
            _userManager = userManager;
        }

        // =====================================================================
        // GET: /SellerOrder
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var sellerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(sellerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var orders = await _sellerOrderService.GetSellerOrdersAsync(sellerId);
            return View(orders);
        }

        // =====================================================================
        // GET: /SellerOrder/Details/{id}
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var sellerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(sellerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var order = await _sellerOrderService.GetSellerOrderDetailsAsync(id, sellerId);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // =====================================================================
        // POST: /SellerOrder/UpdateStatus
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(SellerOrderStatusUpdateVM model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid status update request.";
                return RedirectToAction(nameof(Details), new { id = model.OrderId });
            }

            var sellerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(sellerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var (success, message) = await _sellerOrderService.UpdateOrderStatusAsync(sellerId, model);
            if (success)
            {
                TempData["SuccessMessage"] = message;
            }
            else
            {
                TempData["ErrorMessage"] = message;
            }

            return RedirectToAction(nameof(Details), new { id = model.OrderId });
        }
    }
}
