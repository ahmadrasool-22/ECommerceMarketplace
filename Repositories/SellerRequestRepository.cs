using ECommerceMarketplace.Data;
using ECommerceMarketplace.Interfaces.Repositories;
using ECommerceMarketplace.Models;
using ECommerceMarketplace.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ECommerceMarketplace.Repositories
{
    public class SellerRequestRepository : ISellerRequestRepository
    {
        private readonly AppDbContext _context;

        public SellerRequestRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<SellerRequest?> GetByIdAsync(int id)
        {
            return await _context.SellerRequests
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<SellerRequest?> GetByUserIdAsync(string userId)
        {
            return await _context.SellerRequests
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt)
                .FirstOrDefaultAsync(r => r.UserId == userId);
        }

        public async Task<SellerRequest?> GetPendingByUserIdAsync(string userId)
        {
            return await _context.SellerRequests
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.UserId == userId && r.Status == SellerRequestStatus.Pending);
        }

        public async Task<List<SellerRequest>> GetAllAsync()
        {
            return await _context.SellerRequests
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(SellerRequest request)
        {
            await _context.SellerRequests.AddAsync(request);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(SellerRequest request)
        {
            _context.SellerRequests.Update(request);
            await _context.SaveChangesAsync();
        }
    }
}
