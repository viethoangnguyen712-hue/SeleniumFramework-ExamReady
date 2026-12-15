using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumFramework.Pages;

/// <summary>Page Object cơ sở: explicit wait và thao tác phổ biến; không dùng Thread.Sleep.</summary>
public abstract class BasePage
{
    protected IWebDriver Driver { get; }
    protected WebDriverWait Wait { get; }

    protected BasePage(IWebDriver driver, int timeoutSeconds)
    {
        Driver = driver ?? throw new ArgumentNullException(nameof(driver));
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    protected IWebElement FindVisible(By locator)
    {
        return Wait.Until(driver =>
        {
            foreach (IWebElement element in driver.FindElements(locator))
            {
                try
                {
                    if (element.Displayed) return element;
                }
                catch (StaleElementReferenceException) { }
            }
            return null;
        })!;
    }

    protected IWebElement FindClickable(By locator)
    {
        return Wait.Until(driver =>
        {
            foreach (IWebElement element in driver.FindElements(locator))
            {
                try
                {
                    if (element.Displayed && element.Enabled) return element;
                }
                catch (StaleElementReferenceException) { }
            }
            return null;
        })!;
    }

    protected void Click(By locator) => FindClickable(locator).Click();

    protected void Type(By locator, string value)
    {
        IWebElement element = FindVisible(locator);
        element.Clear();
        element.SendKeys(value);
    }

    protected string ReadText(By locator) => FindVisible(locator).Text.Trim();

    protected bool IsDisplayed(By locator)
    {
        try
        {
            return Driver.FindElements(locator).Any(element =>
            {
                try { return element.Displayed; }
                catch (StaleElementReferenceException) { return false; }
            });
        }
        catch (WebDriverException) { return false; }
    }

    public void WaitForUrl(string urlPart)
    {
        Wait.Until(driver => driver.Url.Contains(urlPart, StringComparison.OrdinalIgnoreCase));
    }
}
