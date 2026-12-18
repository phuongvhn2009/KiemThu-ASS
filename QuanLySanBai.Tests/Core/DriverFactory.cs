using System.Collections.Concurrent;
using System.Drawing;
using System.Runtime.InteropServices;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using QuanLySanBai.Tests.Config;

namespace QuanLySanBai.Tests.Core;

public static class DriverFactory
{
    private const int ColumnCount = 3;
    private static readonly ConcurrentDictionary<int, int> ThreadSlots = new();
    private static readonly ThreadLocal<int> PerTestWindowIndex = new(() => 0);
    private static int _nextSlot = -1;

    /// <summary>
    /// Đặt lại bộ đếm cửa sổ phụ cho mỗi ca test trên luồng hiện tại.
    /// </summary>
    public static void BeginTestOnCurrentThread() => PerTestWindowIndex.Value = 0;

    public static IWebDriver Create(TestConfig config)
    {
        var slot = GetSlotForCurrentCall();
        var visibleDesktop = !config.Headless;

        IWebDriver driver = config.Browser.Trim().ToLowerInvariant() switch
        {
            "chrome" => new ChromeDriver(BuildChromeOptions(config, visibleDesktop)),
            "firefox" => new FirefoxDriver(BuildFirefoxOptions(config)),
            "edge" => new EdgeDriver(BuildEdgeOptions(config, visibleDesktop)),
            _ => throw new ArgumentException(
                $"Trinh duyet khong duoc ho tro: '{config.Browser}'. Chi ho tro: Chrome, Firefox, Edge.")
        };

        if (visibleDesktop)
            ArrangeWindowInColumn(driver, slot);

        return driver;
    }

    private static int GetSlotForCurrentCall()
    {
        var baseSlot = ThreadSlots.GetOrAdd(
            Environment.CurrentManagedThreadId,
            _ => Interlocked.Increment(ref _nextSlot) % ColumnCount);
        var offset = PerTestWindowIndex.Value;
        PerTestWindowIndex.Value = offset + 1;
        return (baseSlot + offset) % ColumnCount;
    }

    private static void ArrangeWindowInColumn(IWebDriver driver, int slot)
    {
        try
        {
            var (left, top, width, height) = GetWorkingArea();
            // Giữ kích thước chuẩn desktop (>= 1000x700) để không gãy navbar và không bị che nút khi click,
            // đồng thời xếp bậc thang ngang (trái -> giữa -> phải) để quan sát rõ 3 luồng song song.
            var winWidth = Math.Min(width, Math.Max(1000, width * 2 / 3));
            var winHeight = height;
            var slackX = Math.Max(0, width - winWidth);

            var posX = slot switch
            {
                0 => left,
                1 => left + slackX / 2,
                _ => left + slackX
            };

            driver.Manage().Window.Size = new Size(winWidth, winHeight);
            driver.Manage().Window.Position = new Point(posX, top);
        }
        catch
        {
            // Giữ kích thước mặc định nếu môi trường không cho phép đổi vị trí cửa sổ
        }
    }

    private static (int Left, int Top, int Width, int Height) GetWorkingArea()
    {
        if (OperatingSystem.IsWindows() && SystemParametersInfo(0x0030, 0, out var rect, 0))
        {
            var w = rect.Right - rect.Left;
            var h = rect.Bottom - rect.Top;
            if (w >= 900 && h >= 500)
                return (rect.Left, rect.Top, w, h);
        }
        return (0, 0, 1536, 816);
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SystemParametersInfo(int uiAction, int uiParam, out NativeRect pvParam, int fWinIni);

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    private static ChromeOptions BuildChromeOptions(TestConfig config, bool visibleDesktop)
    {
        var options = new ChromeOptions();
        if (config.Headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument($"--window-size={config.WindowWidth},{config.WindowHeight}");
        }
        else if (visibleDesktop)
        {
            options.AddArgument("--window-size=1024,760");
        }

        options.AddArguments(
            "--no-sandbox",
            "--disable-dev-shm-usage",
            "--incognito",
            "--disable-features=PasswordLeakDetection");
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);
        return options;
    }

    private static FirefoxOptions BuildFirefoxOptions(TestConfig config)
    {
        var options = new FirefoxOptions();
        if (config.Headless)
        {
            options.AddArgument("--headless");
            options.AddArguments(
                $"--width={config.WindowWidth}",
                $"--height={config.WindowHeight}");
        }
        return options;
    }

    private static EdgeOptions BuildEdgeOptions(TestConfig config, bool visibleDesktop)
    {
        var options = new EdgeOptions();
        if (config.Headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument($"--window-size={config.WindowWidth},{config.WindowHeight}");
        }
        else if (visibleDesktop)
        {
            options.AddArgument("--window-size=1024,760");
        }

        options.AddArguments(
            "--no-sandbox",
            "--disable-dev-shm-usage",
            "--inprivate");
        return options;
    }
}
