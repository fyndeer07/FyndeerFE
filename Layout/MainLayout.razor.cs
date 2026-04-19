using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using MudBlazor;
using Fyndeer.App.Services;

namespace Fyndeer.App.Layout;

public partial class MainLayout : IDisposable
{
    [Inject] private LanguageService LangService { get; set; } = default!;
    [Inject] private NavigationManager Nav { get; set; } = default!;

    private bool _drawerOpen;
    private MudThemeProvider _themeProvider = default!;
    private string _langKey = "en";

    protected override async Task OnInitializedAsync()
    {
        await LangService.InitializeAsync();
        _langKey = LangService.CurrentLanguage;
        LangService.OnChange += HandleLangChange;
        Nav.LocationChanged += HandleLocationChanged;
    }

    private async void HandleLangChange()
    {
        _langKey = LangService.CurrentLanguage;
        await InvokeAsync(StateHasChanged);
    }

    private void HandleLocationChanged(object? sender, LocationChangedEventArgs e)
    {
        _drawerOpen = false;
        InvokeAsync(StateHasChanged);
    }

    private void ToggleDrawer() => _drawerOpen = !_drawerOpen;

    public void Dispose()
    {
        LangService.OnChange -= HandleLangChange;
        Nav.LocationChanged -= HandleLocationChanged;
    }
}
