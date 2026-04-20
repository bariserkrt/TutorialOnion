using Microsoft.EntityFrameworkCore;
using Project.Application.Interfaces.Repository;
using Project.Domain.Entities;
using Project.Infastructure.Context;
using System.Linq.Expressions;

namespace Project.Infastructure.Repositories
{
    public abstract class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly OnionDbContext _onionDbContext;
        protected readonly DbSet<T> _entity;

        protected GenericRepository(OnionDbContext onionDbContext)
        {
            _onionDbContext = onionDbContext;
            _entity = _onionDbContext.Set<T>();
        }

        public async Task AddAsync(T Entity, CancellationToken cancellation = default)
        {
            await _entity.AddAsync(Entity, cancellation);
        }

        public Task DeleteAsync(T Entity, CancellationToken cancellation = default)
        {
            _entity.Remove(Entity);

            return Task.CompletedTask;
        }

        public async Task<T?> GetByIdAsync(int id, CancellationToken cancellation = default)
        {
            return await _entity.FirstOrDefaultAsync(entity => entity.Id == id,cancellation);
        }

        public Task UpdateAsync(T Entity, CancellationToken cancellation = default)
        {
            _entity.Update(Entity);
            return Task.CompletedTask;
        }

        public async Task<bool> AnyAsync(int id,CancellationToken cancellationToken = default)
        {
           return await _entity.AnyAsync(entity => entity.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyList<T>> GetAllWithNoIncludeAsync(CancellationToken cancellationToken = default)
        {
            return await _entity.ToListAsync(cancellationToken);
        }

        public async Task<int> CountAsync(CancellationToken cancellationToken = default)
        {
            return await _entity.CountAsync();
        }

        public async Task<IReadOnlyList<T>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default, Expression<Func<T, bool>> where = null, Expression<Func<T, object>> order = null, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _entity.AsNoTracking();

            if (where is not null) 
                query = query.Where(where);
            
            if(includes is not null) 
            {
                foreach (var item in includes)
                {
                    query = query.Include(item);
                }
            }

            if (order is not null)
                query = query.OrderBy(order);

            return await query.Skip(page).Take(pageSize).ToListAsync(cancellationToken);
        }
    }
}
