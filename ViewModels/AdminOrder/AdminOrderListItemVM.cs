using ECommerceMarketplace.Models.Enums;

namespace ECommerceMarketplace.ViewModels.AdminOrder
{
    public class AdminOrderListItemVM
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerId { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public int ItemCount { get; set; }
    }
}
