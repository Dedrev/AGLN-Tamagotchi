using Microsoft.EntityFrameworkCore;
using AGLN_Tamagotchi.Model;

namespace AGLN_Tamagotchi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Player> Players => Set<Player>();

    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }

    private void UpdateTimestamps()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State is EntityState.Added or EntityState.Modified)
            {
                if (entry.Metadata.FindProperty(nameof(Player.LastUpdatedAt)) != null)
                {
                    entry.Property(nameof(Player.LastUpdatedAt)).CurrentValue = now;
                }
            }
        }
    }
}

