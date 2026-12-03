using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Studio.Web.Services;

/// <summary>
/// Trạng thái theme (scoped theo circuit Blazor Server — KHÔNG dùng singleton cho trạng thái cá nhân).
/// Đồng bộ lựa chọn với localStorage (qua JS) và áp dụng theme Fluent.
/// Khi mode = System, theo dõi thay đổi prefers-color-scheme của hệ điều hành qua JS interop.
/// </summary>
public sealed class ThemeState : IAsyncDisposable
{
    private readonly IThemeService _themeService;
    private readonly IJSRuntime _js;
    private readonly object _sync = new();

    private DotNetObjectReference<ThemeState>? _selfRef;
    private Task? _initTask;
    private Task? _disposeTask;
    private bool _initialized;
    private bool _disposed;

    public ThemeMode Current { get; private set; } = ThemeMode.System;

    public event Action? OnChange;

    public ThemeState(IThemeService themeService, IJSRuntime js)
    {
        _themeService = themeService;
        _js = js;
    }

    /// <summary>
    /// Khởi tạo một lần duy nhất (single-flight). Nhiều caller đồng thời sẽ chờ cùng một tác vụ.
    /// Nếu khởi tạo thất bại, tác vụ được xóa để lần gọi sau có thể thử lại an toàn.
    /// </summary>
    public async Task InitializeAsync()
    {
        Task init;
        lock (_sync)
        {
            if (_disposed || _initialized)
            {
                return;
            }

            init = _initTask ??= InitializeCoreAsync();
        }

        try
        {
            await init;
        }
        catch
        {
            lock (_sync)
            {
                // Chỉ xóa nếu chưa có tác vụ mới thay thế và chưa dispose → cho phép retry.
                if (_initTask == init && !_disposed)
                {
                    _initTask = null;
                }
            }

            throw;
        }
    }

    private async Task InitializeCoreAsync()
    {
        if (_disposed)
        {
            return;
        }

        string? saved = null;
        try
        {
            saved = await _js.InvokeAsync<string?>("studioGetTheme");
        }
        catch (JSException)
        {
            // JS không khả dụng: dùng mặc định System, không làm hỏng hiển thị.
        }

        if (_disposed)
        {
            return;
        }

        Current = Enum.TryParse<ThemeMode>(saved, ignoreCase: true, out var mode)
            ? mode
            : ThemeMode.System;

        await _themeService.SetThemeAsync(Current);

        if (_disposed)
        {
            return;
        }

        var selfRef = DotNetObjectReference.Create(this);
        _selfRef = selfRef;
        try
        {
            await _js.InvokeVoidAsync("studioWatchSystemTheme", selfRef, nameof(OnSystemThemeChanged));
            _initialized = true;
        }
        catch
        {
            // Giải phóng reference ngay để retry không rò rỉ tài nguyên.
            try
            {
                await _js.InvokeVoidAsync("studioUnwatchSystemTheme");
            }
            catch (Exception)
            {
                // Lỗi cleanup không được che ngoại lệ khởi tạo ban đầu.
            }
            finally
            {
                selfRef.Dispose();
                if (_selfRef == selfRef)
                {
                    _selfRef = null;
                }
            }

            throw;
        }
    }

    public async Task SetAsync(ThemeMode mode)
    {
        if (_disposed)
        {
            return;
        }

        Current = mode;
        await _themeService.SetThemeAsync(mode);

        try
        {
            await _js.InvokeVoidAsync("studioSetTheme", mode.ToString().ToLowerInvariant());
        }
        catch (JSException)
        {
            // Bỏ qua lỗi localStorage/JS: theme Fluent đã được áp dụng.
        }

        OnChange?.Invoke();
    }

    /// <summary>
    /// Được gọi từ JS khi hệ điều hành đổi Light/Dark. Chỉ áp dụng khi Current = System.
    /// </summary>
    [JSInvokable(nameof(OnSystemThemeChanged))]
    public async Task OnSystemThemeChanged(string resolved)
    {
        if (_disposed || !_initialized || Current != ThemeMode.System)
        {
            return;
        }

        await _themeService.SetThemeAsync(ThemeMode.System);

        try
        {
            await _js.InvokeVoidAsync("studioSetTheme", "system");
        }
        catch (JSException)
        {
        }

        OnChange?.Invoke();
    }

    /// <summary>
    /// Hủy đăng ký listener JS (chờ hoàn tất) rồi giải phóng DotNetObjectReference.
    /// An toàn khi gọi nhiều lần; phối hợp với initialization đang chạy; không fire-and-forget.
    /// </summary>
    public ValueTask DisposeAsync()
    {
        lock (_sync)
        {
            if (_disposeTask is null)
            {
                _disposed = true;
                _disposeTask = DisposeCoreAsync();
            }

            return new ValueTask(_disposeTask!);
        }
    }

    private async Task DisposeCoreAsync()
    {
        try
        {
            // Chờ initialization (nếu đang chạy) để không tạo tài nguyên sau khi dispose.
            if (_initTask is not null)
            {
                try
                {
                    await _initTask;
                }
                catch (Exception)
                {
                    // Lỗi khởi tạo không chặn việc giải phóng tài nguyên.
                }
            }
        }
        finally
        {
            if (_selfRef is not null)
            {
                try
                {
                    await _js.InvokeVoidAsync("studioUnwatchSystemTheme");
                }
                catch (Exception)
                {
                    // Mọi lỗi (JSException, circuit ngắt, JS runtime đã dispose, ngoại lệ khác)
                    // không được chặn việc giải phóng reference.
                }
                finally
                {
                    _selfRef.Dispose();
                    _selfRef = null;
                }
            }

            _initialized = false;
            OnChange = null;
        }
    }
}