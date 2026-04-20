using Project.Application.Dtos.Category;
using Project.Application.Dtos.Product;
using Project.Application.Exceptions;
using Project.Application.Interfaces.Repository;
using Project.Application.Interfaces.Services;
using Project.Application.Wrappers;
using Project.Domain.Entities;
using System.Linq.Expressions;

namespace Project.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task CreateCategoryAsync(CreateCategoryDTO createCategoryDTO, CancellationToken cancellationToken = default)
        {
            if (createCategoryDTO is null)
                throw new NullCreateCategoryDtoException();

            Category category = new Category
                (
                    name: createCategoryDTO.Name
                );

            await _categoryRepository.AddAsync(category, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteCategoryAsync(int id, CancellationToken cancellationToken = default)
        {
            var category = await _categoryRepository.GetByIdAsync(id, cancellationToken);

            if (category is null)
                throw new CategoryNotFoundException();

            await _categoryRepository.DeleteAsync(category,cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<DetailCategoryDTO>> GetCategoryDetailDTOsAsync(CancellationToken cancellationToken = default)
        {
            var categories = await _categoryRepository.GetAllWithNoIncludeAsync(cancellationToken);

            return categories.Select
                (
                   category => new DetailCategoryDTO 
                   {
                      Id = category.Id,
                      Name = category.Name
                   }
                ).ToList();
        }

        public async Task<DetailCategoryDTO> GetDetailCategoryDTOAsync(int id, CancellationToken cancellationToken = default)
        {
            var category = await _categoryRepository.GetByIdAsync(id, cancellationToken);

            if (category is null)
                throw new CategoryNotFoundException();

            return new DetailCategoryDTO
            {
                Id = category.Id,
                Name = category.Name
            };
        }

        public async Task<GenericPaginationResult<DetailCategoryDTO>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default, Expression<Func<Category, bool>>? where = null, Expression<Func<Category, object>>? order = null)
        {
            int skip = (page - 1) * pageSize;

            var categories = await _categoryRepository.GetPagedAsync(skip, pageSize, cancellationToken,where,order);

            int totalCount = await _categoryRepository.CountAsync(cancellationToken);

            var dto = categories.Select
                (
                    category => new DetailCategoryDTO
                    {
                       Name = category.Name,
                       Id = category.Id
                    }
                ).ToList();

            return new GenericPaginationResult<DetailCategoryDTO>
            {
                PageSize = pageSize,
                CurrentPage = page,
                TotalCount = totalCount,
                Items = dto
            };
        }

        public async Task UpdateCategoryAsync(UpdateCategoryDTO updateCategoryDTO, CancellationToken cancellationToken = default)
        {
            if (updateCategoryDTO is null)
                throw new NullUpdateCategoryDtoException();

            var category = await _categoryRepository.GetByIdAsync(updateCategoryDTO.Id, cancellationToken);

            if (category is null)
                throw new CategoryNotFoundException();

            category.ChangeName(updateCategoryDTO.Name);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
