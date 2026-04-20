using Project.Domain.Entities;
using System.Linq.Expressions;

namespace Project.Application.Interfaces.Repository
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<bool> AnyAsync(int id,CancellationToken cancellationToken = default);
        Task AddAsync(T Entity, CancellationToken cancellation = default);
        Task UpdateAsync(T Entity, CancellationToken cancellation = default);
        Task DeleteAsync(T Entity, CancellationToken cancellation = default);
        Task<T?> GetByIdAsync(int id, CancellationToken cancellation = default);
        Task<IReadOnlyList<T>> GetAllWithNoIncludeAsync(CancellationToken cancellationToken = default);
        Task<int> CountAsync(CancellationToken cancellationToken = default); 
        Task<IReadOnlyList<T>> GetPagedAsync(int page,int pageSize,CancellationToken cancellationToken = default,Expression<Func<T,bool>> where = null,Expression<Func<T,object>> order = null,params Expression<Func<T, object>>[] includes);
    }
}
