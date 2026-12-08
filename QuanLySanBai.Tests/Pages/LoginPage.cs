using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Pages;

public class LoginPage : BasePage
{
    private readonly By loginInput = By.Id("Login");
    private readonly By passwordInput = By.Id("Password");
    private readonly By submitButton = By.CssSelector("main form button[type='submit']");
    private readonly By errorAlert = By.CssSelector("div[role='alert']");
    private readonly By registerLink = By.CssSelector("a[href*='/Account/Register']");

    public LoginPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds) { }

    public LoginPage MoTrang(string baseUrl)
    {
        Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Account/Login");
        Tim(loginInput);
        return this;
    }

    public LoginPage DangNhap(string login, string password)
    {
        var oldButton = Tim(submitButton);
        Nhap(loginInput, login);
        Nhap(passwordInput, password);
        oldButton.Click();
        ChoTaiLai(oldButton);
        return this;
    }

    public CourtsPage DangNhapThanhCong(string login, string password)
    {
        DangNhap(login, password);
        ChoUrlChua("/Courts");
        return new CourtsPage(Driver, TimeoutSeconds);
    }

    public void DangNhapTheoVaiTro(string login, string password, string expectedUrlPart)
    {
        DangNhap(login, password);
        ChoUrlChua(expectedUrlPart);
    }

    public string LayThongBaoLoi()
    {
        var alert = Wait.Until(d =>
        {
            var el = d.FindElement(errorAlert);
            return el.Displayed && !string.IsNullOrWhiteSpace(el.Text) ? el : null;
        });
        return alert!.Text.Trim();
    }

    public bool DangOTrangDangNhap()
    {
        ChoUrlChua("/Account/Login");
        return Tim(loginInput).Displayed && TonTaiVaHienThi(registerLink);
    }
}
