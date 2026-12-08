using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using QuanLySanBai.Tests.Config;

namespace QuanLySanBai.Tests.AI;

public static class AiIntentParser
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };

    public static AiActionCommand Parse(string prompt, TestConfig config)
    {
        if (!string.IsNullOrWhiteSpace(config.GeminiApiKey))
        {
            var gemini = TryParseWithGemini(prompt, config.GeminiApiKey!, config.GeminiModel);
            if (gemini is not null)
                return gemini;
        }

        return ParseOfflineVietnamese(prompt);
    }

    private static AiActionCommand? TryParseWithGemini(string prompt, string apiKey, string model)
    {
        try
        {
            var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";
            var systemInstruction = """
                Ban la bo phan tich yeu cau cho he thong QuanLySanBai. Hay chuyen cau lenh tieng Viet thanh JSON hop le gom cac truong:
                - intent: mot trong ["SCAN_SLOTS", "BOOK_HOLD_DEMO", "INSPECT_ADMIN", "INSPECT_COSO", "ANALYZE_REPORT"]
                - sportName: ten mon the thao neu co (vi du "Cầu lông", "Bóng đá", "Pickleball", "Tennis"), hoac null
                - area: khu vuc neu co (vi du "Hồ Chí Minh", "Hà Nội"), hoac null
                - daysOffset: so nguyen lech ngay so voi hom nay ("hôm qua" = -1, "hôm nay" = 0, "ngày mai" = 1, mac dinh 22)
                - cancelAfterHold: boolean (mac dinh true, chi false neu yeu cau ghi ro khong huy)
                - reasoning: giai thich ngan bang tieng Viet
                """;

            var body = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = $"{systemInstruction}\n\nYeu cau nguoi dung: {prompt}" }
                        }
                    }
                },
                generationConfig = new
                {
                    responseMimeType = "application/json"
                }
            };

            using var resp = Http.PostAsJsonAsync(endpoint, body).GetAwaiter().GetResult();
            if (!resp.IsSuccessStatusCode) return null;

            using var doc = JsonDocument.Parse(resp.Content.ReadAsStringAsync().GetAwaiter().GetResult());
            var text = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            if (string.IsNullOrWhiteSpace(text)) return null;

            using var parsed = JsonDocument.Parse(text);
            var root = parsed.RootElement;
            var intent = root.TryGetProperty("intent", out var iEl) ? iEl.GetString() ?? "SCAN_SLOTS" : "SCAN_SLOTS";
            var sport = root.TryGetProperty("sportName", out var sEl) && sEl.ValueKind == JsonValueKind.String ? sEl.GetString() : null;
            var area = root.TryGetProperty("area", out var aEl) && aEl.ValueKind == JsonValueKind.String ? aEl.GetString() : null;
            var days = root.TryGetProperty("daysOffset", out var dEl) && dEl.ValueKind == JsonValueKind.Number ? dEl.GetInt32() : 22;
            var cancel = !root.TryGetProperty("cancelAfterHold", out var cEl) || cEl.ValueKind != JsonValueKind.False;
            var reasoning = root.TryGetProperty("reasoning", out var rEl) ? rEl.GetString() ?? "Phân tích qua Gemini API" : "Phân tích qua Gemini API";

            return new AiActionCommand(intent, sport, area, days, cancel, reasoning, UsedGeminiApi: true);
        }
        catch
        {
            return null;
        }
    }

    public static AiActionCommand ParseOfflineVietnamese(string prompt)
    {
        var lower = (prompt ?? "").ToLowerInvariant();

        string intent;
        if (lower.Contains("phân tích") || lower.Contains("phan tich") || lower.Contains("báo cáo") || lower.Contains("bao cao") || lower.Contains("log"))
            intent = "ANALYZE_REPORT";
        else if (lower.Contains("admin") || lower.Contains("quản trị") || lower.Contains("quan tri"))
            intent = "INSPECT_ADMIN";
        else if (lower.Contains("chủ sân") || lower.Contains("chu san") || lower.Contains("cơ sở") || lower.Contains("co so"))
            intent = "INSPECT_COSO";
        else if (lower.Contains("đặt") || lower.Contains("dat ") || lower.Contains("giữ chỗ") || lower.Contains("giu cho"))
            intent = "BOOK_HOLD_DEMO";
        else
            intent = "SCAN_SLOTS";

        string? sport = null;
        if (lower.Contains("cầu lông") || lower.Contains("cau long")) sport = "Cầu lông";
        else if (lower.Contains("bóng đá") || lower.Contains("bong da")) sport = "Bóng đá";
        else if (lower.Contains("pickleball")) sport = "Pickleball";
        else if (lower.Contains("tennis")) sport = "Tennis";
        else if (lower.Contains("bóng rổ") || lower.Contains("bong ro")) sport = "Bóng rổ";
        else
        {
            var customSport = Regex.Match(prompt ?? "", @"môn\s+([^\d,;.\n]+?)(?=\s+(?:ở|tai|tại|ngày|ngay|trống|trong|hôm|hom|sau|$))", RegexOptions.IgnoreCase);
            if (customSport.Success)
                sport = customSport.Groups[1].Value.Trim();
        }

        string? area = null;
        if (lower.Contains("hồ chí minh") || lower.Contains("ho chi minh") || lower.Contains("hcm") || lower.Contains("sài gòn"))
            area = "Hồ Chí Minh";
        else if (lower.Contains("hà nội") || lower.Contains("ha noi"))
            area = "Hà Nội";
        else if (lower.Contains("đà nẵng") || lower.Contains("da nang"))
            area = "Đà Nẵng";

        var daysOffset = 22;
        if (lower.Contains("hôm qua") || lower.Contains("hom qua"))
            daysOffset = -1;
        else if (lower.Contains("hôm nay") || lower.Contains("hom nay"))
            daysOffset = 0;
        else if (lower.Contains("ngày mai") || lower.Contains("ngay mai"))
            daysOffset = 1;
        else if (lower.Contains("ngày mốt") || lower.Contains("ngay mot"))
            daysOffset = 2;
        else
        {
            var pastMatch = Regex.Match(lower, @"(\d+)\s*ngày\s*trước");
            var futureMatch = Regex.Match(lower, @"(?:sau|tới|toi)\s*(\d+)\s*ngày|(\d+)\s*ngày\s*(?:tới|toi|nữa|nua)");
            if (pastMatch.Success && int.TryParse(pastMatch.Groups[1].Value, out var pastDays))
                daysOffset = -pastDays;
            else if (futureMatch.Success)
            {
                var numStr = !string.IsNullOrEmpty(futureMatch.Groups[1].Value)
                    ? futureMatch.Groups[1].Value
                    : futureMatch.Groups[2].Value;
                if (int.TryParse(numStr, out var futureDays))
                    daysOffset = futureDays;
            }
        }

        var cancelAfterHold = !(lower.Contains("không hủy") || lower.Contains("khong huy"));
        var reasoning = $"Bộ phân tích NLP tiếng Việt nhận diện intent={intent}, môn={sport ?? "Tất cả"}, khu vực={area ?? "Tất cả"}, lệch ngày={daysOffset}.";

        return new AiActionCommand(intent, sport, area, daysOffset, cancelAfterHold, reasoning, UsedGeminiApi: false);
    }
}
