using ECommerceMarketplace.ViewModels.SellerOrder;

namespace ECommerceMarketplace.Interfaces.Services
{
    public interface ISellerOrderService
    {
        Task<List<SellerOrderListItemVM>> GetSellerOrdersAsync(string sellerId);
        Task<SellerOrderDetailsVM?> GetSellerOrderDetailsAsync(int orderId, string sellerId);
        Task<(bool Success, string Message)> UpdateOrderStatusAsync(string sellerId, SellerOrderStatusUpdateVM model);
    }
}
