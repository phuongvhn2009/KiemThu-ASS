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
        var reportDir = Path.GetDirectoryName(Path.GetFullPath(path)) ?? Directory.GetCurrentDirectory();
        var total = records.Count;
        var passed = records.Count(r => r.Status == "PASS");
        var failed = records.Count(r => r.Status == "FAIL");
        var other = total - passed - failed;
        var passRate = total == 0 ? 0.0 : passed * 100.0 / total;
        var totalSec = records.Sum(r => r.DurationMs) / 1000.0;
        var suiteStatusClass = failed == 0 && total > 0 ? "suite-pass" : "suite-fail";
        var suiteStatusText = failed == 0 && total > 0 ? "ALL TESTS PASSED" : $"{failed} FAILED";

        var groups = records
            .GroupBy(r => r.FixtureName)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .ToList();

        var sections = new StringBuilder();
        foreach (var g in groups)
        {
            var gPass = g.Count(r => r.Status == "PASS");
            var gFail = g.Count(r => r.Status == "FAIL");
            var gTotal = g.Count();
            var gSec = (g.Sum(r => r.DurationMs) / 1000.0).ToString("F2");
            var gBadgeClass = gFail == 0 ? "pass" : "fail";

            var rows = new StringBuilder();
            foreach (var r in g)
            {
                var statusLabel = r.Status == "PASS" ? "Passed" : (r.Status == "FAIL" ? "Failed" : r.Status);
                var badge = r.Status == "PASS" ? "pass" : (r.Status == "FAIL" ? "fail" : "other");
                var expected = string.IsNullOrWhiteSpace(r.ExpectedResult)
                    ? (string.IsNullOrWhiteSpace(r.Scenario) ? "-" : r.Scenario)
                    : r.ExpectedResult;
                var sec = (r.DurationMs / 1000.0).ToString("F3");
                var moduleName = string.IsNullOrWhiteSpace(r.Module) ? g.Key : r.Module;

                var shotHtml = "-";
                if (!string.IsNullOrWhiteSpace(r.ScreenshotPath))
                {
                    var relShot = ToRelativeWebPath(reportDir, r.ScreenshotPath);
                    var fileName = WebUtility.HtmlEncode(Path.GetFileName(r.ScreenshotPath));
                    var encodedRel = WebUtility.HtmlEncode(relShot);
                    shotHtml = $"<button type='button' class='shot-btn' onclick=\"openShot('{encodedRel}','{WebUtility.HtmlEncode(r.TestCode)} — {WebUtility.HtmlEncode(r.TestName)}')\">Xem ảnh</button><div class='shot-name'>{fileName}</div>";
                }

                var pre = string.IsNullOrWhiteSpace(r.Precondition) ? "-" : WebUtility.HtmlEncode(r.Precondition);
                var steps = string.IsNullOrWhiteSpace(r.Steps) ? "-" : WebUtility.HtmlEncode(r.Steps);
                var errHtml = string.IsNullOrWhiteSpace(r.ErrorMessage)
                    ? ""
                    : $"<div class='err-box'>{WebUtility.HtmlEncode(r.ErrorMessage)}</div>";

                rows.AppendLine(
                    $"<tr data-status='{WebUtility.HtmlEncode(r.Status)}' data-search='{WebUtility.HtmlEncode((r.TestCode + " " + r.TestName + " " + moduleName + " " + expected + " " + r.ErrorMessage).ToLowerInvariant())}'>" +
                    $"<td><div class='tc-title'><span class='code-pill'>{WebUtility.HtmlEncode(r.TestCode)}</span><b>{WebUtility.HtmlEncode(r.TestName)}</b></div><div class='tc-meta'>Phân hệ: {WebUtility.HtmlEncode(moduleName)} · Thread #{r.ThreadId}</div></td>" +
                    $"<td><div>{WebUtility.HtmlEncode(expected)}</div>" +
                    $"<details class='steps-box'><summary>Điều kiện &amp; Các bước thực hiện</summary><div><b>Điều kiện trước:</b> {pre}</div><div><b>Các bước:</b> {steps}</div></details>" +
                    $"{errHtml}</td>" +
                    $"<td class='center'><span class='badge {badge}'>{statusLabel}</span></td>" +
                    $"<td class='num'>{sec}s</td>" +
                    $"<td class='shot-col'>{shotHtml}</td>" +
                    $"</tr>");
            }

            sections.AppendLine($$"""
              <section class="group" data-group>
                <div class="group-header" onclick="toggleGroup(this)">
                  <div class="group-title">
                    <span class="chev">▾</span>
                    <span>{{WebUtility.HtmlEncode(g.Key)}}</span>
                  </div>
                  <div class="group-stats">
                    <span class="badge {{gBadgeClass}}">{{gPass}}/{{gTotal}} Passed</span>
                    <span class="group-time">{{gSec}}s</span>
                  </div>
                </div>
                <div class="group-body">
                  <table>
                    <thead>
                      <tr>
                        <th style="width:28%">Mã &amp; Tên ca kiểm thử</th>
                        <th style="width:44%">Kết quả mong đợi / Các bước / Lỗi</th>
                        <th style="width:10%" class="center">Trạng thái</th>
                        <th style="width:8%" class="num">Thời gian</th>
                        <th style="width:10%">Ảnh (.png)</th>
                      </tr>
                    </thead>
                    <tbody>{{rows}}</tbody>
                  </table>
                </div>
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
  :root { --navy:#0f2942; --teal:#0d5c63; --bg:#f1f5f9; --card:#ffffff; --border:#e2e8f0; --text:#0f172a; --muted:#64748b; }
  * { box-sizing: border-box; }
  body { font-family: 'Segoe UI', system-ui, -apple-system, sans-serif; margin: 0; color: var(--text); background: var(--bg); }
  .topbar { background: linear-gradient(135deg, var(--navy), var(--teal)); color: #fff; padding: 24px 32px; }
  .topbar-inner { max-width: 1360px; margin: 0 auto; display: flex; flex-wrap: wrap; justify-content: space-between; align-items: center; gap: 16px; }
  .topbar h1 { margin: 0 0 6px; font-size: 24px; letter-spacing: -0.3px; }
  .topbar .meta { font-size: 13px; color: #cbd5e1; line-height: 1.5; }
  .suite-pill { padding: 8px 16px; border-radius: 999px; font-weight: 700; font-size: 13px; letter-spacing: 0.4px; }
  .suite-pass { background: #16a34a; color: #fff; }
  .suite-fail { background: #dc2626; color: #fff; }
  .container { max-width: 1360px; margin: 22px auto 48px; padding: 0 24px; }
  .summary { display: grid; grid-template-columns: repeat(auto-fit, minmax(170px, 1fr)); gap: 14px; margin-bottom: 16px; }
  .card { background: var(--card); border: 1px solid var(--border); border-radius: 10px; padding: 14px 18px; box-shadow: 0 1px 2px rgba(15,23,42,.04); }
  .card .label { font-size: 12px; color: var(--muted); font-weight: 600; text-transform: uppercase; letter-spacing: 0.3px; }
  .card .val { font-size: 24px; font-weight: 700; margin-top: 4px; }
  .card .val.pass { color: #15803d; }
  .card .val.fail { color: #b91c1c; }
  .progress-wrap { background: var(--card); border: 1px solid var(--border); border-radius: 10px; padding: 12px 18px; margin-bottom: 18px; }
  .progress-label { display: flex; justify-content: space-between; font-size: 13px; font-weight: 600; margin-bottom: 8px; }
  .progress-bar { height: 10px; border-radius: 999px; background: #fee2e2; overflow: hidden; }
  .progress-fill { height: 100%; background: linear-gradient(90deg, #16a34a, #22c55e); width: {{passRate.ToString("F1", System.Globalization.CultureInfo.InvariantCulture)}}%; }
  .toolbar { display: flex; flex-wrap: wrap; gap: 10px; align-items: center; justify-content: space-between; margin-bottom: 18px; }
  .filters { display: flex; flex-wrap: wrap; gap: 8px; }
  .filters button { padding: 7px 14px; cursor: pointer; border: 1px solid #cbd5e1; border-radius: 8px; background: #fff; font-size: 13px; font-weight: 600; color: #334155; transition: all .15s; }
  .filters button.active, .filters button:hover { background: var(--navy); color: #fff; border-color: var(--navy); }
  .search-wrap { display: flex; gap: 8px; align-items: center; }
  .search-input { padding: 8px 12px; width: 290px; border: 1px solid #cbd5e1; border-radius: 8px; font-size: 13px; background: #fff; }
  .group { background: var(--card); border: 1px solid var(--border); border-radius: 10px; margin-bottom: 16px; overflow: hidden; box-shadow: 0 1px 2px rgba(15,23,42,.04); }
  .group-header { background: #f8fafc; padding: 12px 16px; font-weight: 700; font-size: 14px; display: flex; justify-content: space-between; align-items: center; cursor: pointer; border-bottom: 1px solid var(--border); user-select: none; }
  .group-header:hover { background: #f1f5f9; }
  .group-title { display: flex; align-items: center; gap: 8px; }
  .group-stats { display: flex; align-items: center; gap: 10px; }
  .group-time { font-size: 12px; color: var(--muted); font-weight: 600; }
  .group.collapsed .group-body { display: none; }
  .group.collapsed .chev { transform: rotate(-90deg); display: inline-block; }
  table { width: 100%; border-collapse: collapse; font-size: 13px; }
  th, td { border-top: 1px solid var(--border); padding: 11px 14px; text-align: left; vertical-align: top; }
  th { background: #fcfcfd; font-weight: 600; color: #475569; font-size: 12px; text-transform: uppercase; border-top: none; }
  tbody tr:hover { background: #f8fafc; }
  .center { text-align: center; }
  .num { text-align: right; white-space: nowrap; font-family: Consolas, monospace; font-size: 12.5px; }
  .tc-title { line-height: 1.4; }
  .tc-meta { font-size: 12px; color: var(--muted); margin-top: 4px; }
  .code-pill { background: #e0f2fe; color: #0369a1; padding: 2px 7px; border-radius: 5px; font-family: Consolas, monospace; font-size: 11.5px; font-weight: 700; margin-right: 6px; display: inline-block; }
  .badge { padding: 3px 10px; border-radius: 999px; font-weight: 700; font-size: 12px; display: inline-block; }
  .badge.pass { background: #dcfce7; color: #166534; }
  .badge.fail { background: #fee2e2; color: #991b1b; }
  .badge.other { background: #fef3c7; color: #92400e; }
  .steps-box { margin-top: 6px; font-size: 12px; color: #475569; }
  .steps-box summary { cursor: pointer; color: #0369a1; font-weight: 600; }
  .steps-box div { margin-top: 4px; padding-left: 8px; border-left: 2px solid #cbd5e1; }
  .err-box { margin-top: 8px; padding: 8px 10px; background: #fef2f2; border: 1px solid #fecaca; border-radius: 6px; color: #991b1b; font-family: Consolas, monospace; font-size: 12px; white-space: pre-wrap; }
  .shot-btn { padding: 4px 10px; border: 1px solid #bae6fd; background: #f0f9ff; color: #0369a1; border-radius: 6px; cursor: pointer; font-size: 12px; font-weight: 600; }
  .shot-btn:hover { background: #0369a1; color: #fff; }
  .shot-name { font-size: 11px; color: var(--muted); font-family: Consolas, monospace; margin-top: 4px; word-break: break-all; }
  .modal { display: none; position: fixed; inset: 0; background: rgba(15,23,42,.78); z-index: 999; align-items: center; justify-content: center; padding: 24px; }
  .modal.open { display: flex; }
  .modal-card { background: #fff; border-radius: 12px; max-width: 1100px; max-height: 92vh; overflow: auto; padding: 16px; box-shadow: 0 20px 50px rgba(0,0,0,.35); }
  .modal-head { display: flex; justify-content: space-between; align-items: center; gap: 12px; margin-bottom: 12px; font-weight: 700; }
  .modal-close { border: none; background: #e2e8f0; border-radius: 6px; padding: 6px 12px; cursor: pointer; font-weight: 700; }
  .modal-card img { max-width: 100%; border-radius: 8px; border: 1px solid var(--border); display: block; }
</style>
</head>
<body>
  <header class="topbar">
    <div class="topbar-inner">
      <div>
        <h1>Báo cáo Kiểm thử Tự động — QuanLySanBai.Tests</h1>
        <div class="meta">
          SUT: <b>{{WebUtility.HtmlEncode(baseUrl)}}</b> · Trình duyệt: <b>{{WebUtility.HtmlEncode(browser)}}</b><br>
          Bắt đầu: {{startedAt:dd/MM/yyyy HH:mm:ss}} · Xuất báo cáo: {{DateTime.Now:dd/MM/yyyy HH:mm:ss}}
        </div>
      </div>
      <div class="suite-pill {{suiteStatusClass}}">{{suiteStatusText}}</div>
    </div>
  </header>

  <main class="container">
    <div class="summary">
      <div class="card"><div class="label">Test Suites</div><div class="val">{{groups.Count}}</div></div>
      <div class="card"><div class="label">Tổng Test Cases</div><div class="val">{{total}}</div></div>
      <div class="card"><div class="label">Passed</div><div class="val pass">{{passed}}</div></div>
      <div class="card"><div class="label">Failed</div><div class="val fail">{{failed}}</div></div>
      <div class="card"><div class="label">Tỷ lệ Đạt</div><div class="val pass">{{passRate:F1}}%</div></div>
      <div class="card"><div class="label">Tổng thời gian ca</div><div class="val">{{totalSec:F1}}s</div></div>
    </div>

    <div class="progress-wrap">
      <div class="progress-label">
        <span>Tiến độ &amp; Chất lượng lượt chạy</span>
        <span>{{passed}} Passed / {{failed}} Failed / {{other}} Other ({{passRate:F1}}%)</span>
      </div>
      <div class="progress-bar"><div class="progress-fill"></div></div>
    </div>

    <div class="toolbar">
      <div class="filters">
        <button class="active" onclick="setStatus('ALL', this)">Tất cả ({{total}})</button>
        <button onclick="setStatus('PASS', this)">Passed ({{passed}})</button>
        <button onclick="setStatus('FAIL', this)">Failed ({{failed}})</button>
        <button onclick="toggleAllGroups()">Thu gọn / Mở rộng tất cả</button>
      </div>
      <div class="search-wrap">
        <input id="searchBox" class="search-input" type="search" placeholder="Tìm mã TC, tên ca, phân hệ, lỗi..." oninput="applyFilters()">
      </div>
    </div>

    {{sections}}
  </main>

  <div id="shotModal" class="modal" onclick="if(event.target===this)closeShot()">
    <div class="modal-card">
      <div class="modal-head">
        <span id="shotTitle">Ảnh chụp minh chứng</span>
        <button class="modal-close" onclick="closeShot()">Đóng (ESC)</button>
      </div>
      <img id="shotImg" src="" alt="Screenshot">
    </div>
  </div>

  <script>
    let currentStatus = 'ALL';
    let allCollapsed = false;

    function setStatus(s, btn) {
      currentStatus = s;
      document.querySelectorAll('.filters button').forEach(b => b.classList.remove('active'));
      if (btn) btn.classList.add('active');
      applyFilters();
    }

    function applyFilters() {
      const q = (document.getElementById('searchBox').value || '').trim().toLowerCase();
      document.querySelectorAll('[data-group]').forEach(sec => {
        let visibleCount = 0;
        sec.querySelectorAll('tbody tr').forEach(tr => {
          const okStatus = (currentStatus === 'ALL' || tr.dataset.status === currentStatus);
          const okSearch = (!q || (tr.dataset.search || '').includes(q));
          const show = okStatus && okSearch;
          tr.style.display = show ? '' : 'none';
          if (show) visibleCount++;
        });
        sec.style.display = visibleCount > 0 ? '' : 'none';
      });
    }

    function toggleGroup(header) {
      header.closest('[data-group]').classList.toggle('collapsed');
    }

    function toggleAllGroups() {
      allCollapsed = !allCollapsed;
      document.querySelectorAll('[data-group]').forEach(sec => {
        sec.classList.toggle('collapsed', allCollapsed);
      });
    }

    function openShot(src, title) {
      document.getElementById('shotImg').src = src;
      document.getElementById('shotTitle').textContent = title;
      document.getElementById('shotModal').classList.add('open');
    }

    function closeShot() {
      document.getElementById('shotModal').classList.remove('open');
    }

    document.addEventListener('keydown', e => { if (e.key === 'Escape') closeShot(); });
  </script>
</body>
</html>
""";
        File.WriteAllText(path, html, Encoding.UTF8);
    }

    private static string ToRelativeWebPath(string reportDir, string targetPath)
    {
        try
        {
            return Path.GetRelativePath(reportDir, Path.GetFullPath(targetPath)).Replace('\\', '/');
        }
        catch
        {
            return targetPath.Replace('\\', '/');
        }
    }
}
