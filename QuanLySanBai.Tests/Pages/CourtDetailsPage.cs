using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Pages;

public class CourtDetailsPage : BasePage
{
    private readonly By bookingStepper = By.CssSelector(".booking-stepper");
    private readonly By courtHeading = By.CssSelector("main h1");
    private readonly By datePills = By.CssSelector(".date-strip a.date-pill");
    private readonly By slotCards = By.CssSelector("article.slot-card");
    private readonly By zoomTrigger = By.Id("courtGalleryZoomTrigger");
    private readonly By lightboxModal = By.Id("courtLightboxModal");
    private readonly By lightboxCloseButton = By.CssSelector("#courtLightboxModal .btn-close");

    public CourtDetailsPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds) { }

    public CourtDetailsPage ChoTaiXong()
    {
        ChoUrlChua("/Courts/Details/");
        TimHienThi(bookingStepper);
        return this;
    }

    public string LayTenSan() => TimHienThi(courtHeading).Text.Trim();

    public string LayNoiDungStepper() => TimHienThi(bookingStepper).Text.Trim();

    public int DemSoKhungGio() => Driver.FindElements(slotCards).Count;

    public CourtDetailsPage ChonNgayNhanh(int index)
    {
        var pills = Driver.FindElements(datePills);
        if (index >= 0 && index < pills.Count)
            pills[index].Click();
        TimHienThi(bookingStepper);
        return this;
    }

    public bool MoLightboxAnh()
    {
        Bam(zoomTrigger);
        ChoModalMo(lightboxModal);
        return TonTaiVaHienThi(lightboxModal);
    }

    public bool DongLightboxAnh()
    {
        Bam(lightboxCloseButton);
        ChoModalDong(lightboxModal);
        return !TonTaiVaHienThi(lightboxModal);
    }
}
