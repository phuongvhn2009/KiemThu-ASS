using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using QuanLySanBai.Tests.Pages;

namespace QuanLySanBai.Tests.Tests;

[TestFixture]
public class CourtSearchAndDetailsTests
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
    public void LocSanTheoKhuVucKhongTonTai_HienThiTrangThaiRong()
    {
        var courtsPage = new CourtsPage(_driver)
            .MoTrang(BaseUrl)
            .TimSan(null, "KhongTonTaiXYZ999");

        Assert.That(courtsPage.CoTrangThaiRong(), Is.True);
        Assert.That(courtsPage.LayThongBaoRong(), Does.Contain("Không có sân phù hợp"));
    }

    [Test]
    public void MoChiTietSanVaPhongToAnh_HienThiModalLightbox()
    {
        var detailsPage = new CourtsPage(_driver)
            .MoTrang(BaseUrl)
            .MoChiTietSanDauTien();

        Assert.That(detailsPage.LayNoiDungStepper(), Does.Contain("Chọn khung giờ"));
        Assert.That(detailsPage.MoLightboxAnh(), Is.True);
        Assert.That(detailsPage.DongLightboxAnh(), Is.True);
    }

    [Test]
    public void ChuaDangNhapTruyCapLichDat_ChuyenHuongVeDangNhap()
    {
        new BookingsPage(_driver).MoTrang(BaseUrl);
        var loginPage = new LoginPage(_driver);

        Assert.That(loginPage.DangOTrangDangNhap(), Is.True);
    }
}
