using ECommerceMarketplace.Interfaces.Repositories;
using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.Models;
using ECommerceMarketplace.ViewModels.Review;

namespace ECommerceMarketplace.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IProductRepository _productRepository;

        public ReviewService(IReviewRepository reviewRepository, IProductRepository productRepository)
        {
            _reviewRepository = reviewRepository;
            _productRepository = productRepository;
        }

        public async Task<List<ReviewItemVM>> GetProductReviewsAsync(int productId)
        {
            var reviews = await _reviewRepository.GetByProductIdAsync(productId);

            return reviews.Select(r => new ReviewItemVM
            {
                Id = r.Id,
                Rating = r.Rating,
                Comment = r.Comment,
                CustomerName = !string.IsNullOrWhiteSpace(r.Customer?.FullName) ? r.Customer.FullName : "Customer",
                CreatedAt = r.CreatedAt
            }).ToList();
        }

        public async Task<double> GetAverageRatingAsync(int productId)
        {
            var reviews = await _reviewRepository.GetByProductIdAsync(productId);
            if (!reviews.Any())
            {
                return 0.0;
            }

            return Math.Round(reviews.Average(r => r.Rating), 1);
        }

        public async Task<bool> HasCustomerPurchasedAsync(string customerId, int productId)
        {
            return await _reviewRepository.HasCustomerPurchasedProductAsync(customerId, productId);
        }

        public async Task<bool> HasCustomerReviewedAsync(string customerId, int productId)
        {
            var existing = await _reviewRepository.GetByCustomerAndProductAsync(customerId, productId);
            return existing != null;
        }

        public async Task<(bool Success, string Message)> CreateReviewAsync(string customerId, CreateReviewVM model)
        {
            // 1. Rating validation
            if (model.Rating < 1 || model.Rating > 5)
            {
                return (false, "Rating must be between 1 and 5 stars.");
            }

            // 2. Comment validation
            if (string.IsNullOrWhiteSpace(model.Comment) || model.Comment.Trim().Length < 3)
            {
                return (false, "Review comment must be at least 3 characters long.");
            }

            // 3. Verify product exists, is not soft-deleted, and category is active
            var product = await _productRepository.GetByIdAsync(model.ProductId);
            if (product == null || product.IsDeleted || product.Category == null || !product.Category.IsActive)
            {
                return (false, "This product is no longer available for reviews.");
            }

            // 4. Verify verified purchase
            var hasPurchased = await _reviewRepository.HasCustomerPurchasedProductAsync(customerId, model.ProductId);
            if (!hasPurchased)
            {
                return (false, "You can only review products that you have purchased.");
            }

            // 5. Prevent duplicate reviews
            var existingReview = await _reviewRepository.GetByCustomerAndProductAsync(customerId, model.ProductId);
            if (existingReview != null)
            {
                return (false, "You have already reviewed this product.");
            }

            // 6. Create Review entity
            var review = new Review
            {
                ProductId = model.ProductId,
                CustomerId = customerId,
                Rating = model.Rating,
                Comment = model.Comment.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            await _reviewRepository.AddAsync(review);
            return (true, "Thank you! Your review has been submitted.");
        }
    }
}
