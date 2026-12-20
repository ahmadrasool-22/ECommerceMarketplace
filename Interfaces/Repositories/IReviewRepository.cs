using ECommerceMarketplace.Models;

namespace ECommerceMarketplace.Interfaces.Repositories
{
    public interface IReviewRepository
    {
        Task<List<Review>> GetByProductIdAsync(int productId);
        Task<Review?> GetByCustomerAndProductAsync(string customerId, int productId);
        Task<bool> HasCustomerPurchasedProductAsync(string customerId, int productId);
        Task AddAsync(Review review);
    }
}
