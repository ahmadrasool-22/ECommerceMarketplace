using ECommerceMarketplace.Interfaces.Repositories;
using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.Models;
using ECommerceMarketplace.ViewModels.Wishlist;

namespace ECommerceMarketplace.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly IWishlistRepository _wishlistRepository;
        private readonly IProductRepository _productRepository;

        public WishlistService(IWishlistRepository wishlistRepository, IProductRepository productRepository)
        {
            _wishlistRepository = wishlistRepository;
            _productRepository = productRepository;
        }

        public async Task<WishlistVM> GetWishlistAsync(string customerId)
        {
            var items = await _wishlistRepository.GetByCustomerIdAsync(customerId);

            var itemsVM = items.Select(w => new WishlistItemVM
            {
                WishlistItemId = w.Id,
                ProductId = w.ProductId,
                ProductName = w.Product?.Name ?? "Unavailable Product",
                ProductImageUrl = w.Product?.ImageUrl,
                CategoryName = w.Product?.Category?.Name ?? "Uncategorized",
                Price = w.Product?.Price ?? 0m,
                AvailableQuantity = w.Product?.AvailableQuantity ?? 0,
                DateAdded = w.DateAdded,
                IsDeleted = w.Product == null || w.Product.IsDeleted,
                IsCategoryActive = w.Product?.Category?.IsActive ?? false
            }).ToList();

            return new WishlistVM
            {
                Items = itemsVM
            };
        }

        public async Task<(bool Success, string Message)> AddToWishlistAsync(string userId, int productId)
        {
            // 1. Verify product exists, is not deleted, and category is active
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null || product.IsDeleted || product.Category == null || !product.Category.IsActive)
            {
                return (false, "This product is no longer available.");
            }

            // 2. Prevent sellers from adding their own product to their wishlist
            if (product.SellerId == userId)
            {
                return (false, "You cannot add your own product to your wishlist.");
            }

            // 3. Check for duplicate wishlist entry
            var existingItem = await _wishlistRepository.GetItemAsync(userId, productId);
            if (existingItem != null)
            {
                return (false, $"'{product.Name}' is already in your wishlist.");
            }

            // 4. Create and save new wishlist item
            var newItem = new WishlistItem
            {
                CustomerId = userId,
                ProductId = productId,
                DateAdded = DateTime.UtcNow
            };

            await _wishlistRepository.AddAsync(newItem);
            return (true, $"Added '{product.Name}' to your wishlist.");
        }

        public async Task<(bool Success, string Message)> RemoveFromWishlistAsync(string customerId, int wishlistItemId)
        {
            var item = await _wishlistRepository.GetByIdAsync(wishlistItemId, customerId);
            if (item == null)
            {
                return (false, "Wishlist item not found.");
            }

            var productName = item.Product?.Name ?? "Item";
            await _wishlistRepository.DeleteAsync(item);
            return (true, $"Removed '{productName}' from your wishlist.");
        }

        public async Task<(bool Success, string Message)> RemoveByProductAsync(string customerId, int productId)
        {
            var item = await _wishlistRepository.GetItemAsync(customerId, productId);
            if (item == null)
            {
                return (false, "Item not found in your wishlist.");
            }

            var productName = item.Product?.Name ?? "Item";
            await _wishlistRepository.DeleteAsync(item);
            return (true, $"Removed '{productName}' from your wishlist.");
        }

        public async Task<bool> IsInWishlistAsync(string customerId, int productId)
        {
            var item = await _wishlistRepository.GetItemAsync(customerId, productId);
            return item != null;
        }
    }
}
