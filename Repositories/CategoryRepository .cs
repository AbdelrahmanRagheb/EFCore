using EFCore.Dtos;
using EFCore.Entities;
using EFCore.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Repositories
{
    public class CategoryRepository: ICategoryRepository
    {
        private readonly AppDbContext _context;
        public CategoryRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<CategoryDto>> GetAllAsync() =>
            await _context.Categories
                .Select(c => new CategoryDto(c.Id, c.Name, c.Products.Count))
                .ToListAsync();

        public async Task CreateAsync(string name)
        {
            _context.Categories.Add(new Category { Name = name });
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, string newName)
        {
            var cat = await _context.Categories.FindAsync(id);
            if (cat != null)
            {
                cat.Name = newName;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var cat = await _context.Categories.FindAsync(id);
            if (cat != null)
            {
                cat.IsDeleted = true;
                await _context.SaveChangesAsync();
            }
        }
    }
}
