using NUnit.Framework;
using SeleniumFramework.Core;
using SeleniumFramework.Pages;

namespace SeleniumFramework.Tests;

[TestFixture]
public sealed class ShoppingCartTests : BaseTest
{
    [Test]
    public void AddBackpack_ShouldShowCartBadgeOne()
    {
        InventoryPage inventory = LoginAsStandardUser();
        inventory.AddBackpackToCart();
        inventory.WaitForCartItemCount("1");
        Assert.That(inventory.GetCartItemCount(), Is.EqualTo("1"));
    }

    [Test]
    public void AddBackpackAndOpenCart_ShouldShowBackpack()
    {
        InventoryPage inventory = LoginAsStandardUser();
        inventory.AddBackpackToCart();

        // Xác nhận ứng dụng đã cập nhật trạng thái giỏ hàng trước khi điều hướng.
        // Nếu bỏ bước này, thao tác mở cart có thể chạy trước khi React render badge.
        inventory.WaitForCartItemCount("1");
        Assert.That(inventory.GetCartItemCount(), Is.EqualTo("1"),
            "Backpack phải được thêm thành công trước khi mở trang cart.");

        inventory.OpenCart();
        var cart = new CartPage(Driver, Config.TimeoutSeconds);
        cart.WaitForCartPage();
        cart.WaitForProductName("Sauce Labs Backpack");

        Assert.Multiple(() =>
        {
            Assert.That(cart.GetCartItemCount(), Is.EqualTo(1));
            Assert.That(cart.GetProductNames(), Does.Contain("Sauce Labs Backpack"));
        });
    }

    [Test]
    public void RemoveBackpackFromCart_ShouldLeaveCartEmpty()
    {
        InventoryPage inventory = LoginAsStandardUser();
        inventory.AddBackpackToCart();
        inventory.WaitForCartItemCount("1");
        inventory.OpenCart();

        var cart = new CartPage(Driver, Config.TimeoutSeconds);
        cart.WaitForCartPage();
        cart.WaitForProductName("Sauce Labs Backpack");
        cart.RemoveProduct("sauce-labs-backpack");
        cart.WaitUntilEmpty();
        Assert.That(cart.IsEmpty(), Is.True);
    }
}
