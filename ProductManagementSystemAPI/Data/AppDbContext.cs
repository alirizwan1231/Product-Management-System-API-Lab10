using Microsoft.EntityFrameworkCore;
using ProductManagementSystemAPI.Models;

namespace ProductManagementSystemAPI.Data
{
    // Entity Framework Core context of the API.
    // The Products set represents the dbo.products table.
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}
