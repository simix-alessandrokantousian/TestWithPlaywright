using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DemoAppTest;

[TestClass]
public sealed class Test1 {
    [TestMethod]
    public async Task HomePage_Should_Show_HelloWorld() {
        // Ensure the app is running at the URL from launchSettings.json
        // Default fallback to http://localhost:5166
        var baseUrl = Environment.GetEnvironmentVariable("E2E_BASE_URL") ?? "http://localhost:5166";

        using var playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() {
            Headless = true
        });

        var context = await browser.NewContextAsync();
        var page = await context.NewPageAsync();

        await page.GotoAsync(baseUrl);

        // Assert the Home page contains the header text
        var locator = page.Locator("h1").Filter(new() { HasTextString = "Hello, world!" });
        await locator.WaitForAsync();
        Assert.IsTrue(await locator.IsVisibleAsync(), "Expected to find heading 'Hello, world!' on the Home page.");
    }
}