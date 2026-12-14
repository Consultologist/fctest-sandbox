using System.Text.Json;
using Microsoft.Playwright;
using Sandbox;

namespace Sandbox.BrowserTests;

/// <summary>
/// Real browser tests: Chromium renders a page holding the library's greeting, and a page whose
/// button shows the library's farewell when clicked.
/// They need Playwright's Chromium: in CI the workflow installs it; on the build server it is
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

    [Fact]
    public async Task ClickingTheButtonShowsTheFarewell()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync();
        var farewell = JsonSerializer.Serialize(Greeting.Farewell("browser"));
        await page.SetContentAsync($$"""
            <button id="show-farewell" type="button">Say goodbye</button>
            <p id="farewell"></p>
            <script>
              document.getElementById("show-farewell").addEventListener("click", () => {
                document.getElementById("farewell").textContent = {{farewell}};
              });
            </script>
            """);
        Assert.Equal("", await page.InnerTextAsync("#farewell"));

        await page.ClickAsync("#show-farewell");

        Assert.Equal("Goodbye, browser!", await page.InnerTextAsync("#farewell"));
    }
}
