using Microsoft.AspNetCore.Components;
using Fyndeer.App.Models;
using Fyndeer.App.Services;
using Fyndeer.App.Theme;

namespace Fyndeer.App.Components;

public partial class ProfessionalCard
{
    [CascadingParameter(Name = "LangKey")] private string _langKey { get; set; } = "en";

    [Parameter, EditorRequired] public Professional Professional { get; set; } = default!;
    [Parameter] public EventCallback<string> OnViewProfile { get; set; }

    [Inject] private LanguageService Lang { get; set; } = default!;

    private string _initials = "";
    private string _avatarBg = "";
    private string _starsDisplay = "";
    private IEnumerable<string> _allTags = [];

    protected override void OnParametersSet()
    {
        var parts = Professional.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        _initials = parts.Length >= 2
            ? $"{parts[0][0]}{parts[^1][0]}"
            : Professional.FullName[..Math.Min(2, Professional.FullName.Length)];
        _initials = _initials.ToUpper();

        _avatarBg = FyndeerTheme.AvatarColors.ForCategory(Professional.CategoryId);

        var filled = (int)Math.Round(Professional.Rating);
        _starsDisplay = new string('★', filled) + new string('☆', 5 - filled);

        _allTags = Professional.Languages
            .Concat(Professional.Specialties)
            .Take(5);
    }

    private void HandleViewProfile()
    {
        OnViewProfile.InvokeAsync(Professional.Slug);
    }
}
