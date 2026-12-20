using ECommerceMarketplace.Models;

namespace ECommerceMarketplace.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task<bool> HasProductsAsync(int categoryId);
        Task DeleteAsync(Category category);
    }
}
