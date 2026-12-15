using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumFramework.Pages;

public sealed class CheckoutPage : BasePage
{
    private readonly By _firstName = By.Id("first-name");
    private readonly By _lastName = By.Id("last-name");
    private readonly By _postalCode = By.Id("postal-code");
    private readonly By _continue = By.Id("continue");
    private readonly By _finish = By.Id("finish");
    private readonly By _error = By.CssSelector("[data-test='error']");
    private readonly By _completeHeader = By.ClassName("complete-header");

    public CheckoutPage(IWebDriver driver, int timeoutSeconds) : base(driver, timeoutSeconds) { }

    public void FillCustomerInformation(string firstName, string lastName, string postalCode)
    {
        Type(_firstName, firstName);
        Type(_lastName, lastName);
        Type(_postalCode, postalCode);
    }

    public void ContinueToOverview() => Click(_continue);
    public void FinishOrder() => Click(_finish);
    public string GetCompletionMessage() => ReadText(_completeHeader);

    public bool IsErrorDisplayed()
    {
        try
        {
            Wait.Until(_ => IsDisplayed(_error));
            return IsDisplayed(_error);
        }
        catch (WebDriverTimeoutException) { return false; }
    }

    public string GetErrorMessage() => ReadText(_error);
}
