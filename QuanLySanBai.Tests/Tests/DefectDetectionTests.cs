using NUnit.Framework;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Tests;

[TestFixture]
[Category("DemoFail")]
[Category("BugReport")]
public class DefectDetectionTests : BaseTest
{
    [Test]
    [TestCaseInfo(
        Code = "TC_BUG_01",
        Module = "Tìm kiếm sân (Phát hiện Bug)",
        Precondition = "Web QuanLySanBai đang chạy; có sân tại khu vực 'Hồ Chí Minh'.",
        Steps = "Mở /Courts, nhập từ khóa khu vực có khoảng trắng đầu/cuối '  Hồ Chí Minh  ' và bấm Tìm sân.",
        ExpectedResult = "Hệ thống tự động Trim() khoảng trắng thừa (giống ô Đăng nhập & Admin) và trả về danh sách sân tại Hồ Chí Minh (> 0 sân).")]
    [Description("Phat hien Bug UX: O tim kiem khu vuc chua Trim() khoang trang dau/cuoi")]
    public void TimSan_KhuVucCoKhoangTrangDauCuoi_KyVongTuDongTrimVaTimThaySan()
    {
        CourtsPage.MoTrang(Config.BaseUrl)
            .TimSan(monTheThao: null, khuVuc: "  Hồ Chí Minh  ");

        Assert.That(
            CourtsPage.DemSoSan(),
            Is.GreaterThan(0),
            "BUG UX: O tim kiem Khu vuc tren /Courts chua Trim() khoang trang dau/cuoi nen '  Hồ Chí Minh  ' tra ve 0 san.");
    }

    [Test]
    [TestCaseInfo(
        Code = "TC_BUG_02",
        Module = "Đăng ký (Phát hiện Bug)",
        Precondition = "Mở trang /Account/Register ở trạng thái chưa đăng nhập.",
        Steps = "Nhập Họ và tên toàn ký tự đặc biệt & số '@@@ 12345 ###' (kèm SĐT '099' để không tạo user rác trên DB), điền các trường còn lại và bấm Đăng ký.",
        ExpectedResult = "Trường Họ và tên phải hiển thị thông báo lỗi không chấp nhận ký tự đặc biệt/chữ số.")]
    [Description("Phat hien Bug Validation: Truong HoVaTen chap nhan ky tu dac biet '@@@ 12345 ###'")]
    public void DangKy_HoVaTenToanKyTuDacBiet_KyVongBaoLoiValidationHoTen()
    {
        var registerPage = new RegisterPage(Driver, Config.TimeoutSeconds)
            .MoTrang(Config.BaseUrl)
            .DienThongTinVaGui("@@@ 12345 ###", "099", "kiemthu.bug02@gmail.com", "Abcd1234!", "Abcd1234!");

        Assert.That(registerPage.DangOTrangDangKy(), Is.True);
        Assert.That(
            registerPage.LayLoiTruong("HoVaTen"),
            Is.Not.Empty,
            "BUG Validation: Truong HoVaTen chap nhan chuoi toan ky tu dac biet '@@@ 12345 ###' ma khong bao loi.");
    }
}
