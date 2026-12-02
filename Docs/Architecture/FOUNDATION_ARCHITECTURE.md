# KIẾN TRÚC FOUNDATION — AI GAME STUDIO

> Tài liệu mô tả kiến trúc nền tảng (Giai đoạn A). Cập nhật: 2026-12-02.

## 1. Tổng quan

Dự án áp dụng **Clean Architecture** đơn giản, dễ mở rộng, gồm 5 project nguồn và 2 project kiểm thử:

```text
Studio.Web ───────────────> Studio.Application ─────> Studio.Domain
     │                            │
     │                            │
     └───────────────────> Studio.Infrastructure ──> Studio.Application
                                   │
Studio.Worker ────────────────────┘
     │
     └───────────────────> Studio.Infrastructure
```

## 2. Vai trò từng project

| Project | Vai trò | Phụ thuộc |
|---|---|---|
| **Studio.Domain** | Entities, Value Objects, Enums, Domain Rules, Domain Exceptions. Không phụ thuộc framework/EF. | (không) |
| **Studio.Application** | Use Cases, Application Services, Interfaces/Abstractions, DTOs, Validation. | Studio.Domain |
| **Studio.Infrastructure** | EF Core, SQL Server, DbContext, Entity Configurations, Migrations, tích hợp ngoài. | Studio.Application (+ Domain khi cần) |
| **Studio.Web** | Blazor UI, composition root, DI, cấu hình web. | Studio.Application, Studio.Infrastructure |
| **Studio.Worker** | Background Services, workflow, scheduled tasks. | Studio.Application, Studio.Infrastructure |
| **Studio.UnitTests** | Kiểm thử Domain/Application. | Studio.Domain |
| **Studio.IntegrationTests** | Kiểm thử DbContext/DI (SQLite in-memory). | Studio.Application, Studio.Infrastructure |

## 3. Dependency Rules

- `Domain ← Application ← Infrastructure`.
- Web và Worker chỉ dùng Application và đăng ký implementation từ Infrastructure.
- Không có dependency vòng tròn.
- Domain không chứa kiểu EF Core (`DbContext`, `EntityEntry`...).
- DbContext không chứa business logic.

## 4. Dependency Injection

- `AddApplication()` — `Studio.Application/DependencyInjection.cs`. Đăng ký use case/application service (hiện để trống, mở rộng sau).
- `AddInfrastructure(IConfiguration)` — `Studio.Infrastructure/DependencyInjection.cs`. Đăng ký `StudioDbContext` với SQL Server provider, đọc connection string qua `ConnectionStringResolver`.
- Web và Worker đều gọi `AddApplication()` rồi `AddInfrastructure(configuration)`.

### Connection string resolution

`ConnectionStringResolver` đọc theo thứ tự ưu tiên:

1. `ConnectionStrings:DefaultConnection` (khớp User Secrets hiện có).
2. `ConnectionStrings:StudioDatabase` (theo đặc tả Foundation A).

Nếu thiếu cả hai → ném `InfrastructureConfigurationException` với thông báo rõ ràng.

## 5. Luồng khởi tạo ứng dụng

### Web (`Studio.Web/Program.cs`)

1. `WebApplication.CreateBuilder(args)`.
2. `AddRazorComponents().AddInteractiveServerComponents()`.
3. `AddApplication()` → `AddInfrastructure(builder.Configuration)`.
4. `AddHealthChecks().AddCheck<DatabaseHealthCheck>("database")`.
5. Build app, cấu hình pipeline, `MapHealthChecks("/health")`, `MapRazorComponents<App>()`.
6. `app.Run()`.

### Worker (`Studio.Worker/Program.cs`)

1. `Host.CreateApplicationBuilder(args)`.
2. `AddApplication()` → `AddInfrastructure(builder.Configuration)`.
3. `AddHostedService<Worker>()`.
4. `host.Run()`.

## 6. Health Checks

- Endpoint: `GET /health`.
- `DatabaseHealthCheck` dùng `StudioDbContext.Database.CanConnectAsync`, trả `Healthy`/`Unhealthy`, không tiết lộ connection string.
- Ứng dụng không crash khi database tạm thời không sẵn sàng (chỉ báo Unhealthy).

## 7. Nguyên tắc mở rộng

- Không thêm package/abstraction khi chưa có use case cụ thể.
- Giữ kiến trúc đơn giản; mở rộng dần theo nhu cầu thật.
- Mọi thay đổi cấu trúc database phải qua migration có kiểm soát.