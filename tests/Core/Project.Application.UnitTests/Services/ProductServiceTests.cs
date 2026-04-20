using Moq;
using Project.Application.Dtos.Product;
using Project.Application.Exceptions;
using Project.Application.Interfaces.Repository;
using Project.Application.Interfaces.Services;
using Project.Application.Services;
using Project.Domain.Entities;
using System.Linq.Expressions;
using Xunit;


namespace Project.Application.UnitTests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _mockRepo;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<ICategoryRepository> _mockCategoryRepo;
        private readonly ProductService _productService;

        public ProductServiceTests()
        {
            _mockRepo = new Mock<IProductRepository>();
            _mockCategoryRepo = new Mock<ICategoryRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _productService = new ProductService(_mockRepo.Object,_mockUnitOfWork.Object,_mockCategoryRepo.Object);
        }

        [Fact]
        public async Task IncreaseStockAsync_WithValidStockValue_ShouldIncreaseStock()
        {
            //Arrange
            int increaseStockAmount = 5;
            int productId = 1;
            var fakeProduct = CreateFakeProduct(stock: 5, name: "Sokratesin savunması", price: 5444);
            
           _mockRepo.Setup(repo => repo.GetByIdAsync(productId,It.IsAny<CancellationToken>())).ReturnsAsync(fakeProduct);

            //Act
            await _productService.IncreaseStockAsync(productId,increaseStockAmount);

            //Assert
            Assert.Equal(10, fakeProduct.Stock);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DecreaseStockAsync_WithValidStockValue_ShouldDecreaseStock()
        {
            //Arrange
            int decreaseStockAmount = 5;
            int productId = 1;
            var fakeProduct = CreateFakeProduct(stock: 6, name: "Sokratesin savunması", price: 5444);

            _mockRepo.Setup(repo => repo.GetByIdAsync(productId, It.IsAny<CancellationToken>())).ReturnsAsync(fakeProduct);

            //Act
            await _productService.DecreaseStockAsync(productId, decreaseStockAmount);

            //Assert
            Assert.Equal(1, fakeProduct.Stock);

            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task IncreaseStockAsync_WithInvalidNullProduct_ShouldProductNotFoundException()
        {
            //Arrange
            int increaseStockAmount = 5;
            int productId = 1;

            Product product = null;

            _mockRepo.Setup(repo => repo.GetByIdAsync(productId, It.IsAny<CancellationToken>())).ReturnsAsync(product);


            //Act&Assert
            await Assert.ThrowsAsync<ProductNotFoundException>(() => _productService.IncreaseStockAsync(productId, increaseStockAmount));
           
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task DecreaseStockAsync_WithInvalidNullProduct_ShouldProductNotFoundException()
        {
            //Arrange
            int decreaseStockAmount = 5;
            int productId = 1;

            Product product = null;

            _mockRepo.Setup(repo => repo.GetByIdAsync(productId, It.IsAny<CancellationToken>())).ReturnsAsync(product);


            //Act&Assert
            await Assert.ThrowsAsync<ProductNotFoundException>(() => _productService.DecreaseStockAsync(productId, decreaseStockAmount));

            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task GetProductDetailResponseAsync_WithValidValue_ShouldReturnProductDetailResponseDTO()
        {
            //Arrange
            int productId = 1;
            var fakeCategory = new Category("Book");
            var fakeProduct = CreateFakeProduct(stock: 5, name: "Sokratesin savunması", price: 5444);
            
            typeof(Product)
                 .GetProperty("Category")?
                 .SetValue(fakeProduct, fakeCategory);


            _mockRepo.Setup(repo => repo.GetByIdProductDetailsAsync(productId,It.IsAny<CancellationToken>())).ReturnsAsync(fakeProduct);

            //Act
            var expected = await _productService.GetProductDetailDTOAsync(productId);

            //Assert
            Assert.Equal(fakeProduct.Name,expected.Name);
            Assert.Equal(fakeProduct.Price, expected.Price);
            Assert.Equal(fakeProduct.Stock,expected.Stock);
            Assert.Equal(fakeProduct.Category.Name, expected.CategoryName);
        }

        [Fact]
        public async Task GetProductDetailResponseAsync_WithNull_ShouldThrowProductNotFound()
        {
            //Arrange
            Product fakeProduct = null;

            _mockRepo.Setup(repo => repo.GetByIdProductDetailsAsync(0, It.IsAny<CancellationToken>())).ReturnsAsync(fakeProduct);

            //Act&Assert
            await Assert.ThrowsAsync<ProductNotFoundException>(() => _productService.GetProductDetailDTOAsync(0));   
        }

        [Fact]
        public async Task CreateProductAsync_WithValidCreateDTO_ShouldCreateProduct()
        {
            //Arrange
            var createDto = new CreateProductDTO
            {
                Price = 43,
                CategoryId = 4,
                Stock = 21,
                Name = "Kozmos"
            };

            bool isCategoryExist = true;
            Product capturedProduct = null;

            _mockRepo.Setup(repo => repo.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Callback<Product, CancellationToken>((product, token) => capturedProduct = product);

            _mockCategoryRepo.Setup(categoryRepo => categoryRepo.AnyAsync(createDto.CategoryId.Value, It.IsAny<CancellationToken>())).ReturnsAsync(isCategoryExist);


            //Act
            await _productService.CreateProductAsync(createDto);

            //Assert
            Assert.Equal(createDto.Name, capturedProduct.Name);
            Assert.Equal(createDto.Price, capturedProduct.Price);
            Assert.Equal(createDto.Stock, capturedProduct.Stock);
            Assert.Equal(createDto.CategoryId, capturedProduct.CategoryId);

            _mockRepo.Verify(repo => repo.AddAsync(capturedProduct, It.IsAny<CancellationToken>()), Times.Once);
            _mockUnitOfWork.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreateProductAsync_WithNullCreateDTO_ShouldThrowNullCreateProductDTO() 
        {
            //Arrange
            CreateProductDTO dto = null;

            //Act&Assert
            await Assert.ThrowsAsync<NullCreateProductDto>(() => _productService.CreateProductAsync(dto));

            _mockRepo.Verify(repo => repo.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
            _mockUnitOfWork.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UpdateProductAsync_WithValidUpdateDTO_ShouldUpdateProduct()
        {
            //Arrange
            UpdateProductDTO updateProductDTO = new UpdateProductDTO
            {
                CategoryId = 1,
                Name = "Kozmos",
                Price = 13,
                Stock = 5,
                Id = 1
            };
            bool isCategoryExist = true;
            Product fakeProduct = CreateFakeProduct(stock: 3, name: "Sokratesin savunmas", price: 555);

            _mockRepo.Setup(repo => repo.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(fakeProduct);
            _mockCategoryRepo.Setup(categoryRepo => categoryRepo.AnyAsync(updateProductDTO.CategoryId.Value, It.IsAny<CancellationToken>())).ReturnsAsync(isCategoryExist);
            //Act
            await _productService.UpdateProductAsync(updateProductDTO);

            //Assert
            Assert.Equal(updateProductDTO.Name, fakeProduct.Name);
            Assert.Equal(updateProductDTO.Price, fakeProduct.Price);
            Assert.Equal(updateProductDTO.Stock, fakeProduct.Stock);
            Assert.Equal(updateProductDTO.CategoryId, fakeProduct.CategoryId);

            _mockUnitOfWork.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateProductAsync_WithNullUpdateDTO_ShouldThrowNullUpdateProductDTO()
        {
            //Arrange
            UpdateProductDTO dto = null;

            //Act&Assert
            await Assert.ThrowsAsync<NullUpdateProductDto>(() => _productService.UpdateProductAsync(dto));

            _mockUnitOfWork.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task DeleteProductAsync_WithNull_ShouldThrowProductNotFound()
        {
            //Arrange
            Product product = null;

            _mockRepo.Setup(repo => repo.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(product);

            //Act&Assert
            await Assert.ThrowsAsync<ProductNotFoundException>(() => _productService.DeleteProductAsync(0));

            _mockRepo.Verify(repo => repo.DeleteAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
            _mockUnitOfWork.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task DeleteProductAsync_WithValid_ShouldDeleteProduct()
        {
            var productId = 1;
            var product = CreateFakeProduct(stock: 5, name: "Sokratesin savunması", price: 4444);

            _mockRepo.Setup(repo => repo.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(product);

            await _productService.DeleteProductAsync(productId);

            _mockRepo.Verify(repo => repo.DeleteAsync(product, It.IsAny<CancellationToken>()), Times.Once);
            _mockUnitOfWork.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()),Times.Once);
        }

        [Fact]
        public async Task GetProductDetailDTOsAsync_WithValid_ShouldReturnDTOList()
        {
            //Arrange
            List<ProductDetailDTO> dtos = new List<ProductDetailDTO>
            {
                new ProductDetailDTO { CategoryId = 1 , CategoryName = "Book" , Id = 1, Name = "Sokratesin savunması" , Price = 544 , Stock = 5},
                new ProductDetailDTO { CategoryId = 1 , CategoryName = "Book" , Id = 2, Name = "Sokratesin savunması1" , Price = 5441 , Stock = 51},
                new ProductDetailDTO { CategoryId = 2 , CategoryName = "Electronic" , Id = 1, Name = "Laptop" , Price = 544 , Stock = 5},
            };

            _mockRepo.Setup(repo => repo.GetAllProductsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(dtos);

            //Act
            var expected = await _productService.GetProductDetailDTOsAsync();

            //Assert
            _mockRepo.Verify(repo => repo.GetAllProductsAsync(It.IsAny<CancellationToken>()), Times.Once);

            Assert.Equal(dtos[1], expected[1]);
        }

        [Fact]
        public async Task GetPagedAsync_WithValidValues_ShouldReturnPaginationResult() 
        {
            int page = 1;
            int pageSize = 5;
            int totalCount = 3;

            var category = new Category(name: "Book");

            var products = new List<Product>
            {
                new Product(stock:1,name:"sokratesin savunması",price:44),
                new Product(stock:1,name:"sokratesin savunması1",price:42),
                new Product(stock:1,name:"sokratesin savunması2",price:43),
            };

            typeof(Product).GetProperty("Category")?.SetValue(products[0],category);
            typeof(Product).GetProperty("Category")?.SetValue(products[1], category);
            typeof(Product).GetProperty("Category")?.SetValue(products[2], category);

            _mockRepo.Setup(repo => repo.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(3);

            _mockRepo.Setup(repo => repo.GetPagedAsync
            (
            It.IsAny<int>(),
            It.IsAny<int>(),
            It.IsAny<CancellationToken>(),
            It.IsAny<Expression<Func<Product, bool>>>(),
            It.IsAny<Expression<Func<Product, object>>>(),
            It.IsAny<Expression<Func<Product, object>>[]>()
            ))
            .ReturnsAsync(products);

            var result = await _productService.GetPagedAsync(page, pageSize);

            var item = result.Items.First();

            Assert.Equal(category.Name, item.CategoryName);
            Assert.Equal(products[0].Name, item.Name);
            Assert.Equal(products[0].Price, item.Price);
            Assert.Equal(products[0].Stock, item.Stock);
        }

        private Product CreateFakeProduct(int stock, string name, decimal price) => new Product(stock, name, price);
    }
}
