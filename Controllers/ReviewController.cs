using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.Models;
using ECommerceMarketplace.ViewModels.Review;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceMarketplace.Controllers
{
    [Authorize(Roles = "Customer,Seller")]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewController(IReviewService reviewService, UserManager<ApplicationUser> userManager)
        {
            _reviewService = reviewService;
            _userManager = userManager;
        }

        // =====================================================================
        // POST: /Review/Create
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateReviewVM model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Rating must be between 1 and 5 stars and comment must be valid.";
                return RedirectToAction("Details", "Store", new { id = model.ProductId });
            }

            var customerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(customerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var (success, message) = await _reviewService.CreateReviewAsync(customerId, model);
            if (success)
            {
                TempData["SuccessMessage"] = message;
            }
            else
            {
                TempData["ErrorMessage"] = message;
            }

            return RedirectToAction("Details", "Store", new { id = model.ProductId });
        }
    }
}
