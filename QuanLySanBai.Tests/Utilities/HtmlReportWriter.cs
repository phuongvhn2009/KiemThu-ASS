using System.Net;
using System.Text;

namespace QuanLySanBai.Tests.Utilities;

public static class HtmlReportWriter
{
    public static void Write(string path, IReadOnlyList<TestRunRecord> records, string browser, string baseUrl)
    {
        var total = records.Count;
        var passed = records.Count(r => r.Status == "PASS");
        var failed = records.Count(r => r.Status == "FAIL");
        var totalMs = records.Sum(r => r.DurationMs);

        var rows = new StringBuilder();
        foreach (var r in records)
        {
            var badge = r.Status == "PASS" ? "pass" : "fail";
            var shot = string.IsNullOrEmpty(r.ScreenshotPath) ? "-" : WebUtility.HtmlEncode(Path.GetFileName(r.ScreenshotPath));
            rows.AppendLine(
                $"<tr data-status='{r.Status}'><td>{WebUtility.HtmlEncode(r.TestName)}</td><td>{WebUtility.HtmlEncode(r.FixtureName)}</td>" +
                $"<td>{WebUtility.HtmlEncode(r.Categories)}</td><td>T{r.ThreadId:00}</td><td><span class='badge {badge}'>{r.Status}</span></td>" +
                $"<td>{r.DurationMs} ms</td><td>{WebUtility.HtmlEncode(r.Url)}</td>" +
                $"<td>{WebUtility.HtmlEncode(r.ErrorMessage)}</td><td>{shot}</td></tr>");
        }

        var html = $$"""
<!DOCTYPE html>
<html lang="vi">
<head>
<meta charset="utf-8">
<title>Bao cao kiem thu QuanLySanBai.Tests</title>
<style>
  body { font-family: 'Segoe UI', system-ui, sans-serif; margin: 24px; color: #1f2937; background: #ffffff; }
  h1 { margin: 0 0 8px; font-size: 22px; color: #0f2233; }
  .summary { display: flex; gap: 16px; margin: 16px 0; flex-wrap: wrap; }
  .card { border: 1px solid #d1d5db; border-radius: 8px; padding: 10px 16px; background: #f9fafb; }
  .filters button { margin-right: 8px; padding: 6px 12px; cursor: pointer; border: 1px solid #d1d5db; border-radius: 6px; background: #fff; }
  table { width: 100%; border-collapse: collapse; margin-top: 12px; font-size: 13px; }
  th, td { border: 1px solid #e5e7eb; padding: 8px; text-align: left; vertical-align: top; }
  th { background: #f3f4f6; }
  .badge { padding: 2px 8px; border-radius: 12px; font-weight: 600; font-size: 12px; }
  .pass { background: #dcfce7; color: #166534; }
  .fail { background: #fee2e2; color: #991b1b; }
</style>
</head>
<body>
  <h1>Báo cáo kiểm thử tự động — QuanLySanBai.Tests</h1>
  <p>Browser: <b>{{WebUtility.HtmlEncode(browser)}}</b> | BaseUrl: <b>{{WebUtility.HtmlEncode(baseUrl)}}</b> | Xuất lúc: {{DateTime.Now:yyyy-MM-dd HH:mm:ss}}</p>
  <div class="summary">
    <div class="card">Tổng số ca: <b>{{total}}</b></div>
    <div class="card">PASS: <b style="color:#166534">{{passed}}</b></div>
    <div class="card">FAIL: <b style="color:#991b1b">{{failed}}</b></div>
    <div class="card">Tổng thời gian tích lũy: <b>{{totalMs}} ms</b></div>
  </div>
  <div class="filters">
    <button onclick="loc('ALL')">Tất cả</button>
    <button onclick="loc('PASS')">Chỉ PASS</button>
    <button onclick="loc('FAIL')">Chỉ FAIL</button>
  </div>
  <table>
    <thead><tr><th>Ca test</th><th>Fixture</th><th>Category</th><th>Thread</th><th>Trạng thái</th><th>Thời gian</th><th>URL</th><th>Lỗi</th><th>Ảnh lỗi</th></tr></thead>
    <tbody>{{rows}}</tbody>
  </table>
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
