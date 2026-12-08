using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Pages;

public class BookingsPage : BasePage
{
    private readonly By pageHeading = By.CssSelector(".page-heading h1");
    private readonly By orderCards = By.CssSelector("main article.card");

    public BookingsPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds) { }

    public BookingsPage MoTrang(string baseUrl)
    {
        Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Bookings");
        return this;
    }

    public BookingsPage ChoTaiXong()
    {
        ChoUrlChua("/Bookings");
        TimHienThi(pageHeading);
        return this;
    }

    public string LayTieuDeTrang() => TimHienThi(pageHeading).Text.Trim();

    public int DemSoDon() => Driver.FindElements(orderCards).Count;

    public bool CoMaDon(string maDatSan)
        => Driver.FindElements(By.XPath($"//main//a[normalize-space()='{maDatSan}']")).Count > 0;
}
