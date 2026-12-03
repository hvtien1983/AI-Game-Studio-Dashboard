namespace Studio.Web.Services;

/// <summary>
/// Trạng thái UI của shell (spike). Chỉ chứa trạng thái trình bày, không chứa nghiệp vụ.
/// </summary>
public sealed class ShellState
{
    public bool SidebarCollapsed { get; private set; }

    public string? ContextTitle { get; private set; }

    public string? ContextBody { get; private set; }

    public event Action? OnChange;

    public void ToggleSidebar()
    {
        SidebarCollapsed = !SidebarCollapsed;
        OnChange?.Invoke();
    }

    public void OpenContextPanel(string title, string body)
    {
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