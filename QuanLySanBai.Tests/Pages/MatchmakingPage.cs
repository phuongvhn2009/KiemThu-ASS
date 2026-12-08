using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace QuanLySanBai.Tests.Pages;

public class MatchmakingPage : BasePage
{
    private readonly By pageHeading = By.CssSelector(".page-heading h1");
    private readonly By roomTypeSelect = By.CssSelector("select[name='RoomType']");
    private readonly By statusSelect = By.CssSelector("select[name='Status']");
    private readonly By filterSubmitButton = By.CssSelector("main form button[type='submit']");
    private readonly By slotSelect = By.Id("slotSelect");
    private readonly By createRoomCardText = By.CssSelector("main .card p");
    private readonly By blockAlert = By.CssSelector("main .alert-danger");

    public MatchmakingPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds) { }

    public MatchmakingPage MoTrang(string baseUrl)
    {
        Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Matchmaking");
        TimHienThi(pageHeading);
        return this;
    }

    public string LayTieuDe() => TimHienThi(pageHeading).Text.Trim();

    public MatchmakingPage LocPhong(string? roomTypeValue = null, string? statusValue = null)
    {
        var oldHeading = TimHienThi(pageHeading);

        if (!string.IsNullOrWhiteSpace(roomTypeValue))
            new SelectElement(Tim(roomTypeSelect)).SelectByValue(roomTypeValue);

        if (!string.IsNullOrWhiteSpace(statusValue))
            new SelectElement(Tim(statusSelect)).SelectByValue(statusValue);

        Bam(filterSubmitButton);
        ChoTaiLai(oldHeading);
        TimHienThi(pageHeading);
        return this;
    }

    public MatchmakingPage MoTrangTaoPhong(string baseUrl)
    {
        Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Matchmaking/Create");
        return this;
    }

    public bool CoFormChonSlotTaoPhong()
    {
        TimHienThi(pageHeading);
        return Driver.FindElements(slotSelect).Count > 0;
    }

    public string LayThongBaoKhongDuDieuKienTaoPhong()
    {
        TimHienThi(pageHeading);
        var alerts = Driver.FindElements(blockAlert);
        if (alerts.Count > 0 && alerts[0].Displayed)
            return alerts[0].Text.Trim();

        return string.Join(" ", Driver.FindElements(createRoomCardText).Select(p => p.Text.Trim()));
    }
}
