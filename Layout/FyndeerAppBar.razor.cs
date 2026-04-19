using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Fyndeer.App.Services;

namespace Fyndeer.App.Layout;

public partial class FyndeerAppBar : IDisposable
{
    [Parameter] public bool IsDarkMode { get; set; }
    [Parameter] public EventCallback OnDarkModeToggle { get; set; }
    [Parameter] public EventCallback OnMenuClick { get; set; }

    [CascadingParameter(Name = "LangKey")] private string _langKey { get; set; } = "en";

    [Inject] private AppBarService AppBarService { get; set; } = default!;
    [Inject] private LanguageService Lang { get; set; } = default!;
    [Inject] private NavigationManager Nav { get; set; } = default!;

    protected override void OnInitialized()
    {
        AppBarService.OnChange += HandleStateChanged;
    }

    private async void HandleStateChanged()
    {
        await InvokeAsync(StateHasChanged);
    }

    private async Task SwitchLanguage(string lang)
    {
        await Lang.SetLanguageAsync(lang);
    }

    private void HandleSearchKeyDown(KeyboardEventArgs e)
    {
        if (e.Key == "Enter" && !Nav.Uri.Contains("/professionals"))
            Nav.NavigateTo($"/professionals?q={Uri.EscapeDataString(AppBarService.SearchText ?? "")}");
    }

    public void Dispose()
    {
        AppBarService.OnChange -= HandleStateChanged;
    }
}
