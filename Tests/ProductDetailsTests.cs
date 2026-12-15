using NUnit.Framework;
using SeleniumFramework.Core;
using SeleniumFramework.Pages;

namespace SeleniumFramework.Tests;

[TestFixture]
public sealed class ProductDetailsTests : BaseTest
{
    [Test]
    public void OpenBackpackDetails_ShouldShowCorrectNameAndPrice()
    {
        InventoryPage inventory = LoginAsStandardUser();
        inventory.OpenBackpackDetails();
        var details = new ProductDetailsPage(Driver, Config.TimeoutSeconds);

        Assert.Multiple(() =>
        {
            Assert.That(details.GetProductName(), Is.EqualTo("Sauce Labs Backpack"));
            Assert.That(details.GetProductPrice(), Does.StartWith("$"));
        });
    }

    [Test]
    public void AddBackpackFromDetails_ShouldUpdateCartBadge()
    {
        InventoryPage inventory = LoginAsStandardUser();
        inventory.OpenBackpackDetails();
        var details = new ProductDetailsPage(Driver, Config.TimeoutSeconds);
        details.AddToCart();
        details.WaitForCartItemCount("1");
        Assert.That(details.GetCartItemCount(), Is.EqualTo("1"));
    }
}
