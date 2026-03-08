using Microsoft.EntityFrameworkCore;
using MyWeddingManager.Domain; 

namespace MyWeddingManager.Infrastructure;

public class MyWeddingManagerDbContext : DbContext
{
    public MyWeddingManagerDbContext(DbContextOptions<MyWeddingManagerDbContext> options)
        : base(options)
    {
    }

    public DbSet<Wedding> Weddings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Wedding>().ToTable("Wedding");
}
}
