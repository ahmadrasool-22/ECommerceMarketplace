using ECommerceMarketplace.Interfaces.Repositories;
using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.Models;
using ECommerceMarketplace.Models.Enums;
using ECommerceMarketplace.ViewModels.SellerRequest;
using Microsoft.AspNetCore.Identity;

namespace ECommerceMarketplace.Services
{
    public class SellerRequestService : ISellerRequestService
    {
        private readonly ISellerRequestRepository _repository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public SellerRequestService(
            ISellerRequestRepository repository,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _repository = repository;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<bool> HasPendingRequestAsync(string userId)
        {
            var pending = await _repository.GetPendingByUserIdAsync(userId);
            return pending != null;
        }

        public async Task<SellerRequest?> GetUserRequestAsync(string userId)
        {
            return await _repository.GetByUserIdAsync(userId);
        }

        public async Task<List<SellerRequest>> GetAllRequestsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<(bool Success, string Message)> CreateRequestAsync(string userId, SellerRequestCreateVM model)
        {
            // 1. Verify user exists
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return (false, "User not found.");
            }

            // 2. Check if user is already a Seller
            if (await _userManager.IsInRoleAsync(user, "Seller"))
            {
                return (false, "You are already an approved seller.");
            }

            // 3. Check for existing pending request
            if (await HasPendingRequestAsync(userId))
            {
                return (false, "You already have a pending seller request under review.");
            }

            // 4. Create new SellerRequest entity
            var request = new SellerRequest
            {
                UserId = userId,
                StoreName = model.StoreName.Trim(),
                StoreDescription = model.StoreDescription.Trim(),
                Reason = model.Reason.Trim(),
                Status = SellerRequestStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(request);
            return (true, "Your request to become a seller has been submitted successfully.");
        }

        public async Task<(bool Success, string Message)> ApproveRequestAsync(int requestId)
        {
            // 1. Verify the request exists
            var request = await _repository.GetByIdAsync(requestId);
            if (request == null)
            {
                return (false, "Seller request not found.");
            }

            // 2. Verify current status is Pending
            if (request.Status != SellerRequestStatus.Pending)
            {
                return (false, $"Cannot approve this request because its status is already {request.Status}.");
            }

            // 3. Verify associated user exists
            var user = await _userManager.FindByIdAsync(request.UserId);
            if (user == null)
            {
                return (false, "The user associated with this request was not found.");
            }

            // 4. Ensure 'Seller' role exists
            if (!await _roleManager.RoleExistsAsync("Seller"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Seller"));
            }

            // 5. Assign Seller role if not already assigned
            if (!await _userManager.IsInRoleAsync(user, "Seller"))
            {
                var roleResult = await _userManager.AddToRoleAsync(user, "Seller");
                if (!roleResult.Succeeded)
                {
                    return (false, "Failed to assign Seller role to the user.");
                }
            }

            // 6. Update request entity
            request.Status = SellerRequestStatus.Approved;
            request.ProcessedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(request);
            return (true, $"Seller request for '{request.StoreName}' has been approved.");
        }

        public async Task<(bool Success, string Message)> RejectRequestAsync(int requestId, string? feedback)
        {
            // 1. Verify the request exists
            var request = await _repository.GetByIdAsync(requestId);
            if (request == null)
            {
                return (false, "Seller request not found.");
            }

            // 2. Verify current status is Pending
            if (request.Status != SellerRequestStatus.Pending)
            {
                return (false, $"Cannot reject this request because its status is already {request.Status}.");
            }

            // 3. Update request entity
            request.Status = SellerRequestStatus.Rejected;
            request.AdminFeedback = string.IsNullOrWhiteSpace(feedback) ? "Request rejected by administrator." : feedback.Trim();
            request.ProcessedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(request);
            return (true, $"Seller request for '{request.StoreName}' has been rejected.");
        }
    }
}
