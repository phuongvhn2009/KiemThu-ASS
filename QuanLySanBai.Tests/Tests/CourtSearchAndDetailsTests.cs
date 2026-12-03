using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace QuanLySanBai.Tests.Tests;

[TestFixture]
public class CourtSearchAndDetailsTests
{
    private IWebDriver _driver = null!;
    private WebDriverWait _wait = null!;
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
        _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
        _wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    [TearDown]
    public void TearDown()
    {
        try
        {
            _driver?.Quit();
        }
        finally
        {
            _driver?.Dispose();
        }
    }

    [Test]
    public void LocSanTheoKhuVucKhongTonTai_HienThiTrangThaiRong()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/Courts");

        var areaInput = _wait.Until(d => d.FindElement(By.Id("filterArea")));
        areaInput.Clear();
        areaInput.SendKeys("KhongTonTaiXYZ999");

        _driver.FindElement(By.CssSelector("section.sb-search-hero button[type='submit']")).Click();

        var emptyState = _wait.Until(d =>
        {
            try
            {
                var el = d.FindElement(By.CssSelector(".empty-state"));
                return el.Displayed ? el : null;
            }
            catch (NoSuchElementException)
            {
                return null;
            }
        });

        Assert.That(emptyState!.Text, Does.Contain("Không có sân phù hợp"));
    }

    [Test]
    public void MoChiTietSanVaPhongToAnh_HienThiModalLightbox()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/Courts");

        var detailsLink = _wait.Until(d =>
        {
            var el = d.FindElement(By.CssSelector("article.sb-court-list-card a[href*='/Courts/Details/']"));
            return el.Displayed && el.Enabled ? el : null;
        });
        detailsLink!.Click();

        var stepper = _wait.Until(d =>
        {
            try
            {
                var el = d.FindElement(By.CssSelector(".booking-stepper"));
                return el.Displayed ? el : null;
            }
            catch (NoSuchElementException)
            {
                return null;
            }
        });
        Assert.That(stepper!.Text, Does.Contain("Chọn khung giờ"));

        var zoomTrigger = _wait.Until(d =>
        {
            var el = d.FindElement(By.Id("courtGalleryZoomTrigger"));
            return el.Displayed && el.Enabled ? el : null;
        });
        zoomTrigger!.Click();

        var openModal = _wait.Until(d =>
        {
            try
            {
                var modal = d.FindElement(By.Id("courtLightboxModal"));
                var cls = modal.GetAttribute("class") ?? "";
                return modal.Displayed && cls.Contains("show") ? modal : null;
            }
            catch (NoSuchElementException)
            {
                return null;
            }
        });
        Assert.That(openModal!.Displayed, Is.True);

        var closeButton = _wait.Until(d =>
        {
            var btn = d.FindElement(By.CssSelector("#courtLightboxModal .btn-close"));
            return btn.Displayed && btn.Enabled ? btn : null;
        });
        closeButton!.Click();

        var closed = _wait.Until(d =>
        {
            var modal = d.FindElement(By.Id("courtLightboxModal"));
            var cls = modal.GetAttribute("class") ?? "";
            return !cls.Contains("show") && !modal.Displayed;
        });
        Assert.That(closed, Is.True);
    }

    [Test]
    public void ChuaDangNhapTruyCapLichDat_ChuyenHuongVeDangNhap()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/Bookings");

        var redirected = _wait.Until(d => d.Url.Contains("/Account/Login", StringComparison.OrdinalIgnoreCase));
        Assert.That(redirected, Is.True);
    }
}
