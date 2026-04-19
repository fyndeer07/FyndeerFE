using Microsoft.AspNetCore.Components;
using Fyndeer.App.Services;

namespace Fyndeer.App.Layout;

public partial class NavMenu
{
    [CascadingParameter(Name = "LangKey")] private string _langKey { get; set; } = "en";
    [Inject] private LanguageService Lang { get; set; } = default!;
}
