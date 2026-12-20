using ECommerceMarketplace.ViewModels.AdminUser;

namespace ECommerceMarketplace.Interfaces.Repositories
{
    public interface IUserManagementRepository
    {
        /// <summary>Returns all application users with their roles.</summary>
        Task<List<AdminUserListItemVM>> GetAllUsersWithRolesAsync();

        /// <summary>Activates a user (IsActive = true). Returns false if user not found.</summary>
        Task<bool> SetUserActiveAsync(string userId, bool isActive);

        /// <summary>Returns the number of currently active Administrators.</summary>
        Task<int> CountActiveAdministratorsAsync();

        /// <summary>Returns true if the given user has the Administrator role.</summary>
        Task<bool> IsAdministratorAsync(string userId);
    }
}
