using ECommerceMarketplace.Models;
using ECommerceMarketplace.ViewModels.AdminProduct;
using ECommerceMarketplace.ViewModels.Product;

namespace ECommerceMarketplace.Interfaces.Services
{
    public interface IProductService
    {
        // Seller methods
        Task<List<Product>> GetSellerProductsAsync(string sellerId);
        Task<Product?> GetByIdAsync(int id);
        Task<List<Category>> GetActiveCategoriesAsync();
        Task<(bool Success, string Message)> CreateAsync(string sellerId, ProductCreateVM model);
        Task<(bool Success, string Message)> EditAsync(int id, string sellerId, ProductEditVM model);
        Task<(bool Success, string Message)> DeleteAsync(int id, string sellerId);

        // Customer catalog methods
        Task<ProductCatalogVM> GetCatalogAsync(string? search, int? categoryId, string? sort);
        Task<ProductDetailsVM?> GetCatalogProductDetailsAsync(int id);

        // Admin methods
        Task<List<AdminProductListItemVM>> GetAllProductsForAdminAsync();
        Task<AdminProductDetailsVM?> GetProductDetailsForAdminAsync(int id);
        Task<(bool Success, string Message)> AdminDeleteAsync(int id);
        Task<(bool Success, string Message)> AdminRestoreAsync(int id);
    }
}
