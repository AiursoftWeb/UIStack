using Aiursoft.CSTools.Tools;
using Microsoft.Extensions.Hosting;
using static Aiursoft.WebTools.Extends;

[assembly:DoNotParallelize]

namespace Aiursoft.UiStack.Demo.Tests;

[TestClass]
public class BasicTests
{
    private readonly string _endpointUrl;
    private readonly int _port;
    private readonly HttpClient _http;
    private IHost? _server;

    public BasicTests()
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
    public async Task TestGetHome()
    {
        var response = await _http.GetAsync(_endpointUrl);
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync();
        StringAssert.Contains(html, "/node_modules/@aiursoft/uistack/dist/css/app.css");
        StringAssert.Contains(html, "/node_modules/@aiursoft/uistack/dist/js/app.js");
    }

    [TestMethod]
    [DataRow("css/app.css")]
    [DataRow("js/app.js")]
    [DataRow("fonts/poppins-latin-400-normal.woff2")]
    [DataRow("img/flags/cn.png")]
    public async Task TestGetApplicationAssets(string path)
    {
        var response = await _http.GetAsync($"{_endpointUrl}/node_modules/@aiursoft/uistack/dist/{path}");
        response.EnsureSuccessStatusCode();
        Assert.IsTrue((await response.Content.ReadAsByteArrayAsync()).Length > 0);
    }

    [TestMethod]
    [DataRow("ltr", false, Layout.UiStackLayoutViewModel.LtrStylesheetRelativePath)]
    [DataRow("ltr", true, Layout.UiStackLayoutViewModel.LtrStylesheetRelativePath)]
    [DataRow("rtl", false, Layout.UiStackLayoutViewModel.LtrStylesheetRelativePath)]
    [DataRow("rtl", true, Layout.UiStackLayoutViewModel.RtlStylesheetRelativePath)]
    [DataRow("RTL", true, Layout.UiStackLayoutViewModel.RtlStylesheetRelativePath)]
    [DataRow(null, true, Layout.UiStackLayoutViewModel.LtrStylesheetRelativePath)]
    public void TestResolveStylesheetRelativePath(string? direction, bool hasRtlStylesheet, string expected)
    {
        Assert.AreEqual(expected, Layout.UiStackLayoutViewModel.ResolveStylesheetRelativePath(direction, hasRtlStylesheet));
    }

    [TestMethod]
    public async Task TestGetHomeRtlFallbackWhenRtlCssMissing()
    {
        var env = (Microsoft.AspNetCore.Hosting.IWebHostEnvironment)_server!.Services.GetService(typeof(Microsoft.AspNetCore.Hosting.IWebHostEnvironment))!;
        var rtlPath = Path.Combine(env.WebRootPath, "node_modules", "@aiursoft", "uistack", "dist", "css", "app.rtl.css");
        var backupPath = rtlPath + ".testbak";
        var moved = File.Exists(rtlPath);
        if (moved)
        {
            File.Move(rtlPath, backupPath, overwrite: true);
        }

        try
        {
            var response = await _http.GetAsync($"{_endpointUrl}/?dir=rtl");
            response.EnsureSuccessStatusCode();
            var html = await response.Content.ReadAsStringAsync();
            StringAssert.Contains(html, "dir=\"rtl\"");
            StringAssert.Contains(html, "/node_modules/@aiursoft/uistack/dist/css/app.css");
        }
        finally
        {
            if (moved && File.Exists(backupPath))
            {
                File.Move(backupPath, rtlPath, overwrite: true);
            }
        }
    }

    [TestMethod]
    public async Task TestGetHomeRtlUsesRtlStylesheetWhenPresent()
    {
        var env = (Microsoft.AspNetCore.Hosting.IWebHostEnvironment)_server!.Services.GetService(typeof(Microsoft.AspNetCore.Hosting.IWebHostEnvironment))!;
        var rtlPath = Path.Combine(env.WebRootPath, "node_modules", "@aiursoft", "uistack", "dist", "css", "app.rtl.css");
        var existed = File.Exists(rtlPath);
        if (!existed)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(rtlPath)!);
            await File.WriteAllTextAsync(rtlPath, "/* test rtl stylesheet */");
        }

        try
        {
            var rtlResponse = await _http.GetAsync($"{_endpointUrl}/?dir=rtl");
            rtlResponse.EnsureSuccessStatusCode();
            var rtlHtml = await rtlResponse.Content.ReadAsStringAsync();
            StringAssert.Contains(rtlHtml, "dir=\"rtl\"");
            StringAssert.Contains(rtlHtml, "/node_modules/@aiursoft/uistack/dist/css/app.rtl.css");

            var cssResponse = await _http.GetAsync($"{_endpointUrl}/node_modules/@aiursoft/uistack/dist/css/app.rtl.css");
            cssResponse.EnsureSuccessStatusCode();

            var ltrResponse = await _http.GetAsync(_endpointUrl);
            ltrResponse.EnsureSuccessStatusCode();
            var ltrHtml = await ltrResponse.Content.ReadAsStringAsync();
            StringAssert.Contains(ltrHtml, "/node_modules/@aiursoft/uistack/dist/css/app.css");
        }
        finally
        {
            if (!existed && File.Exists(rtlPath))
            {
                File.Delete(rtlPath);
            }
        }
    }
}
