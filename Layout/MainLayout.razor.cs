using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Fyndeer.App.Layout;

public partial class MainLayout
{
    private bool _isDarkMode;
    private bool _drawerOpen;
    private MudThemeProvider _themeProvider = default!;

    private void ToggleDarkMode() => _isDarkMode = !_isDarkMode;
    private void ToggleDrawer() => _drawerOpen = !_drawerOpen;
}
