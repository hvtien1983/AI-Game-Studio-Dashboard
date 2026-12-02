namespace Studio.Infrastructure.Persistence;

/// <summary>
/// Ngoại lệ cấu hình hạ tầng (ví dụ thiếu connection string).
/// </summary>
public sealed class InfrastructureConfigurationException : Exception
{
    public InfrastructureConfigurationException(string message) : base(message)
    {
    }
}