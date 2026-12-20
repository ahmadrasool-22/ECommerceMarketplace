using ECommerceMarketplace.Models.Enums;

namespace ECommerceMarketplace.ViewModels.SellerOrder
{
    public class SellerOrderListItemVM
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public int SellerItemCount { get; set; }
        public decimal SellerTotal { get; set; }
    }
}
