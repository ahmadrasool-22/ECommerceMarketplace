using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.Models;
using ECommerceMarketplace.ViewModels.SellerRequest;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceMarketplace.Controllers
{
    [Authorize(Roles = "Customer")]
    public class SellerRequestController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ISellerRequestService _sellerRequestService;

        public SellerRequestController(
            UserManager<ApplicationUser> userManager,
            ISellerRequestService sellerRequestService)
        {
            _userManager = userManager;
            _sellerRequestService = sellerRequestService;
        }

        // =====================================================================
        // GET: /SellerRequest/RequestSeller
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> RequestSeller()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            // If user already has a pending or approved request, redirect to MyRequest
            if (await _sellerRequestService.HasPendingRequestAsync(userId))
            {
                TempData["InfoMessage"] = "You already have a pending seller application under review.";
                return RedirectToAction(nameof(MyRequest));
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user != null && await _userManager.IsInRoleAsync(user, "Seller"))
            {
                TempData["InfoMessage"] = "You are already an approved seller.";
                return RedirectToAction(nameof(MyRequest));
            }

            return View();
        }

        // =====================================================================
        // POST: /SellerRequest/RequestSeller
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestSeller(SellerRequestCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var (success, message) = await _sellerRequestService.CreateRequestAsync(userId, model);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, message);
                return View(model);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(MyRequest));
        }

        // =====================================================================
        // GET: /SellerRequest/MyRequest
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> MyRequest()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var request = await _sellerRequestService.GetUserRequestAsync(userId);
            return View(request);
        }
    }
}
