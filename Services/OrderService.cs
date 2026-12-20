using ECommerceMarketplace.Data;
using ECommerceMarketplace.Interfaces.Repositories;
using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.Models;
using ECommerceMarketplace.Models.Enums;
using ECommerceMarketplace.ViewModels.AdminOrder;
using ECommerceMarketplace.ViewModels.Order;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerceMarketplace.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;

        public OrderService(
            IOrderRepository orderRepository,
            ICartRepository cartRepository,
            IProductRepository productRepository,
            UserManager<ApplicationUser> userManager,
            AppDbContext context)
        {
            _orderRepository = orderRepository;
            _cartRepository = cartRepository;
            _productRepository = productRepository;
            _userManager = userManager;
            _context = context;
        }

        // =====================================================================
        // Prepare checkout form with pre-filled address from user profile
        // =====================================================================
        public async Task<CheckoutVM> PrepareCheckoutAsync(string customerId)
        {
            var user = await _userManager.FindByIdAsync(customerId);
            return new CheckoutVM
            {
                ShippingAddress = user?.Address ?? string.Empty,
                City = user?.City ?? string.Empty,
                PostalCode = user?.PostalCode ?? string.Empty,
                PhoneNumber = user?.PhoneNumber ?? string.Empty
            };
        }

        // =====================================================================
        // Place Order: validate → create order → deduct stock → clear cart (atomic)
        // =====================================================================
        public async Task<(bool Success, string Message, int? OrderId)> PlaceOrderAsync(string customerId, CheckoutVM model)
        {
            // 1. Load customer's cart items with product data
            var cartItems = await _cartRepository.GetByCustomerIdAsync(customerId);

            if (!cartItems.Any())
            {
                return (false, "Your cart is empty. Please add items before checking out.", null);
            }

            // 2. Begin a database transaction — all operations must succeed together
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var orderItems = new List<OrderItem>();

                // 3. Validate every cart item against live database product data
                foreach (var cartItem in cartItems)
                {
                    // Re-load product fresh to get current stock and price (never trust cart snapshot)
                    var product = await _context.Products
                        .Include(p => p.Category)
                        .FirstOrDefaultAsync(p => p.Id == cartItem.ProductId);

                    if (product == null || product.IsDeleted)
                    {
                        return (false, $"'{cartItem.Product?.Name ?? "A product"}' is no longer available. Please remove it from your cart and try again.", null);
                    }

                    if (product.Category == null || !product.Category.IsActive)
                    {
                        return (false, $"'{product.Name}' is in an inactive category and cannot be ordered. Please remove it from your cart.", null);
                    }

                    // Prevent seller from purchasing their own product at checkout
                    if (product.SellerId == customerId)
                    {
                        return (false, $"You cannot purchase your own product ('{product.Name}'). Please remove it from your cart before checking out.", null);
                    }

                    if (product.AvailableQuantity < cartItem.Quantity)
                    {
                        return (false, $"Insufficient stock for '{product.Name}'. Requested: {cartItem.Quantity}, Available: {product.AvailableQuantity}. Please update your cart.", null);
                    }

                    // 4. Build OrderItem snapshot (lock in current price and product name)
                    orderItems.Add(new OrderItem
                    {
                        ProductId = product.Id,
                        SellerId = product.SellerId,
                        ProductName = product.Name,
                        ProductImageUrl = product.ImageUrl,
                        UnitPrice = product.Price,
                        Quantity = cartItem.Quantity,
                        SubTotal = product.Price * cartItem.Quantity
                    });

                    // 5. Deduct stock immediately (within same transaction)
                    product.AvailableQuantity -= cartItem.Quantity;
                    _context.Products.Update(product);
                }

                // 6. Calculate total from server-side OrderItem values
                var totalAmount = orderItems.Sum(oi => oi.SubTotal);

                // 7. Create the Order
                var order = new Order
                {
                    OrderNumber = GenerateOrderNumber(),
                    CustomerId = customerId,
                    OrderDate = DateTime.UtcNow,
                    TotalAmount = totalAmount,
                    OrderStatus = OrderStatus.Pending,
                    ShippingAddress = model.ShippingAddress,
                    City = model.City,
                    PostalCode = model.PostalCode,
                    PhoneNumber = model.PhoneNumber,
                    CustomerNotes = model.CustomerNotes,
                    OrderItems = orderItems
                };

                await _orderRepository.CreateOrderAsync(order);

                // 8. Clear the cart
                await _cartRepository.ClearCartAsync(customerId);

                // 9. Save everything in one SaveChanges inside the transaction
                await _orderRepository.SaveChangesAsync();

                // 10. Commit transaction
                await transaction.CommitAsync();

                return (true, $"Order #{order.OrderNumber} placed successfully!", order.Id);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Checkout failed: {ex.Message}. Please try again.", null);
            }
        }

        // =====================================================================
        // Get order history for a specific customer (newest first)
        // =====================================================================
        public async Task<List<OrderListItemVM>> GetCustomerOrdersAsync(string customerId)
        {
            var orders = await _orderRepository.GetCustomerOrdersAsync(customerId);

            return orders.Select(o => new OrderListItemVM
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                OrderStatus = o.OrderStatus,
                ItemCount = o.OrderItems.Sum(oi => oi.Quantity)
            }).ToList();
        }

        // =====================================================================
        // Get order details for a specific customer order
        // =====================================================================
        public async Task<OrderDetailsVM?> GetCustomerOrderDetailsAsync(int orderId, string customerId)
        {
            var order = await _orderRepository.GetCustomerOrderByIdAsync(orderId, customerId);
            if (order == null) return null;

            return new OrderDetailsVM
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                OrderDate = order.OrderDate,
                OrderStatus = order.OrderStatus,
                ShippingAddress = order.ShippingAddress,
                City = order.City,
                PostalCode = order.PostalCode,
                PhoneNumber = order.PhoneNumber,
                CustomerNotes = order.CustomerNotes,
                CancellationReason = order.CancellationReason,
                CancelledAt = order.CancelledAt,
                TotalAmount = order.TotalAmount,
                Items = order.OrderItems.Select(oi => new OrderItemVM
                {
                    Id = oi.Id,
                    ProductName = oi.ProductName,
                    ProductImageUrl = oi.ProductImageUrl,
                    UnitPrice = oi.UnitPrice,
                    Quantity = oi.Quantity,
                    SubTotal = oi.SubTotal
                }).ToList()
            };
        }

        // =====================================================================
        // Customer Order Cancellation: validates ownership & Pending status,
        // restores stock atomically, and marks order as Cancelled.
        // =====================================================================
        public async Task<(bool Success, string Message)> CancelOrderAsync(int orderId, string customerId)
        {
            // 1. Retrieve order scoped by customerId (prevent cross-customer IDOR)
            var order = await _orderRepository.GetCustomerOrderForUpdateAsync(orderId, customerId);
            if (order == null)
            {
                return (false, "Order not found or you are not authorized to cancel this order.");
            }

            // 2. Validate cancellable state — ONLY Pending orders can be cancelled by the customer
            if (order.OrderStatus != OrderStatus.Pending)
            {
                if (order.OrderStatus == OrderStatus.Cancelled)
                {
                    return (false, "This order has already been cancelled.");
                }
                return (false, $"Order #{order.OrderNumber} cannot be cancelled because it is already {order.OrderStatus}.");
            }

            // 3. Begin transaction to safely update order status and restore inventory
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Restore allocated stock for all products in the order
                foreach (var item in order.OrderItems)
                {
                    if (item.Product != null && !item.Product.IsDeleted)
                    {
                        item.Product.AvailableQuantity += item.Quantity;
                        _context.Products.Update(item.Product);
                    }
                }

                // Update Order status
                order.OrderStatus = OrderStatus.Cancelled;
                order.CancellationReason = "Cancelled by customer.";
                order.CancelledAt = DateTime.UtcNow;

                await _orderRepository.SaveChangesAsync();
                await transaction.CommitAsync();

                return (true, $"Order #{order.OrderNumber} has been cancelled successfully.");
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return (false, "An error occurred while cancelling your order. Please try again.");
            }
        }

        // =====================================================================
        // Admin Methods
        // =====================================================================

        public async Task<List<AdminOrderListItemVM>> GetAllOrdersForAdminAsync()
        {
            var orders = await _orderRepository.GetAllForAdminAsync();

            return orders.Select(o => new AdminOrderListItemVM
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                CustomerId = o.CustomerId,
                CustomerName = o.Customer?.FullName ?? "Unknown Customer",
                CustomerEmail = o.Customer?.Email ?? "No Email",
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                OrderStatus = o.OrderStatus,
                ItemCount = o.OrderItems.Sum(oi => oi.Quantity)
            }).ToList();
        }

        public async Task<AdminOrderDetailsVM?> GetOrderDetailsForAdminAsync(int id)
        {
            var order = await _orderRepository.GetByIdForAdminAsync(id);
            if (order == null) return null;

            return new AdminOrderDetailsVM
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                CustomerId = order.CustomerId,
                CustomerName = order.Customer?.FullName ?? "Unknown Customer",
                CustomerEmail = order.Customer?.Email ?? "No Email",
                PhoneNumber = order.PhoneNumber,
                ShippingAddress = order.ShippingAddress,
                City = order.City,
                PostalCode = order.PostalCode,
                CustomerNotes = order.CustomerNotes,
                CancellationReason = order.CancellationReason,
                CancelledAt = order.CancelledAt,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                OrderStatus = order.OrderStatus,
                Items = order.OrderItems.Select(oi => new AdminOrderItemVM
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.ProductName,
                    ProductImageUrl = oi.ProductImageUrl,
                    SellerId = oi.SellerId,
                    SellerName = oi.Seller?.FullName ?? "Unknown Seller",
                    SellerEmail = oi.Seller?.Email ?? "No Email",
                    UnitPrice = oi.UnitPrice,
                    Quantity = oi.Quantity,
                    SubTotal = oi.SubTotal
                }).ToList()
            };
        }

        // =====================================================================
        // Server-side unique order number generation
        // =====================================================================
        private static string GenerateOrderNumber()
        {
            var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
            var randomPart = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
            return $"ORD-{datePart}-{randomPart}";
        }
    }
}
