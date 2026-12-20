namespace ECommerceMarketplace.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public string CustomerId { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime DateAdded { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public ApplicationUser? Customer { get; set; }
        public Product? Product { get; set; }
    }
}
