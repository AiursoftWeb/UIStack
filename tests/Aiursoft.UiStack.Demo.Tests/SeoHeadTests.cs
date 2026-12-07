using System.Text.Json;
using System.Text.RegularExpressions;
using Aiursoft.CSTools.Tools;
using Aiursoft.UiStack.Layout;
using Microsoft.Extensions.Hosting;
using static Aiursoft.WebTools.Extends;

namespace Aiursoft.UiStack.Demo.Tests;

[TestClass]
public partial class SeoHeadTests
{
    private readonly string _endpointUrl;
    private readonly int _port;
    private readonly HttpClient _http;
    private IHost? _server;

    public SeoHeadTests()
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
    public async Task DefaultPageWithoutSeoEmitsNoEmptySeoTags()
    {
        var response = await _http.GetAsync(_endpointUrl);
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync();

        Assert.DoesNotContain("<meta name=\"description\"", html);
        Assert.DoesNotContain("<meta name=\"robots\"", html);
        Assert.DoesNotContain("<link rel=\"canonical\"", html);
        Assert.DoesNotContain("application/ld+json", html);
    }

    [TestMethod]
    public async Task PageWithSeoAndHeadSectionRendersEncodedMetadataAndSafeJsonLd()
    {
        var response = await _http.GetAsync($"{_endpointUrl}/Home/Analytics");
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync();

        var headMatch = HeadTagRegex().Match(html);
        Assert.IsTrue(headMatch.Success);
        var head = headMatch.Groups[1].Value;

        Assert.Contains("<meta name=\"description\" content=\"Analytics dashboard with &quot;quotes&quot; &amp; metrics.\">", head);
        Assert.Contains("<meta name=\"robots\" content=\"index, follow\">", head);
        Assert.Contains("<link rel=\"canonical\" href=\"https://uistack.aiursoft.com/Home/Analytics\">", head);
        Assert.Contains("<meta property=\"og:type\" content=\"website\">", head);

        var jsonLdMatches = JsonLdScriptRegex().Matches(head);
        Assert.AreEqual(1, jsonLdMatches.Count);

        var rawJsonLd = jsonLdMatches[0].Groups[1].Value;
        Assert.DoesNotContain("</script>", rawJsonLd, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<!--", rawJsonLd, StringComparison.Ordinal);

        using var doc = JsonDocument.Parse(rawJsonLd);
        Assert.AreEqual("WebPage", doc.RootElement.GetProperty("@type").GetString());
        Assert.AreEqual("Analytics </script><!-- test", doc.RootElement.GetProperty("name").GetString());
    }

    [TestMethod]
    public void SanitizeJsonLdPreventsScriptBreakoutWhileRemainingValidJson()
    {
        const string input = "{\"title\":\"</script></SCRIPT><!--<script>alert(1)</script>\"}";
        var sanitized = UiStackSeoViewModel.SanitizeJsonLd(input);

        Assert.DoesNotContain("<", sanitized, StringComparison.Ordinal);
        using var doc = JsonDocument.Parse(sanitized);
        Assert.AreEqual("</script></SCRIPT><!--<script>alert(1)</script>", doc.RootElement.GetProperty("title").GetString());
    }

    [GeneratedRegex("<head[^>]*>(.*?)</head>", RegexOptions.Singleline | RegexOptions.IgnoreCase)]
    private static partial Regex HeadTagRegex();

    [GeneratedRegex("<script\\s+type=\"application/ld\\+json\">(.*?)</script>", RegexOptions.Singleline | RegexOptions.IgnoreCase)]
    private static partial Regex JsonLdScriptRegex();
}
