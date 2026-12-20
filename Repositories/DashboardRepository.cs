using ECommerceMarketplace.Data;
using ECommerceMarketplace.Interfaces.Repositories;
using ECommerceMarketplace.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ECommerceMarketplace.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly AppDbContext _context;

        public DashboardRepository(AppDbContext context)
        {
            _context = context;
        }

        // =====================================================================
        // Admin Dashboard Aggregations
        // =====================================================================

        public async Task<int> GetTotalCustomersCountAsync()
        {
            var customerRole = await _context.Roles
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Name == "Customer");

            if (customerRole == null) return 0;

            return await _context.UserRoles
                .AsNoTracking()
                .CountAsync(ur => ur.RoleId == customerRole.Id);
        }

        public async Task<int> GetTotalSellersCountAsync()
        {
            var sellerRole = await _context.Roles
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Name == "Seller");

            if (sellerRole == null) return 0;

            return await _context.UserRoles
                .AsNoTracking()
                .CountAsync(ur => ur.RoleId == sellerRole.Id);
        }

        public async Task<int> GetTotalProductsCountAsync()
        {
            return await _context.Products
                .AsNoTracking()
                .CountAsync(p => !p.IsDeleted);
        }

        public async Task<int> GetTotalOrdersCountAsync()
        {
            return await _context.Orders
                .AsNoTracking()
                .CountAsync();
        }

        public async Task<int> GetPendingOrdersCountAsync()
        {
            return await _context.Orders
                .AsNoTracking()
                .CountAsync(o => o.OrderStatus == OrderStatus.Pending);
        }

        // =====================================================================
        // Seller Dashboard Aggregations
        // =====================================================================

        public async Task<int> GetSellerProductsCountAsync(string sellerId)
        {
            return await _context.Products
                .AsNoTracking()
                .CountAsync(p => p.SellerId == sellerId && !p.IsDeleted);
        }

        public async Task<int> GetSellerOrdersCountAsync(string sellerId)
        {
            // Distinct order count for orders containing at least one item from this seller
            return await _context.Orders
                .AsNoTracking()
                .CountAsync(o => o.OrderItems.Any(oi => oi.SellerId == sellerId));
        }

        public async Task<decimal> GetSellerSalesTotalAsync(string sellerId)
        {
            // Sum of OrderItem.SubTotal for non-cancelled orders
            var total = await _context.OrderItems
                .AsNoTracking()
                .Where(oi => oi.SellerId == sellerId && oi.Order != null && oi.Order.OrderStatus != OrderStatus.Cancelled)
                .SumAsync(oi => (decimal?)oi.SubTotal);

            return total ?? 0m;
        }
    }
}
