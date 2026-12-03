using NUnit.Framework;
using QuanLySanBai.Tests.Config;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests;

[SetUpFixture]
public class TestSuiteHooks
{
    [OneTimeSetUp]
    public void BeforeSuite()
    {
        TestReportCollector.Reset();
        Log.Info("SUITE START QuanLySanBai.Tests");
    }

    [OneTimeTearDown]
    public void AfterSuite()
    {
        if (TestReportCollector.Count == 0) return;

        var cfg = ConfigReader.Load();
        var artifactsRoot = Environment.GetEnvironmentVariable("TEST_ARTIFACTS")
            ?? TestContext.CurrentContext.WorkDirectory;
        var reportDir = Path.Combine(artifactsRoot, "reports");
        var htmlPath = TestReportCollector.ExportHtml(reportDir, cfg.Browser, cfg.BaseUrl);
        Log.Info($"SUITE END | HTML={htmlPath}");
    }
}
