using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Pages;

public class CoSoDashboardPage : BasePage
{
    private readonly By pageHeading = By.CssSelector("main h1");
    private readonly By facilityCards = By.CssSelector("main article.sb-coso-card, main article.card");
    private readonly By configTabs = By.Id("configTabs");
    private readonly By qrScannerBox = By.CssSelector("[data-qr-scanner]");
    private readonly By counterOrderLink = By.CssSelector("a[href*='/CoSo/Orders/Counter']");

    public CoSoDashboardPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds) { }

    public CoSoDashboardPage ChoTaiXong()
    {
        ChoUrlChua("/CoSo");
        TimHienThi(pageHeading);
        return this;
    }

    public string LayTieuDe() => TimHienThi(pageHeading).Text.Trim();

    public int DemSoCoSo() => Driver.FindElements(facilityCards).Count;

    public CoSoDashboardPage MoCauHinhCoSoDauTien()
    {
        Bam(By.CssSelector("main a[href*='/CoSo/Configuration?id=']"));
        ChoUrlChua("/CoSo/Configuration");
        TimHienThi(configTabs);
        return this;
    }

    public bool CoDu5TabCauHinh()
        => Driver.FindElements(By.Id("tab-courts-btn")).Count > 0
           && Driver.FindElements(By.Id("tab-hours-btn")).Count > 0
           && Driver.FindElements(By.Id("tab-prices-btn")).Count > 0
           && Driver.FindElements(By.Id("tab-policies-btn")).Count > 0
           && Driver.FindElements(By.Id("tab-locks-btn")).Count > 0;

    public CoSoDashboardPage MoLichVaDonDatTuCauHinh()
    {
        Bam(By.CssSelector("main a[href*='/CoSo/Orders']"));
        ChoUrlChua("/CoSo/Orders");
        TimHienThi(pageHeading);
        return this;
    }

    public bool CoKhungQuetQrCheckIn() => TonTaiVaHienThi(qrScannerBox);

    public bool CoNutDatTaiQuay() => TonTaiVaHienThi(counterOrderLink);
}
