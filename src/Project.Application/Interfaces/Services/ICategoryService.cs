using Project.Application.Dtos.Category;
using Project.Application.Wrappers;
using Project.Domain.Entities;
using System.Linq.Expressions;

namespace Project.Application.Interfaces.Services
{
    public interface ICategoryService
    {
        Task UpdateCategoryAsync(UpdateCategoryDTO updateCategoryDTO, CancellationToken cancellationToken = default);
        Task DeleteCategoryAsync(int id, CancellationToken cancellationToken = default);
        Task CreateCategoryAsync(CreateCategoryDTO createCategoryDTO, CancellationToken cancellationToken = default);
        Task<DetailCategoryDTO> GetDetailCategoryDTOAsync(int id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DetailCategoryDTO>> GetCategoryDetailDTOsAsync(CancellationToken cancellationToken = default);
        Task<GenericPaginationResult<DetailCategoryDTO>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default, Expression<Func<Category, bool>>? where = null, Expression<Func<Category, object>>? order = null);
    }
}
