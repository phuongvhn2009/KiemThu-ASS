using System.Reflection;
using System.Text.RegularExpressions;

namespace QuanLySanBai.Tests.Utilities;

[AttributeUsage(AttributeTargets.Method)]
public sealed class TestCaseInfoAttribute : Attribute
{
    public string Code { get; set; } = "";
    public string Module { get; set; } = "";
    public string Precondition { get; set; } = "";
    public string Steps { get; set; } = "";
    public string ExpectedResult { get; set; } = "";
}

public record TestCaseMetadata(
    string Code,
    string Module,
    string Precondition,
    string Steps,
    string ExpectedResult);

public static class TestCaseCatalog
{
    public static TestCaseMetadata Resolve(
        MethodInfo? method,
        string testName,
        string fixtureName,
        string categories,
        string fallbackDescription)
    {
        var attr = method?.GetCustomAttribute<TestCaseInfoAttribute>();
        if (attr is not null)
        {
            return new TestCaseMetadata(
                Code: string.IsNullOrWhiteSpace(attr.Code) ? FallbackCode(fixtureName, testName) : attr.Code,
                Module: string.IsNullOrWhiteSpace(attr.Module) ? FallbackModule(fixtureName, categories) : attr.Module,
                Precondition: string.IsNullOrWhiteSpace(attr.Precondition) ? "Web QuanLySanBai đang hoạt động." : attr.Precondition,
                Steps: string.IsNullOrWhiteSpace(attr.Steps) ? $"Thực thi kịch bản {testName}." : attr.Steps,
                ExpectedResult: string.IsNullOrWhiteSpace(attr.ExpectedResult) ? fallbackDescription : attr.ExpectedResult);
        }

        if (testName.StartsWith("DangNhap_DataDriven", StringComparison.Ordinal))
        {
            var caseId = ExtractCaseId(testName, "LOGIN");
            var isPassCase = caseId is "LOGIN_01" or "LOGIN_02" or "LOGIN_03";
            return new TestCaseMetadata(
                Code: $"TC_{caseId}",
                Module: "Đăng nhập",
                Precondition: "Web QuanLySanBai đang chạy; dữ liệu từ Data/login-cases.json (hoặc SQL Server).",
                Steps: "Mở /Account/Login, nhập tài khoản & mật khẩu theo ca dữ liệu rồi bấm Đăng nhập.",
                ExpectedResult: isPassCase
                    ? "Đăng nhập thành công, chuyển về /Courts, hiển thị vai trò Khách hàng và menu Lịch đặt."
                    : "Ở lại /Account/Login và hiển thị cảnh báo lỗi xác thực tương ứng.");
        }

        if (testName.StartsWith("TimSan_DataDriven", StringComparison.Ordinal))
        {
            var caseId = ExtractCaseId(testName, "SEARCH");
            var expectEmpty = testName.Contains("Bien_KhoangTrang", StringComparison.OrdinalIgnoreCase)
                || testName.Contains("Loi_", StringComparison.OrdinalIgnoreCase);
            return new TestCaseMetadata(
                Code: $"TC_{caseId}",
                Module: "Tìm kiếm sân",
                Precondition: "Web QuanLySanBai đang chạy; dữ liệu từ Data/court-search-cases.json (hoặc SQL Server).",
                Steps: "Mở /Courts, chọn môn thể thao, nhập khu vực, chọn ngày và bấm Tìm sân.",
                ExpectedResult: expectEmpty
                    ? "Hiển thị trạng thái rỗng 'Không có sân phù hợp'."
                    : "Hiển thị danh sách thẻ sân khớp bộ lọc (> 0 sân).");
        }

        if (testName.StartsWith("DangKy_KiemThuValidation", StringComparison.Ordinal))
        {
            var caseId = ExtractCaseId(testName, "REG");
            return new TestCaseMetadata(
                Code: $"TC_{caseId}",
                Module: "Đăng ký tài khoản",
                Precondition: "Mở form /Account/Register ở trạng thái chưa đăng nhập.",
                Steps: "Điền Họ tên, SĐT, Email, Mật khẩu, Xác nhận mật khẩu theo ca kiểm thử biên/lỗi từ Data/register-validation-cases.json và bấm Đăng ký.",
                ExpectedResult: "Ở lại /Account/Register và hiển thị đúng thông báo lỗi validation tại trường mục tiêu.");
        }

        return testName switch
        {
            "MoTrangChu_HienThiTieuDeTimSan" => new TestCaseMetadata(
                "TC_SMOKE_01",
                "Website khách (Smoke)",
                "Web QuanLySanBai đang hoạt động.",
                "Mở trang chủ BaseUrl trên trình duyệt.",
                "Tự động điều hướng đến /Courts, tiêu đề chứa 'Sân Bãi' và hiển thị khu vực 'Chọn sân'."),

            "KhachHangTruyCapTrangAdmin_BiTuChoiQuyen" => new TestCaseMetadata(
                "TC_SEC_01",
                "Phân quyền",
                "Tài khoản khách hàng hợp lệ đã được khởi tạo.",
                "Đăng nhập tài khoản Khách hàng, sau đó truy cập trực tiếp URL /Admin/Management/Users.",
                "Hệ thống chặn quyền (403), chuyển về /Account/Denied với thông báo 'chưa có quyền'."),

            "MoChiTietSanVaPhongToAnh_HienThiModalLightbox" => new TestCaseMetadata(
                "TC_COURT_DETAIL_01",
                "Chi tiết sân",
                "Trang /Courts có ít nhất 1 sân đang mở.",
                "Mở sân đầu tiên từ /Courts, kiểm tra stepper & khung giờ, bấm phóng to ảnh sân rồi đóng modal Lightbox.",
                "Hiển thị stepper 'Chọn khung giờ', danh sách slot > 0, modal Lightbox mở và đóng mượt mà."),

            "ChuaDangNhapTruyCapLichDat_ChuyenHuongVeDangNhap" => new TestCaseMetadata(
                "TC_SEC_02",
                "Phân quyền",
                "Trình duyệt ẩn danh chưa đăng nhập.",
                "Truy cập trực tiếp đường dẫn /Bookings.",
                "Hệ thống yêu cầu xác thực và chuyển hướng về trang /Account/Login."),

            _ => new TestCaseMetadata(
                FallbackCode(fixtureName, testName),
                FallbackModule(fixtureName, categories),
                "Web QuanLySanBai đang chạy.",
                $"Thực thi kịch bản {testName}.",
                string.IsNullOrWhiteSpace(fallbackDescription) ? "Thực thi thành công theo kịch bản." : fallbackDescription)
        };
    }

    private static string ExtractCaseId(string testName, string prefix)
    {
        var match = Regex.Match(testName, $@"({prefix}_\d+)", RegexOptions.IgnoreCase);
        return match.Success ? match.Groups[1].Value.ToUpperInvariant() : prefix;
    }

    private static string FallbackCode(string fixtureName, string testName)
    {
        var stem = fixtureName.Replace("Tests", "", StringComparison.OrdinalIgnoreCase);
        return $"TC_{stem.ToUpperInvariant()}";
    }

    private static string FallbackModule(string fixtureName, string categories)
        => string.IsNullOrWhiteSpace(categories) ? fixtureName : categories;
}
