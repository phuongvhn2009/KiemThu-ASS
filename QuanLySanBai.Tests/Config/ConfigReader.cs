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

        config.UserLoginOverride = Environment.GetEnvironmentVariable("TEST_USER_LOGIN");
        config.UserPasswordOverride = Environment.GetEnvironmentVariable("TEST_USER_PASSWORD");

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

        return config;
    }
}
