using ECommerceMarketplace.Interfaces.Repositories;
using ECommerceMarketplace.Interfaces.Services;
using ECommerceMarketplace.Models;
using ECommerceMarketplace.ViewModels.AdminProduct;
using ECommerceMarketplace.ViewModels.Product;

namespace ECommerceMarketplace.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        // =====================================================================
        // Seller Methods
        // =====================================================================

        public async Task<List<Product>> GetSellerProductsAsync(string sellerId)
        {
            return await _productRepository.GetBySellerAsync(sellerId);
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _productRepository.GetByIdAsync(id);
        }

        public async Task<List<Category>> GetActiveCategoriesAsync()
        {
            return await _productRepository.GetActiveCategoriesAsync();
        }

        public async Task<(bool Success, string Message)> CreateAsync(string sellerId, ProductCreateVM model)
        {
            // Validate category exists and is active
            var category = await _categoryRepository.GetByIdAsync(model.CategoryId);
            if (category == null || !category.IsActive)
            {
                return (false, "The selected category is invalid or inactive.");
            }

            var product = new Product
            {
                Name = model.Name.Trim(),
                Description = model.Description.Trim(),
                Price = model.Price,
                AvailableQuantity = model.AvailableQuantity,
                ImageUrl = model.ImageUrl?.Trim(),
                CategoryId = model.CategoryId,
                SellerId = sellerId,             // ALWAYS from authenticated user, never from client
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            await _productRepository.AddAsync(product);
            return (true, $"Product '{product.Name}' was created successfully.");
        }

        public async Task<(bool Success, string Message)> EditAsync(int id, string sellerId, ProductEditVM model)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null || product.IsDeleted)
            {
                return (false, "Product not found.");
            }

            // Seller ownership check — prevent cross-seller modification
            if (product.SellerId != sellerId)
            {
                return (false, "You are not authorized to edit this product.");
            }

            // Validate category exists and is active
            var category = await _categoryRepository.GetByIdAsync(model.CategoryId);
            if (category == null || !category.IsActive)
            {
                return (false, "The selected category is invalid or inactive.");
            }

            product.Name = model.Name.Trim();
            product.Description = model.Description.Trim();
            product.Price = model.Price;
            product.AvailableQuantity = model.AvailableQuantity;
            product.ImageUrl = model.ImageUrl?.Trim();
            product.CategoryId = model.CategoryId;
            // SellerId, IsDeleted, CreatedAt are NOT updated

            await _productRepository.UpdateAsync(product);
            return (true, $"Product '{product.Name}' was updated successfully.");
        }

        public async Task<(bool Success, string Message)> DeleteAsync(int id, string sellerId)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null || product.IsDeleted)
            {
                return (false, "Product not found.");
            }

            // Seller ownership check — prevent cross-seller deletion
            if (product.SellerId != sellerId)
            {
                return (false, "You are not authorized to delete this product.");
            }

            await _productRepository.SoftDeleteAsync(product);
            return (true, $"Product '{product.Name}' has been removed from your listings.");
        }

        // =====================================================================
        // Customer Catalog Methods
        // =====================================================================

        public async Task<ProductCatalogVM> GetCatalogAsync(string? search, int? categoryId, string? sort)
        {
            // Normalize and sanitize sort option
            var validSort = sort switch
            {
                "price_asc" => "price_asc",
                "price_desc" => "price_desc",
                _ => "newest"
            };

            // Query products at the database level
            var products = await _productRepository.GetCatalogAsync(search, categoryId, validSort);

            // Fetch only active categories for filter dropdown
            var activeCategories = await _productRepository.GetActiveCategoriesAsync();

            var catalogItems = products.Select(p => new ProductCatalogItemVM
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                AvailableQuantity = p.AvailableQuantity,
                ImageUrl = p.ImageUrl,
                CategoryId = p.CategoryId,
                CategoryName = p.Category?.Name ?? "Uncategorized",
                SellerId = p.SellerId,
                SellerName = p.Seller?.FullName ?? "Seller",
                CreatedAt = p.CreatedAt
            }).ToList();

            return new ProductCatalogVM
            {
                Products = catalogItems,
                Search = search?.Trim(),
                CategoryId = categoryId,
                Sort = validSort,
                Categories = activeCategories
            };
        }

        public async Task<ProductDetailsVM?> GetCatalogProductDetailsAsync(int id)
        {
            var product = await _productRepository.GetCatalogProductByIdAsync(id);
            if (product == null)
            {
                return null;
            }

            return new ProductDetailsVM
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                AvailableQuantity = product.AvailableQuantity,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name ?? "Uncategorized",
                SellerId = product.SellerId,
                SellerName = product.Seller?.FullName ?? "Seller",
                CreatedAt = product.CreatedAt
            };
        }

        // =====================================================================
        // Admin Methods
        // =====================================================================

        public async Task<List<AdminProductListItemVM>> GetAllProductsForAdminAsync()
        {
            var products = await _productRepository.GetAllForAdminAsync();

            return products.Select(p => new AdminProductListItemVM
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                AvailableQuantity = p.AvailableQuantity,
                ImageUrl = p.ImageUrl,
                CategoryId = p.CategoryId,
                CategoryName = p.Category?.Name ?? "Uncategorized",
                CategoryIsActive = p.Category?.IsActive ?? false,
                SellerId = p.SellerId,
                SellerName = p.Seller?.FullName ?? "Unknown Seller",
                SellerEmail = p.Seller?.Email ?? "No Email",
                IsDeleted = p.IsDeleted,
                CreatedAt = p.CreatedAt
            }).ToList();
        }

        public async Task<AdminProductDetailsVM?> GetProductDetailsForAdminAsync(int id)
        {
            var product = await _productRepository.GetByIdForAdminAsync(id);
            if (product == null)
            {
                return null;
            }

            return new AdminProductDetailsVM
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                AvailableQuantity = product.AvailableQuantity,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name ?? "Uncategorized",
                CategoryIsActive = product.Category?.IsActive ?? false,
                SellerId = product.SellerId,
                SellerName = product.Seller?.FullName ?? "Unknown Seller",
                SellerEmail = product.Seller?.Email ?? "No Email",
                IsDeleted = product.IsDeleted,
                CreatedAt = product.CreatedAt
            };
        }

        public async Task<(bool Success, string Message)> AdminDeleteAsync(int id)
        {
            var product = await _productRepository.GetByIdForAdminAsync(id);
            if (product == null)
            {
                return (false, "Product not found.");
            }

            if (product.IsDeleted)
            {
                return (false, $"Product '{product.Name}' is already removed.");
            }

            await _productRepository.SoftDeleteAsync(product);
            return (true, $"Product '{product.Name}' has been removed successfully.");
        }

        public async Task<(bool Success, string Message)> AdminRestoreAsync(int id)
        {
            var product = await _productRepository.GetByIdForAdminAsync(id);
            if (product == null)
            {
                return (false, "Product not found.");
            }

            if (!product.IsDeleted)
            {
                return (false, $"Product '{product.Name}' is already active.");
            }

            await _productRepository.RestoreAsync(product);
            return (true, $"Product '{product.Name}' has been restored successfully.");
        }
    }
}
