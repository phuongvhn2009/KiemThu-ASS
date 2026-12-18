using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Pages;

public class RegisterPage : BasePage
{
    private readonly By registerForm = By.Id("registerForm");
    private readonly By hoVaTenInput = By.Id("HoVaTen");
    private readonly By soDienThoaiInput = By.Id("SoDienThoai");
    private readonly By emailInput = By.Id("Email");
    private readonly By passwordInput = By.Id("Password");
    private readonly By confirmPasswordInput = By.Id("ConfirmPassword");
    private readonly By submitButton = By.CssSelector("#registerForm button[type='submit']");

    public RegisterPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds) { }

    public RegisterPage MoTrang(string baseUrl)
    {
        Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Account/Register");
        TimHienThi(registerForm);
        return this;
    }

    public RegisterPage DienThongTinVaGui(
        string hoVaTen,
        string soDienThoai,
        string email,
        string password,
        string confirmPassword)
    {
        Nhap(hoVaTenInput, hoVaTen);
        Nhap(soDienThoaiInput, soDienThoai);
        Nhap(emailInput, email);
        Nhap(passwordInput, password);
        Nhap(confirmPasswordInput, confirmPassword);
        Bam(submitButton);
        return this;
    }

    public string LayLoiTruong(string tenTruong)
    {
        var fieldLocator = By.Id(tenTruong);
        var msgLocator = By.CssSelector($"[data-valmsg-for='{tenTruong}']");
        // Cuộn ngay về đúng ô nhập liệu trước khi đợi lỗi để ảnh chụp khi Fail luôn thấy rõ ô đang kiểm tra
        CuonToi(Driver.FindElements(fieldLocator).Count > 0 ? fieldLocator : msgLocator);

        var span = Wait.Until(d =>
        {
            var el = d.FindElement(msgLocator);
            return el.Displayed && !string.IsNullOrWhiteSpace(el.Text) ? el : null;
        });
        CuonToiPhanTu(span!);
        return span!.Text.Trim();
    }

    public bool DangOTrangDangKy() =>
        Url.Contains("/Account/Register", StringComparison.OrdinalIgnoreCase) && TonTaiVaHienThi(registerForm);
}
