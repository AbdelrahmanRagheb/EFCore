using EFCore.Dtos;

namespace EFCore.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<OrderDto>> GetAllAsync();
        Task<OrderDto?> GetByIdAsync(int id);
        Task PlaceOrderAsync(OrderCreateDto dto);
        Task DeleteAsync(int id);
    }
}
