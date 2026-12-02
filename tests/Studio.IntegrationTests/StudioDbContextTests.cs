using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Studio.Domain.Entities;
using Studio.Infrastructure.Persistence;

namespace Studio.IntegrationTests;

/// <summary>
/// Kiểm thử DbContext và entity configuration bằng SQLite in-memory.
/// Không dùng EF InMemory provider; SQLite hỗ trợ hành vi relational (unique index...).
/// </summary>
public class StudioDbContextTests
{
    private static SqliteConnection CreateOpenConnection()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        return connection;
    }

    private static StudioDbContext CreateContext(SqliteConnection connection)
    {
        var options = new DbContextOptionsBuilder<StudioDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new StudioDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    [Fact]
    public async Task CanPersistAndQuerySystemSetting()
    {
        await using var connection = CreateOpenConnection();
        await using var context = CreateContext(connection);

        var setting = SystemSetting.Create("Theme", "Dark", "Giao diện", DateTime.UtcNow);
        context.SystemSettings.Add(setting);
        await context.SaveChangesAsync();

        var loaded = await context.SystemSettings.SingleAsync(x => x.Key == "Theme");
        Assert.Equal("Dark", loaded.Value);
        Assert.Equal(setting.Id, loaded.Id);
    }

    [Fact]
    public async Task UniqueKeyConstraint_ThrowsOnDuplicate()
    {
        await using var connection = CreateOpenConnection();
        await using var context = CreateContext(connection);

        context.SystemSettings.Add(SystemSetting.Create("Theme", "Dark", null, DateTime.UtcNow));
        await context.SaveChangesAsync();

        context.SystemSettings.Add(SystemSetting.Create("Theme", "Light", null, DateTime.UtcNow));

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task Model_ContainsSystemSettingEntity()
    {
        await using var connection = CreateOpenConnection();
        await using var context = CreateContext(connection);

        var entityType = context.Model.FindEntityType(typeof(SystemSetting));
        Assert.NotNull(entityType);
        Assert.Equal("SystemSettings", entityType!.GetTableName());
    }

    [Fact]
    public async Task KeyProperty_IsRequiredWithMaxLength()
    {
        await using var connection = CreateOpenConnection();
        await using var context = CreateContext(connection);

        var property = context.Model.FindEntityType(typeof(SystemSetting))!.FindProperty("Key")!;
        Assert.False(property.IsNullable);
        Assert.Equal(SystemSetting.KeyMaxLength, property.GetMaxLength());
    }
}