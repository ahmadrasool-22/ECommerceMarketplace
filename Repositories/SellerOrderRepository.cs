using ECommerceMarketplace.Data;
using ECommerceMarketplace.Interfaces.Repositories;
using ECommerceMarketplace.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceMarketplace.Repositories
{
    public class SellerOrderRepository : ISellerOrderRepository
    {
        private readonly AppDbContext _context;

        public SellerOrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Order>> GetOrdersBySellerAsync(string sellerId)
        {
            return await _context.Orders
                .AsNoTracking()
                .Where(o => o.OrderItems.Any(oi => oi.SellerId == sellerId))
                .Include(o => o.OrderItems.Where(oi => oi.SellerId == sellerId))
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderDetailsForSellerAsync(int orderId, string sellerId)
        {
            return await _context.Orders
                .AsNoTracking()
                .Where(o => o.Id == orderId && o.OrderItems.Any(oi => oi.SellerId == sellerId))
                .Include(o => o.OrderItems.Where(oi => oi.SellerId == sellerId))
                .FirstOrDefaultAsync();
        }

        public async Task<Order?> GetOrderForUpdateAsync(int orderId, string sellerId)
        {
            return await _context.Orders
                .Where(o => o.Id == orderId && o.OrderItems.Any(oi => oi.SellerId == sellerId))
                .FirstOrDefaultAsync();
        }

        public async Task UpdateOrderStatusAsync(Order order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
        }
    }
}
