using System.Text.Json;
using NUnit.Framework;
using SeleniumFramework.Core;
using SeleniumFramework.Pages;

namespace SeleniumFramework.Tests;

public sealed class LoginTestData
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string ExpectedResult { get; set; } = "";
    public string ExpectedMessage { get; set; } = "";
}

[TestFixture]
public sealed class LoginTests : BaseTest
{
    public static IEnumerable<TestCaseData> LoginData()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "TestData", "login-data.json");
        if (!File.Exists(path)) throw new FileNotFoundException("Không tìm thấy TestData/login-data.json.", path);

        List<LoginTestData> records = JsonSerializer.Deserialize<List<LoginTestData>>(
            File.ReadAllText(path),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidDataException("File login-data.json rỗng hoặc sai định dạng.");

        foreach (LoginTestData record in records)
        {
            string label = string.IsNullOrWhiteSpace(record.Username) ? "empty_username" : record.Username;
            yield return new TestCaseData(record).SetName($"Login_{record.ExpectedResult}_{label}");
        }
    }

    [TestCaseSource(nameof(LoginData))]
    public void Login_WithJsonData_ShouldMatchExpectedResult(LoginTestData data)
    {
        var loginPage = new LoginPage(Driver, Config.TimeoutSeconds);
        loginPage.Login(data.Username, data.Password);

        if (data.ExpectedResult.Equals("success", StringComparison.OrdinalIgnoreCase))
        {
            var inventory = new InventoryPage(Driver, Config.TimeoutSeconds);
            inventory.WaitForUrl("inventory.html");
            Assert.That(inventory.GetPageTitle(), Is.EqualTo("Products"));
        }
        else
        {
            Assert.That(loginPage.IsErrorDisplayed(), Is.True, "Không hiển thị thông báo lỗi.");
            Assert.That(loginPage.GetErrorMessage(), Does.Contain(data.ExpectedMessage));
        }
    }
}
