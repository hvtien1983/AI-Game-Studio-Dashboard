# FOUNDATION SETUP — AI GAME STUDIO

> Hướng dẫn chuẩn bị môi trường và lệnh thường dùng. Cập nhật: 2026-12-02.

## 1. Yêu cầu môi trường

- Windows 11.
- .NET SDK 10 (đã có 10.0.404).
- SQL Server (`.\SQLEXPRESS`) + database `AI_GameStudio_Dev`.
- VS Code.

## 2. Làm việc đúng thư mục gốc

Trước khi chạy `dotnet new/add/sln` hoặc migration, kiểm tra:

```powershell
Get-Location
# Phải là D:\HVTIEN\DEV\VibeCoding\Projects\AI-Game-Studio-Dashboard
```

## 3. Restore

```powershell
dotnet restore AI.GameStudio.slnx
dotnet tool restore
```

## 4. Build

```powershell
dotnet build AI.GameStudio.slnx
```

## 5. Test

```powershell
dotnet test AI.GameStudio.slnx
```

Kết quả mong đợi: Unit + Integration tests PASS (không cần SQL Server thật; Integration dùng SQLite in-memory).

## 6. Chạy Web

```powershell
dotnet run --project src/Studio.Web/Studio.Web.csproj
```

Mặc định: `http://localhost:5024` (hoặc port trong `launchSettings.json`).

## 7. Chạy Worker

```powershell
dotnet run --project src/Studio.Worker/Studio.Worker.csproj
```

Worker chạy background, ghi log "Worker running at: ...".

## 8. Kiểm tra Health endpoint

```powershell
Invoke-WebRequest -Uri "http://localhost:5024/health" -UseBasicParsing
```

Kỳ vọng: `200` và nội dung `Healthy` (khi database kết nối được).

## 9. Cấu hình connection string

Xem `Docs/Database/DATABASE_SETUP.md`. Connection string thật KHÔNG nằm trong source/Git.

## 10. Migration

Xem `Docs/Database/MIGRATIONS.md`.

## 11. Vấn đề thường gặp

| Triệu chứng | Nguyên nhân | Xử lý |
|---|---|---|
| `Không tìm thấy connection string` | Chưa cấu hình secret/env | Xem DATABASE_SETUP.md |
| `/health` trả Unhealthy | SQL Server chưa chạy / sai kết nối | Kiểm tra service `MSSQL$SQLEXPRESS` |
| `dotnet-ef` không chạy | Chưa `dotnet tool restore` | Chạy `dotnet tool restore` |
| Làm sai thư mục | Terminal không ở gốc | `Get-Location` rồi di chuyển về gốc |