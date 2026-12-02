using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Studio.Infrastructure.Persistence;

/// <summary>
/// Factory chỉ dùng cho công cụ thiết kế (dotnet-ef).
/// Ưu tiên đọc connection string từ biến môi trường ConnectionStrings__DefaultConnection
/// (hoặc ConnectionStrings__StudioDatabase) để phục vụ database update.
/// Nếu không có, dùng placeholder (chỉ đủ để scaffold migration, không kết nối thật).
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<StudioDbContext>
{
    public StudioDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable(ConnectionStringResolver.DefaultConnectionKey.Replace(":", "__"))
            ?? Environment.GetEnvironmentVariable(ConnectionStringResolver.StudioDatabaseKey.Replace(":", "__"))
            ?? "Server=localhost;Database=StudioDesignTime;Trusted_Connection=False;";

        var options = new DbContextOptionsBuilder<StudioDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new StudioDbContext(options);
    }
}