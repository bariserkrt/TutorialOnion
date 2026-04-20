using Project.Domain.Entities;
using Project.Application.Dtos.Product;

namespace Project.Application.Interfaces.Repository
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<Product?> GetByIdProductDetailsAsync(int id,CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ProductDetailDTO>> GetByCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ProductDetailDTO>> GetAllProductsAsync(CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ProductDetailDTO>> GetByPriceRangeAsync(decimal minPrice,decimal maxPrice,CancellationToken cancellationToken = default);
     
    }
}
