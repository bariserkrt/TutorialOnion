using Microsoft.EntityFrameworkCore;
using Project.Domain.Entities;
using Project.Infastructure.EntityConfiguration;

namespace Project.Infastructure.Context
{
    public class OnionDbContext : DbContext
    {
        public OnionDbContext(DbContextOptions options) : base(options)
        {
        }

        public OnionDbContext()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=TutorialOnion;Username=postgres;Password=allame0912");

            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration<Product>(new ProductConfiguration());
            modelBuilder.ApplyConfiguration<Category>(new CategoryConfiguration());
        }

        DbSet<Product> Products { get; set; }
        DbSet<Category> Categories { get; set; }
    }
}
