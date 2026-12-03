using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using QuanLySanBai.Tests.Pages;

namespace QuanLySanBai.Tests.Tests;

[TestFixture]
public class SmokeTests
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
    public void MoTrangChu_HienThiTieuDeTimSan()
    {
        var courtsPage = new CourtsPage(_driver).MoTrang(BaseUrl);

        Assert.That(courtsPage.Title, Does.Contain("Sân Bãi"));
        Assert.That(courtsPage.Url, Does.Contain("/Courts"));
        Assert.That(courtsPage.LayTieuDeTimSan(), Does.Contain("Chọn sân"));
    }
}
