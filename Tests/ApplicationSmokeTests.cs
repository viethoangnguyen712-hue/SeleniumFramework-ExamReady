using NUnit.Framework;
using SeleniumFramework.Core;
using SeleniumFramework.Pages;

namespace SeleniumFramework.Tests;

[TestFixture]
public sealed class ApplicationSmokeTests : BaseTest
{
    [Test]
    public void OpenHomePage_ShouldShowSwagLabsTitleAndLoginForm()
    {
        var page = new LoginPage(Driver, Config.TimeoutSeconds);
        Assert.Multiple(() =>
        {
            Assert.That(Driver.Title, Is.EqualTo("Swag Labs"));
            Assert.That(page.IsLoginFormDisplayed(), Is.True);
        });
    }
}
