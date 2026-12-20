using ECommerceMarketplace.ViewModels.Review;

namespace ECommerceMarketplace.Interfaces.Services
{
    public interface IReviewService
    {
        Task<List<ReviewItemVM>> GetProductReviewsAsync(int productId);
        Task<double> GetAverageRatingAsync(int productId);
        Task<bool> HasCustomerPurchasedAsync(string customerId, int productId);
        Task<bool> HasCustomerReviewedAsync(string customerId, int productId);
        Task<(bool Success, string Message)> CreateReviewAsync(string customerId, CreateReviewVM model);
    }
}
