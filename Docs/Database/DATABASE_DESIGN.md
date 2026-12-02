# THIẾT KẾ DATABASE — AI GAME STUDIO

> Cập nhật: 2026-12-02.

## 1. Chiến lược database

- Hệ quản trị: **Microsoft SQL Server** (Development: `.\SQLEXPRESS`, database `AI_GameStudio_Dev`).
- ORM: **Entity Framework Core 10** (provider `Microsoft.EntityFrameworkCore.SqlServer` 10.0.15).
- Pattern: **DbContext + Fluent API**, entity configuration tách riêng.
- Không dùng EF InMemory provider cho hành vi relational.

## 2. DbContext

- Tên: `StudioDbContext`.
- Vị trí: `Studio.Infrastructure/Persistence/StudioDbContext.cs`.
- Constructor nhận `DbContextOptions<StudioDbContext>` (DI).
- `OnModelCreating` gọi `ApplyConfigurationsFromAssembly` để nạp toàn bộ `IEntityTypeConfiguration<>` trong assembly.
- Không chứa business logic.

## 3. Entity: SystemSetting

Bảng `SystemSettings` — cấu hình hệ thống dạng khóa/giá trị.

| Thuộc tính | Kiểu | Ràng buộc |
|---|---|---|
| `Id` | `Guid` | Khóa chính |
| `Key` | `string` | Bắt buộc, tối đa 128, **duy nhất** |
| `Value` | `string?` | Nullable, tối đa 1024 |
| `Description` | `string?` | Nullable, tối đa 512 |
| `CreatedAtUtc` | `DateTime` | Bắt buộc, UTC |
| `UpdatedAtUtc` | `DateTime?` | Nullable, UTC |

### Quy tắc nghiệp vụ (Domain)

- `Key` không được rỗng/chỉ khoảng trắng.
- `Key`, `Value`, `Description` không vượt quá giới hạn độ dài.
- Vi phạm → `DomainException`.
- **Không lưu secret/API key thật** trong bảng này.

### Entity Configuration

`Studio.Infrastructure/Persistence/Configurations/SystemSettingConfiguration.cs`:

- `ToTable("SystemSettings")`.
- `Key` required + max length.
- Index duy nhất `IX_SystemSettings_Key` trên `Key`.

## 4. Naming conventions

- Bảng: dạng số nhiều PascalCase (`SystemSettings`).
- Khóa chính: `PK_<Table>`.
- Index: `IX_<Table>_<Column>`.
- Cột thời gian: hậu tố `Utc` (ví dụ `CreatedAtUtc`).

## 5. UTC policy

- Mọi mốc thời gian lưu và đọc theo **UTC**.
- Entity dùng `DateTime.UtcNow` làm mặc định khi tạo/cập nhật.
- Không lưu giờ địa phương.

## 6. Migration

- Migration đầu tiên: `InitialCreate` (20261202011315).
- Đã áp dụng lên `AI_GameStudio_Dev`.
- Chi tiết quy trình: xem `MIGRATIONS.md`.