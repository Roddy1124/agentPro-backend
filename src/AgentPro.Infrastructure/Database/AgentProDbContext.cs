
using Microsoft.EntityFrameworkCore;
using AgentPro.Domain.Entities;
using AgentPro.Infrastructure.Constants;
using System.Reflection;

namespace AgentPro.Infrastructure.Database;

public class AgentProDbContext(
    DbContextOptions<AgentProDbContext> options)
    : DbContext(options)
{
    public DbSet<Agent> Agents { get; set; }
    public DbSet<Player> Players { get; set; }
    public DbSet<PlayerStats> PlayerStats { get; set; }
    public DbSet<PlayerContract> PlayerContracts { get; set; }
    public DbSet<Club> Clubs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Agent
        modelBuilder.Entity<Agent>(entity =>
        {
            entity.ToTable("Agent");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(SqlLenghts.Large);

            entity.Property(e => e.Surname)
                .IsRequired()
                .HasMaxLength(SqlLenghts.Large);
        });

        // Player
        modelBuilder.Entity<Player>(entity =>
        {
            entity.ToTable("Player");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.FirstName)
                .IsRequired(false)
                .HasMaxLength(SqlLenghts.Large);

            entity.Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(SqlLenghts.Large);

            entity.Property(e => e.Height)
                .HasMaxLength(SqlLenghts.ExtraSmall);

            entity.Property(e => e.Weight)
                .HasMaxLength(SqlLenghts.ExtraSmall);

            entity.Property(e => e.PreferredFoot)
                .IsRequired(false)
                .HasConversion<string>()
                .HasMaxLength(SqlLenghts.Small);

            entity.Property(e => e.Nationality)
                .IsRequired()
                .HasMaxLength(SqlLenghts.Large);

            entity.Property(e => e.BirthDate)
                .IsRequired(false);
            
            entity.Property(e => e.TransferValue)
                .IsRequired(false);

            entity.Property(e => e.Position)
                .IsRequired(false)
                .HasConversion<string>()
                .HasMaxLength(SqlLenghts.Small);

            entity.Property(e => e.ExternalId)
                .IsRequired(false);

            entity.HasIndex(e => e.ExternalId)
                .IsUnique();
            
            entity.HasMany(p => p.Stats)
                .WithOne(s => s.Player)
                .HasForeignKey(s => s.PlayerId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasMany(p => p.Contracts)
                .WithOne(c => c.Player)
                .HasForeignKey(c => c.PlayerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // PlayerStats
        modelBuilder.Entity<PlayerStats>(entity =>
        {
            entity.ToTable("PlayerStats");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.NbMatchs)
                .IsRequired();

            entity.Property(e => e.NbGoals)
                .IsRequired();

            entity.Property(e => e.NbAssists)
                .IsRequired();
        });

        // PlayerContract
        modelBuilder.Entity<PlayerContract>(entity =>
        {
            entity.ToTable("PlayerContract");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.StartDate)
                .IsRequired();

            entity.Property(e => e.EndDate)
                .IsRequired();
        });

        // Club
        modelBuilder.Entity<Club>(entity =>
        {
            entity.ToTable("Club");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(SqlLenghts.Large);

            entity.Property(e => e.Country)
                .IsRequired()
                .HasMaxLength(SqlLenghts.Large);
            
            entity.Property(e => e.City)
                .IsRequired(false)
                .HasMaxLength(SqlLenghts.Large);
            
            entity.Property(e => e.Address)
                .IsRequired(false)
                .HasMaxLength(SqlLenghts.ExtraLarge);
            
            entity.Property(e => e.StadiumName)
                .IsRequired(false)
                .HasMaxLength(SqlLenghts.Large);

            entity.Property(e => e.ExternalId)
                .IsRequired(false);

            entity.HasIndex(e => e.ExternalId)
                .IsUnique();
            
            entity.HasMany(c => c.Players)
                .WithOne(p => p.Club)
                .HasForeignKey(p => p.ClubId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Global Soft Delete Filter
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(AgentProDbContext)
                    .GetMethod(
                        nameof(SetSoftDeleteFilter),
                        BindingFlags.NonPublic |
                        BindingFlags.Static)!
                    .MakeGenericMethod(entityType.ClrType);

                method.Invoke(null, new object[] { modelBuilder });
            }
        }
    }

    // Global Soft Delete Filter
    private static void SetSoftDeleteFilter<T>(ModelBuilder modelBuilder)
        where T : BaseEntity
    {
        modelBuilder.Entity<T>()
            .HasQueryFilter(e => !e.IsDeleted);
    }

    // SaveChangesAsync
    public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.SoftDelete();
                entry.Entity.SetUpdatedAt();
            }
            
            if (entry.State == EntityState.Added)
            {
                entry.Entity.SetCreatedAt();
            }

            // UpdatedAt
            if (entry.State == EntityState.Modified)
            {
                if (entry.Entity.UpdatedAt == null)
                {
                    entry.Entity.SetUpdatedAt();
                }

                entry.Property(e => e.CreatedAt).IsModified = false;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
