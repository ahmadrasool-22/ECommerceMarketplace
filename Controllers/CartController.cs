using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.Models;
using ECommerceMarketplace.ViewModels.Cart;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceMarketplace.Controllers
{
    [Authorize(Roles = "Customer,Seller")]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(ICartService cartService, UserManager<ApplicationUser> userManager)
        {
            _cartService = cartService;
            _userManager = userManager;
        }

        // =====================================================================
        // GET: /Cart
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var customerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(customerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var cart = await _cartService.GetCartAsync(customerId);
            return View(cart);
        }

        // =====================================================================
        // POST: /Cart/Add
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(AddToCartVM model, string? returnUrl = null)
        {
            var targetReturnUrl = !string.IsNullOrEmpty(model.ReturnUrl) ? model.ReturnUrl : returnUrl;

            if (!ModelState.IsValid)
            {
                if (IsAjaxRequest())
                {
                    return Json(new { success = false, message = "Invalid quantity or product." });
                }
                TempData["ErrorMessage"] = "Invalid quantity or product.";
                if (!string.IsNullOrEmpty(targetReturnUrl) && Url.IsLocalUrl(targetReturnUrl))
                {
                    return Redirect(targetReturnUrl);
                }
                return RedirectToAction("Index", "Store");
            }

            var customerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(customerId))
            {
                if (IsAjaxRequest())
                {
                    return Json(new { success = false, message = "Please sign in to add items to your cart.", redirectUrl = Url.Action("Login", "Account") });
                }
                return RedirectToAction("Login", "Account");
            }

            var (success, message) = await _cartService.AddToCartAsync(customerId, model.ProductId, model.Quantity);

            if (IsAjaxRequest())
            {
                var cart = await _cartService.GetCartAsync(customerId);
                return Json(new
                {
                    success,
                    message,
                    cartCount = cart.TotalItemCount,
                    actionUrl = Url.Action("Index", "Cart"),
                    actionText = "View Cart"
                });
            }

            if (success)
            {
                TempData["SuccessMessage"] = message;
                TempData["ToastActionUrl"] = Url.Action("Index", "Cart");
                TempData["ToastActionText"] = "View Cart";
            }
            else
            {
                TempData["ErrorMessage"] = message;
            }

            if (!string.IsNullOrEmpty(targetReturnUrl) && Url.IsLocalUrl(targetReturnUrl))
            {
                return Redirect(targetReturnUrl);
            }

            return RedirectToAction("Index", "Store");
        }

        private bool IsAjaxRequest()
        {
            return Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                   Request.Headers.Accept.ToString().Contains("application/json");
        }

        // =====================================================================
        // POST: /Cart/Increase
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Increase(int cartItemId)
        {
            var customerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(customerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var (success, message) = await _cartService.IncreaseQuantityAsync(customerId, cartItemId);
            if (success)
            {
                TempData["SuccessMessage"] = message;
            }
            else
            {
                TempData["ErrorMessage"] = message;
            }

            return RedirectToAction(nameof(Index));
        }

        // =====================================================================
        // POST: /Cart/Decrease
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Decrease(int cartItemId)
        {
            var customerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(customerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var (success, message) = await _cartService.DecreaseQuantityAsync(customerId, cartItemId);
            if (success)
            {
                TempData["SuccessMessage"] = message;
            }
            else
            {
                TempData["ErrorMessage"] = message;
            }

            return RedirectToAction(nameof(Index));
        }

        // =====================================================================
        // POST: /Cart/Remove
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int cartItemId)
        {
            var customerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(customerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var (success, message) = await _cartService.RemoveFromCartAsync(customerId, cartItemId);
            if (success)
            {
                TempData["SuccessMessage"] = message;
            }
            else
            {
                TempData["ErrorMessage"] = message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
