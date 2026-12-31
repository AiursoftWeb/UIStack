using System.Text.RegularExpressions;
using Aiursoft.CSTools.Tools;
using Microsoft.Extensions.Hosting;
using static Aiursoft.WebTools.Extends;

namespace Aiursoft.UiStack.Demo.Tests;

[TestClass]
public partial class LanguagesDropdownTests
{
    private readonly string _endpointUrl;
    private readonly int _port;
    private readonly HttpClient _http;
    private IHost? _server;

    public LanguagesDropdownTests()
    {
        _port = Network.GetAvailablePort();
        _endpointUrl = $"http://localhost:{_port}";
        _http = new HttpClient();
    }

    [TestInitialize]
    public async Task CreateServer()
    {
        _server = await AppAsync<Startup>([], port: _port);
        await _server.StartAsync();
    }

    [TestCleanup]
    public async Task CleanServer()
    {
        if (_server == null) return;
        await _server.StopAsync();
        _server.Dispose();
    }

    [TestMethod]
    public async Task LanguagesDropdownRendersPostFormWithoutCrawlableGetLinks()
    {
        var response = await _http.GetAsync($"{_endpointUrl}/?tab=overview");
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync();

        var dropdownMatch = LanguageDropdownSectionRegex().Match(html);
        Assert.IsTrue(dropdownMatch.Success, "Expected language dropdown menu in rendered HTML.");
        var dropdownHtml = dropdownMatch.Value;

        StringAssert.Contains(dropdownHtml, "<form method=\"post\" action=\"/Culture/Set\" class=\"m-0\">");
        StringAssert.Contains(dropdownHtml, "<input type=\"hidden\" name=\"returnUrl\" value=\"/?tab=overview\"/>");
        StringAssert.Contains(dropdownHtml, "<button type=\"submit\" name=\"culture\" value=\"en-US\" class=\"dropdown-item\">");
        StringAssert.Contains(dropdownHtml, "<button type=\"submit\" name=\"culture\" value=\"zh-CN\" class=\"dropdown-item\">");
        StringAssert.Contains(dropdownHtml, "<button type=\"submit\" name=\"culture\" value=\"hr-HR\" class=\"dropdown-item\">");

        // Must not emit Set-Cookie (e.g. Antiforgery cookie) on anonymous GET pages,
        // which would break CDN caching and OIDC error-page cookie invariants.
        Assert.IsFalse(response.Headers.Contains("Set-Cookie"),
            "Rendering LanguagesDropdown on a GET page must not emit Set-Cookie headers.");

        // Ensure no crawlable <a href> link or inline CSP-violating handler/style exists inside the menu.
        Assert.IsFalse(dropdownHtml.Contains("<a ", StringComparison.OrdinalIgnoreCase),
            "Language dropdown menu must not emit crawlable <a> links.");
        Assert.IsFalse(dropdownHtml.Contains("onclick=", StringComparison.OrdinalIgnoreCase),
            "Language dropdown menu must not emit inline onclick handlers.");
        Assert.IsFalse(dropdownHtml.Contains("style=", StringComparison.OrdinalIgnoreCase),
            "Language dropdown menu must not emit inline styles.");
    }

    [GeneratedRegex(
        "<div class=\"dropdown-menu dropdown-menu-end\" aria-labelledby=\"languageDropdown\">[\\s\\S]*?</div>",
        RegexOptions.Compiled)]
    private static partial Regex LanguageDropdownSectionRegex();
}
