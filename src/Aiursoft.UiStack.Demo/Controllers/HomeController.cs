using Aiursoft.UiStack.Demo.Models.ViewModels.HomeViewModels;
using Aiursoft.UiStack.Demo.Services;
using Aiursoft.UiStack.Layout;
using Microsoft.AspNetCore.Mvc;

namespace Aiursoft.UiStack.Demo.Controllers;

public class HomeController(LayoutSettingsConfigure layout) : Controller
{
    public IActionResult Index(string? dir = null)
    {
        var model = new IndexViewModel
        {
            PageTitle = "Index"
        };
        if (string.Equals(dir, "rtl", StringComparison.OrdinalIgnoreCase))
        {
            model.Direction = "rtl";
            model.Language = "ar-SA";
        }
        layout.ConfigureLayout(model);
        return this.UiStackView(model);
    }

    public IActionResult Analytics()
    {
        var model = new IndexViewModel
        {
            PageTitle = "Analytics",
            Seo = new UiStackSeoViewModel
            {
                Description = "Analytics dashboard with \"quotes\" & metrics.",
                CanonicalUrl = "https://uistack.aiursoft.com/Home/Analytics",
                Robots = "index, follow",
                JsonLdScripts =
                [
                    "{\"@context\":\"https://schema.org\",\"@type\":\"WebPage\",\"name\":\"Analytics </script><!-- test\"}",
                    "   "
                ]
            }
        };
        layout.ConfigureLayout(model);
        return this.UiStackView(model);
    }
}
