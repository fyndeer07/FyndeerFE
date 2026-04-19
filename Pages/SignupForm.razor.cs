using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Fyndeer.App.Models;
using Fyndeer.App.Services;

namespace Fyndeer.App.Pages;

public partial class SignupForm
{
    [CascadingParameter(Name = "LangKey")] private string _langKey { get; set; } = "en";

    [Inject] private IDataService DataService { get; set; } = default!;
    [Inject] private LanguageService Lang { get; set; } = default!;

    private SignupFormModel _form = new();
    private List<Category> _categories = [];
    private List<LanguageOption> _availableLanguages = [];
    private bool _isSubmitting;
    private bool _isSubmitted;
    private string? _selectedFileName;

    private int BioWordCount => string.IsNullOrWhiteSpace(_form.Bio)
        ? 0
        : _form.Bio.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;

    protected override async Task OnInitializedAsync()
    {
        _categories = await DataService.GetCategoriesAsync();
        _availableLanguages =
        [
            new() { Name = "Nepali" },
            new() { Name = "Hindi" },
            new() { Name = "English" },
            new() { Name = "Maithili" },
            new() { Name = "Newari" },
            new() { Name = "Tamang" },
            new() { Name = "Gurung" },
            new() { Name = "Other" },
        ];
    }

    private async Task HandleSubmit()
    {
        _isSubmitting = true;
        _form.Languages = _availableLanguages
            .Where(l => l.IsSelected)
            .Select(l => l.Name)
            .ToList();

        var success = await DataService.SubmitSignupFormAsync(_form);
        _isSubmitting = false;

        if (success)
            _isSubmitted = true;
    }

    private void HandlePhotoSelected(InputFileChangeEventArgs e)
    {
        _selectedFileName = e.File.Name;
    }

    private sealed class LanguageOption
    {
        public string Name { get; set; } = "";
        public bool IsSelected { get; set; }
    }
}
