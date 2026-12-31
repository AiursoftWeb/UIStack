namespace Aiursoft.UiStack.Views.Shared.Components.LanguagesDropdown;

public class LanguagesDropdownViewModel
{
    public required LanguageSelection SelectedLanguage { get; init; }
    public required LanguageSelection[] Languages { get; init; } = [];

    /// <summary>
    /// Target POST endpoint for switching culture (defaults to "/Culture/Set").
    /// Used when <see cref="LanguageSelection.Culture"/> is supplied.
    /// </summary>
    public string SetCultureEndpoint { get; init; } = "/Culture/Set";

    /// <summary>
    /// Optional returnUrl submitted as a hidden form field when switching culture.
    /// When omitted, the view component falls back to the current request path and query string.
    /// </summary>
    public string? ReturnUrl { get; init; }
}

public class LanguageSelection
{
    public string? FlagUrl { get; set; }

    /// <summary>
    /// Culture identifier (e.g., "en-US", "zh-CN") submitted via POST form field <c>culture</c>.
    /// </summary>
    public string? Culture { get; set; }

    /// <summary>
    /// Legacy action URL (e.g., "/Culture/Set?culture=en-US&amp;returnUrl=/").
    /// When only <see cref="Link"/> is populated by existing callers, the dropdown still submits
    /// via an HTML POST form rather than rendering a crawlable &lt;a href&gt; link.
    /// </summary>
    public string Link { get; set; } = "#";

    public required string Name { get; set; }
}
