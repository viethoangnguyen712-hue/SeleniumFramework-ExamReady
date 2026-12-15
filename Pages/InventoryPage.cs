using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumFramework.Pages;

public sealed class InventoryPage : BasePage
{
    private readonly By _title = By.ClassName("title");
    private readonly By _items = By.ClassName("inventory_item");
    private readonly By _names = By.ClassName("inventory_item_name");
    private readonly By _prices = By.ClassName("inventory_item_price");
    private readonly By _sort = By.ClassName("product_sort_container");
    private readonly By _cartBadge = By.ClassName("shopping_cart_badge");
    private readonly By _cartLink = By.ClassName("shopping_cart_link");
    private readonly By _backpackLink = By.Id("item_4_title_link");

    public InventoryPage(IWebDriver driver, int timeoutSeconds) : base(driver, timeoutSeconds) { }

    public string GetPageTitle() => ReadText(_title);

    public int GetProductCount()
    {
        Wait.Until(driver => driver.FindElements(_items).Count == 6);
        return Driver.FindElements(_items).Count;
    }

    public void AddProductToCart(string productSlug) => Click(By.CssSelector($"[data-test='add-to-cart-{productSlug}']"));
    public void RemoveProduct(string productSlug) => Click(By.CssSelector($"[data-test='remove-{productSlug}']"));
    public void AddBackpackToCart() => AddProductToCart("sauce-labs-backpack");

    public string GetCartItemCount()
    {
        IWebElement? badge = Driver.FindElements(_cartBadge).FirstOrDefault();
        return badge?.Text.Trim() ?? "0";
    }

    public void WaitForCartItemCount(string expectedCount)
    {
        Wait.Until(_ => GetCartItemCount() == expectedCount);
    }

    public void SortBy(string visibleOption) => new SelectElement(FindVisible(_sort)).SelectByText(visibleOption);

    public IReadOnlyList<string> GetProductNames()
    {
        return Wait.Until(driver =>
        {
            List<IWebElement> elements = driver.FindElements(_names).ToList();
            if (elements.Count != 6) return null;
            return (IReadOnlyList<string>)elements.Select(element => element.Text.Trim()).ToList();
        })!;
    }

    public IReadOnlyList<decimal> GetProductPrices()
    {
        return Wait.Until(driver =>
        {
            List<IWebElement> elements = driver.FindElements(_prices).ToList();
            if (elements.Count != 6) return null;
            return (IReadOnlyList<decimal>)elements.Select(element => decimal.Parse(
                element.Text.Replace("$", "").Trim(), CultureInfo.InvariantCulture)).ToList();
        })!;
    }

    public void OpenCart() => Click(_cartLink);
    public void OpenBackpackDetails() => Click(_backpackLink);
}
