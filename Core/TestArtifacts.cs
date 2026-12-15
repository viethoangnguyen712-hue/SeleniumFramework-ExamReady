using System.Text.RegularExpressions;

namespace SeleniumFramework.Core;

/// <summary>Ghi log an toàn và quản lý nơi lưu log/screenshot/TRX.</summary>
public static class TestArtifacts
{
    private static readonly object LogLock = new();

    public static string ProjectDirectory => FindProjectDirectory();
    public static string ResultsDirectory => Path.GetFullPath(
        System.Environment.GetEnvironmentVariable("TEST_ARTIFACTS_DIR") ??
        Path.Combine(ProjectDirectory, "TestResults"));
    public static string ScreenshotDirectory => Path.Combine(ResultsDirectory, "Screenshots");
    public static string LogDirectory => Path.Combine(ResultsDirectory, "Logs");

    private static string FindProjectDirectory()
    {
        DirectoryInfo? current = new(AppContext.BaseDirectory);
        while (current is not null)
        {
            if (File.Exists(Path.Combine(current.FullName, "SeleniumFramework.csproj")))
            {
                return current.FullName;
            }
            current = current.Parent;
        }
        return Directory.GetCurrentDirectory();
    }

    public static string SafeFileName(string value)
    {
        string result = Regex.Replace(value, @"[^a-zA-Z0-9._-]+", "_");
        return result.Length > 100 ? result[..100] : result;
    }

    public static void Log(string message)
    {
        try
        {
            Directory.CreateDirectory(LogDirectory);
            string file = Path.Combine(LogDirectory, $"test-run-{DateTime.Now:yyyyMMdd}.log");
            string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}{System.Environment.NewLine}";
            lock (LogLock)
            {
                File.AppendAllText(file, line);
            }
        }
        catch (Exception ex)
        {
            // Logging không được phép làm một test nghiệp vụ chuyển từ pass sang fail.
            System.Diagnostics.Debug.WriteLine($"Không ghi được log: {ex.Message}");
        }
    }
}
