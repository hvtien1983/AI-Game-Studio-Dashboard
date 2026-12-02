using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Studio.Application;
using Studio.Infrastructure;
using Studio.Infrastructure.Persistence;

namespace Studio.IntegrationTests;

/// <summary>
/// Kiểm thử DI có thể resolve các dịch vụ của Application và Infrastructure.
/// Không mở kết nối SQL Server thật.
/// </summary>
public class DependencyInjectionTests
{
    private static IConfiguration BuildConfiguration(string? connectionString)
    {
        var settings = new Dictionary<string, string?>
        {
            [ConnectionStringResolver.DefaultConnectionKey] = connectionString
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(settings!)
            .Build();
    }

    [Fact]
    public void AddApplication_DoesNotThrow()
    {
        var services = new ServiceCollection();
        services.AddApplication();

        var provider = services.BuildServiceProvider();
        Assert.NotNull(provider);
    }

    [Fact]
    public void AddInfrastructure_RegistersStudioDbContext()
    {
        var services = new ServiceCollection();
        var configuration = BuildConfiguration("Server=localhost;Database=StudioTest;Trusted_Connection=False;");
        services.AddInfrastructure(configuration);

        var provider = services.BuildServiceProvider();
        var scope = provider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<StudioDbContext>();

        Assert.NotNull(dbContext);
    }

    [Fact]
    public void AddInfrastructure_ThrowsWhenConnectionStringMissing()
    {
        var services = new ServiceCollection();
        var configuration = BuildConfiguration(null);

        Assert.Throws<InfrastructureConfigurationException>(() => services.AddInfrastructure(configuration));
    }
}