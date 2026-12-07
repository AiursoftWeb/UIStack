namespace Aiursoft.UiStack.Layout;

public class UiStackSeoViewModel
{
    public string? Description { get; set; }

    public string? CanonicalUrl { get; set; }

    public string? Robots { get; set; }

    public List<string> JsonLdScripts { get; set; } = [];

    public static string SanitizeJsonLd(string json)
    {
        return json.Replace("<", "\\u003c", StringComparison.Ordinal);
    }
}
