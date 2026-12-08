using System.Net;
using System.Text;

namespace QuanLySanBai.Tests.Utilities;

public static class HtmlReportWriter
{
    public static void Write(
        string path,
        IReadOnlyList<TestRunRecord> records,
        string browser,
        string baseUrl,
        DateTime startedAt)
    {
        var total = records.Count;
        var passed = records.Count(r => r.Status == "PASS");
        var failed = records.Count(r => r.Status == "FAIL");
        var other = total - passed - failed;
        var totalSec = records.Sum(r => r.DurationMs) / 1000.0;

        var groups = records
            .GroupBy(r => r.FixtureName)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .ToList();

        var sections = new StringBuilder();
        foreach (var g in groups)
        {
            var rows = new StringBuilder();
            foreach (var r in g)
            {
                var statusLabel = r.Status == "PASS" ? "Passed" : (r.Status == "FAIL" ? "Failed" : r.Status);
                var badge = r.Status == "PASS" ? "pass" : (r.Status == "FAIL" ? "fail" : "other");
                var expected = string.IsNullOrWhiteSpace(r.ExpectedResult)
                    ? (string.IsNullOrWhiteSpace(r.Scenario) ? "-" : r.Scenario)
                    : r.ExpectedResult;
                var sec = (r.DurationMs / 1000.0).ToString("F3");
                var shot = string.IsNullOrEmpty(r.ScreenshotPath) ? "-" : WebUtility.HtmlEncode(Path.GetFileName(r.ScreenshotPath));
                rows.AppendLine(
                    $"<tr data-status='{r.Status}'>" +
                    $"<td class='mono'><span class='code-pill'>{WebUtility.HtmlEncode(r.TestCode)}</span> {WebUtility.HtmlEncode(r.TestName)}</td>" +
                    $"<td>{WebUtility.HtmlEncode(expected)}</td>" +
                    $"<td><span class='badge {badge}'>{statusLabel}</span></td>" +
                    $"<td class='num'>{sec}</td>" +
                    $"<td class='err'>{WebUtility.HtmlEncode(r.ErrorMessage)}</td>" +
                    $"<td class='mono'>{shot}</td>" +
                    $"</tr>");
            }

            sections.AppendLine($$"""
              <section class="group">
                <div class="group-header">QuanLySanBai.Tests.Tests.{{WebUtility.HtmlEncode(g.Key)}}</div>
                <table>
                  <thead>
                    <tr>
                      <th>Ca kiểm thử</th>
                      <th>Mô tả / Kết quả mong đợi</th>
                      <th>Trạng thái (NUnit)</th>
                      <th>Giây</th>
                      <th>Lỗi NUnit</th>
                      <th>Ảnh chụp (.png)</th>
                    </tr>
                  </thead>
                  <tbody>{{rows}}</tbody>
                </table>
              </section>
            """);
        }

        var html = $$"""
<!DOCTYPE html>
<html lang="vi">
<head>
<meta charset="utf-8">
<title>Test Report — QuanLySanBai.Tests</title>
<style>
  body { font-family: 'Segoe UI', system-ui, sans-serif; margin: 28px auto; max-width: 1280px; padding: 0 20px; color: #1f2937; background: #f8fafc; }
  h1 { margin: 0 0 4px; font-size: 26px; color: #0f2233; }
  .subtitle { color: #64748b; font-size: 13px; margin-bottom: 18px; }
  .summary { display: grid; grid-template-columns: repeat(auto-fit, minmax(150px, 1fr)); gap: 12px; margin: 16px 0 20px; }
  .card { border: 1px solid #e2e8f0; border-radius: 8px; padding: 12px 16px; background: #ffffff; }
  .card .label { font-size: 12px; color: #64748b; margin-bottom: 4px; }
  .card .val { font-size: 20px; font-weight: 700; color: #0f172a; }
  .card .val.pass { color: #166534; }
  .card .val.fail { color: #b91c1c; }
  .filters { margin-bottom: 16px; }
  .filters button { margin-right: 8px; padding: 6px 14px; cursor: pointer; border: 1px solid #cbd5e1; border-radius: 6px; background: #fff; font-size: 13px; }
  .filters button:hover { background: #f1f5f9; }
  .group { background: #fff; border: 1px solid #e2e8f0; border-radius: 8px; margin-bottom: 20px; overflow: hidden; }
  .group-header { background: #e2e8f0; padding: 10px 14px; font-weight: 700; font-size: 14px; color: #0f172a; }
  table { width: 100%; border-collapse: collapse; font-size: 13px; }
  th, td { border-top: 1px solid #e2e8f0; padding: 10px 12px; text-align: left; vertical-align: top; }
  th { background: #f8fafc; font-weight: 600; color: #334155; }
  .mono { font-family: Consolas, monospace; font-size: 12.5px; }
  .num { text-align: right; white-space: nowrap; }
  .err { color: #991b1b; font-family: Consolas, monospace; font-size: 12px; white-space: pre-wrap; }
  .code-pill { background: #e0f2fe; color: #0369a1; padding: 1px 6px; border-radius: 4px; font-size: 11px; font-weight: 600; margin-right: 4px; }
  .badge { padding: 2px 8px; border-radius: 12px; font-weight: 600; font-size: 12px; display: inline-block; }
  .badge.pass { background: #dcfce7; color: #166534; }
  .badge.fail { background: #fee2e2; color: #991b1b; }
  .badge.other { background: #f1f5f9; color: #475569; }
</style>
</head>
<body>
  <h1>Test Report</h1>
  <div class="subtitle">
    QuanLySanBai.Tests | BaseUrl: <b>{{WebUtility.HtmlEncode(baseUrl)}}</b><br>
    Bắt đầu: {{startedAt:yyyy-MM-dd HH:mm:ss}} | Xuất lúc: {{DateTime.Now:yyyy-MM-dd HH:mm:ss}} | Trình duyệt: <b>{{WebUtility.HtmlEncode(browser)}}</b>
  </div>
  <div class="summary">
    <div class="card"><div class="label">Test Classes</div><div class="val">{{groups.Count}}</div></div>
    <div class="card"><div class="label">Test Cases</div><div class="val">{{total}}</div></div>
    <div class="card"><div class="label">Passed</div><div class="val pass">{{passed}}</div></div>
    <div class="card"><div class="label">Failed</div><div class="val fail">{{failed}}</div></div>
    <div class="card"><div class="label">Other</div><div class="val">{{other}}</div></div>
    <div class="card"><div class="label">Tổng thời gian ca (s)</div><div class="val">{{totalSec:F1}}</div></div>
  </div>
  <div class="filters">
    <button onclick="loc('ALL')">Tất cả</button>
    <button onclick="loc('PASS')">Chỉ Passed</button>
    <button onclick="loc('FAIL')">Chỉ Failed</button>
  </div>
  {{sections}}
  <script>
    function loc(s) {
      document.querySelectorAll('tbody tr').forEach(tr => {
        tr.style.display = (s === 'ALL' || tr.dataset.status === s) ? '' : 'none';
      });
    }
  </script>
</body>
</html>
""";
        File.WriteAllText(path, html, Encoding.UTF8);
    }
}
