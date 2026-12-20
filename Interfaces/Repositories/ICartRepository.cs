using ECommerceMarketplace.Models;

namespace ECommerceMarketplace.Interfaces.Repositories
{
    public interface ICartRepository
    {
        Task<List<CartItem>> GetByCustomerIdAsync(string customerId);
        Task<CartItem?> GetItemAsync(string customerId, int productId);
        Task<CartItem?> GetByIdAsync(int cartItemId, string customerId);
        Task AddAsync(CartItem item);
        Task UpdateAsync(CartItem item);
        Task DeleteAsync(CartItem item);
        Task ClearCartAsync(string customerId);
    }
}
