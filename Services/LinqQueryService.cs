using Microsoft.EntityFrameworkCore;
using EFCore.Entities;
using EFCore.Dtos;

namespace EFCore.Services
{
    public class LinqQueryService
    {
        private readonly AppDbContext _context;

        public LinqQueryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllProductsWithCategoryNames()
        {
            return await _context.Products
                .Include(p => p.Category)
                .ToListAsync();
        }

        public async Task<List<Product>> GetLowStockProducts(int threshold = 10)
        {
            return await _context.Products
                .Where(p => p.Stock < threshold)
                .Include(p => p.Category)
                .ToListAsync();
        }

        public async Task<List<Product>> GetTop5ExpensiveProducts()
        {
            return await _context.Products
                .OrderByDescending(p => p.Price)
                .Take(5)
                .Include(p => p.Category)
                .ToListAsync();
        }

        public async Task<List<Order>> GetAllOrdersWithUserPaymentProducts()
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Payment)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalSalesAmount()
        {
            return await _context.Orders
                .SumAsync(o => o.TotalAmount);
        }

        public async Task<List<UserOrderCountDto>> GetOrdersCountForEachUser()
        {
            return await _context.Users
                .Select(u => new UserOrderCountDto
                {
                    UserId = u.Id,
                    Username = u.Username,
                    OrderCount = u.Orders.Count()
                })
                .ToListAsync();
        }

        public async Task<List<ProductSalesDto>> GetMostSoldProducts()
        {
            return await _context.OrderItems
                .GroupBy(oi => new { oi.ProductId, oi.Product.Name })
                .Select(g => new ProductSalesDto
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.Name,
                    TotalQuantitySold = g.Sum(oi => oi.Quantity)
                })
                .OrderByDescending(p => p.TotalQuantitySold)
                .ToListAsync();
        }

        public async Task<List<Product>> SearchProductsByName(string searchTerm)
        {
            return await _context.Products
                .Where(p => p.Name.Contains(searchTerm))
                .Include(p => p.Category)
                .ToListAsync();
        }

        public async Task<List<Order>> GetOrdersCreatedThisMonth()
        {
            var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            return await _context.Orders
                .Where(o => o.OrderDate >= startOfMonth)
                .Include(o => o.User)
                .Include(o => o.Payment)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .ToListAsync();
        }

        public async Task<List<CategoryProductCountDto>> GetCategoriesOrderedByNumberOfProducts()
        {
            return await _context.Categories
                .Select(c => new CategoryProductCountDto
                {
                    CategoryId = c.Id,
                    CategoryName = c.Name,
                    ProductCount = c.Products.Count()
                })
                .OrderByDescending(c => c.ProductCount)
                .ToListAsync();
        }
    }
}