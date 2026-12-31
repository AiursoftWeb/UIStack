using Aiursoft.UiStack.Views.Shared.Components.LanguagesDropdown;

namespace Aiursoft.UiStack.Demo.Services;

public class LanguagesDropdownProvider
{
    public LanguagesDropdownViewModel GetLanguagesDropdown() => new()
    {
        SelectedLanguage = new LanguageSelection
        {
            FlagUrl = "/node_modules/@aiursoft/uistack/dist/img/flags/us.png",
            Culture = "en-US",
            Name = "English - United States"
        },
        Languages =
        [
            new LanguageSelection
            {
                FlagUrl = "/node_modules/@aiursoft/uistack/dist/img/flags/us.png",
                Culture = "en-US",
                Name = "English - United States"
            },
            new LanguageSelection
            {
                FlagUrl = "/node_modules/@aiursoft/uistack/dist/img/flags/cn.png",
                Culture = "zh-CN",
                Name = "中文 - 简体"
            },
            new LanguageSelection
            {
                FlagUrl = "/node_modules/@aiursoft/uistack/dist/img/flags/hr.png",
                Culture = "hr-HR",
                Name = "Hrvatski"
            }
        ]
    };
}