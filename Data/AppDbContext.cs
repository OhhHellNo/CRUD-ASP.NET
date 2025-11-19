using FinalCrud.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalCrud.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)

    {
        public DbSet<Products> Products { get; set; }
    }
}
