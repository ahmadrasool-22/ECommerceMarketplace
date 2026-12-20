using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceMarketplace.Controllers
{
    [Authorize(Roles = "Seller")]
    public class SellerDashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly UserManager<ApplicationUser> _userManager;

        public SellerDashboardController(
            IDashboardService dashboardService,
            UserManager<ApplicationUser> userManager)
        {
            _dashboardService = dashboardService;
            _userManager = userManager;
        }

        // =====================================================================
        // GET: /SellerDashboard
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var sellerId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(sellerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var model = await _dashboardService.GetSellerDashboardAsync(sellerId);
            return View(model);
        }
    }
}
