using Microsoft.EntityFrameworkCore;

namespace Earthquakes.Data;

public class EarthquakeDbContext : DbContext
{
    public EarthquakeDbContext(DbContextOptions<EarthquakeDbContext> options)
        : base(options)
    {
    }

    public DbSet<EarthquakeEntity> Earthquakes => Set<EarthquakeEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EarthquakeEntity>(entity =>
        {
            entity.ToTable("Earthquakes");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ExternalId).IsUnique();
            entity.HasIndex(e => e.Country);
        });
    }
}