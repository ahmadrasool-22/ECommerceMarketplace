using ECommerceMarketplace.Models;
using ECommerceMarketplace.ViewModels.Category;

namespace ECommerceMarketplace.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<(bool Success, string Message)> CreateAsync(CategoryCreateVM model);
        Task<(bool Success, string Message)> EditAsync(int id, CategoryEditVM model);
        Task<(bool Success, string Message)> DeleteAsync(int id);
    }
}
