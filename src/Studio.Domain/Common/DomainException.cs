namespace Studio.Domain.Common;

/// <summary>
/// Ngoại lệ nghiệp vụ chung của tầng Domain.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}