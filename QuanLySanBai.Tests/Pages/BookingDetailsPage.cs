using System.Text.RegularExpressions;
using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Pages;

public class BookingDetailsPage : BasePage
{
    private readonly By pageHeading = By.CssSelector("main h1");
    private readonly By orderCodeElement = By.CssSelector("main p strong");
    private readonly By statusPill = By.CssSelector("main > div .sb-pill");
    private readonly By countdownElement = By.Id("countdown");
    private readonly By rescheduleLink = By.CssSelector("a[href*='/Bookings/DoiLich']");
    private readonly By payNowLink = By.CssSelector("a[href*='/ThanhToan']");
    private readonly By cancelForm = By.CssSelector("form[action*='/Bookings/Cancel']");
    private readonly By cancelReasonInput = By.CssSelector("form[action*='/Bookings/Cancel'] input[name='Reason']");
    private readonly By cancelSubmitButton = By.CssSelector("form[action*='/Bookings/Cancel'] button");
    private readonly By confirmModal = By.Id("sbConfirmModal");
    private readonly By confirmOkButton = By.Id("sbConfirmOk");

    public BookingDetailsPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds) { }

    public BookingDetailsPage ChoTaiXong()
    {
        ChoUrlChua("/Bookings/Details/");
        TimHienThi(pageHeading);
        return this;
    }

    public long LayOrderIdTuUrl()
    {
        var match = Regex.Match(Driver.Url, @"/Bookings/Details/(\d+)", RegexOptions.IgnoreCase);
        if (!match.Success)
            throw new InvalidOperationException($"Khong doc duoc orderId tu URL: {Driver.Url}");
        return long.Parse(match.Groups[1].Value);
    }

    public string LayMaDatSan() => TimHienThi(orderCodeElement).Text.Trim();

    public string LayTrangThaiDon() => TimHienThi(statusPill).Text.Trim();

    public bool CoDongHoGiuCho() => TonTaiVaHienThi(countdownElement);

    public bool CoNutDoiLich() => Driver.FindElements(rescheduleLink).Count > 0;

    public PaymentPage MoTrangThanhToan()
    {
        Bam(payNowLink);
        return new PaymentPage(Driver, TimeoutSeconds).ChoTaiXong();
    }

    public BookingDetailsPage MoTrangTheoId(string baseUrl, long orderId)
    {
        Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Bookings/Details/{orderId}");
        return ChoTaiXong();
    }

    public BookingDetailsPage HuyDonChuaThuTien(string lyDo)
    {
        var form = Driver.FindElement(cancelForm);
        if (!form.Displayed)
        {
            Bam(By.XPath("//form[contains(@action,'/Bookings/Cancel')]/ancestor::details/summary"));
        }

        Tim(cancelReasonInput);
        Nhap(cancelReasonInput, lyDo);
        Bam(cancelSubmitButton);

        ChoModalMo(confirmModal);
        Bam(confirmOkButton);

        Wait.Until(d => d.FindElement(statusPill).Text.Contains("Đã hủy", StringComparison.OrdinalIgnoreCase));
        return this;
    }
}
