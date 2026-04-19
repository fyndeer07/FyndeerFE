using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;
using Fyndeer.App.Models;
using Fyndeer.App.Services;
using Fyndeer.App.Theme;

namespace Fyndeer.App.Pages;

public partial class Home
{
    [CascadingParameter(Name = "LangKey")] private string _langKey { get; set; } = "en";

    [Inject] private IDataService DataService { get; set; } = default!;
    [Inject] private NavigationManager Nav { get; set; } = default!;
    [Inject] private LanguageService Lang { get; set; } = default!;

    private string _searchText = "";
    private List<Category> _categories = [];
    private Dictionary<string, int> _categoryCounts = [];
    private List<Professional> _allProfessionals = [];

    private List<SearchSuggestion> _suggestions = [];
    private bool _showSuggestions;

    protected override async Task OnInitializedAsync()
    {
        _categories = await DataService.GetCategoriesAsync();
        _allProfessionals = await DataService.GetProfessionalsAsync();
        _categoryCounts = _allProfessionals.GroupBy(p => p.CategoryId)
                                           .ToDictionary(g => g.Key, g => g.Count());
    }

    private void HandleInput(ChangeEventArgs e)
    {
        _searchText = e.Value?.ToString() ?? "";
        UpdateSuggestions();
        _showSuggestions = _suggestions.Count > 0;
    }

    private void HandleFocus()
    {
        if (_suggestions.Count > 0)
            _showSuggestions = true;
    }

    private async Task HandleBlur()
    {
        await Task.Delay(150);
        _showSuggestions = false;
    }

    private void UpdateSuggestions()
    {
        _suggestions = [];
        var q = _searchText.Trim();
        if (q.Length < 2) return;

        var results = new List<SearchSuggestion>();

        // Category matches
        foreach (var cat in _categories.Where(c =>
            c.Name.Contains(q, StringComparison.OrdinalIgnoreCase)))
        {
            results.Add(new(
                cat.Name,
                $"{GetCatCount(cat.Id)} professionals",
                "category",
                $"/professionals?category={cat.Id}"));
        }

        // Professional name matches
        foreach (var p in _allProfessionals
            .Where(p => p.FullName.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Take(4))
        {
            results.Add(new(
                p.FullName,
                $"{p.Title} · {p.ServiceArea.Split('·')[0].Trim()}",
                "professional",
                $"/professionals/{p.Slug}"));
        }

        // Specialty / title matches (unique terms)
        var terms = _allProfessionals
            .SelectMany(p => p.Specialties.Append(p.Title))
            .Where(s => s.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(3);
        foreach (var term in terms)
        {
            results.Add(new(
                term,
                "Search professionals",
                "specialty",
                $"/professionals?q={Uri.EscapeDataString(term)}"));
        }

        _suggestions = results.Take(7).ToList();
    }

    private void SelectSuggestion(SearchSuggestion s)
    {
        _showSuggestions = false;
        _searchText = "";
        _suggestions = [];
        Nav.NavigateTo(s.Url);
    }

    private int GetCatCount(string categoryId) =>
        _categoryCounts.TryGetValue(categoryId, out var count) ? count : 0;

    private string GetCatIconBg(string categoryId) => categoryId switch
    {
        "immigration-attorney" => FyndeerTheme.Colors.BlueLight,
        "cpa-accountant"       => FyndeerTheme.Colors.GreenLight,
        "realtor"              => FyndeerTheme.Colors.AmberLight,
        "primary-care-doctor"  => FyndeerTheme.Colors.RedLight,
        "home-services"        => FyndeerTheme.Colors.PurpleLight,
        _                      => FyndeerTheme.Colors.SurfaceGray,
    };

    private string GetCatIcon(string categoryId) => categoryId switch
    {
        "immigration-attorney" => Icons.Material.Outlined.AccountBalance,
        "cpa-accountant"       => Icons.Material.Outlined.Receipt,
        "realtor"              => Icons.Material.Outlined.Home,
        "primary-care-doctor"  => Icons.Material.Outlined.PersonOutline,
        "home-services"        => Icons.Material.Outlined.Build,
        _                      => Icons.Material.Outlined.Category,
    };

    private string GetCatIconStyle(string categoryId) => categoryId switch
    {
        "immigration-attorney" => $"color:{FyndeerTheme.Colors.PrimaryBlue}; font-size:24px;",
        "cpa-accountant"       => $"color:{FyndeerTheme.Colors.CommunityGreen}; font-size:24px;",
        "realtor"              => $"color:{FyndeerTheme.Colors.Amber}; font-size:24px;",
        "primary-care-doctor"  => $"color:{FyndeerTheme.Colors.ErrorRed}; font-size:24px;",
        "home-services"        => $"color:#7C6FCD; font-size:24px;",
        _                      => "color:#666666; font-size:24px;",
    };

    private void HandleSearch()
    {
        _showSuggestions = false;
        var url = string.IsNullOrWhiteSpace(_searchText)
            ? "/professionals"
            : $"/professionals?q={Uri.EscapeDataString(_searchText)}";
        Nav.NavigateTo(url);
    }

    private void HandleSearchKeyDown(KeyboardEventArgs e)
    {
        if (e.Key == "Enter")
            HandleSearch();
        else if (e.Key == "Escape")
            _showSuggestions = false;
    }

    private record SearchSuggestion(string Label, string SubLabel, string SuggestionType, string Url);
}
