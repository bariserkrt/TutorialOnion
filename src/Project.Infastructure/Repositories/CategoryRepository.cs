using Project.Application.Interfaces.Repository;
using Project.Domain.Entities;
using Project.Infastructure.Context;

namespace Project.Infastructure.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(OnionDbContext onionDbContext) : base(onionDbContext)
        {
        }
    }
}
