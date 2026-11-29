using Microsoft.Playwright;
using Sandbox;

namespace Sandbox.BrowserTests;

/// <summary>
/// One real browser test: Chromium renders a page holding the library's greeting.
/// It needs Playwright's Chromium: in CI the workflow installs it; on the build server it is
/// root-owned at the folder PLAYWRIGHT_BROWSERS_PATH names (the session's template sets it).
/// </summary>
public class GreetingPageTests
{
    [Fact]
    public async Task ChromiumShowsTheGreeting()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync();
        await page.SetContentAsync($"<h1 id=\"greeting\">{Greeting.For("browser")}</h1>");
        Assert.Equal("Hello, browser!", await page.InnerTextAsync("#greeting"));
    }
}
