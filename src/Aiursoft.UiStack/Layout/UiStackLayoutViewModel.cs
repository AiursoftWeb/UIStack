using Aiursoft.UiStack.Views.Shared.Components.FooterMenu;
using Aiursoft.UiStack.Views.Shared.Components.Navbar;
using Aiursoft.UiStack.Views.Shared.Components.Sidebar;

namespace Aiursoft.UiStack.Layout;

public enum UiTheme
{
    Dark,
    Light
}

public enum UiLayout
{
    Fluid,
    Boxed
}

public enum UiSidebarTheme
{
    Default,
    Dark,
    Colored,
    Light
}

public enum UiSidebarPosition
{
    Left,
    Right
}

public enum UiSidebarBehavior
{
    Sticky,
    Fixed,
    Compact
}

public class UiStackLayoutViewModel
{
    public const string LtrStylesheetRelativePath = "node_modules/@aiursoft/uistack/dist/css/app.css";
    public const string RtlStylesheetRelativePath = "node_modules/@aiursoft/uistack/dist/css/app.rtl.css";

    public static string ResolveStylesheetRelativePath(string? direction, bool hasRtlStylesheet) =>
        string.Equals(direction, "rtl", StringComparison.OrdinalIgnoreCase) && hasRtlStylesheet
            ? RtlStylesheetRelativePath
            : LtrStylesheetRelativePath;

    public string? PageTitle { get; set; }
    public string? AppName { get; set; }

    public string Language { get; set; } = System.Globalization.CultureInfo.CurrentUICulture.Name;
    public string Direction { get; set; } = System.Globalization.CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? "rtl" : "ltr";

    public bool ContentNoPadding { get; set; }

    public UiTheme Theme { get; set; } = UiTheme.Dark;
    public UiLayout Layout { get; set; } = UiLayout.Fluid;
    public UiSidebarTheme SidebarTheme { get; set; } = UiSidebarTheme.Dark;
    public UiSidebarPosition SidebarPosition { get; set; } = UiSidebarPosition.Left;
    public UiSidebarBehavior SidebarBehavior { get; set; } = UiSidebarBehavior.Sticky;

    public UiStackSeoViewModel? Seo { get; set; }

    public FooterMenuViewModel? FooterMenu { get; set; }

    public SidebarViewModel? Sidebar { get; set; }

    public NavbarViewModel? Navbar { get; set; }
}
