using NUnit.Framework;
using SeleniumFramework.Core;
using SeleniumFramework.Pages;

namespace SeleniumFramework.Tests;

[TestFixture]
public sealed class CheckoutTests : BaseTest
{
    [Test]
    public void CheckoutWithValidInformation_ShouldCompleteOrder()
    {
        InventoryPage inventory = LoginAsStandardUser();
        inventory.AddBackpackToCart();
        inventory.OpenCart();

        var cart = new CartPage(Driver, Config.TimeoutSeconds);
        cart.Checkout();

        var checkout = new CheckoutPage(Driver, Config.TimeoutSeconds);
        checkout.FillCustomerInformation("Test", "Student", "550000");
        checkout.ContinueToOverview();
        checkout.FinishOrder();
        checkout.WaitForUrl("checkout-complete.html");

        Assert.That(checkout.GetCompletionMessage(), Is.EqualTo("Thank you for your order!"));
    }

    [Test]
    public void CheckoutWithoutFirstName_ShouldShowValidationError()
    {
        InventoryPage inventory = LoginAsStandardUser();
        inventory.AddBackpackToCart();
        inventory.OpenCart();
        new CartPage(Driver, Config.TimeoutSeconds).Checkout();

        var checkout = new CheckoutPage(Driver, Config.TimeoutSeconds);
        checkout.FillCustomerInformation("", "Student", "550000");
        checkout.ContinueToOverview();

        Assert.That(checkout.IsErrorDisplayed(), Is.True);
        Assert.That(checkout.GetErrorMessage(), Does.Contain("First Name is required"));
    }
}
