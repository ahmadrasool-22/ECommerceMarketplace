using ECommerceMarketplace.Models.Enums;

namespace ECommerceMarketplace.Models
{
    public class SellerRequest
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string StoreName { get; set; } = string.Empty;
        public string StoreDescription { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public SellerRequestStatus Status { get; set; } = SellerRequestStatus.Pending;
        public string? AdminFeedback { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ProcessedAt { get; set; }

        // Navigation Properties
        public ApplicationUser? User { get; set; }
    }
}
