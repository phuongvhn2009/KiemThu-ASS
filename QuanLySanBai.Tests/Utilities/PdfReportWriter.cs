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
        var other = total - passed - failed;
        var groups = records
            .GroupBy(r => r.FixtureName)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .ToList();

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(28);
                page.DefaultTextStyle(x => x.FontSize(9.5f).FontColor("#1F2937"));

                page.Header().Column(col =>
                {
                    col.Item().Text("Test Report").FontSize(22).Bold().FontColor("#0F2233");
                    col.Item().Text($"QuanLySanBai.Tests | BaseUrl: {baseUrl} | Trình duyệt: {browser}")
                        .FontSize(9.5f).FontColor("#4B5563");
                    col.Item().Text($"Started: {startedAt:yyyy-MM-ddTHH:mm:ss} | Exported: {DateTime.Now:yyyy-MM-ddTHH:mm:ss}")
                        .FontSize(8.5f).FontColor("#6B7280");
                    col.Item().PaddingTop(8).LineHorizontal(1).LineColor("#E5E7EB");
                });

                page.Content().PaddingTop(12).Column(col =>
                {
                    col.Spacing(10);

                    col.Item().Row(row =>
                    {
                        row.Spacing(12);
                        row.RelativeItem().Background("#F3F4F6").Border(1).BorderColor("#E5E7EB").Padding(10).Column(c =>
                        {
                            c.Item().Text($"Test Classes ({groups.Count})").Bold().FontSize(10.5f);
                            c.Item().Text("Lớp kiểm thử trong lượt chạy").FontSize(9).FontColor("#4B5563");
                        });

                        row.RelativeItem().Background("#F3F4F6").Border(1).BorderColor("#E5E7EB").Padding(10).Column(c =>
                        {
                            c.Item().Text($"Test Cases ({total})").Bold().FontSize(10.5f);
                            c.Item().Text($"{passed} passed").FontSize(9).FontColor("#166534").Bold();
                            c.Item().Text($"{failed} failed").FontSize(9).FontColor("#991B1B").Bold();
                            c.Item().Text($"{other} other").FontSize(9).FontColor("#4B5563");
                        });
                    });

                    foreach (var group in groups)
                    {
                        col.Item().PaddingTop(6).Background("#E5E7EB").PaddingVertical(5).PaddingHorizontal(8)
                            .Text($"QuanLySanBai.Tests.Tests.{group.Key}").Bold().FontSize(10).FontColor("#111827");

                        foreach (var r in group)
                        {
                            var isPass = r.Status == "PASS";
                            var bg = isPass ? "#DCFCE7" : (r.Status == "FAIL" ? "#FEE2E2" : "#F3F4F6");
                            var border = isPass ? "#86EFAC" : (r.Status == "FAIL" ? "#FCA5A5" : "#D1D5DB");
                            var statusColor = isPass ? "#166534" : (r.Status == "FAIL" ? "#991B1B" : "#374151");
                            var statusLabel = isPass ? "Passed" : (r.Status == "FAIL" ? "Failed" : r.Status);
                            var sec = $"{r.DurationMs / 1000.0:F3} s";
                            var expected = string.IsNullOrWhiteSpace(r.ExpectedResult) ? r.Scenario : r.ExpectedResult;

                            col.Item().Background(bg).Border(1).BorderColor(border).Padding(8).Column(card =>
                            {
                                card.Spacing(2);
                                card.Item().Row(top =>
                                {
                                    top.RelativeItem().Text($"[{r.TestCode}] {r.TestName}").Bold().FontSize(9.5f).FontColor("#111827");
                                    top.ConstantItem(55).AlignRight().Text(statusLabel).Bold().FontSize(9).FontColor(statusColor);
                                    top.ConstantItem(55).AlignRight().Text(sec).FontSize(9).FontColor("#374151");
                                });

                                if (!string.IsNullOrWhiteSpace(expected))
                                {
                                    card.Item().Text($"Kết quả mong đợi: {expected}").FontSize(8.5f).FontColor("#374151");
                                }

                                if (!isPass && !string.IsNullOrWhiteSpace(r.ErrorMessage))
                                {
                                    card.Item().Text($"Lỗi NUnit: {r.ErrorMessage}").FontSize(8.5f).FontColor("#7F1D1D");
                                }
                            });
                        }
                    }
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Trang ").FontSize(8.5f).FontColor("#6B7280");
                    x.CurrentPageNumber().FontSize(8.5f).FontColor("#6B7280");
                    x.Span(" / ").FontSize(8.5f).FontColor("#6B7280");
                    x.TotalPages().FontSize(8.5f).FontColor("#6B7280");
                });
            });
        }).GeneratePdf(path);
    }
}
