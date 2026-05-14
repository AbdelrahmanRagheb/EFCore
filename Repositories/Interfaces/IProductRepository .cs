using EFCore.Dtos;
using EFCore.Entities;

namespace EFCore.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(int id);
        Task<PaginatedResult<ProductDto>> GetProductsAsync(ProductFilter filter);
        Task CreateAsync(ProductCreateDto dto);
        Task UpdateAsync(int id, ProductCreateDto dto);
        Task DeleteAsync(int id);
    }
}
