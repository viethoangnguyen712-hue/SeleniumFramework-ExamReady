using NUnit.Framework;
using SeleniumFramework.Core;
using SeleniumFramework.Pages;

namespace SeleniumFramework.Tests;

[TestFixture]
public sealed class InventoryTests : BaseTest
{
    [Test]
    public void Inventory_ShouldContainSixProducts()
    {
        InventoryPage page = LoginAsStandardUser();
        Assert.That(page.GetProductCount(), Is.EqualTo(6));
    }

    [Test]
    public void SortByNameAscending_ShouldBeAlphabetical()
    {
        InventoryPage page = LoginAsStandardUser();
        page.SortBy("Name (A to Z)");
        Assert.That(page.GetProductNames(), Is.Ordered.Ascending);
    }

    [Test]
    public void SortByNameDescending_ShouldBeReverseAlphabetical()
    {
        InventoryPage page = LoginAsStandardUser();
        page.SortBy("Name (Z to A)");
        Assert.That(page.GetProductNames(), Is.Ordered.Descending);
    }

    [Test]
    public void SortByPriceAscending_ShouldBeLowToHigh()
    {
        InventoryPage page = LoginAsStandardUser();
        page.SortBy("Price (low to high)");
        Assert.That(page.GetProductPrices(), Is.Ordered.Ascending);
    }

    [Test]
    public void SortByPriceDescending_ShouldBeHighToLow()
    {
        InventoryPage page = LoginAsStandardUser();
        page.SortBy("Price (high to low)");
        Assert.That(page.GetProductPrices(), Is.Ordered.Descending);
    }
}
