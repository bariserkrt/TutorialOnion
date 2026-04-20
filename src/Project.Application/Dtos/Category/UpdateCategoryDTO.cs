namespace Project.Application.Dtos.Category
{
    public record UpdateCategoryDTO
    {
        public int Id { get; init; }
        public string Name { get; init; }
    }
}
