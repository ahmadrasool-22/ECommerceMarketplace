using ECommerceMarketplace.Interfaces.Repositories;
using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.ViewModels.Dashboard;

namespace ECommerceMarketplace.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;

        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public async Task<AdminDashboardVM> GetAdminDashboardAsync()
        {
            var totalCustomers = await _dashboardRepository.GetTotalCustomersCountAsync();
            var totalSellers = await _dashboardRepository.GetTotalSellersCountAsync();
            var totalProducts = await _dashboardRepository.GetTotalProductsCountAsync();
            var totalOrders = await _dashboardRepository.GetTotalOrdersCountAsync();
            var pendingOrders = await _dashboardRepository.GetPendingOrdersCountAsync();

            return new AdminDashboardVM
            {
                TotalCustomers = totalCustomers,
                TotalSellers = totalSellers,
                TotalProducts = totalProducts,
                TotalOrders = totalOrders,
                PendingOrders = pendingOrders
            };
        }

        public async Task<SellerDashboardVM> GetSellerDashboardAsync(string sellerId)
        {
            var myProducts = await _dashboardRepository.GetSellerProductsCountAsync(sellerId);
            var myOrders = await _dashboardRepository.GetSellerOrdersCountAsync(sellerId);
            var mySales = await _dashboardRepository.GetSellerSalesTotalAsync(sellerId);

            return new SellerDashboardVM
            {
                MyProducts = myProducts,
                MyOrders = myOrders,
                MySales = mySales
            };
        }
    }
}
