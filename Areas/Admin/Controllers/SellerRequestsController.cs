using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.ViewModels.SellerRequest;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceMarketplace.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class SellerRequestsController : Controller
    {
        private readonly ISellerRequestService _sellerRequestService;

        public SellerRequestsController(ISellerRequestService sellerRequestService)
        {
            _sellerRequestService = sellerRequestService;
        }

        // =====================================================================
        // GET: /Admin/SellerRequests
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var requests = await _sellerRequestService.GetAllRequestsAsync();
            return View(requests);
        }

        // =====================================================================
        // POST: /Admin/SellerRequests/Approve/5
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var (success, message) = await _sellerRequestService.ApproveRequestAsync(id);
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
        // POST: /Admin/SellerRequests/Reject
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(SellerRequestRejectVM model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Rejection feedback is required.";
                return RedirectToAction(nameof(Index));
            }

            var (success, message) = await _sellerRequestService.RejectRequestAsync(model.RequestId, model.AdminFeedback);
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
