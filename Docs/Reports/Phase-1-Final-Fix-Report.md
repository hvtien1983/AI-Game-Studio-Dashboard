# Phase 1 — Final Fix Report (Theme Lifecycle & Skeleton Fallback)

> Ngày: 2026-12-02
> Agent: Kilo Code — Implementation Agent
> Nhánh: `feature/core-studio-ui-foundation` (KHÔNG commit/push/PR)
> Phạm vi: 2 mục sửa lỗi nhỏ (A: ThemeState concurrency/lifecycle; B: Skeleton CSS fallback).

## 1. Tóm tắt hai vấn đề đã sửa

- **A — ThemeState concurrency/lifecycle:** `InitializeAsync` cũ dùng `_initializing` khiến caller thứ hai trả về ngay (không chờ) → có thể nhận trạng thái "hoàn tất giả"; đồng thời `InitializeAsync` và `DisposeAsync` có thể xen kẽ tạo `DotNetObjectReference`/watcher sau khi đã dispose → rò rỉ tài nguyên.
- **B — Skeleton CSS fallback:** fallback cũ dùng `@keyframes ... to { display: none }`. `display` không phải thuộc tính có thể nội suy animation; dựa vào nó để "ẩn sau 12s" không đáng tin cậy và không xử lý việc chặn click/bàn phím.

## 2. Giải pháp concurrency/lifecycle được chọn (A)

- **Single-flight initialization:** dùng một `Task? _initTask` được tạo bên trong `lock (_sync)`. Caller đầu tiên tạo `_initTask = InitializeCoreAsync()`; các caller sau thấy `_initTask` khác null và **await cùng tác vụ** → tất cả chờ quá trình khởi tạo đầu tiên hoàn tất, không có "hoàn tất giả". Chỉ một `DotNetObjectReference` và một watcher được tạo.
- **Retry an toàn:** nếu `InitializeCoreAsync` fault (chỉ có thể từ `IThemeService.SetThemeAsync` vì các lời gọi JS đã bắt `JSException`), `InitializeAsync` xóa `_initTask` (nếu chưa bị thay thế và chưa dispose) rồi rethrow → lần gọi sau tạo tác vụ mới. `InitializeCoreAsync` cũng tự giải phóng `DotNetObjectReference` trong nhánh `catch` để retry không rò rỉ.
- **Không refactor:** giữ nguyên `ThemeMode`, `Current`, `SetAsync`, `OnSystemThemeChanged`, `IThemeService`, localStorage, quy tắc Light/Dark/System. Chỉ thêm `_initTask`/`_disposeTask`/`_disposed` và bỏ `_initializing`.

## 3. Bảo đảm không có initialization sau dispose (A2)

- `DisposeAsync` (bên trong `lock`) đặt `_disposed = true` và tạo `_disposeTask = DisposeCoreAsync()`.
- `InitializeCoreAsync` kiểm tra `_disposed` sau **mỗi** `await` (sau `studioGetTheme`, sau `SetThemeAsync`, trước khi tạo ref). Nếu đã dispose, nó dừng mà không tạo reference/watcher.
- `DisposeCoreAsync` **await `_initTask`** trước khi giải phóng → nếu init đang chạy, dispose chờ init kết thúc rồi mới dọn; nếu init đã đặt `_disposed` giữa chừng, init tự dừng, dispose thấy `_selfRef == null`.
- `InitializeAsync` sau khi đã dispose: `lock` thấy `_disposed` → trả `Task.CompletedTask` (không tạo gì).
- Không deadlock: `InitializeAsync` chỉ giữ `_sync` để tạo/await tác vụ (await nằm ngoài lock); `DisposeCoreAsync` await `_initTask` nhưng không giữ `_sync`. Không có chu trình chờ chéo.

## 4. Bảo đảm giải phóng DotNetObjectReference (A3)

- `DisposeCoreAsync` dùng `try/finally`: trong `finally`, nếu `_selfRef != null` → `await studioUnwatchSystemTheme` (bắt `JSException`/`JSDisconnectedException`), rồi `_selfRef.Dispose()` và null. `finally` bảo đảm reference luôn được giải phóng kể cả khi unwatch lỗi.
- Không fire-and-forget: mọi thao tác JS đều `await`.
- Gọi nhiều lần: `_disposeTask` được cache; `DisposeAsync` trả cùng `_disposeTask` → idempotent, không lỗi.
- Nếu init fault sau khi tạo ref, nhánh `catch` của `InitializeCoreAsync` cũng unwatch + dispose ref → không rò rỉ.

## 5. Cách hoạt động của CSS fallback (B)

```css
@keyframes studio-skeleton-hide {
    to { opacity: 0; visibility: hidden; pointer-events: none; }
}
.studio-skeleton {
    /* ...bố cục giữ nguyên... */
    opacity: 1;
    visibility: visible;
    animation: studio-skeleton-hide 0.01s linear 12s forwards;
}
```
- Khi tải: `opacity:1; visibility:visible` → hiển thị bình thường, chặn tương tác (màn hình loading).
- Sau 12s (nếu JS chưa gỡ): `opacity:0` (mờ dần về vô hình), `visibility:hidden` (rút khỏi tab order + không nhận pointer), `pointer-events:none` (không chặn click/bàn phím).
- Không dùng `display:none` → không phá bố cục; không ảnh hưởng UI chính.
- **Không** thay đổi `studioHideSkeleton()` và cơ chế gỡ skeleton hiện tại. Không thêm animation phức tạp, không thêm trạng thái ứng dụng.

## 6. Danh sách file thay đổi

| File | Thay đổi |
|---|---|
| `src/Studio.Web/Services/ThemeState.cs` | Single-flight init (`_initTask` + lock); phối hợp `DisposeAsync` (await init, `_disposed` guards); `try/finally` giải phóng ref; retry an toàn |
| `src/Studio.Web/wwwroot/css/base.css` | Fallback skeleton dùng `opacity`/`visibility`/`pointer-events` thay `display:none` |
| `Docs/Reports/Phase-1-Final-Fix-Report.md` | Báo cáo này |

> Không sửa file khác. Không thêm unit test (xem mục 8).

## 7. Build / Test Results

- `dotnet build AI.GameStudio.slnx`: **0 Warning, 0 Error**.
- `dotnet test AI.GameStudio.slnx`: **Passed 17, Failed 0, Skipped 0** (UnitTests 10, IntegrationTests 7).
- Runtime (HTTP headless): `/health` 200 `Healthy`; `/` 200; `/coming-soon?section=projects` 200; `/preview` 200; route lạ 404. Server log không exception.

## 8. Vấn đề còn tồn tại / ghi nhận

1. **Không bổ sung unit test cho ThemeState:** `tests/Studio.UnitTests` chỉ tham chiếu `Studio.Domain`, không có hạ tầng fake `IJSRuntime`/`IThemeService`. Thêm test sẽ phải sửa `Studio.UnitTests.csproj` (thêm ProjectReference tới `Studio.Web`) và dựng fake — vượt phạm vi "không tạo hệ thống test mới". Vì vậy **không** thêm test; logic concurrency được xác minh bằng build + review tĩnh. (Đánh giá tĩnh, không phải kiểm thử runtime.)
2. **NOT VERIFIED (môi trường headless):** hành vi single-flight thực tế khi nhiều circuit/caller đồng thời, dispose xen init, và fallback CSS 12s trong trình duyệt — cần kiểm bằng trình duyệt/test tự động.
3. Ngoài phạm vi (không xử lý): các mục M2–M6/M8/M9/L1–L7 trong `UI-Architecture-Review.md`.

> Dừng tại đây. Không commit/push. Không sang Phase 2. Chờ Principal Engineer / Technical Reviewer đánh giá độc lập.