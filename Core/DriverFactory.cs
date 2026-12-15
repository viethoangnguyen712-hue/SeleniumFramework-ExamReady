using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace SeleniumFramework.Core;

/// <summary>Tạo browser session độc lập cho mỗi test. Selenium Manager xử lý driver tương thích.</summary>
public static class DriverFactory
{
    public static IWebDriver CreateDriver(string browser, bool headless)
    {
        IWebDriver driver = browser.Trim().ToLowerInvariant() switch
        {
            "chrome" => CreateChrome(headless),
            "edge" => CreateEdge(headless),
            "firefox" => CreateFirefox(headless),
            _ => throw new ArgumentOutOfRangeException(nameof(browser), browser, "Browser không được hỗ trợ.")
        };

        driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
        driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);
        driver.Manage().Timeouts().AsynchronousJavaScript = TimeSpan.FromSeconds(30);
        return driver;
    }

    private static IWebDriver CreateChrome(bool headless)
    {
        var options = new ChromeOptions();
        options.AddArgument("--window-size=1920,1080");
        options.AddArgument("--disable-notifications");
        options.AddArgument("--disable-popup-blocking");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--no-first-run");
        if (OperatingSystem.IsLinux()) options.AddArgument("--no-sandbox");
        if (headless) options.AddArgument("--headless=new");
        return new ChromeDriver(options);
    }

    private static IWebDriver CreateEdge(bool headless)
    {
        var options = new EdgeOptions();
        options.AddArgument("--window-size=1920,1080");
        if (OperatingSystem.IsLinux()) options.AddArgument("--no-sandbox");
        if (headless) options.AddArgument("--headless=new");
        return new EdgeDriver(options);
    }

    private static IWebDriver CreateFirefox(bool headless)
    {
        var options = new FirefoxOptions();
        if (headless) options.AddArgument("--headless");
        return new FirefoxDriver(options);
    }
}
