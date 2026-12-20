using ECommerceMarketplace.Data;
using ECommerceMarketplace.Interfaces.Repositories;
using ECommerceMarketplace.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceMarketplace.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly AppDbContext _context;

        public CartRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CartItem>> GetByCustomerIdAsync(string customerId)
        {
            return await _context.CartItems
                .AsNoTracking()
                .Include(c => c.Product)
                    .ThenInclude(p => p!.Category)
                .Where(c => c.CustomerId == customerId)
                .OrderByDescending(c => c.DateAdded)
                .ToListAsync();
        }

        public async Task<CartItem?> GetItemAsync(string customerId, int productId)
        {
            return await _context.CartItems
                .Include(c => c.Product)
                    .ThenInclude(p => p!.Category)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId && c.ProductId == productId);
        }

        public async Task<CartItem?> GetByIdAsync(int cartItemId, string customerId)
        {
            return await _context.CartItems
                .Include(c => c.Product)
                    .ThenInclude(p => p!.Category)
                .FirstOrDefaultAsync(c => c.Id == cartItemId && c.CustomerId == customerId);
        }

        public async Task AddAsync(CartItem item)
        {
            await _context.CartItems.AddAsync(item);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CartItem item)
        {
            _context.CartItems.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(CartItem item)
        {
            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
        }

        public async Task ClearCartAsync(string customerId)
        {
            var items = await _context.CartItems
                .Where(c => c.CustomerId == customerId)
                .ToListAsync();

            if (items.Any())
            {
                _context.CartItems.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
        }
    }
}
