namespace Project.Application.Dtos.Product
{
    public record ProductDetailDTO
    {
        public int Id { get; init; }
        public string Name { get; set; }
        public int? CategoryId { get; init; }
        public int Stock { get; init; }
        public decimal Price { get; init; }
        public string? CategoryName { get; init; }
    }
}
