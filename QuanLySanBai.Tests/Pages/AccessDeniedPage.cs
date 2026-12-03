using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Pages;

public class AccessDeniedPage : BasePage
{
    private readonly By deniedTitle = By.CssSelector("main h1");

    public AccessDeniedPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds) { }

    public AccessDeniedPage MoTrangAdminNguoiDung(string baseUrl)
    {
        Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Admin/Management/Users");
        ChoUrlChua("/Account/Denied");
        return this;
    }

    public bool DangBiTuChoiQuyen()
    {
        ChoUrlChua("/Account/Denied");
        return TimHienThi(deniedTitle).Displayed;
    }

    public string LayThongDiepTuChoi() => TimHienThi(deniedTitle).Text.Trim();
}
