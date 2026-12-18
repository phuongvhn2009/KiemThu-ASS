using System.Diagnostics;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using QuanLySanBai.Tests.Config;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Core;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestConfig Config = null!;
    protected CourtsPage CourtsPage = null!;
    protected LoginPage LoginPage = null!;
    private Stopwatch _stopwatch = null!;

    [SetUp]
    public void SetUp()
    {
        _stopwatch = Stopwatch.StartNew();
        Config = ConfigReader.Load();
        Log.Info($"START {TestContext.CurrentContext.Test.Name} | Browser={Config.Browser} | BaseUrl={Config.BaseUrl}");

        DriverFactory.BeginTestOnCurrentThread();
        Driver = DriverFactory.Create(Config);
        CourtsPage = new CourtsPage(Driver, Config.TimeoutSeconds);
        LoginPage = new LoginPage(Driver, Config.TimeoutSeconds);
    }

    [TearDown]
    public void TearDown()
    {
        _stopwatch?.Stop();
        var durationMs = _stopwatch?.ElapsedMilliseconds ?? 0;
        var test = TestContext.CurrentContext.Test;
        var currentUrl = Config?.BaseUrl ?? "";

        try
        {
            if (Driver is not null && !string.IsNullOrWhiteSpace(Driver.Url))
                currentUrl = Driver.Url;
        }
        catch { }

        try
        {
            var result = TestContext.CurrentContext.Result;
            var outcome = result.Outcome.Status;
            var status = outcome switch
            {
                TestStatus.Passed => "PASS",
                TestStatus.Failed => "FAIL",
                TestStatus.Skipped => "SKIP",
                _ => outcome.ToString().ToUpperInvariant()
            };
            var compactError = CompactSingleLine(result.Message);
            var screenshotPath = "";
            var artifactsRoot = ScreenshotHelper.GetArtifactsRoot();

            if (outcome == TestStatus.Failed)
            {
                try
                {
                    var dir = Path.Combine(artifactsRoot, "failed-screenshots");
                    screenshotPath = ScreenshotHelper.Capture(Driver, dir) ?? "";
                }
                catch (Exception ex)
                {
                    Log.Error($"Khong chup duoc anh loi cho {test.Name}: {ex.Message}");
                }

                Log.Error($"FAIL {test.Name} ({durationMs}ms) | URL={currentUrl} | Error={compactError} | Screenshot={screenshotPath}");
            }
            else if (outcome == TestStatus.Passed)
            {
                if (Config?.CaptureScreenshotOnPass ?? true)
                {
                    try
                    {
                        var dir = Path.Combine(artifactsRoot, "passed-screenshots");
                        screenshotPath = ScreenshotHelper.Capture(Driver, dir) ?? "";
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Khong chup duoc anh PASS cho {test.Name}: {ex.Message}");
                    }
                }

                Log.Info($"PASS {test.Name} ({durationMs}ms) | URL={currentUrl} | Screenshot={screenshotPath}");
            }
            else
            {
                Log.Info($"{status} {test.Name} ({durationMs}ms) | URL={currentUrl}");
            }

            var categories = string.Join(", ",
                GetType().GetCustomAttributes(typeof(CategoryAttribute), inherit: true)
                    .OfType<CategoryAttribute>()
                    .Select(c => c.Name)
                    .Concat(test.Properties["Category"].OfType<string>())
                    .Distinct(StringComparer.OrdinalIgnoreCase));
            var scenario = test.Properties["Description"].OfType<string>().FirstOrDefault() ?? "";
            var methodInfo = string.IsNullOrWhiteSpace(test.MethodName)
                ? null
                : GetType().GetMethod(test.MethodName);
            var meta = TestCaseCatalog.Resolve(methodInfo, test.Name, GetType().Name, categories, scenario);

            TestReportCollector.Record(new TestRunRecord(
                TestCode: meta.Code,
                Module: meta.Module,
                TestName: test.Name,
                FixtureName: GetType().Name,
                Categories: categories,
                Precondition: meta.Precondition,
                Steps: meta.Steps,
                ExpectedResult: meta.ExpectedResult,
                Scenario: scenario,
                Url: currentUrl,
                Status: status,
                DurationMs: durationMs,
                ThreadId: Environment.CurrentManagedThreadId,
                ErrorMessage: compactError,
                ScreenshotPath: screenshotPath,
                FinishedAt: DateTime.UtcNow));
        }
        finally
        {
            try { Driver?.Quit(); }
            finally { Driver?.Dispose(); }
        }
    }

    private static string CompactSingleLine(string? value)
        => string.IsNullOrWhiteSpace(value)
            ? ""
            : string.Join(" ", value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}
