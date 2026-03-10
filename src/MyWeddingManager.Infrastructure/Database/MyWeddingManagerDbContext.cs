using Microsoft.EntityFrameworkCore;
using MyWeddingManager.Domain;
using MyWeddingManager.Domain.constants;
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
    public DbSet<Table> Tables { get; set; }
    public DbSet<Expense> Expenses { get; set; }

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

            entity.HasMany(e => e.Expenses)
                .WithOne(e => e.Wedding)
                .HasForeignKey(e => e.IdWedding)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Tables)
                .WithOne(e => e.Wedding)
                .HasForeignKey(e => e.IdWedding)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Partners)
                .WithOne(e => e.Wedding)
                .HasForeignKey(e => e.IdWedding)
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

            entity.HasOne(g => g.Table)
            .WithMany(t => t.Guests)
            .HasForeignKey(g => g.IdTable)
            .OnDelete(DeleteBehavior.NoAction);

        });

        // Expense
        modelBuilder.Entity<Expense>(entity =>
        {
            entity.ToTable("Expense", t =>
            {
                t.HasCheckConstraint(
                    "CK_Partner_Status",
                    "Status IN ('paid', 'unpaid')"
                );
            });

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            entity.Property(e => e.PaymentDueDate);

            entity.Property(e => e.IdWedding)
                .IsRequired();

            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue(ExpenseStatus.Unpaid);

            entity.HasOne(e => e.Wedding)
                .WithMany(w => w.Expenses)
                .HasForeignKey(e => e.IdWedding)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Partner)
                .WithMany()
                .HasForeignKey(e => e.IdPartner)
                .OnDelete(DeleteBehavior.NoAction);

        });

        // Table
        modelBuilder.Entity<Table>(entity =>
        {
            entity.ToTable("Table");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.IdWedding)
                .IsRequired();

            entity.HasOne(t => t.Wedding)
                .WithMany(w => w.Tables)
                .HasForeignKey(t => t.IdWedding)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(t => t.Guests)
                 .WithOne(g => g.Table)
                 .HasForeignKey(g => g.IdTable)
                 .OnDelete(DeleteBehavior.NoAction);

        });

        // Partner
        modelBuilder.Entity<Partner>(entity =>
        {
            entity.ToTable("Partner", t =>
            {
                t.HasCheckConstraint(
                    "CK_Partner_Role",
                    "Role IN ('bride', 'groom')"
                );
            });

            entity.HasKey(p => p.Id);

            entity.Property(p => p.Firstname)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.Lastname)
                .HasMaxLength(100);

            entity.Property(p => p.Role)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(p => p.Wedding)
                .WithMany(w => w.Partners)
                .HasForeignKey(p => p.IdWedding)
                .OnDelete(DeleteBehavior.Cascade);

        });

    }
}
