namespace ECommerceMarketplace.ViewModels.Order
{
    public class OrderItemVM
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImageUrl { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal { get; set; }
    }
}
