using ECommerceMarketplace.ViewModels.Wishlist;

namespace ECommerceMarketplace.Interfaces.Services
{
    public interface IWishlistService
    {
        Task<WishlistVM> GetWishlistAsync(string customerId);
        Task<(bool Success, string Message)> AddToWishlistAsync(string customerId, int productId);
        Task<(bool Success, string Message)> RemoveFromWishlistAsync(string customerId, int wishlistItemId);
        Task<(bool Success, string Message)> RemoveByProductAsync(string customerId, int productId);
        Task<bool> IsInWishlistAsync(string customerId, int productId);
    }
}
