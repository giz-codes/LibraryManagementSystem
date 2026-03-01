using Library.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.DataAccess.Context;

public class AppDbContext : DbContext
{
   
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

   
    public DbSet<Book> Books { get; set; }
}
