namespace EFCore.Dtos
{
    public record OrderCreateDto(int UserId, List<OrderItemRequest> Items);

}
