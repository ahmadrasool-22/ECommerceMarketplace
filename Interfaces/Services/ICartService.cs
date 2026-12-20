using ECommerceMarketplace.ViewModels.Cart;

namespace ECommerceMarketplace.Interfaces.Services
{
    public interface ICartService
    {
        Task<CartVM> GetCartAsync(string customerId);
        Task<(bool Success, string Message)> AddToCartAsync(string customerId, int productId, int quantity);
        Task<(bool Success, string Message)> IncreaseQuantityAsync(string customerId, int cartItemId);
        Task<(bool Success, string Message)> DecreaseQuantityAsync(string customerId, int cartItemId);
        Task<(bool Success, string Message)> RemoveFromCartAsync(string customerId, int cartItemId);
    }
}
