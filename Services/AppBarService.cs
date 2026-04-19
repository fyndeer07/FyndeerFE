namespace Fyndeer.App.Services;

public class AppBarService
{
    private string? _searchText;
    private bool _showSearch;

    public bool ShowSearch => _showSearch;
    public string? SearchText => _searchText;

    public event Action? OnChange;
    public event Action<string?>? OnSearchChanged;

    public void EnableSearch(string? initialText = null)
    {
        _showSearch = true;
        _searchText = initialText;
        OnChange?.Invoke();
    }

    public void DisableSearch()
    {
        _showSearch = false;
        _searchText = null;
        OnChange?.Invoke();
    }

    public void SetSearchText(string? text)
    {
        _searchText = text;
        OnChange?.Invoke();
        OnSearchChanged?.Invoke(text);
    }
}
