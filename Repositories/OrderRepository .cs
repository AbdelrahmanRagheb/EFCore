using EFCore.Dtos;
using EFCore.Entities;
using EFCore.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;
        public OrderRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<OrderDto>> GetAllAsync() =>
            await _context.Orders.Include(o => o.User).Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                .Select(o => new OrderDto(o.Id, o.OrderDate, o.TotalAmount, o.User.Email,
                    o.OrderItems.Select(oi => new OrderItemDto(oi.ProductId, oi.Product.Name, oi.Quantity, oi.UnitPrice)).ToList()))
                .ToListAsync();

        public async Task<OrderDto?> GetByIdAsync(int id) =>
            await _context.Orders.Include(o => o.User).Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                .Where(o => o.Id == id)
                .Select(o => new OrderDto(o.Id, o.OrderDate, o.TotalAmount, o.User.Email,
                    o.OrderItems.Select(oi => new OrderItemDto(oi.ProductId, oi.Product.Name, oi.Quantity, oi.UnitPrice)).ToList()))
                .FirstOrDefaultAsync();

        public async Task PlaceOrderAsync(OrderCreateDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = new Order { UserId = dto.UserId, OrderDate = DateTime.UtcNow, OrderItems = new List<OrderItem>() };
                decimal total = 0;

                foreach (var item in dto.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null || product.Stock < item.Quantity)
                        throw new Exception($"Product {item.ProductId} out of stock");

                    
                    product.Stock -= item.Quantity;

                    var orderItem = new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price
                    };
                    order.OrderItems.Add(orderItem);
                    total += (product.Price * item.Quantity);
                }

                order.TotalAmount = total;
                await _context.Orders.AddAsync(order);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                await _context.SaveChangesAsync();
            }
        }
    }
}
