using ECommerceMarketplace.Models;

namespace ECommerceMarketplace.Interfaces.Repositories
{
    public interface IWishlistRepository
    {
        Task<List<WishlistItem>> GetByCustomerIdAsync(string customerId);
        Task<WishlistItem?> GetItemAsync(string customerId, int productId);
        Task<WishlistItem?> GetByIdAsync(int wishlistItemId, string customerId);
        Task AddAsync(WishlistItem item);
        Task DeleteAsync(WishlistItem item);
    }
}
