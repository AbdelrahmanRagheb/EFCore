namespace EFCore.Dtos
{
    public record ProductCreateDto(string Name, decimal Price, int Stock, int CategoryId);
}
