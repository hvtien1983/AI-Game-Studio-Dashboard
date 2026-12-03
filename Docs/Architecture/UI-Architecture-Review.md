# UI ARCHITECTURE REVIEW — AI GAME STUDIO DASHBOARD

> Phiên bản: **v2** (2026-12-02) — cập nhật theo quyết định của người dùng đối với báo cáo v1 cùng ngày.
> Vai trò: Principal Engineer / Technical Reviewer (Claude). Reviewer, không phải Developer.
> Đối tượng: thiết kế UI Foundation do Gemini đề xuất (`Docs/Design/*`) và hiện trạng `Studio.Web`.
> Giới hạn: chỉ ghi nhận và phản biện. Không sửa `Docs/Design/*`, không sửa source, không build, không triển khai.

---

## 0. QUY ƯỚC ĐỌC TÀI LIỆU

### 0.1 Nhãn trạng thái

| Nhãn | Ý nghĩa |
|---|---|
| **[ĐÃ DUYỆT]** | Quyết định kiến trúc chính thức do người dùng phê duyệt ngày 2026-12-02. |
| **[DUYỆT CÓ ĐIỀU KIỆN]** | Đã duyệt hướng đi; có điều kiện đi kèm phải thỏa mãn trước khi thực hiện. |
| **[CẦN SPIKE]** | Nội dung chi tiết phải được kiểm chứng bằng spike hoặc xác minh trước khi coi là chắc chắn. |
| **[ĐỀ XUẤT]** | Gợi ý thực thi của Reviewer, **chưa** được duyệt. Không tự biến thành yêu cầu. |
| **[MỞ]** | Phát hiện Medium/Low chưa được quyết định. Giữ nguyên nội dung gốc. |

### 0.2 Thứ tự ưu tiên khi có mâu thuẫn
1. Quyết định **[ĐÃ DUYỆT]** trong mục 2 của tài liệu này.
2. `Docs/Design/*` như hiện có (đây là **baseline** cho mọi điểm chưa có quyết định mới).
3. Các mục **[ĐỀ XUẤT]** và **[MỞ]** (chỉ để tham khảo, không ràng buộc).

Ví dụ: tài liệu Design System ghi chuẩn WCAG 2.1 AA và tự định nghĩa bộ biến `--bg-*`, `--accent-*`; các điểm này bị **thay thế** bởi QĐ-M7 (WCAG 2.2 AA) và QĐ-H1 (không tạo hệ token thứ hai). Các phần còn lại của `Docs/Design/*` vẫn là baseline.

---

## 1. KẾT LUẬN HIỆN HÀNH

# APPROVED WITH CHANGES

Hướng thiết kế được chấp thuận. Bảy quyết định đã được người dùng duyệt (mục 2). Không có phát hiện Critical.

| Giai đoạn | Có thể chuyển cho Kilo chưa? | Điều kiện |
|---|---|---|
| **Giai đoạn 0 — Spike Fluent UI Blazor v5** | **Có** | Theo mục 4 và checklist mục 10 |
| **Giai đoạn 1 — Thực hiện UI Foundation** | **Chưa** | Spike đạt Gate G1 (mục 4.3) và các xác nhận chặn Giai đoạn 1 ở mục 9 |
| **Tác vụ Infrastructure H3** (`IDbContextFactory`) | **Chưa** | Người dùng xác nhận thời điểm và phạm vi (mục 9, Q1) |
| **Giai đoạn B — nghiệp vụ thật** | Ngoài phạm vi báo cáo này | Theo CONTEXT.md |

---

## 2. QUYẾT ĐỊNH KIẾN TRÚC CHÍNH THỨC (ĐÃ DUYỆT 2026-12-02)

Nguồn: người dùng phê duyệt sau khi xem xét báo cáo v1. Mỗi quyết định gồm: nội dung đã duyệt, rồi phần **hệ quả / chi tiết thực thi** do Reviewer ghi nhận (có gắn nhãn riêng).

### QĐ-H1 — UI Framework: Fluent UI Blazor v5 &nbsp; **[ĐÃ DUYỆT] · [CẦN SPIKE]**

**Nội dung đã duyệt**
- Chọn **Fluent UI Blazor v5** (`Microsoft.FluentUI.AspNetCore.Components`).
- **Bắt buộc** thực hiện spike nhỏ để kiểm chứng (mục 4).
- Dùng **Custom Design Tokens theo hướng Fluent 2**.
- **Không** xây dựng hệ thống token thứ hai trùng lặp với Fluent.
- Studio Components **bọc** thư viện; các Page **không** phụ thuộc trực tiếp vào Fluent Components.

**Hệ quả đã suy ra từ quyết định** (nguyên tắc, không phải chi tiết thực thi)
- Nguồn token duy nhất là hệ token/theme của Fluent v5. Studio chỉ được thêm **token mở rộng** cho khoảng trống mà Fluent không có, và token mở rộng phải **tham chiếu** token Fluent chứ không sao chép giá trị.
- Các tên biến trong `Design-System-Specification.md` (`--bg-canvas`, `--text-primary`, `--accent-primary`, `--space-*`, `--radius-*`...) **không** được tạo thành bộ biến CSS thứ hai chạy song song. Tài liệu đó vẫn là tham chiếu định hướng về ý đồ thiết kế.
- Thư viện là dự án mã nguồn mở, **không thuộc chính thức ASP.NET Core**, nên không cam kết cập nhật theo lịch .NET. Phiên bản phải **ghim chính xác**; không nâng cấp nếu không được duyệt (AGENTS.md mục 6).

**[CẦN SPIKE] — phải xác minh, chưa coi là chắc chắn**
- Phiên bản ổn định mới nhất tại thời điểm cài (báo cáo v1 đã thấy 5.0.0, 5.0.1, 5.1.0 trên NuGet; phải kiểm lại).
- Tên token Fluent v5 thực tế và **bảng ánh xạ** từ token trong tài liệu Design System sang token Fluent hoặc token mở rộng. Có vẻ nhiều giá trị mặc định trùng nhau (ví dụ màu nhấn `#0F6CBD`), nhưng chưa xác minh.
- Fluent v5 chạy đúng trong Blazor Server với InteractiveServer toàn cục và `prerender: false`.

**[ĐỀ XUẤT] — cách thực thi quy tắc "Page không phụ thuộc trực tiếp Fluent"**
- Chỉ đặt `@using Microsoft.FluentUI.AspNetCore.Components` trong `_Imports.razor` của thư mục `Layout/` và `Shared/`, **không** đặt ở `_Imports.razor` gốc. Khi đó `<Fluent...>` trong Page sẽ không biên dịch trừ khi ai đó chủ động thêm `using`.
- Chỉ bọc những thành phần Page thực sự dùng, giữ lớp bọc **mỏng**. Không dựng lại toàn bộ bộ component Fluent (tránh abstraction thừa, AGENTS.md mục 4.2). Nếu Fluent đã đủ dùng ở tầng `Layout/`, `Shared/` thì không cần bọc thêm.

### QĐ-H2 — Render Mode &nbsp; **[ĐÃ DUYỆT] · [CẦN SPIKE]**

**Nội dung đã duyệt**
- **InteractiveServer toàn cục**, cấu hình tại `App.razor`.
- Chốt chiến lược prerender phù hợp.
- Có **skeleton** trong thời gian chờ Interactive Server kết nối.
- Tránh khởi tạo và truy vấn dữ liệu trùng lặp.

**Chiến lược prerender (chốt theo yêu cầu của người dùng): TẮT prerender (`prerender: false`)**
- Lý do: (1) công cụ nội bộ, không cần SEO; (2) prerender bật làm `OnInitialized*` chạy hai lần (một lần lúc prerender, một lần khi circuit kết nối), đúng điều quyết định yêu cầu tránh; (3) component Fluent tương tác dựa vào JS interop nên tắt prerender giảm rủi ro lỗi giai đoạn prerender.
- Đánh đổi: có khoảng trống trước khi circuit kết nối. Bù bằng skeleton.
- Cấu hình: áp dụng `InteractiveServerRenderMode(prerender: false)` cho cả `Routes` và `HeadOutlet` trong `App.razor`.

**Skeleton**
- Skeleton phải là markup tĩnh nằm **ngoài** vùng interactive (vì khi `prerender: false` server không render nội dung trang), hiển thị ngay khi tải trang.
- Phải biến mất đúng lúc nội dung interactive xuất hiện, không nhấp nháy, không bị kẹt nếu kết nối lỗi, và có thông báo `noscript`.
- Cơ chế gỡ skeleton (CSS, sự kiện Blazor hay cách khác) **[CẦN SPIKE]**.

**[CẦN SPIKE] — các điểm có khả năng phát sinh khi bật toàn cục**
- `Error.razor` hiện đọc `HttpContext` (chỉ có khi static SSR). Với interactive toàn cục, trang này cần được loại khỏi interactive routing; cách xử lý chuẩn của template Blazor Web App (toàn cục) phải được kiểm chứng.
- `NotFound.razor` và `UseStatusCodePagesWithReExecute("/not-found")` vẫn hoạt động.
- `Counter.razor` đang tự gắn `@rendermode InteractiveServer`; kiểm tra có xung đột khi `Routes` đã interactive hay không (Counter là trang mẫu; việc xóa hay giữ thuộc M2, mục 5).
- `/health` vẫn trả `200 Healthy`.

**Tránh khởi tạo/truy vấn trùng lặp (quy tắc)**
- Tải dữ liệu ở **một** chỗ vòng đời (`OnInitializedAsync`); không lặp ở `OnParametersSet*` trừ khi tham số thay đổi thật.
- Hủy tác vụ bất đồng bộ khi component bị dispose (`CancellationToken`).
- Kiểm chứng bằng bộ đếm/log: một lần khởi tạo cho mỗi lần hiển thị trang.

### QĐ-H3 — Truy cập dữ liệu &nbsp; **[ĐÃ DUYỆT — CÓ ĐIỀU KIỆN]**

**Nội dung đã duyệt**
- Dùng `IDbContextFactory<StudioDbContext>`.
- Mỗi thao tác tạo `DbContext` **ngắn hạn**.
- Dashboard dùng **use case tổng hợp** khi có dữ liệu thật.
- Razor Components **không** truy cập trực tiếp Infrastructure hoặc `DbContext`.
- Bảo toàn Clean Architecture.
- Mọi thay đổi Infrastructure phải nằm trong phạm vi được phê duyệt.

**Điều kiện (suy ra từ "approved with changes")**
- **UI Foundation (Giai đoạn 1) không chạm Infrastructure.** UI Foundation không có truy cập dữ liệu (QĐ-H4), nên thay đổi đăng ký factory **không** thuộc phạm vi tác vụ UI.
- Thay đổi Infrastructure là **tác vụ riêng**, chỉ thực hiện khi người dùng xác nhận thời điểm và phạm vi (mục 9, Q1).

**[ĐỀ XUẤT] — phạm vi tác vụ Infrastructure H3 (chờ xác nhận ở Q1)**
- Chỉ sửa `Studio.Infrastructure/DependencyInjection.cs`.
- Ưu tiên **thay** `AddDbContext` bằng `AddDbContextFactory` (xác minh khi thực hiện: cách đăng ký factory và context scoped cùng tồn tại, tránh xung đột vòng đời), giữ `EnableRetryOnFailure`.
- Xác minh `DatabaseHealthCheck` (hiện inject `StudioDbContext` trực tiếp) và 17 test hiện có vẫn PASS.
- Không đổi entity, không tạo migration, không đụng DB khác ngoài `AI_GameStudio_Dev`.
- Chưa thiết kế hình dạng abstraction truy vấn trong Application (query interface hay repository): thiết kế ở Giai đoạn B và **cần phê duyệt riêng**. Lưu ý Application không được tham chiếu Infrastructure, nên abstraction nằm ở Application, cài đặt dùng factory nằm ở Infrastructure.

**Quy tắc áp dụng ngay (đã duyệt)**
- Không `using` `Studio.Infrastructure`, `Microsoft.EntityFrameworkCore` hay `StudioDbContext` trong `Components/`.
- Không giữ `DbContext` làm field của component hoặc của service scoped (scope trong Blazor Server là cả circuit).

### QĐ-H4 — Phạm vi UI Foundation &nbsp; **[ĐÃ DUYỆT]**

**Nội dung đã duyệt**
- Giới hạn theo mục 5.4 của báo cáo v1.
- **Chỉ** xây dựng: Shell, Sidebar, Topbar, Theme, Design Tokens, Primitives, Context Panel Host và Dashboard Skeleton.
- Dashboard có **6 panel dạng khung rỗng với Empty State**.
- **Chưa** triển khai: nghiệp vụ thật, Global Search, Notifications, Authentication, tích hợp AI.

Chi tiết phạm vi (đã hiệu chỉnh để không vượt danh sách đã duyệt) xem mục 7.4.

### QĐ-H5 — Trạng thái Agent &nbsp; **[ĐÃ DUYỆT]**

**Nội dung đã duyệt**
- Không tuyên bố "thời gian thực" khi chưa có nguồn dữ liệu xác thực.
- Phân biệt **trạng thái do người dùng cập nhật** và **trạng thái do Worker ghi nhận**.
- Có **Last Activity**.
- Giai đoạn đầu dùng **polling** hợp lý.
- **Không** tự xây SignalR/Event Bus.

**Phạm vi áp dụng:** đây là ràng buộc thiết kế cho Giai đoạn B (entity Agent, use case, `AgentStatusCard`) và cho nhãn/ngôn ngữ giao diện. **Giai đoạn 1 không có dữ liệu Agent** nên không triển khai polling hay thẻ Agent.

**[ĐỀ XUẤT] — chi tiết polling, chốt ở Giai đoạn B**
- Một bộ hẹn giờ duy nhất ở trang/container (`PeriodicTimer`), hủy khi dispose, không chồng tick, chu kỳ cấu hình được.
- Giá trị chu kỳ mặc định chưa chốt; quyết định khi có dữ liệu thật và đo tải.
- Nhãn hiển thị: "Trạng thái hiện tại" kèm **nguồn** (người dùng / Worker) và **Last Activity**; không dùng "real-time".
- `Docs/Design/Navigation-Structure.md` mục 3.2 hiện còn nhãn "thời gian thực": cần chủ tài liệu chỉnh (mục 3, C5). Reviewer không sửa.

### QĐ-M1 — Mô hình trạng thái Agent &nbsp; **[ĐÃ DUYỆT]**

**Nội dung đã duyệt**
- Tách **Operational Mode** và **Execution Status** thành hai thuộc tính **độc lập**.
- **Không** gộp `Manual Controlled` vào `Working`/`Idle`.

**Phần còn lại của M1 chưa được duyệt riêng [MỞ]:** thống nhất tên "Quota Alert"/"Quota Exceeded", việc `Completed` không thuộc vòng đời Task, và việc dùng một nguồn enum duy nhất cho trạng thái. Chốt cùng thiết kế entity ở Giai đoạn B. Bộ giá trị cụ thể của hai thuộc tính cũng chốt ở Giai đoạn B (gợi ý ban đầu: Operational Mode = Manual / Automated-Local; Execution Status = Working / Waiting Review / Idle / Blocked) và **chưa phải quyết định**.

### QĐ-M7 — Accessibility &nbsp; **[ĐÃ DUYỆT]**

**Nội dung đã duyệt**
- Kiểm tra tương phản **bằng công cụ**.
- Đạt **WCAG 2.2 AA**.

**Hệ quả (chuẩn đã duyệt thay thế "WCAG 2.1 AA" trong Design System Specification)**
- Các tiêu chí mới của 2.2 AA liên quan trực tiếp đến shell: **2.4.11 Focus Not Obscured (Minimum)** (Topbar cố định, Context Panel dạng overlay không được che hoàn toàn phần tử đang focus), **2.5.8 Target Size (Minimum)** (điều khiển tối thiểu 24×24 CSS px, có ngoại lệ). Các tiêu chí 2.5.7, 3.2.6, 3.3.7, 3.3.8 chủ yếu không áp dụng ở Giai đoạn 1 (không kéo thả, không form, không đăng nhập) và phải ghi rõ "N/A".
- Viền control phải đạt **≥ 3:1** (1.4.11) ở cả Light và Dark. Giá trị `--border-strong` trong Design System (≈1.9:1 theo tính tay ở v1) **không** được dùng cho viền control. Nếu token Fluent mặc định đạt thì dùng; nếu không, điều chỉnh qua token mở rộng.
- Công cụ tự động chỉ phủ một phần tiêu chí. Developer chỉ được báo cáo **những gì đã đo/kiểm thật**; kết luận "đạt AA" chỉ đưa ra sau khi có bằng chứng, phần chưa kiểm phải ghi "chưa xác minh". Cách thực hiện cụ thể của skip-link, quản lý focus, `aria-current` vẫn thuộc L4 [MỞ] nhưng kết quả phải thỏa chuẩn đã duyệt.

---

## 3. BẢNG ĐIỀU KIỆN C1–C5 (CẬP NHẬT)

| # | Điều kiện (từ v1) | Trạng thái | Còn lại |
|---|---|---|---|
| C1 | Chốt thư viện UI | **ĐÃ DUYỆT** (QĐ-H1) | Spike bắt buộc; ghim phiên bản; xác nhận Q8 (gói Icons) |
| C2 | Chốt render mode + prerender | **ĐÃ DUYỆT** (QĐ-H2; prerender tắt) | Xác minh trong spike (lỗi `Error.razor`, skeleton, gọi trùng) |
| C3 | Chốt cách truy cập dữ liệu | **ĐÃ DUYỆT CÓ ĐIỀU KIỆN** (QĐ-H3) | Q1: thời điểm và phạm vi tác vụ Infrastructure |
| C4 | Cắt phạm vi UI Foundation | **ĐÃ DUYỆT** (QĐ-H4) | Mục 7.4: các hạng mục phụ thuộc quyết định chưa có |
| C5 | Chỉnh 4 điểm trong tài liệu thiết kế | **MỘT PHẦN** | Nhãn "real-time" (H5), mô hình trạng thái (M1) và tương phản/chuẩn WCAG (M7) đã được duyệt nhưng **`Docs/Design/*` chưa được cập nhật** (ngoài phạm vi Reviewer, cần chủ tài liệu). Breakpoint (M6) vẫn **[MỞ]** |

---

## 4. SPIKE BẮT BUỘC — GIAI ĐOẠN 0

> Thực hiện bởi Kilo (đây là việc triển khai/kiểm chứng, không thuộc vai trò Reviewer). Spike phải **nhỏ**.

### 4.1 Mục tiêu
Chứng minh Fluent UI Blazor v5 hoạt động ổn định cho shell của dự án trong **Blazor Server, InteractiveServer toàn cục, prerender tắt**, và đạt chuẩn truy cập đã duyệt, trước khi cam kết triển khai UI Foundation.

### 4.2 Nội dung spike

| # | Hạng mục | Cần chứng minh |
|---|---|---|
| S1 | Cài đặt | Gói ổn định mới nhất, **ghim phiên bản chính xác**, ghi ngày kiểm tra NuGet; build 0 lỗi, 0 cảnh báo; test cũ vẫn PASS |
| S2 | Render mode | `InteractiveServer(prerender: false)` ở `App.razor` cho `Routes` và `HeadOutlet`; xử lý `Error`/`NotFound`; `/health` vẫn `Healthy`; không khởi tạo trùng (bộ đếm/log) |
| S3 | Skeleton | Hiện trước khi circuit kết nối, biến mất đúng lúc, không nhấp nháy, không kẹt khi lỗi |
| S4 | Shell | Bố cục cơ bản Sidebar + Topbar + vùng nội dung bằng thành phần Fluent v5; Sidebar mở rộng/thu gọn; dạng drawer trên màn hình hẹp |
| S5 | Theme | Light/Dark/System chuyển đổi được; ghi nhận cơ chế dùng và có/không nhấp nháy khi tải; **chưa chốt** cơ chế lưu (M3 vẫn [MỞ]) |
| S6 | Lớp bọc | `StatusPill` (icon + nhãn + màu, không chỉ dựa vào màu) và `PageHeader` bọc Fluent; một Page mẫu dùng chúng mà **không** có `using` Fluent; kiểm chứng cách chặn bằng `_Imports.razor` phân tầng |
| S7 | Context Panel Host | Dựng bằng Drawer/Dialog của Fluent: mở/đóng, `Esc`, đưa focus vào khi mở và trả focus khi đóng, không che phần tử đang focus (2.4.11), không bẫy bàn phím (2.1.2) |
| S8 | Token | Bảng ánh xạ token (Design System → Fluent hoặc token mở rộng), liệt kê khoảng trống; **không** tạo bộ token trùng |
| S9 | Truy cập | Đo bằng công cụ: tương phản (chữ, viền control ≥ 3:1, focus ring) ở Light và Dark; kích thước mục tiêu 24px; thao tác bàn phím; nêu rõ công cụ đã dùng |
| S10 | Ghi nhận | Kích thước CSS/JS do thư viện thêm vào (thông tin tham khảo); lỗi console; hành vi `ReconnectModal` và `#blazor-error-ui` ở Dark (báo cáo, **không** tự xử lý nếu thuộc M2) |

### 4.3 Gate G1 (điều kiện qua spike)
- **Đạt** khi S1–S7 và S9 đạt, S8 được nộp, S10 được báo cáo.
- **Không đạt:** Kilo dừng và báo cáo bằng chứng. **Không** tự chuyển sang phương án khác. Người dùng quyết định (phương án B/C của v1 hoặc điều chỉnh).

### 4.4 Ràng buộc của spike
- Không đổi Domain/Application/Infrastructure; không truy cập database; không dữ liệu nghiệp vụ.
- Dùng nhánh/bản làm việc tách biệt; **không commit/push** trừ khi người dùng yêu cầu. Mã spike là **mã bỏ đi** trừ khi người dùng duyệt giữ lại.
- Không thêm gói ngoài Fluent UI Blazor chính. **Không** thêm `...Components.Icons` trong spike; nếu cần icon, dùng SVG tối thiểu và báo cáo có cần gói Icons hay không (Q8).
- Sản phẩm bàn giao: báo cáo spike theo quy ước `.temp/logs/YYYY-MM-DD-fluentui-spike-report.md` và tài liệu bàn giao trong `.temp/handoffs/` (AGENTS.md mục 11).

---

## 5. PHÁT HIỆN CHƯA QUYẾT ĐỊNH — GIỮ NGUYÊN **[MỞ]**

> Nội dung dưới đây là nội dung gốc của báo cáo v1 (Medium/Low chưa được quyết định). Không phải yêu cầu triển khai. Mỗi mục có thể có ghi chú giao thoa với quyết định đã duyệt.

### 5.1 MEDIUM

#### M2. Còn nguyên template: Bootstrap, layout gradient, icon Bootstrap, màu cứng
- **Vị trí:** `App.razor` nạp `bootstrap.min.css` và `app.css`; `MainLayout.razor.css` (gradient `rgb(5,39,103)`), `NavMenu.razor(.css)` (class `navbar`, `nav-link`, icon data-URI); `Home/Counter/Weather` mẫu.
- **Tác động:** Style Bootstrap (`.btn`, `.table`, `.nav-link`, reset toàn cục) sẽ va chạm với hệ token mới, đặc biệt khi dùng Fluent UI Blazor. Thiết kế **không đề cập kế hoạch dọn template**.
- **Dark mode bị phá bởi màu cứng:** `ReconnectModal.razor.css` có `background-color: white`; `#blazor-error-ui` có `color-scheme: light only` và nền `lightyellow`.
- **Đề xuất gốc:** Thêm bước "Template cleanup": gỡ Bootstrap, thay `MainLayout`/`NavMenu`, xóa `Counter`/`Weather` khi không còn cần, chuyển modal kết nối lại và error UI sang token.
- *Ghi chú giao thoa:* tài liệu của thư viện cho biết style Bootstrap có thể gỡ khi không còn dùng. Quyết định **có gỡ Bootstrap và dọn template trong UI Foundation hay không** vẫn chờ người dùng (Q3).

#### M3. Theme management chưa có cơ chế
- Thiết kế chỉ nói "menu chuyển Light/Dark" và "ghi nhớ tùy chọn" (Sidebar) mà không nói **lưu ở đâu, áp dụng khi nào**.
- **Rủi ro:** nhấp nháy sai theme khi tải trang (FOUC); `SystemSettings` là bảng **toàn hệ thống**, không phải cấu hình từng người dùng, và chưa có User.
- **Đề xuất gốc:** Mặc định theo `prefers-color-scheme`; tùy chọn người dùng lưu ở cookie (để server render đúng thuộc tính `data-theme` ngay) hoặc `localStorage` + script nhỏ trong `<head>` chạy trước khi vẽ. Không dùng `SystemSettings` cho tùy chọn cá nhân. Sidebar collapse cũng lưu cùng cơ chế.
- *Ghi chú giao thoa:* Theme thuộc phạm vi đã duyệt (QĐ-H4) nhưng **cơ chế lưu chưa được duyệt** (Q4). Lưu ý với `prerender: false` (QĐ-H2), vấn đề nhấp nháy theme cần được đánh giá lại trong spike S5.

#### M4. Cơ chế Layout ↔ Page chưa xác định
- Cây component đặt `WorkspaceHeader` (Title, Description, Primary Actions), Breadcrumb và nội dung Context Panel **trong layout**, nhưng Razor layout không nhận tham số từ trang.
- **Đề xuất gốc (có sẵn trong framework, không cần package):** `SectionOutlet`/`SectionContent` cho `PageActions`, `Breadcrumb`, `ContextPanel`; hoặc mỗi trang dùng component `PageHeader` (Title/Description/Actions) thay vì đưa header vào layout. Layout chỉ giữ vỏ shell. `FocusOnNavigate Selector="h1"` hiện có yêu cầu tiêu đề trang là `h1`.

#### M5. Context Panel và routing
- Chọn Project/Task/Agent mở panel nhưng không nói trạng thái lưu ở đâu. Lưu chỉ trong service scoped thì mất khi circuit rớt/tải lại, không có deep link, nút Back không đóng panel.
- Breadcrumb ví dụ `Projects / CyberDrift RPG / Tasks` ngụ ý route lồng `/projects/{id}/tasks`, nhưng Navigation lại định nghĩa `/tasks` phẳng. Hai ngữ cảnh Task (toàn cục vs theo dự án) chưa được phân định.
- **Đề xuất gốc:** thực thể đang chọn nằm ở **query string** (ví dụ `?inspect=task:{id}`); service scoped chỉ giữ trạng thái đóng/mở UI. Giữ route phẳng ở giai đoạn này, dự kiến route theo dự án ở Giai đoạn B. **Không** thêm tiền tố "workspace" vào route trước khi có nhu cầu thật.

#### M6. Responsive dựa viewport trong khi độ rộng khả dụng phụ thuộc Context Panel
- Phép tính ở `>= 1440px` khi mở panel: 1440 − 240 (Sidebar) − 360 (Panel) = 840px; trừ padding 24×2 và gap 20 còn khoảng 772px; cột `7/12` ≈ 450px; trừ padding panel 20×2 còn ≈ 410px, chỉ đủ **2 thẻ agent** (≈199px mỗi thẻ), không đủ 3 thẻ như thiết kế mô tả.
- Breakpoint không nhất quán: Design System dùng 768/1024/1440; Layout có thêm ngưỡng 1280px (thu Sidebar khi mở panel); Navigation gộp "768–1439px".
- **Đề xuất gốc:** dùng **CSS container queries** cho lưới panel/thẻ (hỗ trợ rộng rãi trên trình duyệt hiện đại) thay vì chỉ media query theo viewport; chốt một bảng breakpoint duy nhất.
- *Ghi chú giao thoa:* khi chưa có quyết định, Developer theo **baseline** `Docs/Design/Studio-Layout-Specification.md` như hiện có. Dashboard Skeleton (rỗng) chưa chịu ảnh hưởng của vấn đề thẻ agent.

#### M8. Ranh giới UI ↔ Infrastructure chỉ dựa vào kỷ luật
- `Studio.Web` tham chiếu cả Application lẫn Infrastructure (đúng cho composition root) nên biên dịch cho phép component dùng `StudioDbContext`.
- **Đề xuất gốc (chờ duyệt vì có thể thêm package):** một test kiến trúc đơn giản xác nhận không file `.razor`/`.cs` trong `Components/` chứa `Studio.Infrastructure`, `Microsoft.EntityFrameworkCore` hoặc `StudioDbContext`. Có thể bắt đầu bằng test quét văn bản (không cần package), nâng lên NetArchTest nếu cần.
- *Ghi chú giao thoa:* **quy tắc** (không truy cập Infrastructure/DbContext từ Razor) đã được duyệt ở QĐ-H3. Phần **[MỞ]** chỉ là việc có tự động hóa bằng test hay không. Trong lúc đó, kiểm tra thủ công ở mục 8.2.

#### M9. Danh sách AI Agent bị cố định trong thiết kế
- Dashboard liệt kê cứng 5 agent. Yêu cầu mở rộng "bổ sung AI Agent" đòi hỏi thẻ agent **hoàn toàn theo dữ liệu** (tên, vai trò, chế độ, trạng thái đều từ Application). Không hard-code tên agent trong component hay CSS (kể cả màu theo từng agent).

### 5.2 LOW

| # | Phát hiện | Gợi ý gốc |
|---|---|---|
| L1 | `App.razor` có `<html lang="en">` trong khi giao diện tiếng Việt | Đặt `lang="vi"` (ảnh hưởng đọc màn hình, kiểm tra chính tả trình duyệt) |
| L2 | Nhãn menu tiếng Anh ("Studio Overview", "Deliverables") xen mô tả tiếng Việt, chưa có quyết định ngôn ngữ UI | Chốt: UI tiếng Việt hay song ngữ. **Chưa** thêm `IStringLocalizer` nếu chưa cần |
| L3 | Font `Segoe UI Variable` chỉ có sẵn trên Windows 11; `Inter` chưa được nạp | Dùng system font stack, hoặc tự host font. Tránh CDN ngoài (liên quan Giai đoạn G) |
| L4 | Thiếu skip-link, quản lý focus khi mở Context Panel dạng drawer/sheet, `aria-current` cho mục menu đang chọn | Bổ sung vào tiêu chí nghiệm thu UI. *(Chuẩn WCAG 2.2 AA đã duyệt buộc đạt kết quả tương ứng; cách thực hiện vẫn [MỞ].)* |
| L5 | `Docs/Design/*` đã nằm trong `Docs/` (khu vực tài liệu chính thức) | Theo `AGENTS.md` 11.4, đề xuất chưa duyệt nên ở `.temp/`. Xác nhận lại các tài liệu này đã được người dùng phê duyệt |
| L6 | `MapHealthChecks("/health")` chưa lọc theo tag `ready` đã khai báo | Chưa ảnh hưởng; xem lại khi có nhiều health check |
| L7 | Chưa có test cho component UI | Giai đoạn sau cân nhắc bUnit cho vài component logic (ví dụ ánh xạ trạng thái). Chưa cần ở giai đoạn Foundation |

---

## 6. RỦI RO KỸ THUẬT (CẬP NHẬT)

| Rủi ro | Xác suất | Ảnh hưởng | Giảm thiểu | Nguồn |
|---|---|---|---|---|
| Lỗi đồng thời `DbContext` trong Blazor Server khi có dữ liệu thật | Cao | Cao | QĐ-H3: factory + use case tổng hợp; tác vụ Infrastructure riêng | QĐ-H3 |
| Fluent UI Blazor v5 mới ổn định, có thể thay đổi giữa các phiên bản; không thuộc chính thức ASP.NET Core | Trung bình | Trung bình | Ghim phiên bản; lớp bọc mỏng; Page không phụ thuộc trực tiếp; không nâng cấp nếu chưa duyệt | QĐ-H1 |
| Spike không đạt (Fluent không hợp Blazor Server/prerender tắt/chuẩn truy cập) | Thấp–Trung bình | Cao (đổi hướng) | Gate G1; dừng và báo cáo, người dùng quyết định | QĐ-H1, QĐ-H2 |
| Trống màn hình trước khi circuit kết nối (prerender tắt) | Trung bình | Thấp–Trung bình | Skeleton tĩnh, `noscript`, xử lý lỗi kết nối | QĐ-H2 |
| `Error.razor` và `HttpContext` khi bật interactive toàn cục | Trung bình | Thấp | Kiểm chứng ở spike S2 | QĐ-H2 |
| Lớp bọc phình thành "bộ component thứ hai" (abstraction thừa) | Trung bình | Trung bình | Chỉ bọc cái Page dùng; giữ mỏng; Developer báo cáo khi định bọc thêm | QĐ-H1 |
| Hai hệ token chồng nhau (spec cũ + Fluent) | Trung bình | Trung bình | Bảng ánh xạ S8; không tạo biến `--bg-*` song song | QĐ-H1 |
| Hiểu sai trạng thái Agent là "đo được" | Trung bình | Cao | QĐ-H5, QĐ-M1: nguồn trạng thái, Last Activity, tách mode/status | QĐ-H5, QĐ-M1 |
| Công cụ tự động tạo cảm giác "đạt AA" khi chưa đủ | Trung bình | Trung bình | Báo cáo rõ phần đã đo/chưa kiểm; kiểm bàn phím thủ công | QĐ-M7 |
| Dữ liệu giả rò rỉ vào `Studio.Web` | Thấp (đã cắt phạm vi) | Trung bình | Dashboard chỉ có Empty State, không số liệu giả | QĐ-H4 |
| Dọn template/Bootstrap gây va chạm CSS hoặc phá Dark mode | Trung bình | Trung bình | Chờ quyết định M2; spike S10 ghi nhận hiện trạng | M2 [MỞ] |
| Thay đổi `AddDbContextFactory` ảnh hưởng `DatabaseHealthCheck`/test | Thấp | Thấp–Trung bình | Phạm vi tác vụ Infrastructure có kiểm tra rõ (QĐ-H3, mục 8.3) | QĐ-H3 |

---

## 7. KIẾN TRÚC COMPONENT (CẬP NHẬT)

### 7.1 Nguyên tắc

| # | Nguyên tắc | Căn cứ | Trạng thái |
|---|---|---|---|
| 1 | Giữ **một** project UI (`Studio.Web`); chưa tách Razor Class Library | Đơn giản hóa (AGENTS.md 4.2) | [ĐỀ XUẤT] |
| 2 | Page/Container là nơi **duy nhất** gọi use case của Application; component trình bày chỉ nhận `[Parameter]` và phát `EventCallback`, không inject service nghiệp vụ | QĐ-H3 | [ĐÃ DUYỆT] (phần "không truy cập Infrastructure/DbContext"); phần còn lại [ĐỀ XUẤT] |
| 3 | Page **không** phụ thuộc trực tiếp Fluent; dùng Studio Components bọc thư viện | QĐ-H1 | [ĐÃ DUYỆT] |
| 4 | Lớp bọc **mỏng**, chỉ bọc cái Page dùng; không dựng lại toàn bộ Fluent | QĐ-H1 + AGENTS.md 4.2 | [ĐỀ XUẤT] |
| 5 | Không tạo abstraction mới (view-model factory, mediator, event bus) khi chưa có nhu cầu | AGENTS.md 4.2, QĐ-H5 (không tự xây Event Bus) | [ĐÃ DUYỆT] cho Event Bus/SignalR; phần còn lại [ĐỀ XUẤT] |
| 6 | Mỗi loại phần tử UI chỉ có **một** component; biến thể qua tham số | Tránh trùng lặp | [ĐỀ XUẤT] |
| 7 | Trạng thái UI (theme, sidebar, panel) dùng service **scoped**; **không** dùng singleton cho trạng thái người dùng | Đặc thù Blazor Server | [ĐỀ XUẤT] |
| 8 | Tải dữ liệu một lần ở `OnInitializedAsync`, hủy khi dispose | QĐ-H2 | [ĐÃ DUYỆT] (mục tiêu); cách thực hiện [ĐỀ XUẤT] |

### 7.2 Cấu trúc thư mục **[ĐỀ XUẤT]**

```text
src/Studio.Web/
├── Components/
│   ├── App.razor              # InteractiveServer(prerender:false), skeleton tĩnh (QĐ-H2)
│   ├── Routes.razor
│   ├── _Imports.razor         # KHÔNG using Fluent ở gốc (QĐ-H1)
│   ├── Layout/                # StudioShellLayout, SidebarNavigation, TopNavigationBar, ContextPanelHost
│   │   └── _Imports.razor     # có using Fluent
│   ├── Shared/                # Primitives bọc Fluent: StatusPill, EmptyState, PageHeader, Panel...
│   │   └── _Imports.razor     # có using Fluent
│   ├── Studio/                # (Giai đoạn B) component theo nghiệp vụ nhận DTO: AgentStatusCard...
│   └── Pages/
│       └── Overview/          # Dashboard Skeleton ("/")
├── Services/                  # CHỈ trạng thái UI (ThemeState, ShellState nếu cần). Không nghiệp vụ.
└── wwwroot/
    └── css/                   # CSS toàn cục tối thiểu + token mở rộng (nếu cần); không bộ token thứ hai
```

Ghi chú: `Studio/` (component nghiệp vụ như `AgentStatusCard`) **chưa** thuộc Giai đoạn 1.

### 7.3 Token và CSS
- **[ĐÃ DUYỆT]** Nguồn token duy nhất là Fluent; token mở rộng (nếu có) tham chiếu token Fluent; không bộ biến thứ hai (QĐ-H1).
- **[CẦN SPIKE]** Bảng ánh xạ và tên token chính xác (S8).
- **[ĐỀ XUẤT]** Component dùng token, không mã màu/kích thước cứng. `::deep` chỉ khi bắt buộc. Tránh selector theo tên thẻ toàn cục trong `.razor.css`. Cân nhắc `@layer` để kiểm soát thứ tự với CSS thư viện.

### 7.4 Phạm vi UI Foundation (đã hiệu chỉnh theo QĐ-H4)

> Hiệu chỉnh so với mục 5.4 của v1: **rút** các hạng mục phụ thuộc quyết định chưa có hoặc không nằm trong danh sách đã duyệt, để không vượt phạm vi.

**A. Trong phạm vi (đã duyệt)**

| Hạng mục | Nội dung giới hạn |
|---|---|
| Render mode + skeleton | Theo QĐ-H2 |
| Shell | `StudioShellLayout` thay layout mẫu |
| Sidebar | 8 mục theo `Navigation-Structure.md`; mở rộng/thu gọn; drawer trên màn hình hẹp |
| Topbar | Nút menu (mobile), nhận diện, điều khiển Theme. **Không**: Global Search, Notifications, User/Auth, chỉ báo AI Agent Status (cần dữ liệu), điều khiển giả. Các phần này được **ẩn**, không hiển thị dạng nút vô hiệu |
| Theme | Light / Dark / System |
| Design Tokens | Fluent là nguồn; token mở rộng tối thiểu |
| Primitives | Theo mục 5.4 v1: `StatusPill`, `EmptyState`, `PageHeader`, `Panel/Card`; `Button`, `Icon` chỉ bọc khi spike cho thấy cần. Mỗi mục bọc phải báo cáo lý do |
| Context Panel Host | Component nhận tham số (mở/đóng, tiêu đề, nội dung, đóng), `Esc`, quản lý focus. **Không** có nội dung nghiệp vụ |
| Dashboard Skeleton | Trang `/` với **6 panel khung rỗng + Empty State**: AI Team Status, Tasks Overview, Workflow Activity, Active Projects, Recent Deliverables, Recent Activities. Bố cục theo baseline `Navigation-Structure.md`. **Không** số liệu, bộ đếm hay dữ liệu giả; Empty State chỉ mô tả nội dung sẽ hiển thị |

**B. Phụ thuộc quyết định chưa có (không tự thực hiện, chờ xác nhận)**

| Hạng mục | Chờ |
|---|---|
| Gỡ Bootstrap, xóa `Counter`/`Weather`/`Home` mẫu, dọn `NavMenu` cũ | M2 (Q3) |
| `lang="vi"` | L1 (Q10) |
| Cơ chế **lưu** Theme và trạng thái Sidebar | M3 (Q4) |
| Breadcrumb, cách Layout nhận nội dung từ Page | M4 (Q5) |
| Cách Page mở Context Panel (query string / service) | M5 (Q5) |
| Container queries, bảng breakpoint hợp nhất | M6 (Q6) |
| Mục Sidebar trỏ đến trang chưa tồn tại | Q7 |
| Gói `Microsoft.FluentUI.AspNetCore.Components.Icons` | Q8 |

Trong lúc chờ: Theme hoạt động ở mức **Light/Dark/System không lưu** (hoặc theo cơ chế tối thiểu do spike ghi nhận), Page vẫn dùng `PageHeader` trong trang, responsive theo baseline.

**C. Ngoài phạm vi (không làm)**
Nghiệp vụ thật; Global Search; Notifications; Authentication/User Profile; tích hợp AI; polling/SignalR/Event Bus; trang module (`/projects`, `/tasks`...) ngoài việc hiển thị nếu Q7 được duyệt; hành động "New Task/New Project"; thay đổi Domain/Application/Infrastructure; trang mẫu component (chỉ được dùng trong spike); test component UI (L7).

### 7.5 Khả năng mở rộng

| Yêu cầu | Đánh giá |
|---|---|
| Nhiều module | Đạt: mỗi module một thư mục trong `Pages/`, tái dùng `Shared/` và `Studio/` |
| Nhiều workspace | Chưa cần; không thêm tiền tố route trước khi có nhu cầu thật (M5 [MỞ]) |
| Bổ sung AI Agent | Đạt nếu thẻ Agent hoàn toàn theo dữ liệu (M9 [MỞ]); mô hình Mode/Status tách rời (QĐ-M1) |
| Tích hợp Workflow Engine | Đạt: UI chỉ đọc trạng thái qua Application; Worker ghi vào DB; làm mới bằng polling (QĐ-H5), đánh giá lại cơ chế đẩy ở Giai đoạn D |

---

## 8. TIÊU CHÍ NGHIỆM THU CHO KILO

### 8.1 Spike (Giai đoạn 0)
Theo bảng S1–S10 và Gate G1 (mục 4). Báo cáo phải nêu: phiên bản đã ghim, lệnh đã chạy, kết quả thực tế, phần **chưa kiểm chứng** và lý do.

### 8.2 UI Foundation (Giai đoạn 1, sau Gate G1)

**Kiểm tra bắt buộc**
1. `dotnet restore`, `dotnet build AI.GameStudio.slnx` → 0 lỗi, 0 cảnh báo.
2. `dotnet test AI.GameStudio.slnx` → toàn bộ test cũ (17) vẫn PASS.
3. Chạy Web: `/health` trả `200 Healthy`.

**Ranh giới kiến trúc**
4. Không có tham chiếu tới `Studio.Infrastructure`, `Microsoft.EntityFrameworkCore`, `StudioDbContext` trong `src/Studio.Web/Components/`. Cách kiểm tra (không cần package), kết quả mong đợi: không có kết quả.
   ```powershell
   Get-ChildItem src/Studio.Web/Components -Recurse -Include *.razor,*.cs |
     Select-String -Pattern 'Studio\.Infrastructure|Microsoft\.EntityFrameworkCore|StudioDbContext'
   ```
5. Page trong `Components/Pages/` không dùng trực tiếp component `Fluent*` (kiểm tra bằng tìm `Fluent`, kết quả mong đợi: không có).
6. Không đổi Domain/Application/Infrastructure; không migration; không đụng database.
7. Không thêm gói ngoài Fluent UI Blazor đã duyệt; phiên bản ghim; không có secret trong source.

**Render mode và khởi tạo**
8. `InteractiveServer(prerender: false)` ở `App.razor`; skeleton hiển thị trước khi kết nối, biến mất đúng lúc, có `noscript`.
9. Không có khởi tạo/truy vấn trùng (bằng chứng bộ đếm/log); `Error` và `NotFound` hoạt động.

**Shell, Theme, Token**
10. Shell, Sidebar (8 mục), Topbar đúng phạm vi mục 7.4-A; không điều khiển giả cho tính năng ngoài phạm vi.
11. Light/Dark/System chuyển được; toàn shell hiển thị đúng ở cả hai; ghi nhận `ReconnectModal`/`#blazor-error-ui` ở Dark (báo cáo nếu lỗi, xử lý theo M2).
12. Không có bộ biến CSS thứ hai trùng Fluent; có bảng ánh xạ token; không mã màu cứng trong CSS component ngoài token.

**Primitives và Dashboard**
13. `StatusPill` hiển thị **icon + nhãn + màu**, không chỉ màu.
14. Dashboard: đúng 6 panel, Empty State, **không** số liệu/dữ liệu giả; không gọi Application/DB.
15. Context Panel Host: mở/đóng, `Esc`, focus vào khi mở và trả về khi đóng, không bẫy bàn phím.

**Truy cập (WCAG 2.2 AA, QĐ-M7)**
16. Bảng đo tương phản (cặp màu, tỉ lệ, công cụ) ở Light và Dark: chữ thường ≥ 4.5:1, chữ lớn ≥ 3:1, viền control/focus indicator ≥ 3:1.
17. Thao tác bàn phím toàn bộ shell (`Tab`, `Enter`, `Space`, `Esc`); focus nhìn thấy rõ; focus không bị Topbar/panel che hoàn toàn (2.4.11); không bẫy bàn phím.
18. Mục tiêu tương tác ≥ 24×24 CSS px (2.5.8) hoặc ghi rõ ngoại lệ.
19. Reflow ở 320px và phóng to chữ 200% không mất nội dung/chức năng.
20. Tiêu chí không áp dụng (kéo thả, form, đăng nhập) ghi rõ "N/A". Phần chưa kiểm chứng ghi "chưa xác minh". Không tự kết luận "đạt AA" khi thiếu bằng chứng.

**Báo cáo**
21. Theo mẫu `AGENTS.md` mục 9 (Kết quả, File thay đổi, Kiểm tra, Lưu ý, Bước tiếp theo), nêu chính xác lệnh đã chạy và kết quả.

### 8.3 Tác vụ Infrastructure H3 (chỉ khi người dùng kích hoạt, Q1) **[ĐỀ XUẤT]**
1. Chỉ sửa đăng ký trong `Studio.Infrastructure/DependencyInjection.cs`; `IDbContextFactory<StudioDbContext>` resolve được; `EnableRetryOnFailure` giữ nguyên.
2. Có test (SQLite in-memory) chứng minh factory tạo các context độc lập.
3. `DatabaseHealthCheck`, `DependencyInjectionTests`, `StudioDbContextTests` và toàn bộ 17 test vẫn PASS; `/health` vẫn `Healthy`.
4. Không migration mới, không đổi entity, không đụng database khác ngoài `AI_GameStudio_Dev`.

---

## 9. QUYẾT ĐỊNH CÒN CẦN XÁC NHẬN

### 9.1 Chặn Giai đoạn 1 (sau spike)

| # | Câu hỏi | Gợi ý của Reviewer (không ràng buộc) | Liên quan |
|---|---|---|---|
| Q3 | Có gỡ Bootstrap và dọn template (Counter/Weather/Home mẫu, `NavMenu` cũ, layout gradient) **trong** UI Foundation? | Nên có: shell mới thay layout cũ, và thư viện cho biết có thể gỡ Bootstrap | M2 |
| Q7 | Mục Sidebar trỏ tới trang chưa tồn tại thì hiển thị thế nào (trang "Chưa triển khai", mục vô hiệu hóa, hoặc ẩn)? | Mục vô hiệu hóa kèm chú thích tránh sinh nhiều trang giả; cần bạn chọn | QĐ-H4 |
| Q8 | Có dùng gói `Microsoft.FluentUI.AspNetCore.Components.Icons`, hay icon SVG tối thiểu? | Quyết định sau khi spike báo cáo nhu cầu và kích thước; gói thêm phải được duyệt (AGENTS.md mục 6) | QĐ-H1 |
| Q2 | Xác nhận lại chiến lược `prerender: false` sau kết quả spike | Giữ nguyên trừ khi spike chỉ ra vấn đề | QĐ-H2 |

### 9.2 Chặn một phần (có giá trị mặc định tạm)

| # | Câu hỏi | Giá trị tạm trong lúc chờ | Liên quan |
|---|---|---|---|
| Q4 | Cơ chế lưu Theme/Sidebar (cookie, localStorage, khác) | Không lưu | M3 |
| Q5 | Cách Page đưa Breadcrumb/Actions lên Layout và cách mở Context Panel (SectionOutlet, query string...) | `PageHeader` đặt trong trang; Context Panel Host dùng tham số | M4, M5 |
| Q6 | Container queries và bảng breakpoint hợp nhất | Theo baseline Design | M6 |
| Q10 | `lang="vi"` và ngôn ngữ giao diện | Giữ nguyên | L1, L2 |

### 9.3 Không chặn

| # | Câu hỏi | Khi nào cần |
|---|---|---|
| Q1 | **Thời điểm và phạm vi** tác vụ Infrastructure H3: làm ngay như tác vụ riêng hay đầu Giai đoạn B, trước use case đầu tiên? | Trước khi có use case đọc dữ liệu đầu tiên. Gợi ý: đầu Giai đoạn B để tránh thay đổi chưa có người dùng |
| Q11 | Ai cập nhật `Docs/Design/*` theo QĐ-H5, QĐ-M1, QĐ-M7 (nhãn "real-time", trạng thái Agent, chuẩn WCAG 2.2, token viền)? | Trước khi coi tài liệu thiết kế khớp quyết định. Reviewer không sửa |
| Q12 | Xác nhận trạng thái duyệt của `Docs/Design/*` và vị trí lưu (L5) | Khi dọn tài liệu |
| Q13 | Cập nhật `CONTEXT.md` ghi các quyết định QĐ-H1…QĐ-M7 (AGENTS.md mục 8) | Sau khi bạn xác nhận bản v2; giao cho Kilo |
| Q9 | Bộ giá trị Operational Mode / Execution Status, tên "Quota Alert/Exceeded", nguồn enum duy nhất, chu kỳ polling, abstraction truy vấn | Thiết kế entity Giai đoạn B |
| Q14 | Tự động hóa kiểm tra ranh giới bằng test kiến trúc (M8) | Khi cần siết chặt; hiện kiểm thủ công |

---

## 10. CHECKLIST BÀN GIAO CHO KILO

### 10.1 Giai đoạn 0 — Spike (có thể bàn giao ngay)

**Trước khi bắt đầu**
- [ ] Đọc `AGENTS.md`, `CONTEXT.md`, `Docs/Architecture/UI-Architecture-Review.md` (v2), `Docs/Design/*`.
- [ ] Tự kiểm tra vai trò (AGENTS.md mục 2): đây là việc triển khai/kiểm chứng, thuộc Kilo.
- [ ] Chạy `Get-Location` xác nhận đang ở thư mục gốc dự án trước mọi lệnh `dotnet`.
- [ ] Làm việc trên nhánh/bản làm việc tách biệt; **không commit/push**.
- [ ] Kiểm tra phiên bản ổn định mới nhất của Fluent UI Blazor v5 trên NuGet và ghim chính xác.

**Thực hiện**
- [ ] S1–S10 theo mục 4.2.
- [ ] Không đổi Domain/Application/Infrastructure; không truy cập database; không thêm gói ngoài Fluent (không thêm gói Icons).
- [ ] Không sửa `Docs/Design/*`, không sửa `AGENTS.md`.

**Bàn giao lại**
- [ ] Báo cáo spike: `.temp/logs/YYYY-MM-DD-fluentui-spike-report.md`.
- [ ] Tài liệu bàn giao: `.temp/handoffs/YYYY-MM-DD-kilo-to-reviewer.md` (agent gửi/nhận, ngày, mục tiêu, việc đã làm, file đã đổi, vấn đề tồn tại, việc cần làm tiếp).
- [ ] Nêu rõ Gate G1 **đạt/không đạt** kèm bằng chứng; liệt kê phần chưa xác minh.

**Prompt đề xuất cho Kilo (sao chép được)**

```text
Bạn là Kilo Code — Implementation Agent. Nhiệm vụ: SPIKE Fluent UI Blazor v5 cho Studio.Web (Giai đoạn 0).

Bối cảnh & quyết định đã duyệt (xem Docs/Architecture/UI-Architecture-Review.md v2, mục 2):
- Chọn Fluent UI Blazor v5; Studio Components bọc thư viện, Page không dùng trực tiếp Fluent; không tạo hệ token thứ hai.
- InteractiveServer toàn cục tại App.razor, prerender: false, có skeleton, tránh khởi tạo/truy vấn trùng.
- Razor không truy cập Infrastructure/DbContext. Spike KHÔNG truy cập database, KHÔNG đổi Domain/Application/Infrastructure.
- Chuẩn truy cập: WCAG 2.2 AA, đo bằng công cụ.

Việc cần làm: S1–S10 ở mục 4.2 của tài liệu trên. Ghim phiên bản chính xác. Không thêm gói Icons. Không commit/push.
Không sửa Docs/Design/*. Không mở rộng phạm vi (không Global Search, Notifications, Auth, dữ liệu thật, tích hợp AI).
Nghiệm thu: Gate G1 (mục 4.3). Nếu không đạt thì dừng và báo cáo, không tự đổi phương án.
Báo cáo: theo mẫu AGENTS.md mục 9, lưu báo cáo spike và tài liệu bàn giao trong .temp/ theo mục 4.4.
```

### 10.2 Giai đoạn 1 — UI Foundation (chưa bàn giao)
Điều kiện: Gate G1 đạt; người dùng xác nhận Q3, Q7, Q8 (và Q2 nếu spike có vấn đề); các mục chờ ở 9.2 dùng giá trị tạm hoặc đã được quyết định.
- [ ] Phạm vi theo mục 7.4; nghiệm thu theo mục 8.2.
- [ ] Review độc lập trước khi coi là hoàn thành (Reviewer/Copilot).
- [ ] Cập nhật `CONTEXT.md` sau khi người dùng xác nhận (Q13).

### 10.3 Tác vụ Infrastructure H3 (chưa bàn giao)
Điều kiện: người dùng chốt Q1. Phạm vi và nghiệm thu theo QĐ-H3 và mục 8.3.

---

## 11. LỊCH SỬ THAY ĐỔI

| Phiên bản | Nội dung |
|---|---|
| v1 (2026-12-02) | Review ban đầu: 0 Critical, 5 High, 9 Medium, 7 Low; kết luận APPROVED WITH CHANGES |
| v2 (2026-12-02) | Ghi nhận 7 quyết định của người dùng (H1–H5, M1, M7) thành quyết định chính thức; chốt chiến lược prerender; cập nhật bảng C1–C5; thêm đặc tả spike và Gate G1; hiệu chỉnh phạm vi UI Foundation (rút hạng mục phụ thuộc quyết định chưa có); cập nhật kiến trúc component và cấu trúc thư mục; thêm tiêu chí nghiệm thu, danh sách quyết định cần xác nhận, checklist bàn giao. Giữ nguyên nội dung Medium/Low chưa quyết định (M2–M6, M8, M9, L1–L7), chỉ thêm ghi chú giao thoa |

### Tóm tắt phân loại hiện hành

| Mức | Tổng | Đã quyết định | Còn mở |
|---|---|---|---|
| Critical | 0 | — | — |
| High | 5 | 5 (H1–H5; H3 có điều kiện) | 0 |
| Medium | 9 | 2 (M1 một phần, M7) | M2–M6, M8, M9 và phần còn lại của M1 |
| Low | 7 | 0 | L1–L7 |

### Cơ sở review (không đổi so với v1)
Đã đọc: `CONTEXT.md`, `AGENTS.md`, `.github/copilot-instructions.md`, `Docs/Design/*` (4 tài liệu), tài liệu Foundation A, mã nguồn `Studio.Web` (trừ `wwwroot/`), `Studio.Infrastructure`, `Studio.Application/DependencyInjection.cs`, `Studio.Domain/Entities/SystemSetting.cs`. Chưa xác minh: nội dung `wwwroot/`; không build/chạy ứng dụng; các phép tương phản ở v1 là tính tay. Thông tin thư viện tra cứu ngày 2026-12-02. Các điểm kỹ thuật về Blazor/Fluent nêu ở mục 2 và 4 là **[CẦN SPIKE]**, chưa kiểm chứng trên dự án này.

**Kết luận: APPROVED WITH CHANGES.** Được phép bàn giao Giai đoạn 0 (spike) cho Kilo. Chưa bàn giao UI Foundation đầy đủ cho đến khi Gate G1 đạt và các xác nhận chặn ở mục 9.1 được giải quyết. Reviewer không triển khai, không sửa source, không sửa `Docs/Design/*`; các mục [ĐỀ XUẤT] và [MỞ] không phải yêu cầu cho đến khi người dùng quyết định.
