using ECommerceMarketplace.Models;

namespace ECommerceMarketplace.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        Task<Order> CreateOrderAsync(Order order);
        Task<List<Order>> GetCustomerOrdersAsync(string customerId);
        Task<Order?> GetCustomerOrderByIdAsync(int orderId, string customerId);
        Task<Order?> GetCustomerOrderForUpdateAsync(int orderId, string customerId);
        Task SaveChangesAsync();

        // Admin methods
        Task<List<Order>> GetAllForAdminAsync();
        Task<Order?> GetByIdForAdminAsync(int id);
    }
}
