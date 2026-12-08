using Microsoft.Extensions.Configuration;

namespace QuanLySanBai.Tests.Config;

public static class ConfigReader
{
    public static TestConfig Load()
    {
        var root = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("Config/appsettings.json", optional: false)
            .Build();

        using var lifetime = root as IDisposable;
        var config = root.Get<TestConfig>()
            ?? throw new InvalidDataException("Khong doc duoc cau hinh tu Config/appsettings.json.");

        var envBrowser = Environment.GetEnvironmentVariable("TEST_BROWSER");
        if (!string.IsNullOrWhiteSpace(envBrowser))
            config.Browser = envBrowser;

        var envBaseUrl = Environment.GetEnvironmentVariable("TEST_BASE_URL");
        if (!string.IsNullOrWhiteSpace(envBaseUrl))
            config.BaseUrl = envBaseUrl;

        var envHeadless = Environment.GetEnvironmentVariable("TEST_HEADLESS");
        if (bool.TryParse(envHeadless, out var headless))
            config.Headless = headless;

        var envTimeout = Environment.GetEnvironmentVariable("TEST_TIMEOUT");
        if (int.TryParse(envTimeout, out var timeout) && timeout > 0)
            config.TimeoutSeconds = timeout;

        var envScreenshotOnPass = Environment.GetEnvironmentVariable("TEST_SCREENSHOT_ON_PASS");
        if (bool.TryParse(envScreenshotOnPass, out var captureOnPass))
            config.CaptureScreenshotOnPass = captureOnPass;

        config.UserLoginOverride = Environment.GetEnvironmentVariable("TEST_USER_LOGIN");
        config.UserPasswordOverride = Environment.GetEnvironmentVariable("TEST_USER_PASSWORD");
        if (!string.IsNullOrWhiteSpace(config.UserLoginOverride))
            config.CustomerLogin = config.UserLoginOverride;
        if (!string.IsNullOrWhiteSpace(config.UserPasswordOverride))
            config.CustomerPassword = config.UserPasswordOverride;

        var envAdminLogin = Environment.GetEnvironmentVariable("TEST_ADMIN_LOGIN");
        if (!string.IsNullOrWhiteSpace(envAdminLogin))
            config.AdminLogin = envAdminLogin;

        var envAdminPassword = Environment.GetEnvironmentVariable("TEST_ADMIN_PASSWORD");
        if (!string.IsNullOrWhiteSpace(envAdminPassword))
            config.AdminPassword = envAdminPassword;

        var envOwnerLogin = Environment.GetEnvironmentVariable("TEST_OWNER_LOGIN");
        if (!string.IsNullOrWhiteSpace(envOwnerLogin))
            config.OwnerLogin = envOwnerLogin;

        var envOwnerPassword = Environment.GetEnvironmentVariable("TEST_OWNER_PASSWORD");
        if (!string.IsNullOrWhiteSpace(envOwnerPassword))
            config.OwnerPassword = envOwnerPassword;

        var envGeminiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        if (!string.IsNullOrWhiteSpace(envGeminiKey))
            config.GeminiApiKey = envGeminiKey;

        var envDataSource = Environment.GetEnvironmentVariable("TEST_DATA_SOURCE");
        if (!string.IsNullOrWhiteSpace(envDataSource))
            config.DataSource = envDataSource;

        var envSqlConn = Environment.GetEnvironmentVariable("TEST_SQL_CONNECTION_STRING");
        if (!string.IsNullOrWhiteSpace(envSqlConn))
            config.SqlServerConnectionString = envSqlConn;

        if (!Uri.TryCreate(config.BaseUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
        {
            throw new InvalidDataException($"URL cau hinh khong hop le: '{config.BaseUrl}'.");
        }

        if (string.IsNullOrWhiteSpace(config.Browser) ||
            config.TimeoutSeconds <= 0 ||
            config.WindowWidth <= 0 ||
            config.WindowHeight <= 0)
        {
            throw new InvalidDataException("Browser, TimeoutSeconds, WindowWidth va WindowHeight phai hop le.");
        }

        if (string.Equals(config.DataSource, "SqlServer", StringComparison.OrdinalIgnoreCase) &&
            string.IsNullOrWhiteSpace(config.SqlServerConnectionString))
        {
            throw new InvalidDataException("DataSource la SqlServer nhung chua cau hinh SqlServerConnectionString.");
        }

        return config;
    }
}
