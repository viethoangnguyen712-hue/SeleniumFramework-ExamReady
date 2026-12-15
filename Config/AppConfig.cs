using System.Text.Json;

namespace SeleniumFramework.Config;

/// <summary>Đọc cấu hình từ appsettings.json và cho phép ghi đè bằng biến môi trường.</summary>
public sealed class AppConfig
{
    public string BaseUrl { get; set; } = "https://www.saucedemo.com/";
    public string Browser { get; set; } = "Chrome";
    public int TimeoutSeconds { get; set; } = 15;
    public bool Headless { get; set; }
    public string EnvironmentName { get; set; } = "QA";

    public static AppConfig Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Config", "appsettings.json");
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"Không tìm thấy Config/appsettings.json tại thư mục output: {path}. " +
                "Hãy kiểm tra CopyToOutputDirectory trong csproj.");
        }

        AppConfig config = JsonSerializer.Deserialize<AppConfig>(
            File.ReadAllText(path),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidDataException("Không thể đọc Config/appsettings.json.");

        config.BaseUrl = GetEnvironmentValue("TEST_BASE_URL", config.BaseUrl);
        config.Browser = GetEnvironmentValue("TEST_BROWSER", config.Browser);
        config.EnvironmentName = GetEnvironmentValue("TEST_ENV", config.EnvironmentName);

        if (int.TryParse(System.Environment.GetEnvironmentVariable("TEST_TIMEOUT"), out int timeout))
        {
            config.TimeoutSeconds = timeout;
        }

        if (bool.TryParse(System.Environment.GetEnvironmentVariable("TEST_HEADLESS"), out bool headless))
        {
            config.Headless = headless;
        }

        config.Validate();
        return config;
    }

    private static string GetEnvironmentValue(string name, string fallback)
    {
        string? value = System.Environment.GetEnvironmentVariable(name);
        return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
    }

    private void Validate()
    {
        if (!Uri.TryCreate(BaseUrl, UriKind.Absolute, out Uri? uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException($"TEST_BASE_URL/BaseUrl không hợp lệ: {BaseUrl}");
        }

        if (TimeoutSeconds is < 1 or > 180)
        {
            throw new InvalidOperationException("TimeoutSeconds phải nằm trong khoảng 1–180 giây.");
        }

        if (!new[] { "Chrome", "Edge", "Firefox" }.Contains(Browser, StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Browser chỉ nhận Chrome, Edge hoặc Firefox.");
        }
    }
}
