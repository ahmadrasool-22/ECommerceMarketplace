using ECommerceMarketplace.Interfaces.Repositories;
using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.Models;
using ECommerceMarketplace.Models.Enums;
using ECommerceMarketplace.ViewModels.SellerOrder;

namespace ECommerceMarketplace.Services
{
    public class SellerOrderService : ISellerOrderService
    {
        private readonly ISellerOrderRepository _sellerOrderRepository;

        public SellerOrderService(ISellerOrderRepository sellerOrderRepository)
        {
            _sellerOrderRepository = sellerOrderRepository;
        }

        public async Task<List<SellerOrderListItemVM>> GetSellerOrdersAsync(string sellerId)
        {
            var orders = await _sellerOrderRepository.GetOrdersBySellerAsync(sellerId);

            return orders.Select(o => new SellerOrderListItemVM
            {
                OrderId = o.Id,
                OrderNumber = o.OrderNumber,
                OrderDate = o.OrderDate,
                OrderStatus = o.OrderStatus,
                SellerItemCount = o.OrderItems.Sum(oi => oi.Quantity),
                SellerTotal = o.OrderItems.Sum(oi => oi.SubTotal)
            }).ToList();
        }

        public async Task<SellerOrderDetailsVM?> GetSellerOrderDetailsAsync(int orderId, string sellerId)
        {
            var order = await _sellerOrderRepository.GetOrderDetailsForSellerAsync(orderId, sellerId);
            if (order == null)
            {
                return null;
            }

            var vm = new SellerOrderDetailsVM
            {
                OrderId = order.Id,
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
                Items = order.OrderItems.Select(oi => new SellerOrderItemVM
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.ProductName,
                    ProductImageUrl = oi.ProductImageUrl,
                    UnitPrice = oi.UnitPrice,
                    Quantity = oi.Quantity,
                    SubTotal = oi.SubTotal
                }).ToList(),
                AllowedNextStatuses = GetAllowedNextStatuses(order.OrderStatus)
            };

            return vm;
        }

        public async Task<(bool Success, string Message)> UpdateOrderStatusAsync(string sellerId, SellerOrderStatusUpdateVM model)
        {
            var order = await _sellerOrderRepository.GetOrderForUpdateAsync(model.OrderId, sellerId);
            if (order == null)
            {
                return (false, "Order not found or you are not authorized to manage this order.");
            }

            // Validate status transition
            if (!IsValidStatusTransition(order.OrderStatus, model.NewStatus))
            {
                return (false, $"Invalid status change: cannot transition order from {order.OrderStatus} to {model.NewStatus}.");
            }

            // Apply transition
            if (model.NewStatus == OrderStatus.Cancelled)
            {
                order.CancellationReason = !string.IsNullOrWhiteSpace(model.CancellationReason)
                    ? model.CancellationReason.Trim()
                    : "Cancelled by seller.";
                order.CancelledAt = DateTime.UtcNow;
            }

            order.OrderStatus = model.NewStatus;
            await _sellerOrderRepository.UpdateOrderStatusAsync(order);

            return (true, $"Order #{order.OrderNumber} status successfully updated to {model.NewStatus}.");
        }

        private static bool IsValidStatusTransition(OrderStatus current, OrderStatus next)
        {
            return current switch
            {
                OrderStatus.Pending => next == OrderStatus.Confirmed || next == OrderStatus.Cancelled,
                OrderStatus.Confirmed => next == OrderStatus.Shipped,
                OrderStatus.Shipped => next == OrderStatus.Delivered,
                OrderStatus.Delivered => false, // Terminal
                OrderStatus.Cancelled => false, // Terminal
                _ => false
            };
        }

        private static List<OrderStatus> GetAllowedNextStatuses(OrderStatus current)
        {
            return current switch
            {
                OrderStatus.Pending => new List<OrderStatus> { OrderStatus.Confirmed, OrderStatus.Cancelled },
                OrderStatus.Confirmed => new List<OrderStatus> { OrderStatus.Shipped },
                OrderStatus.Shipped => new List<OrderStatus> { OrderStatus.Delivered },
                _ => new List<OrderStatus>()
            };
        }
    }
}
