using EFCore.Dtos;
using EFCore.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Services
{
    public class InvoiceService
    {
        private readonly AppDbContext _context;

        public InvoiceService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<InvoiceDto> CalculateInvoiceAsync(InvoiceRequest request)
        {
            var productIds = request.Items.Select(i => i.ProductId).ToList();
            var productsList = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync();
            var products = productsList.ToDictionary(p => p.Id);

            var invoiceItems = new List<InvoiceItemDto>();
            decimal subtotal = 0;

            foreach (var item in request.Items)
            {
                if (products.TryGetValue(item.ProductId, out var product))
                {
                    var lineTotal = product.Price * item.Quantity;
                    invoiceItems.Add(new InvoiceItemDto
                    {
                        ProductName = product.Name,
                        UnitPrice = product.Price,
                        Quantity = item.Quantity,
                        LineTotal = lineTotal
                    });
                    subtotal += lineTotal;
                }
            }

            decimal taxRate = 0.10m;
            decimal discountRate = subtotal > 1000 ? 0.10m : 0;

            decimal tax = subtotal * taxRate;
            decimal discount = subtotal * discountRate;
            decimal total = subtotal + tax - discount;

            return new InvoiceDto
            {
                Items = invoiceItems,
                Subtotal = Math.Round(subtotal, 2),
                Tax = Math.Round(tax, 2),
                Discount = Math.Round(discount, 2),
                Total = Math.Round(total, 2)
            };
        }
    }
}