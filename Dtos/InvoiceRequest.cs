namespace EFCore.Dtos
{
    public class InvoiceRequest
    {
        public List<InvoiceItemRequest> Items { get; set; } = new();
        public int? UserId { get; set; }
    }

    public class InvoiceItemRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}