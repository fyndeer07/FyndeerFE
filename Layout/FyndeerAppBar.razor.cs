using Microsoft.AspNetCore.Components;
using Fyndeer.App.Services;

namespace Fyndeer.App.Layout;

public partial class FyndeerAppBar : IDisposable
{
    [Parameter] public EventCallback OnMenuClick { get; set; }

    [CascadingParameter(Name = "LangKey")] private string _langKey { get; set; } = "en";

    [Inject] private LanguageService Lang { get; set; } = default!;
    [Inject] private NavigationManager Nav { get; set; } = default!;

    protected override void OnInitialized()
    {
        Nav.LocationChanged += HandleLocationChanged;
    }

    private async void HandleLocationChanged(object? sender, Microsoft.AspNetCore.Components.Routing.LocationChangedEventArgs e)
    {
        await InvokeAsync(StateHasChanged);
    }

    private async Task SwitchLanguage(string lang)
    {
        await Lang.SetLanguageAsync(lang);
    }

    private bool IsActive(string href)
    {
        var path = new Uri(Nav.Uri).AbsolutePath;
        return path.StartsWith(href, StringComparison.OrdinalIgnoreCase);
    }

    public void Dispose()
    {
        Nav.LocationChanged -= HandleLocationChanged;
    }
}
