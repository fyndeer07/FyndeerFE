using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using Fyndeer.App.Models;
using Fyndeer.App.Services;

namespace Fyndeer.App.Components;

public partial class ContactModal
{
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;
    [CascadingParameter(Name = "LangKey")] private string _langKey { get; set; } = "en";

    [Parameter, EditorRequired] public string ProfessionalId { get; set; } = "";
    [Parameter, EditorRequired] public string ProfessionalName { get; set; } = "";

    [Inject] private IDataService DataService { get; set; } = default!;
    [Inject] private LanguageService Lang { get; set; } = default!;

    private ContactForm _form = new();
    private bool _submitting;
    private bool _submitted;

    private async Task HandleSubmit()
    {
        _submitting = true;

        await DataService.LogConnectionEventAsync(new ConnectionEvent(
            ProfessionalId,
            ConnectionEventType.MessageFormSubmit,
            DateTime.UtcNow));

        _submitting = false;
        _submitted = true;
    }

    private sealed class ContactForm
    {
        [Required(ErrorMessage = "Your name is required.")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Your email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "A message is required.")]
        public string Message { get; set; } = "";
    }
}
