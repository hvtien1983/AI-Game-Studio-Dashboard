using Microsoft.Extensions.Configuration;

namespace Studio.Infrastructure.Persistence;

/// <summary>
/// Phân giải connection string từ cấu hình theo thứ tự ưu tiên:
/// 1. ConnectionStrings:DefaultConnection (khớp User Secrets hiện có).
/// 2. ConnectionStrings:StudioDatabase (theo đặc tả Foundation A).
/// </summary>
public static class ConnectionStringResolver
{
    public const string DefaultConnectionKey = "ConnectionStrings:DefaultConnection";
    public const string StudioDatabaseKey = "ConnectionStrings:StudioDatabase";

    public static string Resolve(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = configuration[DefaultConnectionKey];
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            connectionString = configuration[StudioDatabaseKey];
        }

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InfrastructureConfigurationException(
                $"Không tìm thấy connection string. Vui lòng cấu hình '{DefaultConnectionKey}' " +
                $"(hoặc '{StudioDatabaseKey}') trong User Secrets (Development) " +
                "hoặc Environment Variables (Production).");
        }

        return connectionString;
    }
}