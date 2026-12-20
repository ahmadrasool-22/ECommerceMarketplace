using ECommerceMarketplace.ViewModels.AdminUser;

namespace ECommerceMarketplace.Interfaces.Services
{
    public interface IUserManagementService
    {
        /// <summary>Returns all users formatted as list view models.</summary>
        Task<List<AdminUserListItemVM>> GetAllUsersAsync();

        /// <summary>
        /// Activates the specified user.
        /// Returns (true, null) on success, (false, errorMessage) on failure.
        /// </summary>
        Task<(bool Success, string? Error)> ActivateUserAsync(string targetUserId);

        /// <summary>
        /// Suspends the specified user.
        /// Enforces: cannot suspend self, cannot suspend last active administrator.
        /// Returns (true, null) on success, (false, errorMessage) on failure.
        /// </summary>
        Task<(bool Success, string? Error)> SuspendUserAsync(string targetUserId, string currentAdminId);
    }
}
