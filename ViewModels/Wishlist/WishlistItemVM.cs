namespace ECommerceMarketplace.ViewModels.Wishlist
{
    public class WishlistItemVM
    {
        public int WishlistItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImageUrl { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int AvailableQuantity { get; set; }
        public DateTime DateAdded { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsCategoryActive { get; set; }

        public bool IsAvailable => !IsDeleted && IsCategoryActive && AvailableQuantity > 0;
        public bool IsOutOfStock => AvailableQuantity <= 0;
    }
}
