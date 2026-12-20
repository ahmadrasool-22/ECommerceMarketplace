using ECommerceMarketplace.Data;
using ECommerceMarketplace.Interfaces.Repositories;
using ECommerceMarketplace.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceMarketplace.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly AppDbContext _context;

        public ReviewRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Review>> GetByProductIdAsync(int productId)
        {
            return await _context.Reviews
                .AsNoTracking()
                .Include(r => r.Customer)
                .Where(r => r.ProductId == productId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<Review?> GetByCustomerAndProductAsync(string customerId, int productId)
        {
            return await _context.Reviews
                .FirstOrDefaultAsync(r => r.CustomerId == customerId && r.ProductId == productId);
        }

        public async Task<bool> HasCustomerPurchasedProductAsync(string customerId, int productId)
        {
            return await _context.Orders
                .AsNoTracking()
                .AnyAsync(o => o.CustomerId == customerId && o.OrderItems.Any(oi => oi.ProductId == productId));
        }

        public async Task AddAsync(Review review)
        {
            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
        }
    }
}
