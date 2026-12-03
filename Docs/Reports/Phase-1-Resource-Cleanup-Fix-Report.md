# Phase 1 — Resource Cleanup Fix Report

> Ngày: 2026-12-02
> Agent: Kilo Code — Implementation Agent
> Nhánh: `feature/core-studio-ui-foundation` (KHÔNG commit/push/PR)
> Phạm vi: 1 file — `src/Studio.Web/Services/ThemeState.cs` (+ báo cáo).

## 1. Nguyên nhân lỗi

Independent Review phát hiện: nếu `studioUnwatchSystemTheme` ném ngoại lệ **không phải** `JSException` (ví dụ `ObjectDisposedException`, lỗi interop khác), thì:
- Trong `DisposeCoreAsync`: `catch (JSException)` không bắt được → `_selfRef.Dispose()` và `_selfRef = null` (nằm sau catch) **không chạy** → rò rỉ `DotNetObjectReference`.
- Trong `InitializeCoreAsync` (nhánh catch khi đăng ký watcher): unwatch ném non-`JSException` → `selfRef.Dispose()` không chạy (rò rỉ) **và** ngoại lệ cleanup che mất ngoại lệ khởi tạo ban đầu.

## 2. Hai vị trí đã sửa

**A. `DisposeCoreAsync()`** — bọc unwatch trong `try / catch (Exception) / finally`:
```csharp
if (_selfRef is not null)
{
    try { await _js.InvokeVoidAsync("studioUnwatchSystemTheme"); }
    catch (Exception) { /* mọi lỗi không chặn giải phóng */ }
    finally { _selfRef.Dispose(); _selfRef = null; }   // luôn chạy
}
_initialized = false;
OnChange = null;
```

**B. `InitializeCoreAsync()`** — nhánh catch khi watcher đăng ký lỗi, bọc unwatch trong `try / catch (Exception) / finally`:
```csharp
catch
{
    try { await _js.InvokeVoidAsync("studioUnwatchSystemTheme"); }
    catch (Exception) { /* cleanup lỗi không che ngoại lệ gốc */ }
    finally
    {
        selfRef.Dispose();
        if (_selfRef == selfRef) { _selfRef = null; }   // chỉ xóa nếu vẫn trỏ đúng selfRef
    }
    throw;   // ném lại ngoại lệ khởi tạo ban đầu
}
```

## 3. Cách bảo đảm giải phóng reference

- **A:** `_selfRef.Dispose()` + `= null` đặt trong `finally` lồng bên trong `finally` của `DisposeCoreAsync` → chạy **bất kể** unwatch thành công, JS runtime đã dispose, circuit ngắt, hay ném ngoại lệ bất kỳ. `catch (Exception)` chặn mọi ngoại lệ cleanup không cho thoát ra ngoài trước `finally`.
- **B:** `selfRef.Dispose()` đặt trong `finally` → chạy dù unwatch thành công hay thất bại; `catch (Exception)` nuốt lỗi cleanup; `throw;` sau khối finally ném lại **ngoại lệ khởi tạo ban đầu** (không bị cleanup che). `_selfRef` chỉ bị xóa nếu còn trỏ đúng `selfRef` đang xử lý (tránh xóa nhầm reference của lần init khác).

**Vì sao ngoại lệ unwatch không còn ngăn dispose:** vì `Dispose()` nằm trong `finally`, mà `finally` luôn thực thi khi rời khỏi `try` (dù qua `catch` hay exception). `catch (Exception)` bảo đảm không có ngoại lệ cleanup nào thoát ra trước khi tới `finally`.

## 4. Build / Test Results

- `dotnet build AI.GameStudio.slnx`: **0 Warning, 0 Error**.
- `dotnet test AI.GameStudio.slnx`: **Passed 17, Failed 0, Skipped 0** (UnitTests 10, IntegrationTests 7).
- Không đổi cơ chế single-flight `_initTask`, `_disposeTask`, `lock (_sync)`, thứ tự phối hợp Initialize/Dispose, ThemeMode/Current/SetAsync, quy tắc Light/Dark/System, IThemeService, JS watcher, CSS. Không thêm package.

## 5. Chưa kiểm chứng runtime

- **NOT VERIFIED (headless):** mô phỏng unwatch ném non-`JSException` trong lúc dispose/init thực tế; hành vi concurrency (nhiều caller, dispose xen init) ở runtime; fallback CSS 12s trong trình duyệt. Các khẳng định ở mục 3 là **đánh giá code tĩnh**, không phải kiểm thử concurrency runtime.
- Không thêm unit test (ngoài phạm vi; `Studio.UnitTests` không có hạ tầng fake JS).

## 6. Danh sách file thay đổi

| File | Thay đổi |
|---|---|
| `src/Studio.Web/Services/ThemeState.cs` | `DisposeCoreAsync`: `try/catch(Exception)/finally` quanh unwatch, `Dispose()` trong `finally`. `InitializeCoreAsync`: catch dùng `try/catch(Exception)/finally`, `selfRef.Dispose()` trong `finally`, `throw;` giữ ngoại lệ gốc |
| `Docs/Reports/Phase-1-Resource-Cleanup-Fix-Report.md` | Báo cáo này |

> Dừng tại đây. Không commit/push/PR. Không sang Phase 2. Chờ đánh giá độc lập.