using ECommerceMarketplace.Models;

namespace ECommerceMarketplace.Interfaces.Repositories
{
    public interface IProductRepository
    {
        // Seller methods
        Task<List<Product>> GetBySellerAsync(string sellerId);
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task SoftDeleteAsync(Product product);
        Task<List<Category>> GetActiveCategoriesAsync();

        // Customer catalog methods
        Task<List<Product>> GetCatalogAsync(string? search, int? categoryId, string? sort);
        Task<Product?> GetCatalogProductByIdAsync(int id);

        // Admin methods
        Task<List<Product>> GetAllForAdminAsync();
        Task<Product?> GetByIdForAdminAsync(int id);
        Task RestoreAsync(Product product);
    }
}
