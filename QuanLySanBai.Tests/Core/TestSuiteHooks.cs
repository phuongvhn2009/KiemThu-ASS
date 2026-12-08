using NUnit.Framework;
using QuanLySanBai.Tests.Config;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests;

[SetUpFixture]
public class TestSuiteHooks
{
    private static string GetReportDir()
    {
        var artifactsRoot = Environment.GetEnvironmentVariable("TEST_ARTIFACTS")
            ?? TestContext.CurrentContext.WorkDirectory;
        return Path.Combine(artifactsRoot, "reports");
    }

    [OneTimeSetUp]
    public void BeforeSuite()
    {
        TestReportCollector.Reset();
        Log.InitFile(GetReportDir());
        Log.Info("SUITE START QuanLySanBai.Tests");
    }

    [OneTimeTearDown]
    public void AfterSuite()
    {
        if (TestReportCollector.Count == 0) return;

        var cfg = ConfigReader.Load();
        var exported = TestReportCollector.ExportAll(GetReportDir(), cfg.Browser, cfg.BaseUrl);
        Log.Info($"SUITE END | HTML={exported.HtmlPath} | PDF={exported.PdfPath} | XLSX={exported.ExcelPath} | LOG={Log.LogFilePath}");
    }
}
