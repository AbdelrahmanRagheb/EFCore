namespace EFCore.Dtos
{
    public record CategoryDto(int Id, string Name)
    {
        public CategoryDto(int Id, string Name, int count) : this(Id, Name)
        {
            Count = count;
        }

        public int Count { get; }
    }
}
