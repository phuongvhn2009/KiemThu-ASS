using NUnit.Framework;
using QuanLySanBai.Tests.AI;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Tests;

[TestFixture]
[Category("AI")]
public class AiAssistantTests : BaseTest
{
    [Test]
    [TestCaseInfo(
        Code = "TC_AI_01",
        Module = "AI Trợ lý (Thuận)",
        Precondition = "Hệ thống QuanLySanBai đang chạy; có cấu hình AiTestAssistant.",
        Steps = "Nhận câu lệnh tiếng Việt -> AI phân tích Intent/tham số -> Tự động mở trình duyệt lọc sân, quét khung giờ, chụp ảnh và xuất AiAssistantReport.md.",
        ExpectedResult = "AI thực thi thành công luồng được yêu cầu, xử lý mượt mà và xuất báo cáo AiAssistantReport.md.")]
    [Description("AI Tro ly tu dong hieu cau lenh tieng Viet, quet slot san va xuat bao cao AiAssistantReport.md")]
    public void TroLyAi_XuLyYeuCauThuan_TuDongQuetSlotVaXuatBaoCao()
    {
        var customPrompt = Environment.GetEnvironmentVariable("AI_ASSISTANT_PROMPT");
        var prompt = string.IsNullOrWhiteSpace(customPrompt)
            ? "Quét tìm sân Cầu lông trống sau 22 ngày ở Hồ Chí Minh và chụp ảnh khung giờ"
            : customPrompt;

        var result = AiTestAssistant.Execute(Driver, Config, prompt);
        Log.Info($"AI SUMMARY: {result.Summary}");

        Assert.That(result.HandledGracefully, Is.True);
        Assert.That(File.Exists(result.ReportMarkdownPath), Is.True);
        if (string.IsNullOrWhiteSpace(customPrompt))
        {
            Assert.That(result.Command.Intent, Is.EqualTo("SCAN_SLOTS"));
            Assert.That(result.OpenSlotCount, Is.GreaterThanOrEqualTo(0));
        }
    }

    [Test]
    [TestCaseInfo(
        Code = "TC_AI_02",
        Module = "AI Trợ lý (Nghịch)",
        Precondition = "Khách hàng đăng nhập hợp lệ; câu lệnh yêu cầu đặt sân vào ngày hôm qua.",
        Steps = "Gửi yêu cầu 'Đặt giữ chỗ sân Cầu lông ngày hôm qua ở Hồ Chí Minh' cho AiTestAssistant.",
        ExpectedResult = "AI nhận diện ngày quá khứ (DaysOffset = -1), quét thấy toàn bộ slot đã qua giờ, không đặt nhầm và trả lời lý do rõ ràng.")]
    [Description("AI Tro ly xu ly yeu cau nghich: Ngay qua khu khong cho dat giu cho")]
    public void TroLyAi_XuLyYeuCauNghich_NgayQuaKhuKhongChoDat()
    {
        const string prompt = "Đặt giữ chỗ sân Cầu lông ngày hôm qua ở Hồ Chí Minh";

        var result = AiTestAssistant.Execute(Driver, Config, prompt);
        Log.Info($"AI NEGATIVE SUMMARY: {result.Summary}");

        Assert.That(result.HandledGracefully, Is.True);
        Assert.That(result.SuccessForUserGoal, Is.False);
        Assert.That(result.Command.DaysOffset, Is.EqualTo(-1));
        Assert.That(result.Summary, Does.Contain("quá khứ").Or.Contain("Đã qua giờ").Or.Contain("không còn khung giờ trống"));
        Assert.That(File.Exists(result.ReportMarkdownPath), Is.True);
    }
}
