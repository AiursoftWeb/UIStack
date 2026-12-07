using Aiursoft.CSTools.Tools;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using static Aiursoft.WebTools.Extends;

namespace Aiursoft.UiStack.Demo.Tests;

[TestClass]
public class FaviconTests
{
    private readonly string _endpointUrl;
    private readonly int _port;
    private readonly HttpClient _http;
    private IHost? _server;

    public FaviconTests()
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
    public async Task FallsBackToStandardSvgIconWhenNoFaviconFilesExistInWebRoot()
    {
        var response = await _http.GetAsync(_endpointUrl);
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync();

        Assert.Contains("<link rel=\"icon\" type=\"image/svg+xml\" href=\"/favicon.svg\">", html);
        Assert.DoesNotContain("rel=\"shortcut icon\"", html);
        Assert.DoesNotContain("favicon.ico", html);
        Assert.DoesNotContain("favicon-96x96.png", html);
        Assert.DoesNotContain("apple-touch-icon.png", html);
    }

    [TestMethod]
    public async Task EmitsOnlyIcoWhenOnlyFaviconIcoExistsInWebRoot()
    {
        var env = _server!.Services.GetRequiredService<IWebHostEnvironment>();
        var webRootPath = env.WebRootPath;
        Assert.IsFalse(string.IsNullOrWhiteSpace(webRootPath));

        var icoPath = Path.Combine(webRootPath, "favicon.ico");
        var created = false;
        try
        {
            if (!File.Exists(icoPath))
            {
                await File.WriteAllBytesAsync(icoPath, [0, 0, 1, 0, 1, 0]);
                created = true;
            }

            var response = await _http.GetAsync(_endpointUrl);
            response.EnsureSuccessStatusCode();
            var html = await response.Content.ReadAsStringAsync();

            Assert.Contains("<link rel=\"icon\" href=\"/favicon.ico\" sizes=\"48x48\">", html);
            Assert.DoesNotContain("rel=\"shortcut icon\"", html);
            Assert.DoesNotContain("favicon.svg", html);
            Assert.DoesNotContain("favicon-96x96.png", html);
            Assert.DoesNotContain("apple-touch-icon.png", html);

            var icoResponse = await _http.GetAsync($"{_endpointUrl}/favicon.ico");
            icoResponse.EnsureSuccessStatusCode();
        }
        finally
        {
            if (created && File.Exists(icoPath))
            {
                File.Delete(icoPath);
            }
        }
    }

    [TestMethod]
    public async Task EmitsAllStandardFaviconLinksWhenFilesExistInWebRoot()
    {
        var env = _server!.Services.GetRequiredService<IWebHostEnvironment>();
        var webRootPath = env.WebRootPath;
        Assert.IsFalse(string.IsNullOrWhiteSpace(webRootPath));

        var icoPath = Path.Combine(webRootPath, "favicon.ico");
        var svgPath = Path.Combine(webRootPath, "favicon.svg");
        var png96Path = Path.Combine(webRootPath, "favicon-96x96.png");
        var applePath = Path.Combine(webRootPath, "apple-touch-icon.png");

        var createdFiles = new List<string>();
        try
        {
            if (!File.Exists(icoPath))
            {
                await File.WriteAllBytesAsync(icoPath, [0, 0, 1, 0, 1, 0]);
                createdFiles.Add(icoPath);
            }
            if (!File.Exists(svgPath))
            {
                await File.WriteAllTextAsync(svgPath, "<svg xmlns=\"http://www.w3.org/2000/svg\"></svg>");
                createdFiles.Add(svgPath);
            }
            if (!File.Exists(png96Path))
            {
                await File.WriteAllBytesAsync(png96Path, [137, 80, 78, 71]);
                createdFiles.Add(png96Path);
            }
            if (!File.Exists(applePath))
            {
                await File.WriteAllBytesAsync(applePath, [137, 80, 78, 71]);
                createdFiles.Add(applePath);
            }

            var response = await _http.GetAsync(_endpointUrl);
            response.EnsureSuccessStatusCode();
            var html = await response.Content.ReadAsStringAsync();

            Assert.Contains("<link rel=\"icon\" href=\"/favicon.ico\" sizes=\"48x48\">", html);
            Assert.Contains("<link rel=\"icon\" type=\"image/svg+xml\" href=\"/favicon.svg\">", html);
            Assert.Contains("<link rel=\"icon\" type=\"image/png\" sizes=\"96x96\" href=\"/favicon-96x96.png\">", html);
            Assert.Contains("<link rel=\"apple-touch-icon\" sizes=\"180x180\" href=\"/apple-touch-icon.png\">", html);
            Assert.DoesNotContain("rel=\"shortcut icon\"", html);
        }
        finally
        {
            foreach (var file in createdFiles.Where(File.Exists))
            {
                File.Delete(file);
            }
        }
    }
}
