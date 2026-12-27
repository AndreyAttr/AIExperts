using Microsoft.EntityFrameworkCore;

namespace AIExperts.BC.StageConfiguration.Repositories;

internal sealed class StageConfigurationDbContext(DbContextOptions<StageConfigurationDbContext> options)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("StageConfiguration");
    }
}
