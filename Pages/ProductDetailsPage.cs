using OpenQA.Selenium;

namespace SeleniumFramework.Pages;

public sealed class ProductDetailsPage : BasePage
{
    private readonly By _name = By.ClassName("inventory_details_name");
    private readonly By _price = By.ClassName("inventory_details_price");
    private readonly By _addToCart = By.CssSelector("[data-test='add-to-cart']");
    private readonly By _back = By.Id("back-to-products");
    private readonly By _cartBadge = By.ClassName("shopping_cart_badge");

    public ProductDetailsPage(IWebDriver driver, int timeoutSeconds) : base(driver, timeoutSeconds) { }

    public string GetProductName() => ReadText(_name);
    public string GetProductPrice() => ReadText(_price);
    public void AddToCart() => Click(_addToCart);
    public string GetCartItemCount() => Driver.FindElements(_cartBadge).FirstOrDefault()?.Text.Trim() ?? "0";
    public void WaitForCartItemCount(string expectedCount) => Wait.Until(_ => GetCartItemCount() == expectedCount);
    public void BackToProducts() => Click(_back);
}
