using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.ViewModels.AdminProduct;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceMarketplace.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // =====================================================================
        // GET: /Admin/Products
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllProductsForAdminAsync();
            return View(products);
        }

        // =====================================================================
        // GET: /Admin/Products/Details/5
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetProductDetailsForAdminAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // =====================================================================
        // POST: /Admin/Products/Delete/5
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int? id, AdminProductActionVM? model)
        {
            var targetId = id.HasValue && id.Value > 0 ? id.Value : (model?.ProductId ?? 0);
            if (targetId <= 0)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction(nameof(Index));
            }

            var (success, message) = await _productService.AdminDeleteAsync(targetId);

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
        // POST: /Admin/Products/Restore/5
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int? id, AdminProductActionVM? model)
        {
            var targetId = id.HasValue && id.Value > 0 ? id.Value : (model?.ProductId ?? 0);
            if (targetId <= 0)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction(nameof(Index));
            }

            var (success, message) = await _productService.AdminRestoreAsync(targetId);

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
