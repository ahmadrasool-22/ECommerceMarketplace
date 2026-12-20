namespace ECommerceMarketplace.Models
{
    public class WishlistItem
    {
        public int Id { get; set; }
        public string CustomerId { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public DateTime DateAdded { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public ApplicationUser? Customer { get; set; }
        public Product? Product { get; set; }
    }
}
