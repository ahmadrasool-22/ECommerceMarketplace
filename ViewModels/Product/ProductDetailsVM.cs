using ECommerceMarketplace.ViewModels.Review;

namespace ECommerceMarketplace.ViewModels.Product
{
    public class ProductDetailsVM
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

        // Review Properties
        public double AverageRating { get; set; }
        public int ReviewCount => Reviews.Count;
        public List<ReviewItemVM> Reviews { get; set; } = new List<ReviewItemVM>();
        public bool HasPurchased { get; set; }
        public bool HasReviewed { get; set; }
        public bool CanReview => HasPurchased && !HasReviewed;
        public CreateReviewVM NewReview { get; set; } = new CreateReviewVM();
    }
}
