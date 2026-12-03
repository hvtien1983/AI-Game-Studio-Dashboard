# AI Game Studio Dashboard — CONTEXT

> Tài liệu bàn giao ngữ cảnh để có thể tạm dừng và tiếp tục dự án ở phiên làm việc khác.
> Cập nhật lần cuối: 2026-12-03
> Ngôn ngữ làm việc: Tiếng Việt

## 0. Project Status (2026-12-03)

- Foundation: **COMPLETED**.
- Core Studio UI & Workflows — Phase 1: **COMPLETED & ACCEPTED** (ACCEPTED WITH NON-BLOCKING FINDINGS, 2026-12-03).
- Phase 1 Documentation: **COMPLETED**.
- Phase 1 Git Commit/Push/Merge: **COMPLETED**.
  - Final implementation commit: `df8eccf`.
  - GitHub Pull Request: **#1** — **MERGED AND CLOSED**.
  - Merge commit: `4e4a863`.
  - Current branch: `main` (đồng bộ với `origin/main`).
- **main là nhánh baseline ổn định hiện tại.**
- Release Tag `v0.1.0`: **PROPOSED, NOT CREATED**.
- Phase 2: **NOT STARTED**.

### Post-Merge Verification (trên main, do người dùng chạy)

- Release Build: **SUCCESS** (~3,9s).
- Automated Tests: **17/17 PASS**; Failed 0; Skipped 0 (~3,8s).
- (Không suy diễn số warning của lần build sau merge.)

### Technical Baseline (thực tế)

- .NET 10; Solution `AI.GameStudio.slnx`.
- Blazor Web App; InteractiveServer, `prerender:false`.
- Fluent UI Blazor **5.1.0**; Fluent UI Blazor Icons **5.1.0**.
- SQL Server / EF Core.
- Kiến trúc: Domain / Application / Infrastructure / Web / Worker.
- Tests: Studio.UnitTests / Studio.IntegrationTests (xUnit).

### Completed Phase 1 Components

Studio Shell Layout; Top Navigation Bar; Desktop Sidebar Expanded/Collapsed; Mobile Navigation Drawer; Dashboard 6 Empty-state Panels; Navigation 8 sections; Coming Soon Pages; Context Panel Host; Theme Selector; ThemeState; ShellState; Theme persistence; System theme watcher; Breakpoint watcher; Fluent 2 Design Tokens; Studio Component Layer; Responsive Layout; Accessibility Foundation; Development-only Component Preview.

### Important Technical Decisions (đã kiểm chứng)

- `FluentProviders` khai báo **standalone**, KHÔNG bọc Shell/Body.
- Sidebar Expanded **240px**, Collapsed **48px**; Mobile breakpoint **< 768px**.
- Navigation icons **20px**; Navigation controls tối thiểu **40px** (thiết kế hiện tại).
- Theme Selector ở **cuối Sidebar**; Theme dropdown tùy biến thuộc **Studio Component Layer**.
- Không chồng Mobile Drawer và Context Panel (mutual exclusion qua ShellState).
- AppContext NavLink switch hỗ trợ query string + fragment matching.
- CSS override phụ thuộc cấu trúc `FluentNavItem` và FAST shadow parts (`::part(control)`).
- Không đưa Bootstrap trở lại; không tạo Design Token System thứ hai; không đổi phiên bản Fluent UI Blazor khi chưa phê duyệt.

### Verification Baseline

- Release Build: **0 Warning, 0 Error**.
- Automated Tests: **17/17 PASS** (10 Unit, 7 Integration).
- Manual Regression Tests: **59/59 PASS** (Theme 9/9, Mobile Drawer 14/14, Responsive 18/18, Accessibility 18/18; Desktop UI & Navigation 7/7 ghi nhận riêng).
- Health Check: **Healthy**.
- Browser Console: **PASS** trong môi trường `dotnet watch`.
- Production Runtime: **NOT VERIFIED**.
- Full WCAG 2.2 AA Compliance: **NOT CERTIFIED**.

### Technical Debt Backlog (ghi nhận, chưa triển khai)

- **TD-01:** Chuyển `Console.WriteLine` trong catch sang `ILogger`.
- **TD-02:** Đánh giá lại CSS phụ thuộc DOM và FAST khi nâng Fluent UI.
- **TD-03:** Bổ sung browser automation.
- **TD-04:** Screen reader và accessibility audit chuyên sâu.
- **TD-05:** Repository line-ending policy bằng `.gitattributes`.
- **TD-06:** Production Runtime Verification.
- F-03 `aria-current="false"` được chấp nhận (hợp lệ); không bắt buộc sửa.

### Next Session

1. Phase 2 Planning — chờ Studio Director phê duyệt phạm vi.
2. Chỉ bắt đầu implementation Phase 2 khi có yêu cầu chính thức.
3. Cân nhắc tạo Release Tag `v0.1.0` (đang PROPOSED, chưa tạo).

> Không tự định nghĩa lại roadmap hoặc mở rộng phạm vi Phase 2.

## 1. Mục tiêu dự án

Xây dựng một nền tảng web **AI Game Studio** để quản lý và điều phối nhiều AI cùng tham gia quy trình phát triển game. Hệ thống hướng tới việc quản lý dự án, đội AI, nhiệm vụ, workflow, kết quả bàn giao, kiểm thử và tích hợp công cụ phát triển.

### Vai trò AI dự kiến

- **ChatGPT**: Studio Director / Product Owner / Chief Architect; phân tích yêu cầu, kiến trúc, phân rã nhiệm vụ và đánh giá kết quả.
- **Gemini**: Game Designer / Research / Creative; hỗ trợ thiết kế game, nghiên cứu và ý tưởng.
- **Claude**: Principal Engineer / Technical Reviewer; phản biện thiết kế và review kỹ thuật.
- **GitHub Copilot Pro**: coding agent chính trong VS Code.
- **Kilo Code**: coding/automation/QA agent bổ trợ trong VS Code.

Định hướng là **hybrid AI collaboration**. Không giả định rằng gói chat trả phí hoặc miễn phí đồng nghĩa có API miễn phí. Giai đoạn đầu có thể dùng quy trình thủ công có kiểm soát: Studio tạo task/prompt theo vai trò, người dùng chuyển prompt sang ChatGPT/Gemini/Claude rồi đưa kết quả về Studio. Tự động hóa API chỉ triển khai với provider có API và quota phù hợp.

## 2. Quyết định và ràng buộc đã thống nhất

| Hạng mục | Quyết định |
|---|---|
| Nền tảng | Web |
| Backend/UI | ASP.NET Core + Blazor Web App |
| .NET mục tiêu | .NET 10 |
| SDK đã cài | 8.0.100, 10.0.404, 11.0.100 |
| Database | SQL Server |
| ORM dự kiến | Entity Framework Core 10 |
| Hosting mục tiêu | Cloud |
| Chi phí API | Ưu tiên miễn phí; kiểm soát quota/chi phí |
| IDE | VS Code |
| Coding agents | GitHub Copilot Pro, Kilo Code |
| GitHub repository | Chưa tạo |
| Cách hướng dẫn | Từng thao tác một; chờ người dùng xác nhận trước bước kế tiếp |

Không gỡ các SDK .NET 8 hoặc .NET 11. Dự án hiện target `net10.0`.

## 3. Môi trường phát triển

- Hệ điều hành: Windows 11.
- IDE: Visual Studio Code.
- Thư mục dự án:
  `D:\HVTIEN\DEV\VibeCoding\Projects\AI-Game-Studio-Dashboard`
- Solution:
  `AI.GameStudio.slnx`
- `dotnet --list-sdks` gần nhất:
  - `8.0.100 [C:\Program Files\dotnet\sdk]`
  - `10.0.404 [C:\Program Files\dotnet\sdk]`
  - `11.0.100 [C:\Program Files\dotnet\sdk]`

**Lưu ý thao tác quan trọng:** Trước khi chạy lệnh `dotnet new`, `dotnet add` hoặc `dotnet sln`, kiểm tra terminal đang ở thư mục gốc dự án bằng:

```powershell
Get-Location
```

Một lần trước đó, `Studio.Domain` đã được tạo nhầm ở `C:\Users\Admin` vì terminal đứng sai thư mục. Sau đó project đã được tạo lại đúng tại `src\Studio.Domain`. Chưa xử lý/xóa thư mục tạo nhầm trong `C:\Users\Admin`; cần kiểm tra riêng trước khi xóa, không xóa mù.

## 4. Cấu trúc solution hiện tại

```text
AI-Game-Studio-Dashboard/
│
├── AI.GameStudio.slnx
│
├── src/
│   ├── Studio.Web/
│   │   └── Studio.Web.csproj
│   ├── Studio.Domain/
│   │   └── Studio.Domain.csproj
│   ├── Studio.Application/
│   │   └── Studio.Application.csproj
│   ├── Studio.Infrastructure/
│   │   └── Studio.Infrastructure.csproj
│   └── Studio.Worker/
│       └── Studio.Worker.csproj
│
└── tests/
    ├── Studio.UnitTests/
    │   └── Studio.UnitTests.csproj
    └── Studio.IntegrationTests/
        └── Studio.IntegrationTests.csproj
```

Solution đã liệt kê đủ 7 project.

## 5. Tiến độ đã hoàn thành

### Khởi tạo

- [x] Kiểm tra SDK.
- [x] Cài .NET SDK 10.0.404; giữ nguyên SDK 8 và 11.
- [x] Tạo solution `AI.GameStudio.slnx`.
- [x] Tạo Blazor Web App `Studio.Web` với target `net10.0`.
- [x] Thêm `Studio.Web` vào solution.
- [x] Chạy thử ứng dụng Blazor tại `http://localhost:5024`.
- [x] Xác nhận trang mặc định, Counter và Weather hoạt động.
- [x] Tạo `Studio.Domain`.
- [x] Tạo `Studio.Application`.
- [x] Tạo `Studio.Infrastructure`.
- [x] Tạo `Studio.Worker`.
- [x] Tạo `Studio.UnitTests` bằng xUnit.
- [x] Tạo `Studio.IntegrationTests` bằng xUnit.
- [x] Thêm đủ 7 project vào solution.
- [x] `dotnet build AI.GameStudio.slnx` thành công, 0 lỗi.

### Project references đã thiết lập và kiểm tra

| Project | References |
|---|---|
| Studio.Domain | Không có |
| Studio.Application | Studio.Domain |
| Studio.Infrastructure | Studio.Application |
| Studio.Web | Studio.Application, Studio.Infrastructure |
| Studio.Worker | Studio.Application, Studio.Infrastructure |
| Studio.UnitTests | Chưa thêm |
| Studio.IntegrationTests | Chưa thêm |

Các project reference trên đã được kiểm tra bằng `dotnet list <project.csproj> reference`. Lệnh `dotnet list AI.GameStudio.slnx reference` báo Solution invalid do dùng sai loại đầu vào; phải kiểm tra reference theo từng `.csproj`.

Build gần nhất:

```text
Restore complete
Studio.Domain net10.0 succeeded
Studio.UnitTests net10.0 succeeded
Studio.IntegrationTests net10.0 succeeded
Studio.Application net10.0 succeeded
Studio.Infrastructure net10.0 succeeded
Studio.Worker net10.0 succeeded
Studio.Web net10.0 succeeded

Build succeeded in 3,8s
```

## 6. Kiến trúc hiện tại và nguyên tắc

Định hướng Clean Architecture / layered architecture:

- **Domain**: Entities, Value Objects, Enums, domain rules. Không phụ thuộc tầng khác.
- **Application**: Use Cases, application services, abstractions/interfaces, DTOs và điều phối nghiệp vụ. Phụ thuộc Domain.
- **Infrastructure**: Triển khai truy cập dữ liệu, AI providers, lưu trữ, GitHub và dịch vụ ngoài. Hiện tham chiếu Application; chỉ thêm reference trực tiếp Domain nếu mã thực tế cần.
- **Web**: Blazor UI và composition root; gọi Application, đăng ký implementation từ Infrastructure.
- **Worker**: Xử lý tác vụ nền/workflow; gọi Application và dùng implementation từ Infrastructure.

Sơ đồ tham chiếu hiện tại:

```text
Studio.Web ───────────────> Studio.Application ─────> Studio.Domain
     │
     └───────────────────> Studio.Infrastructure ──> Studio.Application

Studio.Worker ────────────> Studio.Application
     │
     └───────────────────> Studio.Infrastructure
```

Không vội thêm package hoặc abstraction khi chưa có use case cụ thể. Giữ kiến trúc đơn giản, mở rộng dần theo nhu cầu thật.

## 7. Hướng phát triển dự kiến

Roadmap tham khảo; cần xác nhận/điều chỉnh khi đến từng giai đoạn.

### Giai đoạn A — Foundation (đang thực hiện)

1. Hoàn tất cấu hình EF Core 10 và SQL Server.
2. Tạo DbContext, cấu hình connection string an toàn.
3. Tạo entity nền tảng và migration đầu tiên.
4. Xác nhận kết nối database và migration.
5. Thiết lập dependency injection cho Web/Worker.
6. Xác định cấu hình môi trường Development/Production.

### Giai đoạn B — Nghiệp vụ cốt lõi

- Quản lý Studio Projects.
- Quản lý AI Agents / provider / role.
- Quản lý Tasks, trạng thái, ưu tiên, phân công.
- Task deliverables, file được phép sửa, file không được sửa, acceptance criteria.
- Audit log và lịch sử thực thi.

Trạng thái task gợi ý:
`Draft → Ready → Assigned/In Progress → Review → Approved`
Các trạng thái ngoại lệ: `Changes Requested`, `Blocked`, `Failed`, `Cancelled`.

### Giai đoạn C — AI collaboration workspace

- Tạo prompt theo vai trò và nhiệm vụ cho ChatGPT, Gemini, Claude.
- Copy/open prompt, nhập kết quả trả về và lưu deliverables.
- Review/approve có người kiểm soát.
- Không giả vờ rằng Studio có thể tự đọc các phiên chat web bên ngoài nếu không có API/connector chính thức.

### Giai đoạn D — Workflow orchestration

- Custom C# Workflow Engine ban đầu; chưa cần phụ thuộc CrewAI/Python.
- Hàng đợi và xử lý tác vụ nền.
- Retry, timeout, cancellation, trạng thái và audit.
- Một coding agent thực hiện một task tại một thời điểm.
- Dùng Git branch/worktree; không merge khi chưa build/test.
- Agent không tự phê duyệt kết quả của chính mình.
- Yêu cầu người dùng phê duyệt các hành động phá hủy hoặc phát hành.

### Giai đoạn E — AI provider API

- Thiết kế provider abstraction.
- Tích hợp API khi có quota/chi phí phù hợp (có thể đánh giá Gemini API free tier).
- Theo dõi quota, token, chi phí, rate limit.
- API key chỉ ở backend/secret store, không đưa vào frontend hoặc Git.
- Kiểm tra điều khoản lưu trữ và sử dụng dữ liệu trước khi gửi code/tài liệu riêng tư cho provider.

### Giai đoạn F — GitHub/VS Code agents

- GitHub repository, branch, pull request và commit integration.
- Copilot/Kilo làm coding agents trong VS Code.
- Studio giao task qua file/task contract, người dùng/agent thực hiện trong môi trường phát triển.
- Tự động build/test và thu thập kết quả.
- Không giả định subscription Copilot/Kilo cung cấp API dùng tự do ngoài sản phẩm.

### Giai đoạn G — Cloud deployment

- Thiết kế deploy Web và Worker.
- HTTPS, authentication/authorization, secrets management.
- SQL Server không được phơi trực tiếp ra Internet; ưu tiên private networking/managed identity hoặc kết nối an toàn.
- Logging, monitoring, backup và migrations có kiểm soát.
- Chỉ triển khai cloud sau khi local MVP hoạt động ổn định.

## 8. Bước tiếp theo chính xác khi quay lại

**Điểm dừng hiện tại:** Giai đoạn A — Foundation đã hoàn thành. Build 0 lỗi, 17/17 test PASS, migration `InitialCreate` đã áp dụng lên `AI_GameStudio_Dev`, health endpoint `/health` trả `Healthy`.

### Đã triển khai trong Giai đoạn A

- EF Core 10.0.15 (`Microsoft.EntityFrameworkCore.SqlServer` + `.Design`) trong `Studio.Infrastructure`.
- Local tool manifest `dotnet-tools.json` với `dotnet-ef` 10.0.15.
- Entity `SystemSetting` (Domain) + `SystemSettingConfiguration` (Infrastructure).
- `StudioDbContext` + `DesignTimeDbContextFactory` + `ConnectionStringResolver`.
- DI: `AddApplication()` và `AddInfrastructure(IConfiguration)`; gọi trong Web và Worker.
- Connection string đọc từ `ConnectionStrings:DefaultConnection` (User Secrets, khớp môi trường) fallback `ConnectionStrings:StudioDatabase`.
- Health Checks: `GET /health` với `DatabaseHealthCheck`.
- `.gitignore` loại trừ bin/obj/secrets.
- Unit tests (SystemSetting) + Integration tests (DbContext/DI, SQLite in-memory).
- Tài liệu `Docs/` (Architecture, Database, Development).

### Thông tin database Development (đã xác nhận)

- Instance `.\SQLEXPRESS`, database `AI_GameStudio_Dev`, SQL Auth `AI_GameStudio_User` (db_owner).
- Secret: `ConnectionStrings:DefaultConnection` trong User Secrets của Studio.Web.
- Migration `20261202011315_InitialCreate` đã áp dụng; bảng `SystemSettings` đã tồn tại.

### Bước tiếp theo (Giai đoạn B — Nghiệp vụ cốt lõi)

1. Thiết kế entity Studio Project.
2. Thiết kế AI Agent / provider / role.
3. Thiết kế Task (trạng thái, ưu tiên, phân công) + deliverables + acceptance criteria.
4. Audit log.
5. Mở rộng `AddApplication()` với use case đầu tiên.

Không chạy migration Production. Không đụng database khác ngoài `AI_GameStudio_Dev`.

## 9. Những điều cần giữ khi tiếp tục hỗ trợ

- Luôn trả lời bằng tiếng Việt, trừ khi người dùng yêu cầu khác.
- Hướng dẫn từng thao tác một. Mỗi lượt chỉ đưa một bước rõ ràng, chờ người dùng báo kết quả rồi mới tiếp tục.
- Người dùng muốn học và cùng viết code, không muốn nhận nguyên bộ code được làm sẵn.
- Trước các lệnh tạo project/file hoặc thêm package, nhắc kiểm tra đang ở thư mục gốc khi có rủi ro sai working directory.
- Không tự ý xóa thư mục hoặc file tạo nhầm; kiểm tra trước.
- Phân biệt rõ lệnh đã chạy thành công với việc mới chỉ được đề xuất.
- Không khẳng định API free hoặc quota cố định nếu chưa kiểm tra điều khoản hiện hành.
- Không đưa secrets/API keys vào mã nguồn, frontend, Git hoặc context file.
- Giữ các thay đổi nhỏ, build/test sau các mốc cấu hình quan trọng.

## 10. Checklist trạng thái nhanh

- [x] .NET 10 SDK
- [x] Solution `.slnx`
- [x] Blazor Web
- [x] Domain
- [x] Application
- [x] Infrastructure
- [x] Worker
- [x] UnitTests
- [x] IntegrationTests
- [x] Project references
- [x] Build 0 errors
- [x] EF Core SQL Server provider
- [x] DbContext
- [x] Connection string / secret strategy
- [x] Initial entities
- [x] First migration
- [x] Database connectivity test
- [x] DI configuration
- [ ] Git repository
- [x] Core Studio UI and workflows (Phase 1 ACCEPTED 2026-12-03)
- [ ] AI collaboration workspace
- [ ] Cloud deployment
