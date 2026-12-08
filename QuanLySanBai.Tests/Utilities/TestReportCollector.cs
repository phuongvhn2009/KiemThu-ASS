using System.Collections.Concurrent;

namespace QuanLySanBai.Tests.Utilities;

public record TestRunRecord(
    string TestCode,
    string Module,
    string TestName,
    string FixtureName,
    string Categories,
    string Precondition,
    string Steps,
    string ExpectedResult,
    string Scenario,
    string Url,
    string Status,
    long DurationMs,
    int ThreadId,
    string ErrorMessage,
    string ScreenshotPath,
    DateTime FinishedAt);

public record ReportExportResult(string HtmlPath, string PdfPath, string ExcelPath);

public static class TestReportCollector
{
    private static readonly ConcurrentBag<TestRunRecord> Records = new();
    private static readonly object ExportLock = new();
    private static DateTime _startedAt = DateTime.Now;

    public static int Count => Records.Count;

    public static void Reset()
    {
        Records.Clear();
        _startedAt = DateTime.Now;
    }

    public static void Record(TestRunRecord record) => Records.Add(record);

    public static ReportExportResult ExportAll(string reportDir, string browser, string baseUrl)
    {
        lock (ExportLock)
        {
            Directory.CreateDirectory(reportDir);
            var ordered = Records
                .OrderBy(r => r.FinishedAt)
                .ThenBy(r => r.FixtureName, StringComparer.Ordinal)
                .ThenBy(r => r.TestName, StringComparer.Ordinal)
                .ToArray();

            var htmlPath = Path.Combine(reportDir, "TestReport.html");
            var pdfPath = Path.Combine(reportDir, "TestReport.pdf");
            var excelPath = Path.Combine(reportDir, "TestReport.xlsx");

            HtmlReportWriter.Write(htmlPath, ordered, browser, baseUrl, _startedAt);
            PdfReportWriter.Write(pdfPath, ordered, browser, baseUrl, _startedAt);
            ExcelReportWriter.Write(excelPath, ordered, browser, baseUrl, _startedAt);

            return new ReportExportResult(htmlPath, pdfPath, excelPath);
        }
    }
}
