using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace QuanLySanBai.Tests.Tests;

[TestFixture]
public class SmokeTests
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
            "--disable-dev-shm-usage");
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
    public void MoTrangChu_HienThiTieuDeTimSan()
    {
        _driver.Navigate().GoToUrl(BaseUrl);

        var heading = _wait.Until(d =>
        {
            var el = d.FindElement(By.Id("searchTitle"));
            return el.Displayed ? el : null;
        });

        Assert.That(_driver.Title, Does.Contain("Sân Bãi"));
        Assert.That(_driver.Url, Does.Contain("/Courts"));
        Assert.That(heading!.Text, Does.Contain("Chọn sân"));
    }
}
