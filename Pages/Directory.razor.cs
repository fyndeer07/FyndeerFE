using Microsoft.AspNetCore.Components;
using Fyndeer.App.Models;
using Fyndeer.App.Services;

namespace Fyndeer.App.Pages;

public partial class Directory
{
    [CascadingParameter(Name = "LangKey")] private string _langKey { get; set; } = "en";

    [Inject] private IDataService DataService { get; set; } = default!;
    [Inject] private NavigationManager Nav { get; set; } = default!;
    [Inject] private LanguageService Lang { get; set; } = default!;

    [SupplyParameterFromQuery(Name = "q")] public string? QueryText { get; set; }
    [SupplyParameterFromQuery(Name = "category")] public string? QueryCategory { get; set; }

    private List<Professional> _all = [];
    private List<Professional> _filtered = [];
    private List<Category> _categories = [];
    private List<string> _availableLanguages = [];
    private List<string> _availableAreas = [];

    private string? _selectedCategoryId;
    private HashSet<string> _selectedLanguages = [];
    private HashSet<string> _selectedAreas = [];
    private string _sortOrder = "reviewed";
    private string _searchText = "";

    private string _categoryLabel => _selectedCategoryId is null
        ? "professionals"
        : _categories.FirstOrDefault(c => c.Id == _selectedCategoryId)?.Name.ToLower() ?? "professionals";

    private bool HasActiveFilters =>
        _selectedCategoryId is not null || _selectedLanguages.Count > 0 || _selectedAreas.Count > 0;

    protected override async Task OnInitializedAsync()
    {
        _searchText = QueryText ?? "";
        _selectedCategoryId = QueryCategory;

        _categories = await DataService.GetCategoriesAsync();
        _all = await DataService.GetProfessionalsAsync();

        _availableLanguages = _all
            .SelectMany(p => p.Languages)
            .Distinct()
            .OrderBy(l => l)
            .ToList();

        _availableAreas = _all
            .SelectMany(p => p.ServiceArea.Split(", ", StringSplitOptions.RemoveEmptyEntries))
            .Distinct()
            .OrderBy(a => a)
            .ToList();

        ApplyFilters();
    }

    private void HandleSearchInput(ChangeEventArgs e)
    {
        _searchText = e.Value?.ToString() ?? "";
        ApplyFilters();
    }

    private void ClearSearch()
    {
        _searchText = "";
        ApplyFilters();
    }

    private string GetCatPillClass(string id) =>
        _selectedCategoryId == id ? "dir-cat-pill dir-cat-pill--active" : "dir-cat-pill";

    private void ToggleCategory(string id)
    {
        _selectedCategoryId = _selectedCategoryId == id ? null : id;
        ApplyFilters();
    }

    private void ToggleLanguage(string lang)
    {
        if (!_selectedLanguages.Remove(lang))
            _selectedLanguages.Add(lang);
        ApplyFilters();
    }

    private void ToggleArea(string area)
    {
        if (!_selectedAreas.Remove(area))
            _selectedAreas.Add(area);
        ApplyFilters();
    }

    private void ClearAllFilters()
    {
        _selectedCategoryId = null;
        _selectedLanguages.Clear();
        _selectedAreas.Clear();
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        var result = _all.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(_searchText))
            result = result.Where(p =>
                p.FullName.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
                p.Title.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
                p.CategoryName.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
                p.Specialties.Any(s => s.Contains(_searchText, StringComparison.OrdinalIgnoreCase)) ||
                p.Bio.Contains(_searchText, StringComparison.OrdinalIgnoreCase));

        if (_selectedCategoryId is not null)
            result = result.Where(p => p.CategoryId == _selectedCategoryId);

        if (_selectedLanguages.Count > 0)
            result = result.Where(p => _selectedLanguages.Any(l =>
                p.Languages.Contains(l, StringComparer.OrdinalIgnoreCase)));

        if (_selectedAreas.Count > 0)
            result = result.Where(p => _selectedAreas.Any(a =>
                p.ServiceArea.Contains(a, StringComparison.OrdinalIgnoreCase)));

        result = _sortOrder switch
        {
            "experience" => result.OrderByDescending(p => p.YearsOfExperience),
            "az"         => result.OrderBy(p => p.FullName),
            _            => result.OrderByDescending(p => p.Rating).ThenByDescending(p => p.ReviewCount),
        };

        _filtered = result.ToList();
    }

    private void HandleViewProfile(string slug) =>
        Nav.NavigateTo($"/professionals/{slug}");
}
