using NUnit.Framework;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Data;
using QuanLySanBai.Tests.Pages;

namespace QuanLySanBai.Tests.Tests;

[TestFixture]
[Category("Login")]
public class LoginTests : BaseTest
{
    [Test, TestCaseSource(typeof(TestDataReader), nameof(TestDataReader.LoadLoginCases))]
    [Description("Kiem thu dang nhap Data-Driven voi ca thuong, ca bien va ca loi")]
    public void DangNhap_DataDriven(LoginCase data)
    {
        var login = data.ExpectSuccess && !string.IsNullOrWhiteSpace(Config.UserLoginOverride)
            ? Config.UserLoginOverride!
            : data.Login;
        var password = data.ExpectSuccess && !string.IsNullOrWhiteSpace(Config.UserPasswordOverride)
            ? Config.UserPasswordOverride!
            : data.Password;

        LoginPage.MoTrang(Config.BaseUrl);

        if (data.ExpectSuccess)
        {
            var courts = LoginPage.DangNhapThanhCong(login, password);
            Assert.That(courts.DaDangNhap, Is.True);
            Assert.That(courts.Url, Does.Contain("/Courts"));
            Assert.That(courts.CoMenuLichDat(), Is.True);
            Assert.That(courts.LayVaiTro(), Does.Contain("Khách hàng"));
        }
        else
        {
            LoginPage.DangNhap(login, password);
            Assert.That(LoginPage.Url, Does.Contain("/Account/Login"));
            Assert.That(LoginPage.LayThongBaoLoi(), Does.Contain(data.ExpectedErrorContains).IgnoreCase);
        }
    }

    [Test]
    [Category("Security")]
    [Description("Kiem tra khach hang khong the truy cap trang quan tri /Admin/Management/Users")]
    public void KhachHangTruyCapTrangAdmin_BiTuChoiQuyen()
    {
        var login = !string.IsNullOrWhiteSpace(Config.UserLoginOverride)
            ? Config.UserLoginOverride!
            : Config.CustomerLogin;
        var password = !string.IsNullOrWhiteSpace(Config.UserPasswordOverride)
            ? Config.UserPasswordOverride!
            : Config.CustomerPassword;

        LoginPage.MoTrang(Config.BaseUrl)
            .DangNhapThanhCong(login, password);

        var deniedPage = new AccessDeniedPage(Driver, Config.TimeoutSeconds)
            .MoTrangAdminNguoiDung(Config.BaseUrl);

        Assert.That(deniedPage.DangBiTuChoiQuyen(), Is.True);
        Assert.That(deniedPage.LayThongDiepTuChoi(), Does.Contain("chưa có quyền"));
    }
}
