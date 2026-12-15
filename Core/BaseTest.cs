using System.Diagnostics;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using SeleniumFramework.Config;
using SeleniumFramework.Pages;

namespace SeleniumFramework.Core;

/// <summary>Base fixture: khởi tạo/đóng browser, ghi thời lượng và chụp ảnh khi test lỗi.</summary>
public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected AppConfig Config = null!;
    private Stopwatch? _timer;

    [SetUp]
    public void SetUpBrowser()
    {
        _timer = Stopwatch.StartNew();
        Config = AppConfig.Load();
        TestArtifacts.Log($"START | {TestContext.CurrentContext.Test.FullName} | " +
                          $"Browser={Config.Browser} | Headless={Config.Headless}");

        Driver = DriverFactory.CreateDriver(Config.Browser, Config.Headless);
        Driver.Navigate().GoToUrl(Config.BaseUrl);
    }

    [TearDown]
    public void TearDownBrowser()
    {
        TestStatus status = TestContext.CurrentContext.Result.Outcome.Status;
        string testName = TestContext.CurrentContext.Test.Name;

        try
        {
            if (Driver is not null && status == TestStatus.Failed)
            {
                CaptureFailureScreenshotFromDriver(testName);
            }
        }
        finally
        {
            _timer?.Stop();
            double seconds = _timer?.Elapsed.TotalSeconds ?? 0;
            TestArtifacts.Log($"END | {testName} | Status={status} | Duration={seconds:F2}s");

            if (Driver is not null)
            {
                try
                {
                    Driver.Quit();
                }
                catch (Exception ex)
                {
                    TestArtifacts.Log($"WARN | Driver.Quit: {ex.Message}");
                }
                finally
                {
                    try { Driver.Dispose(); }
                    catch (Exception ex) { TestArtifacts.Log($"WARN | Driver.Dispose: {ex.Message}"); }
                }
            }
        }
    }

    protected InventoryPage LoginAsStandardUser()
    {
        var login = new LoginPage(Driver, Config.TimeoutSeconds);
        login.Login("standard_user", "secret_sauce");
        var inventory = new InventoryPage(Driver, Config.TimeoutSeconds);
        inventory.WaitForUrl("inventory.html");
        return inventory;
    }

    private void CaptureFailureScreenshotFromDriver(string testName)
    {
        try
        {
            if (Driver is ITakesScreenshot screenshotDriver)
            {
                Directory.CreateDirectory(TestArtifacts.ScreenshotDirectory);
                string fileName = $"{DateTime.Now:yyyyMMdd_HHmmss_fff}_{TestArtifacts.SafeFileName(testName)}.png";
                string path = Path.Combine(TestArtifacts.ScreenshotDirectory, fileName);
                screenshotDriver.GetScreenshot().SaveAsFile(path);
                TestArtifacts.Log($"SCREENSHOT | {path}");
            }
        }
        catch (Exception ex)
        {
            TestArtifacts.Log($"WARN | Không chụp được screenshot: {ex.Message}");
        }
    }

}
