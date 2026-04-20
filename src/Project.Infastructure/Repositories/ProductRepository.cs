using Microsoft.EntityFrameworkCore;
using Project.Application.Dtos.Product;
using Project.Application.Interfaces.Repository;
using Project.Domain.Entities;
using Project.Infastructure.Context;

namespace Project.Infastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product>,IProductRepository
    {
        public ProductRepository(OnionDbContext onionDbContext) : base(onionDbContext)
        {
        }

        public async Task<IReadOnlyList<ProductDetailDTO>> GetAllProductsAsync(CancellationToken cancellationToken = default)
        {
            return await base._entity
                .AsNoTracking()
                .Select
                    (
                        product => new ProductDetailDTO
                        {
                            Price = product.Price,
                            CategoryId = product.CategoryId,
                            CategoryName = product.Category.Name,
                            Id = product.Id,
                            Name = product.Name,
                            Stock = product.Stock,
                        }                   
                    )
                .OrderBy(product => product.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<ProductDetailDTO>> GetByCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
        {
            return await base._entity
                .AsNoTracking()
                .Where(product => product.CategoryId ==  categoryId)
                .Select
                    (
                        product => new ProductDetailDTO
                        {
                            Price = product.Price,
                            CategoryId = product.CategoryId,
                            CategoryName = product.Category.Name,
                            Id = product.Id,
                            Name = product.Name,
                            Stock = product.Stock,
                        }
                    )
                .OrderBy(product => product.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task<Product?> GetByIdProductDetailsAsync(int id, CancellationToken cancellationToken = default)
        {
            return await base._entity
                .AsNoTracking()
                .Include(product => product.Category)
                .FirstOrDefaultAsync(product => product.Id == id,cancellationToken);
        }

        public async Task<IReadOnlyList<ProductDetailDTO>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice, CancellationToken cancellationToken = default)
        {
            return await base._entity
                .AsNoTracking()
                .Where(product => product.Price >= minPrice && product.Price <= maxPrice)
                .Select
                    (
                        product => new ProductDetailDTO 
                        {
                            CategoryId = product.CategoryId,
                            CategoryName = product.Category.Name,
                            Id = product.Id,
                            Price = product.Price,
                            Name = product.Name,
                            Stock = product.Stock,
                        }
                    )
                .OrderBy(product => product.Id)
                .ToListAsync(cancellationToken);
        }
    }
}
