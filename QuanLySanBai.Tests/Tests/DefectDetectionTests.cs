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
        Module = "Đăng ký (Phát hiện Bug i18n)",
        Precondition = "Mở trang /Account/Register ở trạng thái chưa đăng nhập.",
        Steps = "Điền Họ tên, SĐT, Gmail và Mật khẩu hợp lệ; bỏ trống ô Xác nhận mật khẩu rồi bấm Đăng ký.",
        ExpectedResult = "Thông báo lỗi bắt buộc ở trường ConfirmPassword phải hiển thị hoàn toàn bằng tiếng Việt (không lẫn chuỗi mặc định tiếng Anh 'field is required').")]
    [Description("Phat hien Bug UI/i18n: Thong bao bo trong Xac nhan mat khau bi lan tieng Anh 'The Xác nhận mật khẩu field is required.'")]
    public void DangKy_BoTrongXacNhanMatKhau_KyVongThongBaoTiengViet()
    {
        var registerPage = new RegisterPage(Driver, Config.TimeoutSeconds)
            .MoTrang(Config.BaseUrl)
            .DienThongTinVaGui("Nguyen Van A", "0912345678", "kiemthu.bug01@gmail.com", "Abcd1234!", "");

        Assert.That(registerPage.DangOTrangDangKy(), Is.True);
        var msg = registerPage.LayLoiTruong("ConfirmPassword");
        Assert.That(
            msg,
            Does.Not.Contain("field is required").IgnoreCase,
            $"BUG UI/i18n: Truong ConfirmPassword hien thi thong bao lan tieng Anh: '{msg}'.");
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
