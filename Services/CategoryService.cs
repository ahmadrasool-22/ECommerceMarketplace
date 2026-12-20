using ECommerceMarketplace.Interfaces.Repositories;
using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.Models;
using ECommerceMarketplace.ViewModels.Category;

namespace ECommerceMarketplace.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;

        public CategoryService(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<(bool Success, string Message)> CreateAsync(CategoryCreateVM model)
        {
            // Prevent duplicate names (case-insensitive)
            if (await _repository.ExistsByNameAsync(model.Name))
            {
                return (false, $"A category with the name '{model.Name}' already exists.");
            }

            var category = new Category
            {
                Name = model.Name.Trim(),
                Description = model.Description?.Trim(),
                ImageUrl = model.ImageUrl?.Trim(),
                IsActive = true
            };

            await _repository.AddAsync(category);
            return (true, $"Category '{category.Name}' was created successfully.");
        }

        public async Task<(bool Success, string Message)> EditAsync(int id, CategoryEditVM model)
        {
            var category = await _repository.GetByIdAsync(id);
            if (category == null)
            {
                return (false, "Category not found.");
            }

            // Prevent duplicate names (case-insensitive), excluding this category's own current name
            if (await _repository.ExistsByNameAsync(model.Name, excludeId: id))
            {
                return (false, $"A category with the name '{model.Name}' already exists.");
            }

            category.Name = model.Name.Trim();
            category.Description = model.Description?.Trim();
            category.ImageUrl = model.ImageUrl?.Trim();
            category.IsActive = model.IsActive;

            await _repository.UpdateAsync(category);
            return (true, $"Category '{category.Name}' was updated successfully.");
        }

        public async Task<(bool Success, string Message)> DeleteAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);
            if (category == null)
            {
                return (false, "Category not found.");
            }

            // Prevent hard delete if active products reference this category (FK Restrict)
            if (await _repository.HasProductsAsync(id))
            {
                // Soft deactivate instead of hard delete to preserve referential integrity
                category.IsActive = false;
                await _repository.UpdateAsync(category);
                return (true, $"Category '{category.Name}' has been deactivated because it still has active products.");
            }

            await _repository.DeleteAsync(category);
            return (true, $"Category '{category.Name}' was deleted successfully.");
        }
    }
}
