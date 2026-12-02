using Microsoft.Extensions.DependencyInjection;

namespace Studio.Application;

/// <summary>
/// Đăng ký các dịch vụ của tầng Application.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Đăng ký use case / application service tại đây khi có nhu cầu thực tế.
        return services;
    }
}