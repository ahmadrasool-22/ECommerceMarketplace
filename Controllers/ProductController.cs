using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.ViewModels.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ECommerceMarketplace.Models;

namespace ECommerceMarketplace.Controllers
{
    [Authorize(Roles = "Seller")]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProductController(IProductService productService, UserManager<ApplicationUser> userManager)
        {
            _productService = productService;
            _userManager = userManager;
        }

        // =====================================================================
        // GET: /Product
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var sellerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(sellerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var products = await _productService.GetSellerProductsAsync(sellerId);
            return View(products);
        }

        // =====================================================================
        // GET: /Product/Create
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateCategoryDropdownAsync();
            return View();
        }

        // =====================================================================
        // POST: /Product/Create
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateCategoryDropdownAsync();
                return View(model);
            }

            var sellerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(sellerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var (success, message) = await _productService.CreateAsync(sellerId, model);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, message);
                await PopulateCategoryDropdownAsync();
                return View(model);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        // =====================================================================
        // GET: /Product/Edit/5
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var sellerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(sellerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var product = await _productService.GetByIdAsync(id);
            if (product == null || product.IsDeleted)
            {
                return NotFound();
            }

            // Ownership check — seller cannot edit another seller's product
            if (product.SellerId != sellerId)
            {
                return Forbid();
            }

            var model = new ProductEditVM
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                AvailableQuantity = product.AvailableQuantity,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId
            };

            await PopulateCategoryDropdownAsync(product.CategoryId);
            return View(model);
        }

        // =====================================================================
        // POST: /Product/Edit/5
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductEditVM model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                await PopulateCategoryDropdownAsync(model.CategoryId);
                return View(model);
            }

            var sellerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(sellerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var (success, message) = await _productService.EditAsync(id, sellerId, model);
            if (!success)
            {
                // Check if it's an authorization failure vs validation failure
                if (message.Contains("not authorized"))
                {
                    return Forbid();
                }
                ModelState.AddModelError(string.Empty, message);
                await PopulateCategoryDropdownAsync(model.CategoryId);
                return View(model);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        // =====================================================================
        // POST: /Product/Delete/5
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var sellerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(sellerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var (success, message) = await _productService.DeleteAsync(id, sellerId);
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
        // Helper: Populate Category SelectList in ViewBag
        // =====================================================================
        private async Task PopulateCategoryDropdownAsync(int? selectedCategoryId = null)
        {
            var categories = await _productService.GetActiveCategoriesAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategoryId);
        }
    }
}
