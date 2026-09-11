using DemoTestApp;
using Microsoft.Playwright;

namespace DemoAppMSTest;

[TestClass]
public class Test1 {
    private readonly DemoAppMSTestWebApplicationFactory _factory;
    private IPlaywright _playwright;
    private IBrowser _browser;
    public IPage Page { get; private set; }

    public Test1() {
        _factory = new DemoAppMSTestWebApplicationFactory();
    }

    [TestInitialize]
    public void TestInitialize() {
        try {
            InitializeAsync().GetAwaiter().GetResult();
        } catch (Exception ex) {
            System.Diagnostics.Debug.WriteLine($"Erro em InitializeAsync: {ex}");
            throw;
        }
    }

    private async Task InitializeAsync() {
        System.Diagnostics.Debug.WriteLine("InitializeAsync iniciado");

        var serverAddress = _factory.ServerAddress;
        System.Diagnostics.Debug.WriteLine($"Factory inicializada. ServerAddress: {serverAddress}");

        await Task.Delay(500);

        _playwright = await Playwright.CreateAsync();
        System.Diagnostics.Debug.WriteLine("Playwright criado");

        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions {
            Headless = false,
            SlowMo = 50
        });
        System.Diagnostics.Debug.WriteLine("Browser lançado");

        var context = await _browser.NewContextAsync(new BrowserNewContextOptions {
            ViewportSize = new ViewportSize { Width = 1920, Height = 1080 }
        });
        System.Diagnostics.Debug.WriteLine("Context criado");

        Page = await context.NewPageAsync();
        System.Diagnostics.Debug.WriteLine($"Page criada: {Page != null}");
    }

    [TestCleanup]
    public void TestCleanup() {
        TestCleanupAsync().GetAwaiter().GetResult();
    }

    private async Task TestCleanupAsync() {
        if (Page != null) {
            await Page.CloseAsync();
        }
        if (_browser != null) {
            await _browser.CloseAsync();
        }
        _playwright?.Dispose();
        _factory?.Dispose();
    }

    [TestMethod]
    public async Task Access_Panel_Page() {
        System.Diagnostics.Debug.WriteLine($"Page null? {Page == null}");
        System.Diagnostics.Debug.WriteLine($"ServerAddress: {_factory.ServerAddress}");

        await Page.GotoAsync($"{_factory.ServerAddress}");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var element = await Page.QuerySelectorAsync("h1");
        Assert.IsNotNull(element);

        var textContent = await element.InnerTextAsync();
        Assert.AreEqual("HelloWorld", textContent.Trim());
    }
}