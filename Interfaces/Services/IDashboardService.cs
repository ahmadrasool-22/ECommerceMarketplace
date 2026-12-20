using ECommerceMarketplace.ViewModels.Dashboard;

namespace ECommerceMarketplace.Interfaces.Services
{
    public interface IDashboardService
    {
        Task<AdminDashboardVM> GetAdminDashboardAsync();
        Task<SellerDashboardVM> GetSellerDashboardAsync(string sellerId);
    }
}
