using ClosedXML.Excel;

namespace QuanLySanBai.Tests.Utilities;

public static class ExcelReportWriter
{
    private static readonly XLColor NavyHeader = XLColor.FromHtml("#0F2942");
    private static readonly XLColor TealAccent = XLColor.FromHtml("#0D5C63");
    private static readonly XLColor SubBannerBg = XLColor.FromHtml("#F1F5F9");
    private static readonly XLColor ZebraBg = XLColor.FromHtml("#F8FAFC");
    private static readonly XLColor BorderColor = XLColor.FromHtml("#CBD5E1");
    private static readonly XLColor PassBg = XLColor.FromHtml("#DCFCE7");
    private static readonly XLColor PassText = XLColor.FromHtml("#166534");
    private static readonly XLColor FailBg = XLColor.FromHtml("#FEE2E2");
    private static readonly XLColor FailText = XLColor.FromHtml("#991B1B");
    private static readonly XLColor OtherBg = XLColor.FromHtml("#FEF3C7");
    private static readonly XLColor OtherText = XLColor.FromHtml("#92400E");
    private static readonly XLColor LinkColor = XLColor.FromHtml("#0369A1");

    public static void Write(
        string path,
        IReadOnlyList<TestRunRecord> records,
        string browser,
        string baseUrl,
        DateTime startedAt)
    {
        var reportDir = Path.GetDirectoryName(Path.GetFullPath(path)) ?? Directory.GetCurrentDirectory();

        using var wb = new XLWorkbook();
        wb.Style.Font.FontName = "Segoe UI";
        wb.Style.Font.FontSize = 10;

        var overviewWs = wb.Worksheets.Add("Tong_Quan");
        var detailWs = wb.Worksheets.Add("Chi_Tiet_TestCase");
        var bugWs = wb.Worksheets.Add("Danh_Sach_Loi");

        BuildDetailSheet(detailWs, reportDir, records, browser, baseUrl, startedAt);
        BuildOverviewSheet(overviewWs, records, browser, baseUrl, startedAt);
        BuildBugSheet(bugWs, reportDir, records);

        overviewWs.SetTabActive();
        wb.SaveAs(path);
    }

    private static void BuildOverviewSheet(
        IXLWorksheet ws,
        IReadOnlyList<TestRunRecord> records,
        string browser,
        string baseUrl,
        DateTime startedAt)
    {
        ws.ShowGridLines = true;
        var detailLastRow = Math.Max(5, records.Count + 4);

        // Banner chính
        ws.Range("A1:F1").Merge();
        ws.Cell("A1").Value = "BÁO CÁO TỔNG QUAN KIỂM THỬ TỰ ĐỘNG — QUANLYSANBAI.TESTS";
        ws.Cell("A1").Style.Font.Bold = true;
        ws.Cell("A1").Style.Font.FontSize = 15;
        ws.Cell("A1").Style.Font.FontColor = XLColor.White;
        ws.Cell("A1").Style.Fill.BackgroundColor = NavyHeader;
        ws.Cell("A1").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
        ws.Row(1).Height = 34;

        // Thông tin môi trường chạy
        var envRows = new (string Key, string Value)[]
        {
            ("Hệ thống kiểm thử (SUT)", baseUrl),
            ("Trình duyệt thực thi", browser),
            ("Thời gian chạy", $"{startedAt:dd/MM/yyyy HH:mm:ss} → {DateTime.Now:HH:mm:ss}"),
            ("Số lượng Test Suite", records.Select(r => r.FixtureName).Distinct().Count().ToString())
        };
        for (var i = 0; i < envRows.Length; i++)
        {
            var r = 3 + i;
            ws.Cell(r, 1).Value = envRows[i].Key;
            ws.Cell(r, 1).Style.Font.Bold = true;
            ws.Cell(r, 1).Style.Fill.BackgroundColor = SubBannerBg;
            ws.Range(r, 2, r, 6).Merge();
            ws.Cell(r, 2).Value = envRows[i].Value;
            ws.Row(r).Height = 20;
        }
        StyleGrid(ws.Range("A3:F6"));

        // Thẻ KPI dùng công thức Excel động trỏ sang Chi_Tiet_TestCase
        ws.Range("A8:F8").Merge();
        ws.Cell("A8").Value = "CHỈ SỐ TỔNG HỢP (TỰ ĐỘNG TÍNH TỪ CHI_TIET_TESTCASE)";
        ws.Cell("A8").Style.Font.Bold = true;
        ws.Cell("A8").Style.Font.FontColor = XLColor.White;
        ws.Cell("A8").Style.Fill.BackgroundColor = TealAccent;
        ws.Cell("A8").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        ws.Row(8).Height = 24;

        var kpiHeaders = new[] { "Tổng Test Case", "Passed", "Failed", "Khác", "Tỷ lệ Đạt (%)", "Tổng thời gian (s)" };
        for (var i = 0; i < kpiHeaders.Length; i++)
        {
            var c = ws.Cell(9, i + 1);
            c.Value = kpiHeaders[i];
            c.Style.Font.Bold = true;
            c.Style.Fill.BackgroundColor = SubBannerBg;
            c.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            c.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        }
        ws.Row(9).Height = 22;

        ws.Cell(10, 1).FormulaA1 = $"=COUNTA(Chi_Tiet_TestCase!B5:B{detailLastRow})";
        ws.Cell(10, 2).FormulaA1 = $"=COUNTIF(Chi_Tiet_TestCase!I5:I{detailLastRow},\"Passed\")";
        ws.Cell(10, 3).FormulaA1 = $"=COUNTIF(Chi_Tiet_TestCase!I5:I{detailLastRow},\"Failed\")";
        ws.Cell(10, 4).FormulaA1 = "=MAX(0,A10-B10-C10)";
        ws.Cell(10, 5).FormulaA1 = "=IF(A10=0,0,B10/A10)";
        ws.Cell(10, 6).FormulaA1 = $"=SUM(Chi_Tiet_TestCase!J5:J{detailLastRow})";

        ws.Row(10).Height = 30;
        var kpiValueRange = ws.Range("A10:F10");
        kpiValueRange.Style.Font.Bold = true;
        kpiValueRange.Style.Font.FontSize = 14;
        kpiValueRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        kpiValueRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        ws.Cell(10, 2).Style.Fill.BackgroundColor = PassBg;
        ws.Cell(10, 2).Style.Font.FontColor = PassText;
        ws.Cell(10, 3).Style.Fill.BackgroundColor = records.Any(r => r.Status == "FAIL") ? FailBg : PassBg;
        ws.Cell(10, 3).Style.Font.FontColor = records.Any(r => r.Status == "FAIL") ? FailText : PassText;
        ws.Cell(10, 5).Style.NumberFormat.Format = "0.0%";
        ws.Cell(10, 6).Style.NumberFormat.Format = "0.00";
        StyleGrid(ws.Range("A9:F10"));

        // Bảng thống kê theo Phân hệ / Module
        ws.Range("A12:F12").Merge();
        ws.Cell("A12").Value = "THỐNG KÊ THEO PHÂN HỆ / MODULE";
        ws.Cell("A12").Style.Font.Bold = true;
        ws.Cell("A12").Style.Font.FontColor = XLColor.White;
        ws.Cell("A12").Style.Fill.BackgroundColor = TealAccent;
        ws.Cell("A12").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        ws.Row(12).Height = 24;

        var modHeaders = new[] { "Phân hệ / Module", "Tổng ca", "Passed", "Failed", "Tỷ lệ Đạt (%)", "Thời gian (s)" };
        for (var i = 0; i < modHeaders.Length; i++)
        {
            var c = ws.Cell(13, i + 1);
            c.Value = modHeaders[i];
            c.Style.Font.Bold = true;
            c.Style.Fill.BackgroundColor = SubBannerBg;
            c.Style.Alignment.Horizontal = i == 0 ? XLAlignmentHorizontalValues.Left : XLAlignmentHorizontalValues.Center;
            c.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        }
        ws.Row(13).Height = 22;

        var modules = records
            .Select(r => string.IsNullOrWhiteSpace(r.Module) ? r.FixtureName : r.Module)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(m => m, StringComparer.Ordinal)
            .ToList();

        for (var i = 0; i < modules.Count; i++)
        {
            var rowNum = 14 + i;
            var modName = modules[i];
            ws.Cell(rowNum, 1).Value = modName;
            ws.Cell(rowNum, 2).FormulaA1 = $"=COUNTIF(Chi_Tiet_TestCase!$C$5:$C${detailLastRow},A{rowNum})";
            ws.Cell(rowNum, 3).FormulaA1 = $"=COUNTIFS(Chi_Tiet_TestCase!$C$5:$C${detailLastRow},A{rowNum},Chi_Tiet_TestCase!$I$5:$I${detailLastRow},\"Passed\")";
            ws.Cell(rowNum, 4).FormulaA1 = $"=COUNTIFS(Chi_Tiet_TestCase!$C$5:$C${detailLastRow},A{rowNum},Chi_Tiet_TestCase!$I$5:$I${detailLastRow},\"Failed\")";
            ws.Cell(rowNum, 5).FormulaA1 = $"=IF(B{rowNum}=0,0,C{rowNum}/B{rowNum})";
            ws.Cell(rowNum, 6).FormulaA1 = $"=SUMIF(Chi_Tiet_TestCase!$C$5:$C${detailLastRow},A{rowNum},Chi_Tiet_TestCase!$J$5:$J${detailLastRow})";

            var rowRange = ws.Range(rowNum, 1, rowNum, 6);
            if (i % 2 == 1) rowRange.Style.Fill.BackgroundColor = ZebraBg;
            ws.Cell(rowNum, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(rowNum, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(rowNum, 3).Style.Font.FontColor = PassText;
            ws.Cell(rowNum, 3).Style.Font.Bold = true;
            ws.Cell(rowNum, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(rowNum, 4).Style.Font.Bold = true;
            ws.Cell(rowNum, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(rowNum, 5).Style.NumberFormat.Format = "0.0%";
            ws.Cell(rowNum, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            ws.Cell(rowNum, 6).Style.NumberFormat.Format = "0.000";
            ws.Row(rowNum).Height = 20;
        }

        if (modules.Count > 0)
            StyleGrid(ws.Range(13, 1, 13 + modules.Count, 6));

        var noteRow = 15 + modules.Count;
        ws.Range(noteRow, 1, noteRow, 6).Merge();
        ws.Cell(noteRow, 1).Value = "Mẹo sử dụng: Bấm sang sheet 'Chi_Tiet_TestCase' để lọc theo Phân hệ/Trạng thái và bấm trực tiếp vào tên file ở cột 'Ảnh minh chứng' để mở ảnh PNG.";
        ws.Cell(noteRow, 1).Style.Font.Italic = true;
        ws.Cell(noteRow, 1).Style.Font.FontColor = XLColor.FromHtml("#475569");
        ws.Row(noteRow).Height = 20;

        ws.Column(1).Width = 34;
        ws.Column(2).Width = 18;
        ws.Column(3).Width = 18;
        ws.Column(4).Width = 18;
        ws.Column(5).Width = 20;
        ws.Column(6).Width = 22;

        ConfigurePrint(ws, landscape: false);
    }

    private static void BuildDetailSheet(
        IXLWorksheet ws,
        string reportDir,
        IReadOnlyList<TestRunRecord> records,
        string browser,
        string baseUrl,
        DateTime startedAt)
    {
        var lastRow = Math.Max(5, records.Count + 4);

        ws.Range("A1:K1").Merge();
        ws.Cell("A1").Value = "CHI TIẾT TEST CASE & KẾT QUẢ THỰC THI — QUANLYSANBAI.TESTS";
        ws.Cell("A1").Style.Font.Bold = true;
        ws.Cell("A1").Style.Font.FontSize = 14;
        ws.Cell("A1").Style.Font.FontColor = XLColor.White;
        ws.Cell("A1").Style.Fill.BackgroundColor = NavyHeader;
        ws.Cell("A1").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        ws.Row(1).Height = 30;

        ws.Range("A2:H2").Merge();
        ws.Cell("A2").Value =
            $"BaseUrl: {baseUrl} | Trình duyệt: {browser} | Bắt đầu: {startedAt:dd/MM/yyyy HH:mm:ss} | Xuất lúc: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
        ws.Cell("A2").Style.Font.FontSize = 9.5;
        ws.Cell("A2").Style.Font.FontColor = XLColor.FromHtml("#334155");
        ws.Cell("A2").Style.Fill.BackgroundColor = SubBannerBg;
        ws.Cell("A2").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        ws.Cell("I2").FormulaA1 = $"=\"Pass: \"&COUNTIF(I5:I{lastRow},\"Passed\")&\"/\"&COUNTA(B5:B{lastRow})";
        ws.Cell("I2").Style.Font.Bold = true;
        ws.Cell("I2").Style.Font.FontColor = PassText;
        ws.Cell("I2").Style.Fill.BackgroundColor = PassBg;
        ws.Cell("I2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell("I2").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        ws.Cell("J2").FormulaA1 = $"=SUM(J5:J{lastRow})";
        ws.Cell("J2").Style.Font.Bold = true;
        ws.Cell("J2").Style.Fill.BackgroundColor = SubBannerBg;
        ws.Cell("J2").Style.NumberFormat.Format = "0.00\" s\"";
        ws.Cell("J2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
        ws.Cell("J2").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        ws.Cell("K2").FormulaA1 = $"=IF(COUNTA(B5:B{lastRow})=0,0,COUNTIF(I5:I{lastRow},\"Passed\")/COUNTA(B5:B{lastRow}))";
        ws.Cell("K2").Style.Font.Bold = true;
        ws.Cell("K2").Style.Fill.BackgroundColor = SubBannerBg;
        ws.Cell("K2").Style.NumberFormat.Format = "\"Đạt: \"0.0%";
        ws.Cell("K2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell("K2").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        ws.Row(2).Height = 22;

        // 11 cột chuẩn nghiệp vụ
        var headers = new[]
        {
            "STT",
            "Mã Test Case",
            "Phân hệ",
            "Tên ca kiểm thử",
            "Điều kiện trước",
            "Các bước kiểm thử",
            "Kết quả mong đợi",
            "Kết quả thực tế",
            "Trạng thái",
            "Thời gian (s)",
            "Ảnh minh chứng (.png)"
        };

        for (var i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(4, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Fill.BackgroundColor = TealAccent;
            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            cell.Style.Alignment.Horizontal = i is 0 or 8 ? XLAlignmentHorizontalValues.Center : XLAlignmentHorizontalValues.Left;
            cell.Style.Alignment.WrapText = true;
        }
        ws.Row(4).Height = 28;

        for (var idx = 0; idx < records.Count; idx++)
        {
            var r = records[idx];
            var rowNum = idx + 5;
            var isPass = r.Status == "PASS";
            var isFail = r.Status == "FAIL";
            var statusLabel = isPass ? "Passed" : (isFail ? "Failed" : r.Status);
            var moduleName = string.IsNullOrWhiteSpace(r.Module) ? r.FixtureName : r.Module;
            var expected = string.IsNullOrWhiteSpace(r.ExpectedResult) ? r.Scenario : r.ExpectedResult;
            var actualResult = isPass
                ? "Passed — Khớp kỳ vọng (NUnit)"
                : (string.IsNullOrWhiteSpace(r.ErrorMessage) ? "Failed" : r.ErrorMessage);

            ws.Cell(rowNum, 1).Value = idx + 1;
            ws.Cell(rowNum, 2).Value = r.TestCode;
            ws.Cell(rowNum, 3).Value = moduleName;
            ws.Cell(rowNum, 4).Value = r.TestName;
            ws.Cell(rowNum, 5).Value = string.IsNullOrWhiteSpace(r.Precondition) ? "-" : r.Precondition;
            ws.Cell(rowNum, 6).Value = string.IsNullOrWhiteSpace(r.Steps) ? "-" : r.Steps;
            ws.Cell(rowNum, 7).Value = string.IsNullOrWhiteSpace(expected) ? "-" : expected;
            ws.Cell(rowNum, 8).Value = actualResult;
            ws.Cell(rowNum, 9).Value = statusLabel;
            ws.Cell(rowNum, 10).Value = Math.Round(r.DurationMs / 1000.0, 3);
            SetScreenshotCell(ws.Cell(rowNum, 11), reportDir, r.ScreenshotPath);

            var rowRange = ws.Range(rowNum, 1, rowNum, 11);
            rowRange.Style.Alignment.WrapText = true;
            rowRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;

            if (isFail)
                rowRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFF5F5");
            else if (idx % 2 == 1)
                rowRange.Style.Fill.BackgroundColor = ZebraBg;

            ws.Cell(rowNum, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(rowNum, 2).Style.Font.Bold = true;
            ws.Cell(rowNum, 10).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            ws.Cell(rowNum, 10).Style.NumberFormat.Format = "0.000";

            var statusCell = ws.Cell(rowNum, 9);
            statusCell.Style.Font.Bold = true;
            statusCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            statusCell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            if (isPass)
            {
                statusCell.Style.Fill.BackgroundColor = PassBg;
                statusCell.Style.Font.FontColor = PassText;
            }
            else if (isFail)
            {
                statusCell.Style.Fill.BackgroundColor = FailBg;
                statusCell.Style.Font.FontColor = FailText;
            }
            else
            {
                statusCell.Style.Fill.BackgroundColor = OtherBg;
                statusCell.Style.Font.FontColor = OtherText;
            }

            ws.Row(rowNum).Height = EstimateRowHeight(
                (r.Precondition, 32), (r.Steps, 42), (expected, 40), (actualResult, 44), (r.TestName, 34));
        }

        if (records.Count > 0)
            StyleGrid(ws.Range(4, 1, records.Count + 4, 11));

        ws.Column(1).Width = 6;
        ws.Column(2).Width = 18;
        ws.Column(3).Width = 24;
        ws.Column(4).Width = 34;
        ws.Column(5).Width = 32;
        ws.Column(6).Width = 42;
        ws.Column(7).Width = 40;
        ws.Column(8).Width = 44;
        ws.Column(9).Width = 12;
        ws.Column(10).Width = 13;
        ws.Column(11).Width = 32;

        ws.Range(4, 1, Math.Max(4, records.Count + 4), 11).SetAutoFilter();
        ws.SheetView.FreezeRows(4);
        ConfigurePrint(ws, landscape: true);
    }

    private static void BuildBugSheet(
        IXLWorksheet ws,
        string reportDir,
        IReadOnlyList<TestRunRecord> records)
    {
        var fails = records.Where(r => r.Status == "FAIL").ToList();

        ws.Range("A1:G1").Merge();
        ws.Cell("A1").Value = "DANH SÁCH LỖI / BUG PHÁT HIỆN TRONG LƯỢT CHẠY";
        ws.Cell("A1").Style.Font.Bold = true;
        ws.Cell("A1").Style.Font.FontSize = 14;
        ws.Cell("A1").Style.Font.FontColor = XLColor.White;
        ws.Cell("A1").Style.Fill.BackgroundColor = fails.Count > 0 ? FailText : PassText;
        ws.Cell("A1").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        ws.Row(1).Height = 30;

        if (fails.Count == 0)
        {
            ws.Range("A3:G3").Merge();
            ws.Cell("A3").Value = "Không phát hiện lỗi nào (100% các ca trong lượt chạy đều Passed).";
            ws.Cell("A3").Style.Font.Bold = true;
            ws.Cell("A3").Style.Font.FontColor = PassText;
            ws.Cell("A3").Style.Fill.BackgroundColor = PassBg;
            ws.Cell("A3").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            ws.Row(3).Height = 28;
            ws.Column(1).Width = 18;
            ws.Column(2).Width = 24;
            ws.Column(3).Width = 34;
            ws.Column(4).Width = 40;
            ws.Column(5).Width = 44;
            ws.Column(6).Width = 22;
            ws.Column(7).Width = 34;
            return;
        }

        var headers = new[] { "Mã TC / Bug", "Phân hệ", "Tên ca lỗi", "Kết quả mong đợi", "Chi tiết lỗi thực tế", "Thời điểm", "Ảnh chụp lỗi (.png)" };
        for (var i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(3, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Fill.BackgroundColor = NavyHeader;
            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        }
        ws.Row(3).Height = 26;

        for (var i = 0; i < fails.Count; i++)
        {
            var r = fails[i];
            var rowNum = 4 + i;
            var expected = string.IsNullOrWhiteSpace(r.ExpectedResult) ? r.Scenario : r.ExpectedResult;

            ws.Cell(rowNum, 1).Value = r.TestCode;
            ws.Cell(rowNum, 2).Value = string.IsNullOrWhiteSpace(r.Module) ? r.FixtureName : r.Module;
            ws.Cell(rowNum, 3).Value = r.TestName;
            ws.Cell(rowNum, 4).Value = expected;
            ws.Cell(rowNum, 5).Value = string.IsNullOrWhiteSpace(r.ErrorMessage) ? "Failed" : r.ErrorMessage;
            ws.Cell(rowNum, 6).Value = r.FinishedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss");
            SetScreenshotCell(ws.Cell(rowNum, 7), reportDir, r.ScreenshotPath);

            var rowRange = ws.Range(rowNum, 1, rowNum, 7);
            rowRange.Style.Alignment.WrapText = true;
            rowRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
            rowRange.Style.Fill.BackgroundColor = i % 2 == 1 ? ZebraBg : XLColor.FromHtml("#FFF5F5");
            ws.Cell(rowNum, 1).Style.Font.Bold = true;
            ws.Cell(rowNum, 1).Style.Font.FontColor = FailText;
            ws.Row(rowNum).Height = EstimateRowHeight((expected, 40), (r.ErrorMessage, 48), (r.TestName, 34));
        }

        StyleGrid(ws.Range(3, 1, 3 + fails.Count, 7));
        ws.Column(1).Width = 18;
        ws.Column(2).Width = 24;
        ws.Column(3).Width = 34;
        ws.Column(4).Width = 40;
        ws.Column(5).Width = 48;
        ws.Column(6).Width = 20;
        ws.Column(7).Width = 34;
        ws.SheetView.FreezeRows(3);
        ConfigurePrint(ws, landscape: true);
    }

    private static void SetScreenshotCell(IXLCell cell, string reportDir, string screenshotPath)
    {
        if (string.IsNullOrWhiteSpace(screenshotPath))
        {
            cell.Value = "-";
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            return;
        }

        var fileName = Path.GetFileName(screenshotPath);
        cell.Value = $"Mở ảnh: {fileName}";
        try
        {
            var rel = Path.GetRelativePath(reportDir, Path.GetFullPath(screenshotPath)).Replace('\\', '/');
            cell.SetHyperlink(new XLHyperlink(rel));
            cell.Style.Font.FontColor = LinkColor;
            cell.Style.Font.Underline = XLFontUnderlineValues.Single;
        }
        catch
        {
            cell.Value = fileName;
        }
    }

    private static double EstimateRowHeight(params (string? Text, int ColWidth)[] cells)
    {
        var maxLines = 1;
        foreach (var (text, width) in cells)
        {
            if (string.IsNullOrWhiteSpace(text)) continue;
            var usableWidth = Math.Max(12, width - 3);
            var lines = 0;
            foreach (var rawLine in text.Split('\n'))
                lines += Math.Max(1, (int)Math.Ceiling(rawLine.Length / (double)usableWidth));
            if (lines > maxLines) maxLines = lines;
        }
        return Math.Clamp(maxLines * 15.5 + 8, 22, 160);
    }

    private static void StyleGrid(IXLRange range)
    {
        range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        range.Style.Border.OutsideBorderColor = BorderColor;
        range.Style.Border.InsideBorderColor = BorderColor;
    }

    private static void ConfigurePrint(IXLWorksheet ws, bool landscape)
    {
        ws.PageSetup.PageOrientation = landscape ? XLPageOrientation.Landscape : XLPageOrientation.Portrait;
        ws.PageSetup.PaperSize = XLPaperSize.A4Paper;
        ws.PageSetup.FitToPages(1, 0);
    }
}
