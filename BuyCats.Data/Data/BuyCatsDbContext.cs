using BuyCats.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace BuyCats.Data.Data;

public class BuyCatsDbContext : DbContext
{
    public BuyCatsDbContext(DbContextOptions<BuyCatsDbContext> options) : base(options)
    {
    }

    public DbSet<Cat> Cats { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Apply all configurations from the current assembly
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Automatically set UpdatedAt for modified entities
        var entries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Modified && e.Entity is Cat);

        foreach (var entry in entries)
        {
            if (entry.Entity is Cat cat)
            {
                cat.UpdatedAt = DateTime.UtcNow;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}