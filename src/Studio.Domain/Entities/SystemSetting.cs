using Studio.Domain.Common;

namespace Studio.Domain.Entities;

/// <summary>
/// Cấu hình hệ thống dạng khóa/giá trị.
/// Không lưu secret/API key thật trong bảng này.
/// </summary>
public sealed class SystemSetting
{
    public const int KeyMaxLength = 128;
    public const int ValueMaxLength = 1024;
    public const int DescriptionMaxLength = 512;

    private SystemSetting()
    {
    }

    public Guid Id { get; private set; }
    public string Key { get; private set; } = string.Empty;
    public string? Value { get; private set; }
    public string? Description { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    public static SystemSetting Create(string key, string? value, string? description, DateTime createdAtUtc)
    {
        ValidateKey(key);
        ValidateValue(value);
        ValidateDescription(description);

        return new SystemSetting
        {
            Id = Guid.NewGuid(),
            Key = key,
            Value = value,
            Description = description,
            CreatedAtUtc = createdAtUtc == default ? DateTime.UtcNow : createdAtUtc,
            UpdatedAtUtc = null
        };
    }

    public void SetValue(string? value, string? description, DateTime updatedAtUtc)
    {
        ValidateValue(value);
        ValidateDescription(description);

        Value = value;
        Description = description;
        UpdatedAtUtc = updatedAtUtc == default ? DateTime.UtcNow : updatedAtUtc;
    }

    private static void ValidateKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new DomainException("SystemSetting.Key không được để trống.");
        }

        if (key.Length > KeyMaxLength)
        {
            throw new DomainException($"SystemSetting.Key không được vượt quá {KeyMaxLength} ký tự.");
        }
    }

    private static void ValidateValue(string? value)
    {
        if (value is not null && value.Length > ValueMaxLength)
        {
            throw new DomainException($"SystemSetting.Value không được vượt quá {ValueMaxLength} ký tự.");
        }
    }

    private static void ValidateDescription(string? description)
    {
        if (description is not null && description.Length > DescriptionMaxLength)
        {
            throw new DomainException($"SystemSetting.Description không được vượt quá {DescriptionMaxLength} ký tự.");
        }
    }
}