# TestWithPlaywright

A basic demonstration project showcasing how to set up and run automated browser tests using .NET and Playwright.

---

## Project Overview

This project provides a foundational example of integrating Playwright with .NET for end-to-end testing.

The core design focuses on a **Factory Pattern** implementation that manages browser instances efficiently, allowing multiple tests to run against a single project initialization.

### Key Features

- **Factory Pattern Implementation:** Centralized browser instance management through a dedicated factory class.
- **.NET Integration:** Built with .NET for robust and type-safe test automation.
- **Playwright Browser Automation:** Leverages Playwright's powerful cross-browser testing capabilities.
- **Single Instance Initialization:** Optimizes browser initialization and reduces startup overhead.
- **Test Execution:** Streamlines test execution with proper resource management.

---

## Prerequisites

Before running this project, ensure you have the following installed:

- Visual Studio 2022 (or later)
- .NET 6.0+ SDK
- .NET Runtime matching your target framework version
- Playwright browsers

---

## Installation & Setup

### 1. Clone the repository

```bash
git clone https://github.com/simix-alessandrokantousian/TestWithPlaywright.git
cd TestWithPlaywright
```

### 2. Restore NuGet packages

```bash
dotnet restore
```

### 3. Install Playwright browsers

If the browsers are not installed automatically, run:

```bash
pwsh bin/Debug/net*/playwright.ps1 install
```

---

## Project Structure

```text
TestWithPlaywright/
├── Demo/
│   └── # Main project
├── BrowserFactory.cs
│   └── # Factory class for browser instance management
├── Tests/
│   └── # Test classes and test cases
└── ...
```

> The exact structure may vary depending on the target project configuration.

---

## Core Components

### BrowserFactory Class

The `BrowserFactory` class is responsible for:

- Creating and managing browser instances.
- Ensuring a single browser initialization throughout the test execution.
- Providing clean disposal of resources after tests complete.

---

## Running Tests

### Execute all tests using .NET CLI

```bash
dotnet test
```

### Run tests with Visual Studio

1. Open the solution in Visual Studio.
2. Navigate to **Test > Test Explorer**.
3. Click **Run All** or select specific tests to run.

### Run tests with verbose output

```bash
dotnet test --logger "console;verbosity=detailed"
```

---

## How It Works

The test infrastructure follows a simple lifecycle:

1. **Initialization:** When tests start, the `BrowserFactory` creates a browser instance.
2. **Test Execution:** Test cases use the browser instance provided by the factory.
3. **Resource Cleanup:** After all tests complete, the factory disposes of the browser instance and cleans up resources.

This approach helps avoid repeatedly starting the browser for every test and can reduce test execution overhead.

---

## Technologies Used

| Technology | Version | Purpose |
|---|---|---|
| .NET | 6.0+ | Application framework |
| Playwright | Latest | Browser automation library |
| Visual Studio | 2022+ | Development environment |
| xUnit / NUnit | Latest | Testing framework |

---

## Example Usage

A simplified example of a browser factory can look like this:

```csharp
public class BrowserFactory {
    private IBrowser? _browser;

    public async Task<IBrowser> GetBrowserAsync() {
        if (_browser == null) {
            var playwright = await Playwright.CreateAsync();
            _browser = await playwright.Chromium.LaunchAsync();
        }

        return _browser;
    }

    public async ValueTask DisposeAsync() {
        if (_browser != null) {
            await _browser.DisposeAsync();
        }
    }
}
```

> The actual implementation may differ depending on the testing framework and project architecture.

---

## Best Practices

- **Single Browser Instance:** Use the factory pattern when sharing a browser instance improves test performance.
- **Resource Management:** Always dispose of browser instances properly to avoid memory leaks and orphaned browser processes.
- **Wait Strategies:** Prefer Playwright's built-in auto-waiting and explicit assertions over arbitrary delays.
- **Test Isolation:** Keep tests independent to avoid state pollution between test cases.
- **Async APIs:** Prefer Playwright's asynchronous APIs instead of blocking calls such as `.Result` or `.Wait()`.
- **Reliable Selectors:** Prefer stable selectors such as roles, labels, test IDs, or accessible names.

---

## Contributing

Contributions are welcome!

Feel free to fork this repository and submit pull requests for improvements.

---

## License

This project is provided as-is for educational and demonstration purposes.

---

## Support

For questions or issues, please open an issue on the GitHub repository.

---

## Happy Testing! 🚀
