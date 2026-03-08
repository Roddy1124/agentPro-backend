using Microsoft.EntityFrameworkCore;
using MyWeddingManager.Domain;
using MyWeddingManager.Domain.Entities;

namespace MyWeddingManager.Infrastructure;

public class MyWeddingManagerDbContext : DbContext
{
    public MyWeddingManagerDbContext(DbContextOptions<MyWeddingManagerDbContext> options)
        : base(options)
    {
    }

    public DbSet<Wedding> Weddings { get; set; }
    public DbSet<Guest> Guests { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Wedding
        modelBuilder.Entity<Wedding>(entity =>
        {
            entity.ToTable("Wedding");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Date);

            entity.HasMany(e => e.Guests)
                .WithOne(g => g.Wedding)
                .HasForeignKey(g => g.IdWedding)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Guest
        modelBuilder.Entity<Guest>(entity =>
        {
            entity.ToTable("Guest", t =>
            {
                t.HasCheckConstraint(
                    "CK_Guest_Status",
                    "Status IN ('present', 'maybe', 'not_present')"
                );
            });

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Firstname)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Lastname)
                .HasMaxLength(100);

            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue(GuestStatus.Maybe);


        });
    }
}
