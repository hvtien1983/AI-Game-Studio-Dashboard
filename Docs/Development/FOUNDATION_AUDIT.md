# FOUNDATION A — BÁO CÁO KIỂM TRA HIỆN TRẠNG (AUDIT)

> Ngày: 2026-12-02
> Người thực hiện: Principal .NET Architect (Kilo Code)
> Phạm vi: TASK A1 — Chỉ đọc, không chỉnh sửa mã nguồn.

## 1. Cấu trúc hiện tại

```text
AI-Game-Studio-Dashboard/
├── AI.GameStudio.slnx
├── CONTEXT.md
├── Giai_doan_A.md
├── src/
│   ├── Studio.Application/   (net10.0, ref -> Domain)
│   ├── Studio.Domain/        (net10.0, không ref)
│   ├── Studio.Infrastructure/(net10.0, ref -> Application)
│   ├── Studio.Web/           (net10.0, ref -> Application, Infrastructure; UserSecretsId đã cấu hình)
│   └── Studio.Worker/        (net10.0, ref -> Application, Infrastructure; UserSecretsId đã cấu hình)
└── tests/
    ├── Studio.IntegrationTests/ (net10.0, xUnit)
    └── Studio.UnitTests/        (net10.0, xUnit)
```

Solution `AI.GameStudio.slnx` liệt kê đủ 7 project, chia 2 folder `/src/` và `/tests/`.

## 2. Những gì đã hoàn thành

- [x] Solution `.slnx` hợp lệ, liệt kê đủ 7 project.
- [x] Tất cả project target `net10.0`.
- [x] Project references đúng Clean Architecture:
  - Domain ← Application ← Infrastructure.
  - Web/Worker → Application + Infrastructure.
- [x] `dotnet build AI.GameStudio.slnx` thành công, 0 lỗi, 0 cảnh báo.
- [x] `Studio.Web` đã cấu hình `UserSecretsId`.
- [x] `Studio.Worker` đã cấu hình `UserSecretsId` và package `Microsoft.Extensions.Hosting` 10.0.15.
- [x] User Secrets của Studio.Web tồn tại, chứa key `ConnectionStrings:DefaultConnection`.
- [x] SQL Server `.\SQLEXPRESS` đang chạy; kết nối thực tế tới database `AI_GameStudio_Dev` thành công (SQL Server 2019, 15.00.2000).

## 3. Những gì còn thiếu

- [ ] Chưa cài EF Core (provider SqlServer, Design).
- [ ] Chưa có `dotnet-ef` tool manifest.
- [ ] Chưa có DbContext.
- [ ] Chưa có entity nền tảng.
- [ ] Chưa có migration.
- [ ] Chưa có DI (`AddApplication` / `AddInfrastructure`).
- [ ] Chưa cấu hình connection string trong appsettings (đang dùng placeholder rỗng).
- [ ] Chưa có Health Check.
- [ ] Test hiện chỉ là file mẫu `UnitTest1.cs` rỗng.
- [ ] Chưa có `.gitignore`.
- [ ] Chưa có thư mục `Docs/`.
- [ ] Các file `Class1.cs` mẫu trong Domain/Application/Infrastructure chưa có nội dung.

## 4. Vấn đề phát hiện được

1. **Tên connection string không khớp đặc tả gốc.** Đặc tả A4/A5 yêu cầu key `ConnectionStrings:StudioDatabase`, nhưng môi trường thực tế (bổ sung của người dùng) đã cấu hình User Secrets với key `ConnectionStrings:DefaultConnection`. → Quyết định: dùng `ConnectionStrings:DefaultConnection` làm key chính (khớp secret thật), có fallback sang `StudioDatabase` để tương thích đặc tả. Không yêu cầu người dùng gửi lại mật khẩu.
2. **Chưa có `.gitignore`.** Dự án chưa được khởi tạo Git (theo môi trường). Cần tạo `.gitignore` để loại trừ `bin/`, `obj/`, secrets.
3. **SQL Browser đang dừng** nhưng không ảnh hưởng vì kết nối dùng instance `.\SQLEXPRESS` (shared memory/named pipes vẫn hoạt động — đã kiểm chứng kết nối thành công).
4. **Hai instance SQL Server đang chạy** (`MSSQL$SQLEXPRESS` và `MSSQLSERVER`). Không được nhầm sang instance/database khác. Chỉ dùng `.\SQLEXPRESS` / `AI_GameStudio_Dev`.

## 5. Thông tin môi trường database (đã xác nhận)

| Hạng mục | Giá trị |
|---|---|
| Instance | `.\SQLEXPRESS` |
| Database | `AI_GameStudio_Dev` |
| Authentication | SQL Server Authentication |
| Login | `AI_GameStudio_User` (db_owner trên AI_GameStudio_Dev) |
| Connection source | User Secrets (Studio.Web) |
| Secret key | `ConnectionStrings:DefaultConnection` |
| Kết nối thực tế | THÀNH CÔNG |

## 6. Kế hoạch triển khai

1. **A2** — Cài `Microsoft.EntityFrameworkCore.SqlServer` (10.x) vào Infrastructure; tạo tool manifest với `dotnet-ef` 10.x.
2. **A3** — Tạo `SystemSetting` entity trong Domain; `StudioDbContext` + `Configurations/` trong Infrastructure.
3. **A4** — Cấu hình connection string đọc từ configuration, hỗ trợ User Secrets (Dev) và Environment Variables (Prod); key chính `DefaultConnection`.
4. **A5** — `AddApplication()` và `AddInfrastructure()`; gọi trong Web và Worker.
5. **A6** — Bổ sung appsettings theo môi trường; tạo `.gitignore`.
6. **A7** — Tạo migration `InitialCreate`; áp dụng lên `AI_GameStudio_Dev`.
7. **A8** — Health Checks (`/health`), tách application/db.
8. **A9** — Unit tests (Domain/SystemSetting) + Integration tests (DbContext/DI, dùng SQLite in-memory cho relational, không dùng InMemory provider).
9. **A10** — Tài liệu Docs.
10. **A11** — Cập nhật CONTEXT.md.
11. **Final** — restore/build/test; báo cáo hoàn thành.

## 7. Thông tin cần người dùng cung cấp

- Không có blocker. Môi trường database Development đã sẵn sàng và kết nối được.
- Không cần người dùng gửi lại mật khẩu.