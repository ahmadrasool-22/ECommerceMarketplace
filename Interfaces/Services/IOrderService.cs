using ECommerceMarketplace.ViewModels.AdminOrder;
using ECommerceMarketplace.ViewModels.Order;

namespace ECommerceMarketplace.Interfaces.Services
{
    public interface IOrderService
    {
        Task<CheckoutVM> PrepareCheckoutAsync(string customerId);
        Task<(bool Success, string Message, int? OrderId)> PlaceOrderAsync(string customerId, CheckoutVM model);
        Task<List<OrderListItemVM>> GetCustomerOrdersAsync(string customerId);
        Task<OrderDetailsVM?> GetCustomerOrderDetailsAsync(int orderId, string customerId);
        Task<(bool Success, string Message)> CancelOrderAsync(int orderId, string customerId);

        // Admin methods
        Task<List<AdminOrderListItemVM>> GetAllOrdersForAdminAsync();
        Task<AdminOrderDetailsVM?> GetOrderDetailsForAdminAsync(int id);
    }
}
