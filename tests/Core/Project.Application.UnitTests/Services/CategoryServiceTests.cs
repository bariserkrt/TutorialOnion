using Moq;
using Project.Application.Dtos.Category;
using Project.Application.Exceptions;
using Project.Application.Interfaces.Repository;
using Project.Application.Interfaces.Services;
using Project.Application.Services;
using Project.Domain.Entities;
using Xunit;

namespace Project.Application.UnitTests.Services
{
    public class CategoryServiceTests
    {
        private readonly Mock<ICategoryRepository> _mockCategoryRepository;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly CategoryService _categoryService;
        public CategoryServiceTests()
        {
            _mockCategoryRepository = new Mock<ICategoryRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _categoryService = new CategoryService(_mockCategoryRepository.Object, _mockUnitOfWork.Object);
        }


        [Fact]
        public async Task CreateCategoryAsync_WithValidValue_ShouldCreateCategory()
        {
            //Arrange
            CreateCategoryDTO createCategoryDTO = new() { Name = "Book" };
            Category capturedCategory = null;

            _mockCategoryRepository.Setup(repo => repo.AddAsync(It.IsAny<Category>(),It.IsAny<CancellationToken>()))
                .Callback<Category,CancellationToken>((category , token) =>  capturedCategory = category);

            //Act
            await _categoryService.CreateCategoryAsync(createCategoryDTO);

            //Assert
            Assert.Equal(createCategoryDTO.Name, capturedCategory.Name);
            _mockCategoryRepository.Verify(repo => repo.AddAsync(capturedCategory, It.IsAny<CancellationToken>()), Times.Once);
            _mockUnitOfWork.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreateCategoryAsync_WithNull_ShouldThrowNullDTO()
        {
            //Arrange
            CreateCategoryDTO dto = null;

            //Act&Assert
            await Assert.ThrowsAsync<NullCreateCategoryDtoException>(() => _categoryService.CreateCategoryAsync(dto));

            _mockCategoryRepository.Verify(repo => repo.AddAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()), Times.Never);
            _mockUnitOfWork.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task DeleteCategoryAsync_WithValidValue_ShouldDeleteCategory() 
        {
            //Arrange
            int categoryId = 1;
            Category category = new(name: "Book");

            _mockCategoryRepository.Setup(repo => repo.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(category);

            //Act
            await _categoryService.DeleteCategoryAsync(categoryId);

            //Assert
            _mockCategoryRepository.Verify(repo => repo.GetByIdAsync(categoryId,It.IsAny<CancellationToken>()), Times.Once);
            _mockCategoryRepository.Verify(repo => repo.DeleteAsync(category, It.IsAny<CancellationToken>()), Times.Once);
            _mockUnitOfWork.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DeleteCategoryAsync_WithNull_ShouldThrowCategoryNotFound() 
        {
            //Arrange
            int categoryId = 1;
            Category category = null;

            _mockCategoryRepository.Setup(repo => repo.GetByIdAsync(categoryId, It.IsAny<CancellationToken>())).ReturnsAsync(category);

            //Act&Assert
            await Assert.ThrowsAsync<CategoryNotFoundException>(() => _categoryService.DeleteCategoryAsync(categoryId));

            _mockCategoryRepository.Verify(repo => repo.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()), Times.Once);
            _mockCategoryRepository.Verify(repo => repo.DeleteAsync(category, It.IsAny<CancellationToken>()), Times.Never);
            _mockUnitOfWork.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UpdateCategoryAsync_WithNullDto_ShouldThrowNullDTO()
        {
            //Arrange
            UpdateCategoryDTO dto = null;

            //Act&Assert
            await Assert.ThrowsAsync<NullUpdateCategoryDtoException>(() => _categoryService.UpdateCategoryAsync(dto));

            _mockCategoryRepository.Verify(repo => repo.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
            _mockUnitOfWork.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UpdateCategoryAsync_WithNullCategory_ShouldThrowNotFoundCategory()
        {
            //Arrange
            UpdateCategoryDTO dto = new UpdateCategoryDTO { Id = 1, Name = "Book" };
            Category category = null;

            _mockCategoryRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(category);

            //Act&Assert
            await Assert.ThrowsAsync<CategoryNotFoundException>(() => _categoryService.UpdateCategoryAsync(dto));

            _mockCategoryRepository.Verify(repo => repo.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Once);

            _mockUnitOfWork.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UpdateCategoryAsync_WithValidValue_ShouldUpdateCategory()
        {
            //Arrange
            int categoryId = 1;
            UpdateCategoryDTO dto = new UpdateCategoryDTO { Id = 1, Name = "Book" };
            Category category = new Category(name: "Electronic");

            _mockCategoryRepository.Setup(repo => repo.GetByIdAsync(categoryId, It.IsAny<CancellationToken>())).ReturnsAsync(category);

            //Act
            await _categoryService.UpdateCategoryAsync(dto);

            //Assert
            Assert.Equal(dto.Name, category.Name);
            _mockCategoryRepository.Verify(repo => repo.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()), Times.Once);
            _mockUnitOfWork.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetDetailCategoryDTOAsync_WithValidValue_ShouldReturnDTO()
        {
            //Arrange
            int categoryId = 1;
            Category category = new(name: "book");

            _mockCategoryRepository.Setup(repo => repo.GetByIdAsync(categoryId, It.IsAny<CancellationToken>())).ReturnsAsync(category);

            //Act
            var resultDto = await _categoryService.GetDetailCategoryDTOAsync(categoryId);

            //Assert
            Assert.Equal(resultDto.Name, category.Name);
        }

        [Fact]
        public async Task GetDetailCategoryDTOAsync_WithNull_ShouldCategoryNotFound()
        {
            //Arrange
            Category category = null;

            _mockCategoryRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(category);

            //Act&Assert
            await Assert.ThrowsAsync<CategoryNotFoundException>(() => _categoryService.GetDetailCategoryDTOAsync(1));
        }
    }
}
