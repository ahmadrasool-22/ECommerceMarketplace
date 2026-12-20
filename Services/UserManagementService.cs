using ECommerceMarketplace.Interfaces.Repositories;
using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.ViewModels.AdminUser;

namespace ECommerceMarketplace.Services
{
    public class UserManagementService : IUserManagementService
    {
        private readonly IUserManagementRepository _repo;

        public UserManagementService(IUserManagementRepository repo)
        {
            _repo = repo;
        }

        // -----------------------------------------------------------------------
        // GetAllUsersAsync
        // -----------------------------------------------------------------------
        public async Task<List<AdminUserListItemVM>> GetAllUsersAsync()
        {
            return await _repo.GetAllUsersWithRolesAsync();
        }

        // -----------------------------------------------------------------------
        // ActivateUserAsync
        // -----------------------------------------------------------------------
        public async Task<(bool Success, string? Error)> ActivateUserAsync(string targetUserId)
        {
            if (string.IsNullOrWhiteSpace(targetUserId))
                return (false, "Invalid user ID.");

            var updated = await _repo.SetUserActiveAsync(targetUserId, isActive: true);
            if (!updated)
                return (false, "User not found.");

            return (true, null);
        }

        // -----------------------------------------------------------------------
        // SuspendUserAsync
        // -----------------------------------------------------------------------
        public async Task<(bool Success, string? Error)> SuspendUserAsync(
            string targetUserId, string currentAdminId)
        {
            if (string.IsNullOrWhiteSpace(targetUserId))
                return (false, "Invalid user ID.");

            // Rule 1: An admin cannot suspend their own account
            if (targetUserId == currentAdminId)
                return (false, "You cannot suspend your own administrator account.");

            // Rule 2: Cannot remove the last active Administrator
            bool targetIsAdmin = await _repo.IsAdministratorAsync(targetUserId);
            if (targetIsAdmin)
            {
                int activeAdminCount = await _repo.CountActiveAdministratorsAsync();
                if (activeAdminCount <= 1)
                    return (false,
                        "Cannot suspend this account. There must always be at least one active Administrator.");
            }

            var updated = await _repo.SetUserActiveAsync(targetUserId, isActive: false);
            if (!updated)
                return (false, "User not found.");

            return (true, null);
        }
    }
}
