using ECommerceMarketplace.Data;
using ECommerceMarketplace.Interfaces.Repositories;
using ECommerceMarketplace.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceMarketplace.Repositories
{
    public class WishlistRepository : IWishlistRepository
    {
        private readonly AppDbContext _context;

        public WishlistRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<WishlistItem>> GetByCustomerIdAsync(string customerId)
        {
            return await _context.WishlistItems
                .AsNoTracking()
                .Include(w => w.Product)
                    .ThenInclude(p => p!.Category)
                .Where(w => w.CustomerId == customerId)
                .OrderByDescending(w => w.DateAdded)
                .ToListAsync();
        }

        public async Task<WishlistItem?> GetItemAsync(string customerId, int productId)
        {
            return await _context.WishlistItems
                .Include(w => w.Product)
                    .ThenInclude(p => p!.Category)
                .FirstOrDefaultAsync(w => w.CustomerId == customerId && w.ProductId == productId);
        }

        public async Task<WishlistItem?> GetByIdAsync(int wishlistItemId, string customerId)
        {
            return await _context.WishlistItems
                .Include(w => w.Product)
                    .ThenInclude(p => p!.Category)
                .FirstOrDefaultAsync(w => w.Id == wishlistItemId && w.CustomerId == customerId);
        }

        public async Task AddAsync(WishlistItem item)
        {
            await _context.WishlistItems.AddAsync(item);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(WishlistItem item)
        {
            _context.WishlistItems.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
}
