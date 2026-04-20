using Project.Application.Dtos.Product;
using Project.Application.Exceptions;
using Project.Application.Interfaces.Repository;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.Services;
using Project.Application.Wrappers;
using Project.Domain.Entities;
using System.Linq.Expressions;

namespace Project.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IProductRepository productRepository, IUnitOfWork unitOfWork, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
            _categoryRepository = categoryRepository;
        }

        public async Task CreateProductAsync(CreateProductDTO createProductDTO,CancellationToken cancellation = default)
        {
            if (createProductDTO is null)
                throw new NullCreateProductDto();

            var product = new Product
                (
                    stock: createProductDTO.Stock,
                    name: createProductDTO.Name,
                    price: createProductDTO.Price
                );

            if (createProductDTO.CategoryId.HasValue)
            {
                var isCategoryExist = await _categoryRepository.AnyAsync(createProductDTO.CategoryId.Value, cancellation);

                if (isCategoryExist)
                    product.ChangeCategory(createProductDTO.CategoryId);
                else
                    throw new CategoryNotFoundException();
            }

           await _productRepository.AddAsync(product,cancellation);
           await _unitOfWork.SaveChangesAsync(cancellation);
        }

        public async Task DeleteProductAsync(int id,CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.GetByIdAsync(id, cancellationToken);

            NullCheck(product);
            
            await _productRepository.DeleteAsync(product,cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateProductAsync(UpdateProductDTO updateProductDTO,CancellationToken cancellationToken = default)
        {
            if(updateProductDTO is null)
                throw new NullUpdateProductDto();

            var product = await _productRepository.GetByIdAsync(updateProductDTO.Id,cancellationToken);

            NullCheck(product);

            product.SetStock(updateProductDTO.Stock);
            product.SetPrice(updateProductDTO.Price);
            product.ChangeName(updateProductDTO.Name);

            if (updateProductDTO.CategoryId.HasValue)
            {
                var isCategoryExist = await _categoryRepository.AnyAsync(updateProductDTO.CategoryId.Value, cancellationToken);

                if (!isCategoryExist)
                    throw new CategoryNotFoundException();

                product.ChangeCategory(updateProductDTO.CategoryId.Value);
            }
            else
            {
                product.ChangeCategory(null);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        
        public async Task DecreaseStockAsync(int productId, int stockAmount, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.GetByIdAsync(productId,cancellationToken);

            NullCheck(product);

            product.DecreaseStock(stockAmount);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task IncreaseStockAsync(int productId, int stockAmount, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.GetByIdAsync(productId,cancellationToken);

            NullCheck(product);

            product.IncreaseStock(stockAmount);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<ProductDetailDTO> GetProductDetailDTOAsync(int productId,CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.GetByIdProductDetailsAsync(productId, cancellationToken);

            NullCheck(product);

            return new ProductDetailDTO
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                CategoryId = product.CategoryId,
                CategoryName = product.Category is null ? "Uncategorized" : product.Category.Name,
                Stock = product.Stock,
            };
        }

        public async Task<IReadOnlyList<ProductDetailDTO>> GetProductDetailDTOsAsync(CancellationToken cancellationToken = default)
        {
            var products = await _productRepository.GetAllProductsAsync(cancellationToken);

            return products;
        }

        private static void NullCheck(Product product)
        {
            if (product is null)
                throw new ProductNotFoundException();
        }

        public async Task<GenericPaginationResult<ProductDetailDTO>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default, Expression<Func<Product, bool>>? where = null, Expression<Func<Product, object>>? order = null)
        {
            int totalCount = await _productRepository.CountAsync(cancellationToken);

            int skip = (page - 1) * pageSize;

            var products = await _productRepository.GetPagedAsync(skip,pageSize,cancellationToken, where, order, includes: product => product.Category);

            var dto = products.Select
                (
                    product => new ProductDetailDTO
                    {
                        CategoryId = product.CategoryId,
                        Price = product.Price,
                        CategoryName = product.Category is null ? "Uncategorized" : product.Category.Name,
                        Id = product.Id,
                        Name = product.Name,
                        Stock = product.Stock
                    }
                ).ToList();

            return new GenericPaginationResult<ProductDetailDTO>
            {
                PageSize = pageSize,
                CurrentPage = page,
                TotalCount = totalCount,
                Items = dto
            };
        }
    }
}
