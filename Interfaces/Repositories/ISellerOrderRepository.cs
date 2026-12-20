using ECommerceMarketplace.Models;

namespace ECommerceMarketplace.Interfaces.Repositories
{
    public interface ISellerOrderRepository
    {
        Task<List<Order>> GetOrdersBySellerAsync(string sellerId);
        Task<Order?> GetOrderDetailsForSellerAsync(int orderId, string sellerId);
        Task<Order?> GetOrderForUpdateAsync(int orderId, string sellerId);
        Task UpdateOrderStatusAsync(Order order);
    }
}
