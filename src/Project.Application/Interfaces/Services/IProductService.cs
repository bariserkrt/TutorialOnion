using Project.Application.Dtos.Product;
using Project.Application.Wrappers;
using Project.Domain.Entities;
using System.Linq.Expressions;

namespace Project.Application.Interfaces.Service
{
    public interface IProductService
    {
        Task IncreaseStockAsync(int productId, int stockAmount,CancellationToken cancellationToken = default);
        Task DecreaseStockAsync(int productId, int stockAmount, CancellationToken cancellationToken = default);
        Task UpdateProductAsync(UpdateProductDTO updateProductDTO, CancellationToken cancellationToken = default);
        Task DeleteProductAsync(int id,CancellationToken cancellationToken = default);
        Task CreateProductAsync(CreateProductDTO createProductDTO, CancellationToken cancellationToken = default);
        Task<ProductDetailDTO> GetProductDetailDTOAsync(int id,CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ProductDetailDTO>> GetProductDetailDTOsAsync(CancellationToken cancellationToken = default);
        Task<GenericPaginationResult<ProductDetailDTO>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default, Expression<Func<Product, bool>>? where = null, Expression<Func<Product, object>>? order = null);
    }
}
