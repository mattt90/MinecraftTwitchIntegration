namespace MinecraftTwitchIntegration.Data;

using Microsoft.EntityFrameworkCore;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }

    public DbSet<VaultSession> VaultSessions { get; set; }
    public DbSet<VaultRun> VaultRuns { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VaultSession>();
        modelBuilder.Entity<VaultRun>();
    }
}
