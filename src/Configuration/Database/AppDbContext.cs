using Microsoft.EntityFrameworkCore;

namespace AGLN_Tamagotchi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Test> Pets => Set<Test>();
}

public class Test
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
