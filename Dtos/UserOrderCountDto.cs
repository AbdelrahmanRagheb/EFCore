namespace EFCore.Dtos
{
    public class UserOrderCountDto
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public int OrderCount { get; set; }
    }
}