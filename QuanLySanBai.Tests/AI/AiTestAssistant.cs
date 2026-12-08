using System.Text;
using System.Text.RegularExpressions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using QuanLySanBai.Tests.Config;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.AI;

public static class AiTestAssistant
{
    public static AiExecutionResult Execute(IWebDriver driver, TestConfig config, string prompt)
    {
        var command = AiIntentParser.Parse(prompt, config);
        Log.Info($"AI PARSED | Intent={command.Intent} | Sport={command.SportName ?? "-"} | Area={command.Area ?? "-"} | DaysOffset={command.DaysOffset} | Gemini={command.UsedGeminiApi}");

        AiExecutionResult result = command.Intent switch
        {
            "ANALYZE_REPORT" => ExecuteAnalyzeReport(prompt, command),
            "INSPECT_ADMIN" => ExecuteInspectAdmin(driver, config, prompt, command),
            "INSPECT_COSO" => ExecuteInspectCoSo(driver, config, prompt, command),
            "BOOK_HOLD_DEMO" => ExecuteScanOrBook(driver, config, prompt, command, shouldBookHold: true),
            _ => ExecuteScanOrBook(driver, config, prompt, command, shouldBookHold: false)
        };

        File.WriteAllText(result.ReportMarkdownPath, result.DetailsMarkdown, Encoding.UTF8);
        Log.Info($"AI REPORT SAVED: {result.ReportMarkdownPath}");
        return result;
    }

    private static string GetAiReportPath()
    {
        var reportDir = Path.Combine(ScreenshotHelper.GetArtifactsRoot(), "reports");
        Directory.CreateDirectory(reportDir);
        return Path.Combine(reportDir, "AiAssistantReport.md");
    }

    private static AiExecutionResult ExecuteScanOrBook(
        IWebDriver driver,
        TestConfig config,
        string prompt,
        AiActionCommand command,
        bool shouldBookHold)
    {
        var targetDate = DateOnly.FromDateTime(DateTime.Today.AddDays(command.DaysOffset));
        var dateIso = targetDate.ToString("yyyy-MM-dd");

        if (shouldBookHold)
        {
            new LoginPage(driver, config.TimeoutSeconds)
                .MoTrang(config.BaseUrl)
                .DangNhapThanhCong(config.CustomerLogin, config.CustomerPassword);
        }

        var courtsPage = new CourtsPage(driver, config.TimeoutSeconds).MoTrang(config.BaseUrl);

        if (!string.IsNullOrWhiteSpace(command.SportName))
        {
            var selectEl = new SelectElement(driver.FindElement(By.Id("filterSport")));
            var matchedOption = selectEl.Options.FirstOrDefault(o =>
                o.Text.Trim().Contains(command.SportName.Trim(), StringComparison.OrdinalIgnoreCase));

            if (matchedOption is null)
            {
                var shot = ScreenshotHelper.CaptureSlotScan(driver, "AI_MonKhongTonTai");
                var msg = $"Không tìm thấy môn thể thao '{command.SportName}' trong danh mục trên web.";
                return BuildResult(prompt, command, false, true, 0, msg, shot,
                    new[] { $"Môn yêu cầu: `{command.SportName}`", "Danh mục hiện có: " + string.Join(", ", selectEl.Options.Select(o => o.Text.Trim())) });
            }
        }

        courtsPage.TimSan(command.SportName, command.Area, dateIso);
        if (courtsPage.CoTrangThaiRong() || courtsPage.DemSoSan() == 0)
        {
            var emptyText = courtsPage.CoTrangThaiRong() ? courtsPage.LayThongBaoRong() : "Không tìm thấy sân nào.";
            var shot = ScreenshotHelper.CaptureSlotScan(driver, "AI_KhongCoSan");
            var msg = command.DaysOffset < 0
                ? $"Ngày {targetDate:dd/MM/yyyy} là ngày quá khứ (không còn khung giờ trống): {emptyText}"
                : emptyText;
            return BuildResult(prompt, command, false, true, 0, msg, shot,
                new[] { $"Bộ lọc: Môn=`{command.SportName ?? "Tất cả"}`, Khu vực=`{command.Area ?? "Tất cả"}`, Ngày=`{targetDate:dd/MM/yyyy}`", $"Kết quả web: {emptyText}" });
        }

        var details = courtsPage.MoChiTietSanDauTien();
        var courtName = details.LayTenSan();
        var courtId = details.LayCourtIdTuUrl();
        details.MoTheoNgay(config.BaseUrl, courtId, targetDate);

        var slots = details.QuetDanhSachSlot($"AI_San{courtId}_{targetDate:yyyyMMdd}");
        var latestShot = ScreenshotHelper.CaptureSlotScan(driver, $"AI_Detail_{targetDate:yyyyMMdd}");
        var openSlots = slots.Where(s => s.CanBook).ToList();

        var lines = new List<string>
        {
            $"- Sân kiểm tra: **{courtName}** (ID={courtId})",
            $"- Ngày mục tiêu: **{targetDate:dd/MM/yyyy}** (offset={command.DaysOffset})",
            $"- Tổng số khung giờ hiển thị: **{slots.Count}**, còn trống: **{openSlots.Count}**"
        };
        foreach (var s in slots)
            lines.Add($"  - `{s.TimeRange}` | Trạng thái: **{s.Status}** | Giá: {s.PriceText} | Có thể đặt: {(s.CanBook ? "Có" : "Không")}");

        if (openSlots.Count == 0)
        {
            var reason = command.DaysOffset < 0
                ? $"Ngày {targetDate:dd/MM/yyyy} là ngày quá khứ (Đã qua giờ), không còn khung giờ trống để đặt."
                : $"Ngày {targetDate:dd/MM/yyyy} tại {courtName} hiện không còn khung giờ trống.";
            return BuildResult(prompt, command, false, true, 0, reason, latestShot, lines);
        }

        if (!shouldBookHold)
        {
            var summary = $"Tìm thấy {openSlots.Count}/{slots.Count} khung giờ trống tại {courtName} ngày {targetDate:dd/MM/yyyy}.";
            return BuildResult(prompt, command, true, true, openSlots.Count, summary, latestShot, lines);
        }

        var booking = details.DatSlotTrongDauTienTaiQuay("Dat giu cho tu AI Tro ly");
        var orderId = booking.LayOrderIdTuUrl();
        var maDatSan = booking.LayMaDatSan();
        var orderStatus = booking.LayTrangThaiDon();
        lines.Add($"- Đã tạo đơn giữ chỗ: **{maDatSan}** (ID={orderId}, trạng thái: {orderStatus})");

        if (command.CancelAfterHold)
        {
            booking.HuyDonChuaThuTien("AI Tro ly tu dong huy giu cho sau khi demo");
            lines.Add($"- Đã tự động hủy giữ chỗ đơn **{maDatSan}** để giải phóng sân (`{booking.LayTrangThaiDon()}`).");
        }

        var bookSummary = $"AI đã đặt giữ chỗ thành công đơn {maDatSan} tại {courtName} ngày {targetDate:dd/MM/yyyy}" +
                          (command.CancelAfterHold ? " và tự động giải phóng sân." : ".");
        return BuildResult(prompt, command, true, true, openSlots.Count, bookSummary, latestShot, lines);
    }

    private static AiExecutionResult ExecuteInspectAdmin(
        IWebDriver driver,
        TestConfig config,
        string prompt,
        AiActionCommand command)
    {
        new LoginPage(driver, config.TimeoutSeconds)
            .MoTrang(config.BaseUrl)
            .DangNhapTheoVaiTro(config.AdminLogin, config.AdminPassword, "/Admin");

        var adminPage = new AdminDashboardPage(driver, config.TimeoutSeconds).ChoTaiXong();
        var kpis = adminPage.DocThongKeKpi();
        var shot = ScreenshotHelper.CaptureSlotScan(driver, "AI_AdminDashboard");

        var lines = kpis.Select(k => $"- **{k.Label}**: `{k.Value}`").ToList();
        var summary = $"AI đã đăng nhập Admin và thu thập {kpis.Count} chỉ số KPI hệ thống.";
        return BuildResult(prompt, command, true, true, kpis.Count, summary, shot, lines);
    }

    private static AiExecutionResult ExecuteInspectCoSo(
        IWebDriver driver,
        TestConfig config,
        string prompt,
        AiActionCommand command)
    {
        new LoginPage(driver, config.TimeoutSeconds)
            .MoTrang(config.BaseUrl)
            .DangNhapTheoVaiTro(config.OwnerLogin, config.OwnerPassword, "/CoSo");

        var coSoPage = new CoSoDashboardPage(driver, config.TimeoutSeconds).ChoTaiXong();
        var count = coSoPage.DemSoCoSo();
        coSoPage.MoCauHinhCoSoDauTien();
        var hasTabs = coSoPage.CoDu5TabCauHinh();
        var shot = ScreenshotHelper.CaptureSlotScan(driver, "AI_CoSoConfig");

        var lines = new List<string>
        {
            $"- Số cơ sở quản lý: **{count}**",
            $"- Kiểm tra 5 tab cấu hình (Sân bãi, Giờ mở cửa, Bảng giá, Chính sách, Khóa sân): **{(hasTabs ? "Đầy đủ" : "Thiếu")}**"
        };
        var summary = $"AI đã kiểm tra khu vực Chủ cơ sở: {count} cơ sở, cấu hình 5 tab = {(hasTabs ? "Đầy đủ" : "Chưa đủ")}.";
        return BuildResult(prompt, command, hasTabs, true, count, summary, shot, lines);
    }

    private static AiExecutionResult ExecuteAnalyzeReport(string prompt, AiActionCommand command)
    {
        var reportDir = Path.Combine(ScreenshotHelper.GetArtifactsRoot(), "reports");
        var htmlPath = Path.Combine(reportDir, "TestReport.html");
        var lines = new List<string>();

        if (!File.Exists(htmlPath))
        {
            const string msg = "Chưa có file TestReport.html trước đó trong thư mục reports để phân tích.";
            return BuildResult(prompt, command, false, true, 0, msg, null, new[] { msg });
        }

        var html = File.ReadAllText(htmlPath);
        var passCount = Regex.Matches(html, "data-status='PASS'").Count;
        var failCount = Regex.Matches(html, "data-status='FAIL'").Count;
        lines.Add($"- Đã đọc báo cáo gần nhất: `{htmlPath}`");
        lines.Add($"- Thống kê ca trong báo cáo: **{passCount} Passed**, **{failCount} Failed**");

        var summary = $"AI đã phân tích TestReport.html gần nhất: {passCount} Passed, {failCount} Failed.";
        return BuildResult(prompt, command, true, true, passCount, summary, null, lines);
    }

    private static AiExecutionResult BuildResult(
        string prompt,
        AiActionCommand command,
        bool success,
        bool handled,
        int openSlotCount,
        string summary,
        string? screenshotPath,
        IEnumerable<string> detailLines)
    {
        var reportPath = GetAiReportPath();
        var sb = new StringBuilder();
        sb.AppendLine("# Báo cáo Trợ lý AI — QuanLySanBai.Tests");
        sb.AppendLine();
        sb.AppendLine($"- **Thời gian:** {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"- **Yêu cầu người dùng:** {prompt}");
        sb.AppendLine($"- **Chế độ phân tích:** {(command.UsedGeminiApi ? "Gemini API" : "Bộ phân tích NLP tiếng Việt nội bộ")}");
        sb.AppendLine($"- **Ý định nhận diện (Intent):** `{command.Intent}`");
        sb.AppendLine($"- **Suy luận:** {command.Reasoning}");
        sb.AppendLine($"- **Kết quả thực thi:** {summary}");
        if (!string.IsNullOrWhiteSpace(screenshotPath))
            sb.AppendLine($"- **Ảnh minh chứng:** `{screenshotPath}`");
        sb.AppendLine();
        sb.AppendLine("## Chi tiết thực hiện");
        foreach (var line in detailLines)
            sb.AppendLine(line);

        return new AiExecutionResult(
            Prompt: prompt,
            Command: command,
            SuccessForUserGoal: success,
            HandledGracefully: handled,
            OpenSlotCount: openSlotCount,
            Summary: summary,
            DetailsMarkdown: sb.ToString(),
            ScreenshotPath: screenshotPath,
            ReportMarkdownPath: reportPath);
    }
}
