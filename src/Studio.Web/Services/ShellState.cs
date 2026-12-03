namespace Studio.Web.Services;

/// <summary>
/// Trạng thái UI của shell. Chỉ chứa trạng thái trình bày, không chứa nghiệp vụ.
/// </summary>
public sealed class ShellState
{
    public bool SidebarCollapsed { get; private set; }

    /// <summary>Mobile Navigation Drawer đang mở (chỉ dùng ở viewport &lt; 768px).</summary>
    public bool MobileNavOpen { get; private set; }

    /// <summary>Section đang chọn (để đánh dấu Navigation Item active theo query).</summary>
    public string? CurrentSection { get; private set; }

    public string? ContextTitle { get; private set; }

    public string? ContextBody { get; private set; }

    public event Action? OnChange;

    public void ToggleSidebar()
    {
        SidebarCollapsed = !SidebarCollapsed;
        OnChange?.Invoke();
    }

    public void SetMobileNavOpen(bool open)
    {
        if (MobileNavOpen == open)
        {
            return;
        }

        MobileNavOpen = open;

        // Loại trừ lẫn nhau: mở Mobile Nav → đóng Context Panel.
        if (open)
        {
            ContextTitle = null;
            ContextBody = null;
        }

        OnChange?.Invoke();
    }

    public void SetCurrentSection(string? section)
    {
        if (CurrentSection == section)
        {
            return;
        }

        CurrentSection = section;
        OnChange?.Invoke();
    }

    public void OpenContextPanel(string title, string body)
    {
        // Loại trừ lẫn nhau: mở Context Panel → đóng Mobile Nav.
        MobileNavOpen = false;
        ContextTitle = title;
        ContextBody = body;
        OnChange?.Invoke();
    }

    public void CloseContextPanel()
    {
        ContextTitle = null;
        ContextBody = null;
        OnChange?.Invoke();
    }
}