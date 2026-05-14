using System.ComponentModel.DataAnnotations;

namespace EFCore.Entities
{
    public class Order
    {
        public int Id { get; set; }
        [Required]
        public DateTime OrderDate { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }
        public Payment Payment { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
