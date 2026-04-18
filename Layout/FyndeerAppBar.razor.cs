using Microsoft.AspNetCore.Components;

namespace Fyndeer.App.Layout;

public partial class FyndeerAppBar
{
    [Parameter] public bool IsDarkMode { get; set; }
    [Parameter] public EventCallback OnDarkModeToggle { get; set; }
    [Parameter] public EventCallback OnMenuClick { get; set; }
}
