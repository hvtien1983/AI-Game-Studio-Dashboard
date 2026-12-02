# MIGRATIONS — AI GAME STUDIO

> Cập nhật: 2026-12-02.

## 1. Cài dotnet-ef

Dự án dùng **local tool manifest** (`dotnet-tools.json`) để tái lập môi trường:

```powershell
# Khôi phục tool đã khai báo
dotnet tool restore

# Kiểm tra phiên bản
dotnet dotnet-ef --version
```

> Không cài global tool nếu không cần thiết.

## 2. Tạo migration

Migration được tạo trong `Studio.Infrastructure`, dùng chính project làm startup (có `DesignTimeDbContextFactory`):

```powershell
dotnet dotnet-ef migrations add <TenMigration> `
  --project src/Studio.Infrastructure/Studio.Infrastructure.csproj `
  --startup-project src/Studio.Infrastructure/Studio.Infrastructure.csproj `
  --output-dir Persistence/Migrations
```

## 3. Xem migration

```powershell
dotnet dotnet-ef migrations list `
  --project src/Studio.Infrastructure/Studio.Infrastructure.csproj `
  --startup-project src/Studio.Infrastructure/Studio.Infrastructure.csproj
```

## 4. Áp dụng migration (Development)

Cách A — dùng connection string từ biến môi trường (không lộ mật khẩu trong lệnh):

```powershell
# Lấy connection string từ User Secrets và set vào phiên hiện tại
$p = Join-Path $env:APPDATA "Microsoft\UserSecrets\<UserSecretsId>\secrets.json"
$c = Get-Content $p -Raw | ConvertFrom-Json
$env:ConnectionStrings__DefaultConnection = $c.'ConnectionStrings:DefaultConnection'

dotnet dotnet-ef database update `
  --project src/Studio.Infrastructure/Studio.Infrastructure.csproj `
  --startup-project src/Studio.Infrastructure/Studio.Infrastructure.csproj

$env:ConnectionStrings__DefaultConnection = $null
```

Cách B — chạy từ Web (có User Secrets sẵn) nếu Web đã reference package Design.

> Chỉ áp dụng lên `AI_GameStudio_Dev`. **Không** chạy trên Production trong giai đoạn này.

## 5. Rollback migration

```powershell
# Quay về migration trước đó
dotnet dotnet-ef migrations remove `
  --project src/Studio.Infrastructure/Studio.Infrastructure.csproj `
  --startup-project src/Studio.Infrastructure/Studio.Infrastructure.csproj
```

Lệnh `migrations remove` chỉ gỡ migration chưa áp dụng. Với migration đã áp dụng, cần `database update <TenMigrationTruoc>` để rollback an toàn.

## 6. Cảnh báo Production

- KHÔNG chạy migration lên Production khi chưa có phê duyệt.
- KHÔNG DROP/reset database.
- Luôn sao lưu trước khi thay đổi cấu trúc.
- Kiểm tra điều khoản & quyền trước khi thao tác.