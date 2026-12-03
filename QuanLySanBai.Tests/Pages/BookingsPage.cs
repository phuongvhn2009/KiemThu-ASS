using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Pages;

public class BookingsPage : BasePage
{
    private readonly By pageHeading = By.CssSelector(".page-heading h1");

    public BookingsPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds) { }

    public void MoTrang(string baseUrl)
    {
        Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Bookings");
    }

    public string LayTieuDeTrang() => TimHienThi(pageHeading).Text.Trim();
}
