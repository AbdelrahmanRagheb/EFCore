namespace EFCore.Dtos
{
    public record OrderDto(int Id, DateTime OrderDate, decimal TotalAmount, string UserEmail, List<OrderItemDto> Items);

}
