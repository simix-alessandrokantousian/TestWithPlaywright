using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;

namespace DemoAppXUnitTest;

public class UnitTest1 : PageTest, IClassFixture<DemoAppXUnitTestWebApplicationFactory> {
    private readonly DemoAppXUnitTestWebApplicationFactory _factory;

    public UnitTest1(DemoAppXUnitTestWebApplicationFactory factory) {
        _factory = factory;
    }

    [Fact]
    public async Task Access_Panel_Page() {
        // Act
        await Page.GotoAsync($"{_factory.ServerAddress}");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Assert
        var element = await Page.QuerySelectorAsync("h1");
        Assert.NotNull(element);

        var textContent = await element.InnerTextAsync();
        Assert.Equal("HelloWorld", textContent.Trim());
    }
}