using OpenQA.Selenium;

namespace SeleniumFramework.Pages;

/// <summary>Page Object cho trang giỏ hàng SauceDemo.</summary>
public sealed class CartPage : BasePage
{
    // Scope locator vào cart_list để tránh đếm nhầm phần tử cùng class ở vùng khác.
    private readonly By _cartList = By.ClassName("cart_list");
    private readonly By _items = By.CssSelector(".cart_list .cart_item");
    private readonly By _names = By.CssSelector(".cart_list .cart_item .inventory_item_name");
    private readonly By _checkout = By.Id("checkout");
    private readonly By _continueShopping = By.Id("continue-shopping");

    public CartPage(IWebDriver driver, int timeoutSeconds) : base(driver, timeoutSeconds) { }

    /// <summary>Đảm bảo đã chuyển hẳn sang trang cart và vùng danh sách giỏ hàng đã render.</summary>
    public void WaitForCartPage()
    {
        WaitForUrl("cart.html");
        _ = FindVisible(_cartList);
    }

    /// <summary>Chờ đúng sản phẩm cần kiểm tra xuất hiện trong giỏ.</summary>
    public void WaitForProductName(string productName)
    {
        Wait.Until(driver => driver.FindElements(_names).Any(element =>
        {
            try
            {
                return element.Displayed && string.Equals(
                    element.Text.Trim(), productName, StringComparison.Ordinal);
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
        }));
    }

    public void WaitForCartItemCount(int expectedCount)
    {
        WaitForCartPage();
        Wait.Until(driver => driver.FindElements(_items).Count == expectedCount);
    }

    public int GetCartItemCount() => Driver.FindElements(_items).Count;

    public IReadOnlyList<string> GetProductNames()
    {
        Wait.Until(driver => driver.FindElements(_names).Any(element =>
        {
            try { return element.Displayed && !string.IsNullOrWhiteSpace(element.Text); }
            catch (StaleElementReferenceException) { return false; }
        }));

        return Driver.FindElements(_names)
            .Where(element => element.Displayed)
            .Select(element => element.Text.Trim())
            .ToList();
    }

    public void RemoveProduct(string productSlug) => Click(By.CssSelector($"[data-test='remove-{productSlug}']"));
    public bool IsEmpty() => Driver.FindElements(_items).Count == 0;
    public void WaitUntilEmpty() => Wait.Until(_ => IsEmpty());
    public void Checkout() => Click(_checkout);
    public void ContinueShopping() => Click(_continueShopping);
}
