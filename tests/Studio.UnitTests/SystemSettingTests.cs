using Studio.Domain.Common;
using Studio.Domain.Entities;

namespace Studio.UnitTests;

public class SystemSettingTests
{
    private static readonly DateTime FixedNow = new(2026, 12, 2, 1, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_WithValidData_SetsProperties()
    {
        var setting = SystemSetting.Create("Theme", "Dark", "Giao diện tối", FixedNow);

        Assert.NotEqual(Guid.Empty, setting.Id);
        Assert.Equal("Theme", setting.Key);
        Assert.Equal("Dark", setting.Value);
        Assert.Equal("Giao diện tối", setting.Description);
        Assert.Equal(FixedNow, setting.CreatedAtUtc);
        Assert.Null(setting.UpdatedAtUtc);
    }

    [Fact]
    public void Create_WithDefaultDate_UsesUtcNow()
    {
        var setting = SystemSetting.Create("Theme", "Light", null, default);

        Assert.Equal(DateTimeKind.Utc, setting.CreatedAtUtc.Kind);
        Assert.True(setting.CreatedAtUtc > DateTime.MinValue);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithNullOrWhitespaceKey_Throws(string? key)
    {
        Assert.Throws<DomainException>(() => SystemSetting.Create(key!, "v", null, FixedNow));
    }

    [Fact]
    public void Create_WithTooLongKey_Throws()
    {
        var key = new string('k', SystemSetting.KeyMaxLength + 1);

        Assert.Throws<DomainException>(() => SystemSetting.Create(key, "v", null, FixedNow));
    }

    [Fact]
    public void Create_WithTooLongValue_Throws()
    {
        var value = new string('v', SystemSetting.ValueMaxLength + 1);

        Assert.Throws<DomainException>(() => SystemSetting.Create("Key", value, null, FixedNow));
    }

    [Fact]
    public void Create_WithTooLongDescription_Throws()
    {
        var description = new string('d', SystemSetting.DescriptionMaxLength + 1);

        Assert.Throws<DomainException>(() => SystemSetting.Create("Key", "v", description, FixedNow));
    }

    [Fact]
    public void SetValue_UpdatesValueAndTimestamp()
    {
        var setting = SystemSetting.Create("Theme", "Dark", null, FixedNow);
        var later = FixedNow.AddHours(1);

        setting.SetValue("Light", "Mô tả mới", later);

        Assert.Equal("Light", setting.Value);
        Assert.Equal("Mô tả mới", setting.Description);
        Assert.Equal(later, setting.UpdatedAtUtc);
    }

    [Fact]
    public void SetValue_WithTooLongValue_Throws()
    {
        var setting = SystemSetting.Create("Theme", "Dark", null, FixedNow);
        var value = new string('v', SystemSetting.ValueMaxLength + 1);

        Assert.Throws<DomainException>(() => setting.SetValue(value, null, FixedNow));
    }
}