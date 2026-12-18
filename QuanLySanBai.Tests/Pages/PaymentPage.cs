using OpenQA.Selenium;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Pages;

public class PaymentPage : BasePage
{
    private readonly By pageHeading = By.CssSelector("main h1");
    private readonly By checkoutPanel = By.Id("checkoutPanel");
    private readonly By qrSubmitButton = By.Id("qrSubmitBtn");
    private readonly By qrCard = By.Id("qrCard");
    private readonly By counterPayBox = By.Id("counterPayBox");

    public PaymentPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds) { }

    public PaymentPage ChoTaiXong()
    {
        ChoUrlChua("/ThanhToan");
        TimHienThi(checkoutPanel);
        return this;
    }

    public string LayTieuDe() => TimHienThi(pageHeading).Text.Trim();

    public bool CoPhuongThuc(string methodValue)
        => Driver.FindElements(By.CssSelector($"input[name='coMethod'][value='{methodValue}']")).Count > 0;

    public bool SePayDaCauHinh()
        => Driver.FindElements(By.XPath("//div[contains(@class,'alert-warning') and contains(.,'SePay:AccountNumber')]")).Count == 0;

    public BookingDetailsPage ThucHienBuocThanhToanHoacGiuQuay()
    {
        if (SePayDaCauHinh())
        {
            Bam(qrSubmitButton);
            ChoUrlChua("/ThanhToan/Qr/");
            TimHienThi(qrCard);
            ScreenshotHelper.CaptureSlotScan(Driver, "ThanhToan_VietQR");
            Bam(By.CssSelector("main a[href*='/Bookings/Details/']"));
            return new BookingDetailsPage(Driver, TimeoutSeconds).ChoTaiXong();
        }

        var counterRadio = Driver.FindElement(By.CssSelector("input[name='coMethod'][value='QUAY']"));
        ((IJavaScriptExecutor)Driver).ExecuteScript(
            "arguments[0].checked = true; arguments[0].dispatchEvent(new Event('change', { bubbles: true }));",
            counterRadio);
        TimHienThi(counterPayBox);
        Bam(By.CssSelector("#counterPayBox a[href*='/Bookings/Details/']"));
        return new BookingDetailsPage(Driver, TimeoutSeconds).ChoTaiXong();
    }
}
