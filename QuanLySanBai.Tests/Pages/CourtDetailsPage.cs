using System.Text.RegularExpressions;
using OpenQA.Selenium;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Pages;

public record ScannedSlotInfo(
    string TimeRange,
    string Status,
    string PriceText,
    bool CanBook,
    string? SlotId);

public class CourtDetailsPage : BasePage
{
    private readonly By bookingStepper = By.CssSelector(".booking-stepper");
    private readonly By courtHeading = By.CssSelector("main h1");
    private readonly By datePills = By.CssSelector(".date-strip a.date-pill");
    private readonly By slotCards = By.CssSelector("article.slot-card");
    private readonly By openBookingButtons = By.CssSelector("button[data-open-booking]");
    private readonly By loginToBookLinks = By.CssSelector("article.slot-card a[href*='/Account/Login']");
    private readonly By bookingModal = By.Id("bookingModal");
    private readonly By bookingPaymentChoiceInput = By.Id("bmPaymentChoice");
    private readonly By bookingNoteInput = By.Id("bmNote");
    private readonly By bookingSubmitButton = By.Id("bmSubmitBtn");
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

    public long LayCourtIdTuUrl()
    {
        var match = Regex.Match(Driver.Url, @"/Courts/Details/(\d+)", RegexOptions.IgnoreCase);
        if (!match.Success)
            throw new InvalidOperationException($"Khong doc duoc courtId tu URL: {Driver.Url}");
        return long.Parse(match.Groups[1].Value);
    }

    public CourtDetailsPage MoTheoNgay(string baseUrl, long courtId, DateOnly date)
    {
        Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Courts/Details/{courtId}?date={date:yyyy-MM-dd}");
        return ChoTaiXong();
    }

    public IReadOnlyList<ScannedSlotInfo> QuetDanhSachSlot(string? chupAnhVoiNhan = null)
    {
        var cards = Driver.FindElements(slotCards);
        var list = new List<ScannedSlotInfo>(cards.Count);

        foreach (var card in cards)
        {
            var time = card.FindElements(By.CssSelector("h2")).FirstOrDefault()?.Text.Trim() ?? "";
            var status = card.FindElements(By.CssSelector(".sb-pill")).FirstOrDefault()?.Text.Trim() ?? "";
            var price = card.FindElements(By.CssSelector(".sb-price")).FirstOrDefault()?.Text.Trim() ?? "";
            var bookBtns = card.FindElements(By.CssSelector("button[data-open-booking]"));
            var cls = card.GetAttribute("class") ?? "";
            var isOpen = bookBtns.Count > 0 || cls.Contains("is-open", StringComparison.OrdinalIgnoreCase);
            var slotId = bookBtns.FirstOrDefault()?.GetAttribute("data-slot-id");
            list.Add(new ScannedSlotInfo(time, status, price, isOpen, slotId));
        }

        if (!string.IsNullOrWhiteSpace(chupAnhVoiNhan))
            ScreenshotHelper.CaptureSlotScan(Driver, chupAnhVoiNhan);

        return list;
    }

    public (DateOnly FoundDate, ScannedSlotInfo Slot)? TimNgayCoSlotTrong(
        string baseUrl,
        int startOffsetDays = 4,
        int maxOffsetDays = 20)
    {
        var courtId = LayCourtIdTuUrl();
        for (var offset = startOffsetDays; offset <= maxOffsetDays; offset++)
        {
            var date = DateOnly.FromDateTime(DateTime.Today.AddDays(offset));
            MoTheoNgay(baseUrl, courtId, date);
            var slots = QuetDanhSachSlot();
            var open = slots.FirstOrDefault(s => s.CanBook);
            if (open is not null)
            {
                ScreenshotHelper.CaptureSlotScan(Driver, $"San{courtId}_{date:yyyyMMdd}");
                return (date, open);
            }
        }

        return null;
    }

    public bool CoNutDangNhapDeDat()
        => Driver.FindElements(loginToBookLinks).Count > 0 && Driver.FindElements(openBookingButtons).Count == 0;

    public LoginPage BamDangNhapDeDatDauTien()
    {
        var link = Driver.FindElements(loginToBookLinks).FirstOrDefault()
            ?? throw new InvalidOperationException("Khong tim thay nut Dang nhap de dat san.");
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", link);
        link.Click();
        ChoUrlChua("/Account/Login");
        return new LoginPage(Driver, TimeoutSeconds);
    }

    public BookingDetailsPage DatSlotTrongDauTienTaiQuay(string? ghiChu = null)
    {
        var btn = Driver.FindElements(openBookingButtons).FirstOrDefault()
            ?? throw new InvalidOperationException("Khong co khung gio trong co the dat.");
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", btn);
        btn.Click();

        Wait.Until(d =>
        {
            var modal = d.FindElement(bookingModal);
            if (modal.Displayed && (modal.GetAttribute("class") ?? "").Contains("show", StringComparison.Ordinal))
                return true;
            var cont = d.FindElements(By.Id("sbMultiSlotContinueBtn")).FirstOrDefault();
            if (cont is not null && cont.Displayed)
                cont.Click();
            return false;
        });

        var radio = Driver.FindElement(By.CssSelector("#bookingModalForm input[name='bmMethod'][value='TAI_QUAY']"));
        ((IJavaScriptExecutor)Driver).ExecuteScript(
            "arguments[0].checked = true; arguments[0].dispatchEvent(new Event('change', { bubbles: true }));",
            radio);

        Wait.Until(d => d.FindElement(bookingPaymentChoiceInput).GetAttribute("value") == "TAI_QUAY");

        if (!string.IsNullOrWhiteSpace(ghiChu))
            Nhap(bookingNoteInput, ghiChu);

        Bam(bookingSubmitButton);
        return new BookingDetailsPage(Driver, TimeoutSeconds).ChoTaiXong();
    }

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
