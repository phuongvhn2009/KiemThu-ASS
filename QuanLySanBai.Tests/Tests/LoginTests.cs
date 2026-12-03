using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using QuanLySanBai.Tests.Pages;

namespace QuanLySanBai.Tests.Tests;

[TestFixture]
public class LoginTests
{
    private IWebDriver _driver = null!;
    private const string BaseUrl = "https://quanlysanbai-nhatphuong.xyz";

    [SetUp]
    public void SetUp()
    {
        var options = new ChromeOptions();
        options.AddArguments(
            "--headless=new",
            "--window-size=1440,1000",
            "--no-sandbox",
            "--disable-dev-shm-usage",
            "--incognito");
        _driver = new ChromeDriver(options);
    }

    [TearDown]
    public void TearDown()
    {
        try { _driver?.Quit(); }
        finally { _driver?.Dispose(); }
    }

    [Test]
    public void DangNhapThanhCong_ChuyenDenTrangChinhVaHienMenuKhachHang()
    {
        var courtsPage = new LoginPage(_driver)
            .MoTrang(BaseUrl)
            .DangNhapThanhCong("0991111103", "FDFA6A71E713FB94B527C660a!");

        Assert.That(courtsPage.DaDangNhap, Is.True);
        Assert.That(courtsPage.Url, Does.Contain("/Courts"));
        Assert.That(courtsPage.CoMenuLichDat(), Is.True);
        Assert.That(courtsPage.LayVaiTro(), Does.Contain("Khách hàng"));
    }

    [Test]
    public void DangNhapSaiMatKhau_HienThiThongBaoLoi()
    {
        var loginPage = new LoginPage(_driver)
            .MoTrang(BaseUrl)
            .DangNhap("0991111103", "SaiMatKhau123!");

        Assert.That(loginPage.Url, Does.Contain("/Account/Login"));
        Assert.That(loginPage.LayThongBaoLoi(), Does.Contain("Thông tin đăng nhập không hợp lệ"));
    }
}
