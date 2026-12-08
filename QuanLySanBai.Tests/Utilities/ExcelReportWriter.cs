using ClosedXML.Excel;

namespace QuanLySanBai.Tests.Utilities;

public static class ExcelReportWriter
{
    private static readonly XLColor HeaderTeal = XLColor.FromHtml("#0D5C63");
    private static readonly XLColor ZebraBg = XLColor.FromHtml("#F8FAFC");
    private static readonly XLColor PassBg = XLColor.FromHtml("#DCFCE7");
    private static readonly XLColor PassText = XLColor.FromHtml("#166534");
    private static readonly XLColor FailBg = XLColor.FromHtml("#FEE2E2");
    private static readonly XLColor FailText = XLColor.FromHtml("#991B1B");

    public static void Write(
        string path,
        IReadOnlyList<TestRunRecord> records,
        string browser,
        string baseUrl,
        DateTime startedAt)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("TestReport");

        // Title banner
        ws.Range("A1:K1").Merge();
        ws.Cell("A1").Value = "TEST CASE & KẾT QUẢ - QUANLYSANBAI.TESTS";
        ws.Cell("A1").Style.Font.Bold = true;
        ws.Cell("A1").Style.Font.FontSize = 14;
        ws.Cell("A1").Style.Font.FontColor = XLColor.White;
        ws.Cell("A1").Style.Fill.BackgroundColor = HeaderTeal;
        ws.Cell("A1").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        ws.Row(1).Height = 28;

        // Subtitle
        ws.Range("A2:K2").Merge();
        ws.Cell("A2").Value =
            $"QuanLySanBai.Tests | BaseUrl: {baseUrl} | Trình duyệt: {browser} | Bắt đầu: {startedAt:yyyy-MM-dd HH:mm:ss} | Xuất lúc: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
        ws.Cell("A2").Style.Font.FontSize = 10;
        ws.Cell("A2").Style.Font.FontColor = XLColor.FromHtml("#334155");
        ws.Row(2).Height = 20;

        // Table headers at row 4 (11 columns matching template)
        var headers = new[]
        {
            "STT",
            "Mã Test Case",
            "Phần",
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
            cell.Style.Fill.BackgroundColor = HeaderTeal;
            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            cell.Style.Alignment.WrapText = true;
        }
        ws.Row(4).Height = 26;

        // Data rows
        for (var idx = 0; idx < records.Count; idx++)
        {
            var r = records[idx];
            var rowNum = idx + 5;
            var isPass = r.Status == "PASS";
            var statusLabel = isPass ? "Passed" : (r.Status == "FAIL" ? "Failed" : r.Status);
            var actualResult = isPass
                ? "Passed (NUnit)"
                : (string.IsNullOrWhiteSpace(r.ErrorMessage) ? "Failed" : r.ErrorMessage);
            var shot = string.IsNullOrEmpty(r.ScreenshotPath) ? "-" : Path.GetFileName(r.ScreenshotPath);

            ws.Cell(rowNum, 1).Value = idx + 1;
            ws.Cell(rowNum, 2).Value = r.TestCode;
            ws.Cell(rowNum, 3).Value = r.Module;
            ws.Cell(rowNum, 4).Value = r.TestName;
            ws.Cell(rowNum, 5).Value = r.Precondition;
            ws.Cell(rowNum, 6).Value = r.Steps;
            ws.Cell(rowNum, 7).Value = string.IsNullOrWhiteSpace(r.ExpectedResult) ? r.Scenario : r.ExpectedResult;
            ws.Cell(rowNum, 8).Value = actualResult;
            ws.Cell(rowNum, 9).Value = statusLabel;
            ws.Cell(rowNum, 10).Value = Math.Round(r.DurationMs / 1000.0, 3);
            ws.Cell(rowNum, 11).Value = shot;

            var rowRange = ws.Range(rowNum, 1, rowNum, 11);
            rowRange.Style.Alignment.WrapText = true;
            rowRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
            rowRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            rowRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            rowRange.Style.Border.OutsideBorderColor = XLColor.FromHtml("#E2E8F0");
            rowRange.Style.Border.InsideBorderColor = XLColor.FromHtml("#E2E8F0");

            if (idx % 2 == 1)
                rowRange.Style.Fill.BackgroundColor = ZebraBg;

            ws.Cell(rowNum, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(rowNum, 10).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            ws.Cell(rowNum, 10).Style.NumberFormat.Format = "0.000";

            var statusCell = ws.Cell(rowNum, 9);
            statusCell.Style.Font.Bold = true;
            statusCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            if (isPass)
            {
                statusCell.Style.Fill.BackgroundColor = PassBg;
                statusCell.Style.Font.FontColor = PassText;
            }
            else if (r.Status == "FAIL")
            {
                statusCell.Style.Fill.BackgroundColor = FailBg;
                statusCell.Style.Font.FontColor = FailText;
            }
        }

        ws.Column(1).Width = 6;
        ws.Column(2).Width = 20;
        ws.Column(3).Width = 22;
        ws.Column(4).Width = 34;
        ws.Column(5).Width = 34;
        ws.Column(6).Width = 42;
        ws.Column(7).Width = 40;
        ws.Column(8).Width = 44;
        ws.Column(9).Width = 13;
        ws.Column(10).Width = 13;
        ws.Column(11).Width = 34;

        var lastRow = Math.Max(4, records.Count + 4);
        ws.Range(4, 1, lastRow, 11).SetAutoFilter();
        ws.SheetView.FreezeRows(4);

        wb.SaveAs(path);
    }
}
