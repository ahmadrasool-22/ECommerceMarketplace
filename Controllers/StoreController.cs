using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceMarketplace.Controllers
{
    [Authorize(Roles = "Customer,Seller")]
    public class StoreController : Controller
    {
        private readonly IProductService _productService;
        private readonly IReviewService _reviewService;
        private readonly UserManager<ApplicationUser> _userManager;

        public StoreController(
            IProductService productService,
            IReviewService reviewService,
            UserManager<ApplicationUser> userManager)
        {
            _productService = productService;
            _reviewService = reviewService;
            _userManager = userManager;
        }

        // =====================================================================
        // GET: /Store
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Index(string? search, int? categoryId, string? sort)
        {
            var catalog = await _productService.GetCatalogAsync(search, categoryId, sort);
            var currentUserId = _userManager.GetUserId(User);
            if (!string.IsNullOrEmpty(currentUserId))
            {
                foreach (var item in catalog.Products)
                {
                    item.IsOwner = (item.SellerId == currentUserId);
                }
            }

            return View(catalog);
        }

        // =====================================================================
        // GET: /Store/Details/5
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetCatalogProductDetailsAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Load reviews and calculate average rating
            product.Reviews = await _reviewService.GetProductReviewsAsync(id);
            product.AverageRating = await _reviewService.GetAverageRatingAsync(id);

            // Check customer purchase, review status & seller ownership
            var currentUserId = _userManager.GetUserId(User);
            if (!string.IsNullOrEmpty(currentUserId))
            {
                product.IsOwner = (product.SellerId == currentUserId);
                product.HasPurchased = await _reviewService.HasCustomerPurchasedAsync(currentUserId, id);
                product.HasReviewed = await _reviewService.HasCustomerReviewedAsync(currentUserId, id);
                product.NewReview.ProductId = id;
            }

            return View(product);
        }
    }
}
