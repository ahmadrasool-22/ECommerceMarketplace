namespace ECommerceMarketplace.ViewModels.Cart
{
    public class CartItemVM
    {
        public int CartItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImageUrl { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int AvailableQuantity { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsCategoryActive { get; set; }

        public decimal Subtotal => UnitPrice * Quantity;
        public bool IsAvailable => !IsDeleted && IsCategoryActive && AvailableQuantity > 0;
        public bool ExceedsStock => Quantity > AvailableQuantity;
    }
}
