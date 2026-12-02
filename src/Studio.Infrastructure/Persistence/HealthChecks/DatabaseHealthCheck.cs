using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Studio.Infrastructure.Persistence.HealthChecks;

/// <summary>
/// Kiểm tra khả năng kết nối tới database.
/// Không tiết lộ connection string hay thông tin nhạy cảm.
/// </summary>
public sealed class DatabaseHealthCheck : IHealthCheck
{
    private readonly StudioDbContext _dbContext;

    public DatabaseHealthCheck(StudioDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var canConnect = await _dbContext.Database.CanConnectAsync(cancellationToken);
            return canConnect
                ? HealthCheckResult.Healthy("Kết nối database thành công.")
                : HealthCheckResult.Unhealthy("Không thể kết nối tới database.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Lỗi khi kiểm tra kết nối database.", ex);
        }
    }
}