using Microsoft.EntityFrameworkCore;
using Studio.Domain.Entities;

namespace Studio.Infrastructure.Persistence;

/// <summary>
/// DbContext chính của AI Game Studio.
/// Chỉ chứa cấu hình ánh xạ, không chứa business logic.
/// </summary>
public sealed class StudioDbContext : DbContext
{
    public StudioDbContext(DbContextOptions<StudioDbContext> options) : base(options)
    {
    }

    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StudioDbContext).Assembly);
    }
}