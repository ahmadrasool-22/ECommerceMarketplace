using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.ViewModels.AdminUser;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerceMarketplace.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class UsersController : Controller
    {
        private readonly IUserManagementService _userManagementService;

        public UsersController(IUserManagementService userManagementService)
        {
            _userManagementService = userManagementService;
        }

        // =====================================================================
        // GET /Admin/Users
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _userManagementService.GetAllUsersAsync();
            return View(users);
        }

        // =====================================================================
        // POST /Admin/Users/Activate
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(UserActivationVM model)
        {
            var (success, error) = await _userManagementService.ActivateUserAsync(model.UserId);

            if (!success)
                TempData["Error"] = error;
            else
                TempData["Success"] = "User account has been activated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // =====================================================================
        // POST /Admin/Users/Suspend
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Suspend(UserActivationVM model)
        {
            // Resolve the current admin's Identity ID from the authenticated principal.
            // Never accept this from the form input.
            var currentAdminId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            var (success, error) = await _userManagementService
                .SuspendUserAsync(model.UserId, currentAdminId);

            if (!success)
                TempData["Error"] = error;
            else
                TempData["Success"] = "User account has been suspended.";

            return RedirectToAction(nameof(Index));
        }
    }
}
