using ASPWebAPI.Model;
using Microsoft.EntityFrameworkCore;

namespace ASPWebAPI
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; }
        // Add your DbSets (table mappings) here
        // Example:
        // public DbSet<Employee> Employees { get; set; }
    }
}
