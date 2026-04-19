using Microsoft.AspNetCore.Components;
using MudBlazor;
using Fyndeer.App.Services;

namespace Fyndeer.App.Layout;

public partial class MainLayout : IDisposable
{
    [Inject] private LanguageService LangService { get; set; } = default!;

    private bool _isDarkMode;
    private bool _drawerOpen;
    private MudThemeProvider _themeProvider = default!;
    private string _langKey = "en";

    protected override async Task OnInitializedAsync()
    {
        await LangService.InitializeAsync();
        _langKey = LangService.CurrentLanguage;
        LangService.OnChange += HandleLangChange;
    }

    private async void HandleLangChange()
    {
        _langKey = LangService.CurrentLanguage;
        await InvokeAsync(StateHasChanged);
    }

    private void ToggleDarkMode() => _isDarkMode = !_isDarkMode;
    private void ToggleDrawer() => _drawerOpen = !_drawerOpen;

    public void Dispose() => LangService.OnChange -= HandleLangChange;
}
