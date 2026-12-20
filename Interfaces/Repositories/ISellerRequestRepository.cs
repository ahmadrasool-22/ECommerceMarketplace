using ECommerceMarketplace.Models;

namespace ECommerceMarketplace.Interfaces.Repositories
{
    public interface ISellerRequestRepository
    {
        Task<SellerRequest?> GetByIdAsync(int id);
        Task<SellerRequest?> GetByUserIdAsync(string userId);
        Task<SellerRequest?> GetPendingByUserIdAsync(string userId);
        Task<List<SellerRequest>> GetAllAsync();
        Task AddAsync(SellerRequest request);
        Task UpdateAsync(SellerRequest request);
    }
}
