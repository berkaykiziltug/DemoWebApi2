using DemoWebApi2.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoWebApi2.Context
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Character> Characters { get; set; }
    }
}
