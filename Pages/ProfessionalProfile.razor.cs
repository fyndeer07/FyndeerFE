using Microsoft.AspNetCore.Components;
using MudBlazor;
using Fyndeer.App.Components;
using Fyndeer.App.Models;
using Fyndeer.App.Services;
using Fyndeer.App.Theme;

namespace Fyndeer.App.Pages;

public partial class ProfessionalProfile
{
    [CascadingParameter(Name = "LangKey")] private string _langKey { get; set; } = "en";

    [Parameter] public string Slug { get; set; } = "";

    [Inject] private IDataService DataService { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private NavigationManager Nav { get; set; } = default!;
    [Inject] private LanguageService Lang { get; set; } = default!;

    private Professional? _professional;
    private List<Professional> _relatedProfessionals = [];
    private bool _loaded;
    private string _initials = "";
    private string _avatarBg = "";
    private string _starsDisplay = "";

    protected override async Task OnParametersSetAsync()
    {
        _loaded = false;
        _professional = await DataService.GetProfessionalBySlugAsync(Slug);
        _loaded = true;

        if (_professional is not null)
        {
            var parts = _professional.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            _initials = parts.Length >= 2
                ? $"{parts[0][0]}{parts[^1][0]}"
                : _professional.FullName[..Math.Min(2, _professional.FullName.Length)];
            _initials = _initials.ToUpper();

            _avatarBg = FyndeerTheme.AvatarColors.ForCategory(_professional.CategoryId);

            var filled = (int)Math.Round(_professional.Rating);
            _starsDisplay = new string('★', filled) + new string('☆', 5 - filled);

            _relatedProfessionals = await DataService.GetRelatedProfessionalsAsync(
                _professional.CategoryId, _professional.Id);
        }
    }

    private static string GetStars(double rating)
    {
        var filled = (int)Math.Round(rating);
        return new string('★', filled) + new string('☆', 5 - filled);
    }

    private static string GetRelatedInitials(string fullName)
    {
        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var initials = parts.Length >= 2
            ? $"{parts[0][0]}{parts[^1][0]}"
            : fullName[..Math.Min(2, fullName.Length)];
        return initials.ToUpper();
    }

    private string GetFirstName() =>
        _professional?.FullName.Split(' ').FirstOrDefault() ?? "";

    private string GetWhatsAppShareUrl()
    {
        var message = $"Check out {_professional!.FullName} on Fyndeer: {Nav.Uri}";
        return $"https://wa.me/?text={Uri.EscapeDataString(message)}";
    }

    private string FormatPriceRange(decimal min, decimal max)
    {
        static string Fmt(decimal v) => v >= 1_000_000
            ? $"${v / 1_000_000:0.#}M"
            : $"${v / 1_000:0}K";
        return $"{Fmt(min)} – {Fmt(max)}";
    }

    private async Task LogPhoneClick()
    {
        if (_professional is null) return;
        await DataService.LogConnectionEventAsync(new ConnectionEvent(
            _professional.Id,
            ConnectionEventType.PhoneClick,
            DateTime.UtcNow));
    }

    private async Task LogEmailClick()
    {
        if (_professional is null) return;
        await DataService.LogConnectionEventAsync(new ConnectionEvent(
            _professional.Id,
            ConnectionEventType.EmailClick,
            DateTime.UtcNow));
    }

    private async Task OpenContactModal()
    {
        if (_professional is null) return;

        var parameters = new DialogParameters<ContactModal>
        {
            { x => x.ProfessionalId, _professional.Id },
            { x => x.ProfessionalName, _professional.FullName },
        };
        var options = new DialogOptions { MaxWidth = MaxWidth.Small, FullWidth = true };
        await DialogService.ShowAsync<ContactModal>($"Message {_professional.FullName}", parameters, options);
    }
}
