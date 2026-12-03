using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace QuanLySanBai.Tests.Tests;

[TestFixture]
public class LoginTests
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
    public void DangNhapThanhCong_ChuyenDenTrangChinhVaHienMenuKhachHang()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/Account/Login");

        var loginInput = _wait.Until(d => d.FindElement(By.Id("Login")));
        loginInput.Clear();
        loginInput.SendKeys("0991111103");

        var passwordInput = _driver.FindElement(By.Id("Password"));
        passwordInput.Clear();
        passwordInput.SendKeys("FDFA6A71E713FB94B527C660a!");

        _driver.FindElement(By.CssSelector("main form button[type='submit']")).Click();

        var signedInBody = _wait.Until(d =>
        {
            var body = d.FindElement(By.TagName("body"));
            return body.GetAttribute("data-signed-in") == "true" ? body : null;
        });

        var bookingsLink = _wait.Until(d => d.FindElement(By.CssSelector("a[href='/Bookings']")));
        var roleLabel = _driver.FindElement(By.CssSelector(".role-label"));

        Assert.That(signedInBody!.GetAttribute("data-signed-in"), Is.EqualTo("true"));
        Assert.That(_driver.Url, Does.Contain("/Courts"));
        Assert.That(bookingsLink.Displayed, Is.True);
        Assert.That(roleLabel.Text, Does.Contain("Khách hàng"));
    }

    [Test]
    public void DangNhapSaiMatKhau_HienThiThongBaoLoi()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/Account/Login");

        var loginInput = _wait.Until(d => d.FindElement(By.Id("Login")));
        loginInput.Clear();
        loginInput.SendKeys("0991111103");

        var passwordInput = _driver.FindElement(By.Id("Password"));
        passwordInput.Clear();
        passwordInput.SendKeys("SaiMatKhau123!");

        _driver.FindElement(By.CssSelector("main form button[type='submit']")).Click();

        var errorAlert = _wait.Until(d =>
        {
            try
            {
                var el = d.FindElement(By.CssSelector("div[role='alert']"));
                return el.Displayed && !string.IsNullOrWhiteSpace(el.Text) ? el : null;
            }
            catch (NoSuchElementException)
            {
                return null;
            }
        });

        Assert.That(_driver.Url, Does.Contain("/Account/Login"));
        Assert.That(errorAlert!.Text, Does.Contain("Thông tin đăng nhập không hợp lệ"));
    }
}
