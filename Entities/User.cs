using System.ComponentModel.DataAnnotations;

namespace EFCore.Entities
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Username is required")]
        [StringLength(50, MinimumLength = 3)]
        public string Username { get; set; }
        [Required]
public string Email { get; set; }
        
        public ICollection<Order> Orders { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
