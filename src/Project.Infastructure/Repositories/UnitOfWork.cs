using Project.Application.Interfaces.Services;
using Project.Infastructure.Context;

namespace Project.Infastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly OnionDbContext _context;

        public UnitOfWork(OnionDbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
