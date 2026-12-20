using ECommerceMarketplace.Models.Enums;

namespace ECommerceMarketplace.ViewModels.Order
{
    public class OrderListItemVM
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public int ItemCount { get; set; }
    }
}
