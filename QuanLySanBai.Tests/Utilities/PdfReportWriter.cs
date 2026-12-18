using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuanLySanBai.Tests.Utilities;

public static class PdfReportWriter
{
    public static void Write(
        string path,
        IReadOnlyList<TestRunRecord> records,
        string browser,
        string baseUrl,
        DateTime startedAt)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        QuestPDF.Settings.ThrowOnMissingTextGlyphs = false;

        var total = records.Count;
        var passed = records.Count(r => r.Status == "PASS");
        var failed = records.Count(r => r.Status == "FAIL");
        var passRate = total == 0 ? 0.0 : passed * 100.0 / total;
        var totalSec = records.Sum(r => r.DurationMs) / 1000.0;

        var groups = records
            .GroupBy(r => r.FixtureName)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .ToList();

        var modules = records
            .GroupBy(r => string.IsNullOrWhiteSpace(r.Module) ? r.FixtureName : r.Module)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .ToList();

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(24);
                page.DefaultTextStyle(x => x.FontSize(9f).FontColor("#1E293B"));

                page.Header().Column(col =>
                {
                    col.Item().Background("#0F2942").PaddingVertical(10).PaddingHorizontal(14).Row(r =>
                    {
                        r.RelativeItem().Column(c =>
                        {
                            c.Item().Text("BÁO CÁO KIỂM THỬ TỰ ĐỘNG — QUANLYSANBAI.TESTS")
                                .FontSize(13.5f).Bold().FontColor("#FFFFFF");
                            c.Item().Text($"SUT: {baseUrl}  |  Trình duyệt: {browser}  |  Bắt đầu: {startedAt:dd/MM/yyyy HH:mm:ss}")
                                .FontSize(8.5f).FontColor("#CBD5E1");
                        });

                        var statusBg = failed == 0 && total > 0 ? "#16A34A" : "#DC2626";
                        var statusTxt = failed == 0 && total > 0 ? $"PASS {passRate:F1}%" : $"FAIL ({failed})";
                        r.ConstantItem(88).AlignMiddle().AlignRight().Background(statusBg).PaddingVertical(5).PaddingHorizontal(8)
                            .AlignCenter().Text(statusTxt).FontSize(9f).Bold().FontColor("#FFFFFF");
                    });
                });

                page.Content().PaddingTop(12).Column(col =>
                {
                    col.Spacing(10);

                    // 4 KPI Cards
                    col.Item().Row(row =>
                    {
                        row.Spacing(8);
                        AddKpiBox(row, "Test Suites", groups.Count.ToString(), "#0F172A", "#F8FAFC");
                        AddKpiBox(row, "Tổng Test Case", total.ToString(), "#0F172A", "#F8FAFC");
                        AddKpiBox(row, "Passed", $"{passed} ({passRate:F1}%)", "#166534", "#DCFCE7");
                        AddKpiBox(row, "Failed / Thời gian", $"{failed}  |  {totalSec:F1}s",
                            failed > 0 ? "#991B1B" : "#0F172A",
                            failed > 0 ? "#FEE2E2" : "#F8FAFC");
                    });

                    // Bảng tóm tắt theo Phân hệ
                    col.Item().Text("1. Tóm tắt theo Phân hệ / Module").Bold().FontSize(10.5f).FontColor("#0F2942");
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(4);
                            c.RelativeColumn(1);
                            c.RelativeColumn(1);
                            c.RelativeColumn(1);
                            c.RelativeColumn(1.2f);
                            c.RelativeColumn(1.2f);
                        });

                        table.Header(h =>
                        {
                            AddHeaderCell(h, "Phân hệ / Module");
                            AddHeaderCell(h, "Tổng", alignCenter: true);
                            AddHeaderCell(h, "Pass", alignCenter: true);
                            AddHeaderCell(h, "Fail", alignCenter: true);
                            AddHeaderCell(h, "Tỷ lệ", alignCenter: true);
                            AddHeaderCell(h, "Giây", alignRight: true);
                        });

                        for (var i = 0; i < modules.Count; i++)
                        {
                            var m = modules[i];
                            var mTotal = m.Count();
                            var mPass = m.Count(x => x.Status == "PASS");
                            var mFail = m.Count(x => x.Status == "FAIL");
                            var mRate = mTotal == 0 ? 0.0 : mPass * 100.0 / mTotal;
                            var mSec = m.Sum(x => x.DurationMs) / 1000.0;
                            var bg = i % 2 == 1 ? "#F8FAFC" : "#FFFFFF";

                            AddBodyCell(table, m.Key, bg, bold: true);
                            AddBodyCell(table, mTotal.ToString(), bg, alignCenter: true);
                            AddBodyCell(table, mPass.ToString(), bg, alignCenter: true, color: "#166534", bold: true);
                            AddBodyCell(table, mFail.ToString(), bg, alignCenter: true, color: mFail > 0 ? "#991B1B" : "#475569", bold: mFail > 0);
                            AddBodyCell(table, $"{mRate:F0}%", bg, alignCenter: true);
                            AddBodyCell(table, $"{mSec:F2}", bg, alignRight: true);
                        }
                    });

                    // Chi tiết theo từng Test Fixture
                    col.Item().PaddingTop(4).Text("2. Chi tiết từng ca kiểm thử").Bold().FontSize(10.5f).FontColor("#0F2942");

                    foreach (var group in groups)
                    {
                        var gPass = group.Count(x => x.Status == "PASS");
                        var gTotal = group.Count();
                        col.Item().PaddingTop(4).Background("#E2E8F0").PaddingVertical(4).PaddingHorizontal(8).Row(r =>
                        {
                            r.RelativeItem().Text($"Test Suite: {group.Key}").Bold().FontSize(9.5f).FontColor("#0F172A");
                            r.ConstantItem(90).AlignRight().Text($"{gPass}/{gTotal} Passed").Bold().FontSize(8.5f)
                                .FontColor(gPass == gTotal ? "#166534" : "#991B1B");
                        });

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(72);
                                c.RelativeColumn(2.4f);
                                c.RelativeColumn(2.8f);
                                c.ConstantColumn(48);
                                c.ConstantColumn(44);
                            });

                            table.Header(h =>
                            {
                                AddHeaderCell(h, "Mã TC");
                                AddHeaderCell(h, "Tên ca kiểm thử");
                                AddHeaderCell(h, "Kết quả mong đợi / Lỗi");
                                AddHeaderCell(h, "Trạng thái", alignCenter: true);
                                AddHeaderCell(h, "Giây", alignRight: true);
                            });

                            var items = group.ToList();
                            for (var i = 0; i < items.Count; i++)
                            {
                                var r = items[i];
                                var isPass = r.Status == "PASS";
                                var isFail = r.Status == "FAIL";
                                var rowBg = isFail ? "#FFF5F5" : (i % 2 == 1 ? "#F8FAFC" : "#FFFFFF");
                                var statusLabel = isPass ? "Passed" : (isFail ? "Failed" : r.Status);
                                var expected = string.IsNullOrWhiteSpace(r.ExpectedResult) ? r.Scenario : r.ExpectedResult;
                                var detail = isFail && !string.IsNullOrWhiteSpace(r.ErrorMessage)
                                    ? $"{expected}\n[Lỗi]: {r.ErrorMessage}"
                                    : expected;

                                AddBodyCell(table, r.TestCode, rowBg, bold: true, color: "#0369A1");
                                AddBodyCell(table, r.TestName, rowBg);
                                AddBodyCell(table, string.IsNullOrWhiteSpace(detail) ? "-" : detail, rowBg,
                                    color: isFail ? "#991B1B" : "#334155");
                                AddStatusCell(table, statusLabel, rowBg, isPass, isFail);
                                AddBodyCell(table, $"{r.DurationMs / 1000.0:F2}", rowBg, alignRight: true);
                            }
                        });
                    }
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span($"Xuất lúc {DateTime.Now:dd/MM/yyyy HH:mm:ss}  ·  Trang ").FontSize(8f).FontColor("#64748B");
                    x.CurrentPageNumber().FontSize(8f).FontColor("#64748B");
                    x.Span(" / ").FontSize(8f).FontColor("#64748B");
                    x.TotalPages().FontSize(8f).FontColor("#64748B");
                });
            });
        }).GeneratePdf(path);
    }

    private static void AddKpiBox(RowDescriptor row, string label, string value, string valueColor, string bg)
    {
        row.RelativeItem().Background(bg).Border(1).BorderColor("#CBD5E1").Padding(8).Column(c =>
        {
            c.Item().Text(label).FontSize(8f).FontColor("#475569");
            c.Item().PaddingTop(2).Text(value).FontSize(12.5f).Bold().FontColor(valueColor);
        });
    }

    private static void AddHeaderCell(TableCellDescriptor header, string text, bool alignCenter = false, bool alignRight = false)
    {
        var cell = header.Cell().Background("#0D5C63").Border(0.5f).BorderColor("#CBD5E1").PaddingVertical(5).PaddingHorizontal(6);
        var txt = cell.Text(text).FontSize(8.5f).Bold().FontColor("#FFFFFF");
        if (alignCenter) txt.AlignCenter();
        else if (alignRight) txt.AlignRight();
    }

    private static void AddBodyCell(
        TableDescriptor table,
        string text,
        string bg,
        bool alignCenter = false,
        bool alignRight = false,
        bool bold = false,
        string color = "#1E293B")
    {
        var cell = table.Cell().Background(bg).Border(0.5f).BorderColor("#E2E8F0").PaddingVertical(4).PaddingHorizontal(6);
        var t = cell.Text(text).FontSize(8f).FontColor(color);
        if (bold) t.Bold();
        if (alignCenter) t.AlignCenter();
        else if (alignRight) t.AlignRight();
    }

    private static void AddStatusCell(TableDescriptor table, string statusLabel, string rowBg, bool isPass, bool isFail)
    {
        var pillBg = isPass ? "#DCFCE7" : (isFail ? "#FEE2E2" : "#FEF3C7");
        var pillFg = isPass ? "#166534" : (isFail ? "#991B1B" : "#92400E");

        table.Cell().Background(rowBg).Border(0.5f).BorderColor("#E2E8F0").PaddingVertical(4).PaddingHorizontal(4)
            .AlignMiddle().Background(pillBg).PaddingVertical(2).PaddingHorizontal(4)
            .AlignCenter().Text(statusLabel).FontSize(7.5f).Bold().FontColor(pillFg);
    }
}
