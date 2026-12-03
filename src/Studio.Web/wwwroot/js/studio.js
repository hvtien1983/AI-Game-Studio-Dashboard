window.studioHideSkeleton = function () {
    var el = document.getElementById('studio-skeleton');
    if (el && el.parentNode) {
        el.parentNode.removeChild(el);
    }
};

window.studioSetTheme = function (mode) {
    try {
        if (mode === 'system') {
            localStorage.removeItem('studio-theme');
        } else {
            localStorage.setItem('studio-theme', mode);
        }
    } catch (e) { }

    var d = document.documentElement;
    if (mode === 'system') {
        var dark = window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches;
        d.setAttribute('data-theme', dark ? 'dark' : 'light');
    } else {
        d.setAttribute('data-theme', mode);
    }
};

window.studioGetTheme = function () {
    try {
        var t = localStorage.getItem('studio-theme');
        return t || 'system';
    } catch (e) {
        return 'system';
    }
};

// ---- System theme watcher (prefers-color-scheme) ----
// Chỉ một watcher duy nhất; hủy phải giải phóng đúng listener và tham chiếu .NET.
var studioThemeMedia = null;
var studioThemeHandler = null;
var studioThemeDotNet = null;

window.studioWatchSystemTheme = function (objRef, methodName) {
    studioThemeDotNet = { ref: objRef, method: methodName };

    if (studioThemeMedia) {
        return; // đã đăng ký, tránh trùng listener
    }

    if (!window.matchMedia) {
        return; // trình duyệt không hỗ trợ: bỏ qua, không làm hỏng giao diện
    }

    try {
        studioThemeMedia = window.matchMedia('(prefers-color-scheme: dark)');
        studioThemeHandler = function (e) {
            var resolved = e.matches ? 'dark' : 'light';
            if (studioThemeDotNet && studioThemeDotNet.ref) {
                studioThemeDotNet.ref.invokeMethodAsync(studioThemeDotNet.method, resolved).catch(function () { });
            }
        };

        if (typeof studioThemeMedia.addEventListener === 'function') {
            studioThemeMedia.addEventListener('change', studioThemeHandler);
        } else if (typeof studioThemeMedia.addListener === 'function') {
            studioThemeMedia.addListener(studioThemeHandler); // fallback API cũ
        } else {
            studioThemeMedia = null;
            studioThemeHandler = null;
        }
    } catch (e) {
        studioThemeMedia = null;
        studioThemeHandler = null;
    }
};

window.studioUnwatchSystemTheme = function () {
    if (studioThemeMedia && studioThemeHandler) {
        try {
            if (typeof studioThemeMedia.removeEventListener === 'function') {
                studioThemeMedia.removeEventListener('change', studioThemeHandler);
            } else if (typeof studioThemeMedia.removeListener === 'function') {
                studioThemeMedia.removeListener(studioThemeHandler);
            }
        } catch (e) { }
    }
    studioThemeMedia = null;
    studioThemeHandler = null;
    studioThemeDotNet = null;
};

// ---- Desktop breakpoint watcher (min-width: 768px) ----
// Dùng để đóng Mobile Drawer khi viewport chuyển sang Desktop (M3).
var studioDesktopMedia = null;
var studioDesktopHandler = null;
var studioDesktopDotNet = null;

window.studioWatchDesktopBreakpoint = function (objRef, methodName) {
    studioDesktopDotNet = { ref: objRef, method: methodName };
    if (studioDesktopMedia) { return; }
    if (!window.matchMedia) { return; }
    try {
        studioDesktopMedia = window.matchMedia('(min-width: 768px)');
        studioDesktopHandler = function (e) {
            if (e.matches && studioDesktopDotNet && studioDesktopDotNet.ref) {
                studioDesktopDotNet.ref.invokeMethodAsync(studioDesktopDotNet.method).catch(function () { });
            }
        };
        if (typeof studioDesktopMedia.addEventListener === 'function') {
            studioDesktopMedia.addEventListener('change', studioDesktopHandler);
        } else if (typeof studioDesktopMedia.addListener === 'function') {
            studioDesktopMedia.addListener(studioDesktopHandler);
        } else { studioDesktopMedia = null; studioDesktopHandler = null; }
    } catch (e) { studioDesktopMedia = null; studioDesktopHandler = null; }
};

window.studioUnwatchDesktopBreakpoint = function () {
    if (studioDesktopMedia && studioDesktopHandler) {
        try {
            if (typeof studioDesktopMedia.removeEventListener === 'function') {
                studioDesktopMedia.removeEventListener('change', studioDesktopHandler);
            } else if (typeof studioDesktopMedia.removeListener === 'function') {
                studioDesktopMedia.removeListener(studioDesktopHandler);
            }
        } catch (e) { }
    }
    studioDesktopMedia = null;
    studioDesktopHandler = null;
    studioDesktopDotNet = null;
};