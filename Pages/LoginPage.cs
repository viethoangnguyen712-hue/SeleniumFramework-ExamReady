using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumFramework.Pages;

public sealed class LoginPage : BasePage
{
    private readonly By _username = By.Id("user-name");
    private readonly By _password = By.Id("password");
    private readonly By _loginButton = By.Id("login-button");
    private readonly By _error = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver, int timeoutSeconds) : base(driver, timeoutSeconds) { }

    public bool IsLoginFormDisplayed() => IsDisplayed(_username) && IsDisplayed(_password) && IsDisplayed(_loginButton);

    public void Login(string username, string password)
    {
        Type(_username, username);
        Type(_password, password);
        Click(_loginButton);
    }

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
