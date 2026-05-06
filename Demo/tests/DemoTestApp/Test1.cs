using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;

namespace DemoTestApp;

[TestClass]
public class Test1 {

    [TestMethod]
    public async Task Access_Panel_Page()
    {
        var playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        var browser = await playwright.Chromium.LaunchAsync(new() {
            Headless = false,
            SlowMo = 50
        });

        var context = await browser.NewContextAsync(new BrowserNewContextOptions {
            ViewportSize = new ViewportSize { Width = 1920, Height = 1080 },
            ScreenSize = new ScreenSize { Width = 1920, Height = 1080 }
        });
                //Act
        var page = await context.NewPageAsync();
        await page.GotoAsync($"https://localhost:7119");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);


        var element = await page.QuerySelectorAsync("h1");
        Assert.IsNotNull(element, "O elemento <h1> não foi encontrado.");

        var textContent = await element.InnerTextAsync();
        Assert.AreEqual("HelloWorld", textContent.Trim());
    }
}