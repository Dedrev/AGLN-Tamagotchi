using Microsoft.EntityFrameworkCore;
using AGLN_Tamagotchi.Model;

namespace AGLN_Tamagotchi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Player> Players => Set<Player>();
}

