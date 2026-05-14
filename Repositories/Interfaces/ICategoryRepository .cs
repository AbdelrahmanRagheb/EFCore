using EFCore.Dtos;

namespace EFCore.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<CategoryDto>> GetAllAsync();
        Task CreateAsync(string name);
        Task UpdateAsync(int id, string newName);
        Task DeleteAsync(int id);
    }
}
