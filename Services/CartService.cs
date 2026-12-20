using ECommerceMarketplace.Interfaces.Repositories;
using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.Models;
using ECommerceMarketplace.ViewModels.Cart;

namespace ECommerceMarketplace.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;

        public CartService(ICartRepository cartRepository, IProductRepository productRepository)
        {
            _cartRepository = cartRepository;
            _productRepository = productRepository;
        }

        public async Task<CartVM> GetCartAsync(string customerId)
        {
            var cartItems = await _cartRepository.GetByCustomerIdAsync(customerId);

            var itemsVM = cartItems.Select(c => new CartItemVM
            {
                CartItemId = c.Id,
                ProductId = c.ProductId,
                ProductName = c.Product?.Name ?? "Unavailable Product",
                ProductImageUrl = c.Product?.ImageUrl,
                CategoryName = c.Product?.Category?.Name ?? "Uncategorized",
                UnitPrice = c.Product?.Price ?? 0m,
                Quantity = c.Quantity,
                AvailableQuantity = c.Product?.AvailableQuantity ?? 0,
                IsDeleted = c.Product == null || c.Product.IsDeleted,
                IsCategoryActive = c.Product?.Category?.IsActive ?? false
            }).ToList();

            return new CartVM
            {
                Items = itemsVM
            };
        }

        public async Task<(bool Success, string Message)> AddToCartAsync(string customerId, int productId, int quantity)
        {
            if (quantity <= 0)
            {
                return (false, "Quantity must be at least 1.");
            }

            // 1. Load current product from database
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null || product.IsDeleted || product.Category?.IsActive != true)
            {
                return (false, "This product is no longer available.");
            }

            // 2. Prevent seller from purchasing their own product
            if (product.SellerId == customerId)
            {
                return (false, "You cannot purchase your own product.");
            }

            // 3. Check product stock
            if (product.AvailableQuantity <= 0)
            {
                return (false, $"'{product.Name}' is currently out of stock.");
            }

            // 4. Check existing cart item for this customer & product
            var existingItem = await _cartRepository.GetItemAsync(customerId, productId);

            if (existingItem == null)
            {
                // New cart item
                if (quantity > product.AvailableQuantity)
                {
                    return (false, $"Cannot add {quantity} units. Only {product.AvailableQuantity} available in stock.");
                }

                var newItem = new CartItem
                {
                    CustomerId = customerId,
                    ProductId = productId,
                    Quantity = quantity,
                    DateAdded = DateTime.UtcNow
                };

                await _cartRepository.AddAsync(newItem);
                return (true, $"Added {quantity} × '{product.Name}' to your cart.");
            }
            else
            {
                // Increase existing item quantity
                var newQuantity = existingItem.Quantity + quantity;
                if (newQuantity > product.AvailableQuantity)
                {
                    return (false, $"Cannot add {quantity} more units. You already have {existingItem.Quantity} in your cart, and only {product.AvailableQuantity} are available in stock.");
                }

                existingItem.Quantity = newQuantity;
                await _cartRepository.UpdateAsync(existingItem);
                return (true, $"Updated quantity to {newQuantity} for '{product.Name}'.");
            }
        }

        public async Task<(bool Success, string Message)> IncreaseQuantityAsync(string customerId, int cartItemId)
        {
            var item = await _cartRepository.GetByIdAsync(cartItemId, customerId);
            if (item == null)
            {
                return (false, "Cart item not found.");
            }

            if (item.Product == null || item.Product.IsDeleted || item.Product.Category?.IsActive != true)
            {
                return (false, "This product is no longer available.");
            }

            // Prevent seller from increasing quantity of their own product
            if (item.Product.SellerId == customerId)
            {
                return (false, "You cannot purchase your own product.");
            }

            if (item.Quantity + 1 > item.Product.AvailableQuantity)
            {
                return (false, $"Cannot increase quantity. Maximum available stock reached ({item.Product.AvailableQuantity} units).");
            }

            item.Quantity += 1;
            await _cartRepository.UpdateAsync(item);
            return (true, $"Increased quantity for '{item.Product.Name}'.");
        }

        public async Task<(bool Success, string Message)> DecreaseQuantityAsync(string customerId, int cartItemId)
        {
            var item = await _cartRepository.GetByIdAsync(cartItemId, customerId);
            if (item == null)
            {
                return (false, "Cart item not found.");
            }

            var productName = item.Product?.Name ?? "item";

            if (item.Quantity - 1 <= 0)
            {
                await _cartRepository.DeleteAsync(item);
                return (true, $"Removed '{productName}' from your cart.");
            }

            item.Quantity -= 1;
            await _cartRepository.UpdateAsync(item);
            return (true, $"Decreased quantity for '{productName}'.");
        }

        public async Task<(bool Success, string Message)> RemoveFromCartAsync(string customerId, int cartItemId)
        {
            var item = await _cartRepository.GetByIdAsync(cartItemId, customerId);
            if (item == null)
            {
                return (false, "Cart item not found.");
            }

            var productName = item.Product?.Name ?? "item";
            await _cartRepository.DeleteAsync(item);
            return (true, $"Removed '{productName}' from your cart.");
        }
    }
}
