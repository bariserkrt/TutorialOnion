namespace Project.Application.Dtos.Product
{
    public record CreateProductDTO
    {
        public int Stock { get; init; }
        public decimal Price { get; init; }
        public string Name { get; init; }
        public int? CategoryId { get; init; }
    }
}
