using ECommerceMarketplace.Models;
using Microsoft.AspNetCore.Identity;

namespace ECommerceMarketplace.Data
{
    public static class DbInitializer
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. Seed Roles
            string[] roleNames = { "Administrator", "Seller", "Customer" };

            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. Seed Default Administrator from Configuration
            var adminEmail = configuration["AdminSeed:Email"] ?? "admin@example.com";
            var adminPassword = configuration["AdminSeed:Password"] ?? "ChangeThisPassword123!";

            var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
            if (existingAdmin == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Administrator",
                    EmailConfirmed = true,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var createResult = await userManager.CreateAsync(adminUser, adminPassword);
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Administrator");
                }
            }
            else
            {
                // Ensure existing admin has Administrator role
                if (!await userManager.IsInRoleAsync(existingAdmin, "Administrator"))
                {
                    await userManager.AddToRoleAsync(existingAdmin, "Administrator");
                }
            }
        }
    }
}
