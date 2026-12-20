namespace ECommerceMarketplace.Interfaces.Repositories
{
    public interface IDashboardRepository
    {
        // Admin Dashboard Aggregations
        Task<int> GetTotalCustomersCountAsync();
        Task<int> GetTotalSellersCountAsync();
        Task<int> GetTotalProductsCountAsync();
        Task<int> GetTotalOrdersCountAsync();
        Task<int> GetPendingOrdersCountAsync();

        // Seller Dashboard Aggregations
        Task<int> GetSellerProductsCountAsync(string sellerId);
        Task<int> GetSellerOrdersCountAsync(string sellerId);
        Task<decimal> GetSellerSalesTotalAsync(string sellerId);
    }
}
