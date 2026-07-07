using Microsoft.EntityFrameworkCore;

namespace EnterbridgeCaseStudy.Data
{
    public class AppDbContext : DbContext 
    {
        public DbSet<Order> Orders => Set<Order>();

        public DbSet<OrderLine> OrderLines => Set<OrderLine>();

        public DbSet<User> Users => Set<User>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
    }
}
