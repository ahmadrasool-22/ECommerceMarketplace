using ECommerceMarketplace.Data;
using ECommerceMarketplace.Interfaces.Repositories;
using ECommerceMarketplace.Models;
using ECommerceMarketplace.ViewModels.AdminUser;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerceMarketplace.Repositories
{
    public class UserManagementRepository : IUserManagementRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;

        public UserManagementRepository(
            UserManager<ApplicationUser> userManager,
            AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // -----------------------------------------------------------------------
        // GetAllUsersWithRolesAsync
        // -----------------------------------------------------------------------
        public async Task<List<AdminUserListItemVM>> GetAllUsersWithRolesAsync()
        {
            // Load all users ordered by creation date descending
            var users = await _context.Users
                .AsNoTracking()
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            var result = new List<AdminUserListItemVM>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                result.Add(new AdminUserListItemVM
                {
                    UserId      = user.Id,
                    FullName    = user.FullName,
                    Email       = user.Email ?? string.Empty,
                    PhoneNumber = user.PhoneNumber,
                    City        = user.City,
                    CreatedAt   = user.CreatedAt,
                    IsActive    = user.IsActive,
                    Roles       = roles.OrderBy(r => r).ToList()
                });
            }

            return result;
        }

        // -----------------------------------------------------------------------
        // SetUserActiveAsync
        // -----------------------------------------------------------------------
        public async Task<bool> SetUserActiveAsync(string userId, bool isActive)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            user.IsActive = isActive;
            if (!isActive)
            {
                await _userManager.UpdateSecurityStampAsync(user);
            }
            await _context.SaveChangesAsync();
            return true;
        }

        // -----------------------------------------------------------------------
        // CountActiveAdministratorsAsync
        // -----------------------------------------------------------------------
        public async Task<int> CountActiveAdministratorsAsync()
        {
            // Resolve the Administrator role ID
            var adminRole = await _context.Roles
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Name == "Administrator");

            if (adminRole == null) return 0;

            // Count users that: (1) have the Administrator role AND (2) are active
            var count = await _context.UserRoles
                .AsNoTracking()
                .Where(ur => ur.RoleId == adminRole.Id)
                .Join(_context.Users,
                      ur => ur.UserId,
                      u  => u.Id,
                      (ur, u) => u)
                .CountAsync(u => u.IsActive);

            return count;
        }

        // -----------------------------------------------------------------------
        // IsAdministratorAsync
        // -----------------------------------------------------------------------
        public async Task<bool> IsAdministratorAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            return await _userManager.IsInRoleAsync(user, "Administrator");
        }
    }
}
