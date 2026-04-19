namespace Fyndeer.App.Models;

public class SearchQuery
{
    public string? Text { get; set; }
    public string? CategoryId { get; set; }
    public List<string> Languages { get; set; } = [];
    public List<string> Areas { get; set; } = [];
}
