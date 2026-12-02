using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Studio.Domain.Entities;

namespace Studio.Infrastructure.Persistence.Configurations;

/// <summary>
/// Cấu hình Fluent API cho SystemSetting.
/// </summary>
internal sealed class SystemSettingConfiguration : IEntityTypeConfiguration<SystemSetting>
{
    public void Configure(EntityTypeBuilder<SystemSetting> builder)
    {
        builder.ToTable("SystemSettings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Key)
            .IsRequired()
            .HasMaxLength(SystemSetting.KeyMaxLength);

        builder.Property(x => x.Value)
            .HasMaxLength(SystemSetting.ValueMaxLength);

        builder.Property(x => x.Description)
            .HasMaxLength(SystemSetting.DescriptionMaxLength);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc);

        builder.HasIndex(x => x.Key)
            .IsUnique()
            .HasDatabaseName("IX_SystemSettings_Key");
    }
}