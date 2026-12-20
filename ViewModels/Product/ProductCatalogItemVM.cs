namespace ECommerceMarketplace.ViewModels.Product
{
    public class ProductCatalogItemVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int AvailableQuantity { get; set; }
        public string? ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string SellerId { get; set; } = string.Empty;
        public string SellerName { get; set; } = string.Empty;
        public bool IsOwner { get; set; }
        public bool IsOutOfStock => AvailableQuantity <= 0;
        public DateTime CreatedAt { get; set; }
    }
}
