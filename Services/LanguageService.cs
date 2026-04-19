using Microsoft.JSInterop;
using Fyndeer.App.Localization;

namespace Fyndeer.App.Services;

public class LanguageService
{
    private readonly IJSRuntime _js;

    public LanguageService(IJSRuntime js)
    {
        _js = js;
    }

    public string CurrentLanguage { get; private set; } = "en";
    public event Action? OnChange;

    public async Task InitializeAsync()
    {
        try
        {
            var saved = await _js.InvokeAsync<string?>("localStorage.getItem", "fyndeer-lang");
            if (saved is "en" or "ne")
                CurrentLanguage = saved;
        }
        catch { /* localStorage unavailable during prerender */ }
    }

    public async Task SetLanguageAsync(string lang)
    {
        if (lang is not ("en" or "ne")) return;
        CurrentLanguage = lang;
        try { await _js.InvokeVoidAsync("localStorage.setItem", "fyndeer-lang", lang); }
        catch { }
        OnChange?.Invoke();
    }

    public string T(string key, params object[] args) =>
        Translations.Get(key, CurrentLanguage, args);
}
