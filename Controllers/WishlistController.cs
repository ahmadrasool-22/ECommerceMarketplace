using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceMarketplace.Controllers
{
    [Authorize(Roles = "Customer,Seller")]
    public class WishlistController : Controller
    {
        private readonly IWishlistService _wishlistService;
        private readonly ICartService _cartService;
        private readonly UserManager<ApplicationUser> _userManager;

        public WishlistController(
            IWishlistService wishlistService,
            ICartService cartService,
            UserManager<ApplicationUser> userManager)
        {
            _wishlistService = wishlistService;
            _cartService = cartService;
            _userManager = userManager;
        }

        // =====================================================================
        // GET: /Wishlist
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var customerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(customerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var wishlist = await _wishlistService.GetWishlistAsync(customerId);
            return View(wishlist);
        }

        // =====================================================================
        // POST: /Wishlist/Add
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, string? returnUrl)
        {
            var customerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(customerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var (success, message) = await _wishlistService.AddToWishlistAsync(customerId, productId);
            if (success)
            {
                TempData["SuccessMessage"] = message;
            }
            else
            {
                TempData["ErrorMessage"] = message;
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        // =====================================================================
        // POST: /Wishlist/Remove
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int wishlistItemId)
        {
            var customerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(customerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var (success, message) = await _wishlistService.RemoveFromWishlistAsync(customerId, wishlistItemId);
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
        // POST: /Wishlist/AddToCart (Reuses ICartService)
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId)
        {
            var customerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(customerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var (success, message) = await _cartService.AddToCartAsync(customerId, productId, 1);
            if (success)
            {
                TempData["SuccessMessage"] = message;
                return RedirectToAction("Index", "Cart");
            }
            else
            {
                TempData["ErrorMessage"] = message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
