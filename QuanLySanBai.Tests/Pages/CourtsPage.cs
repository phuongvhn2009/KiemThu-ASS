using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Pages;

public class CourtsPage : BasePage
{
    private readonly By searchTitle = By.Id("searchTitle");
    private readonly By filterSport = By.Id("filterSport");
    private readonly By filterArea = By.Id("filterArea");
    private readonly By filterDate = By.Id("filterDate");
    private readonly By searchSubmitButton = By.CssSelector("section.sb-search-hero button[type='submit']");
    private readonly By courtCards = By.CssSelector("article.sb-court-list-card");
    private readonly By emptyState = By.CssSelector(".empty-state");
    private readonly By quickSlotPanel = By.Id("quickSlotPanel");
    private readonly By quickSlotRows = By.CssSelector("[data-quick-slot]");
    private readonly By quickSlotTime = By.Id("qsTime");
    private readonly By quickSlotPrice = By.Id("qsPrice");
    private readonly By firstCourtDetailsLink = By.CssSelector("article.sb-court-list-card a[href*='/Courts/Details/']");
    private readonly By courtsViewToggle = By.CssSelector("a.sb-view-toggle-btn[href*='view=courts']");
    private readonly By bookingsNavLink = By.CssSelector("a[href='/Bookings']");
    private readonly By walletNavLink = By.CssSelector("a[href='/Wallet']");
    private readonly By roleLabel = By.CssSelector(".role-label");
    private readonly By loginNavLink = By.CssSelector("a[href='/Account/Login']");

    public CourtsPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds) { }

    public CourtsPage MoTrang(string baseUrl)
    {
        Driver.Navigate().GoToUrl(baseUrl);
        TimHienThi(searchTitle);
        return this;
    }

    public string LayTieuDeTimSan() => TimHienThi(searchTitle).Text.Trim();

    public CourtsPage ChuyenSangCheDoTungSan()
    {
        var toggles = Driver.FindElements(courtsViewToggle);
        if (toggles.Count > 0)
        {
            var cls = toggles[0].GetAttribute("class") ?? "";
            if (!cls.Contains("is-active", StringComparison.OrdinalIgnoreCase))
            {
                var oldHero = TimHienThi(searchTitle);
                toggles[0].Click();
                ChoTaiLai(oldHero);
                TimHienThi(searchTitle);
            }
        }
        return this;
    }

    public CourtsPage TimSan(string? monTheThao, string? khuVuc, string? ngayIso = null)
    {
        ChuyenSangCheDoTungSan();
        if (!string.IsNullOrWhiteSpace(monTheThao))
            ChonSelectTheoText(filterSport, monTheThao.Trim());

        Nhap(filterArea, khuVuc ?? "");

        if (!string.IsNullOrWhiteSpace(ngayIso))
            NhapNgayIso(filterDate, ngayIso);

        var oldHero = TimHienThi(searchTitle);
        Bam(searchSubmitButton);
        ChoTaiLai(oldHero);
        TimHienThi(searchTitle);
        Wait.Until(d => d.FindElements(courtCards).Count > 0 || d.FindElements(emptyState).Count > 0);
        return this;
    }

    public CourtsPage ChonMonTheoChip(string tenMon)
    {
        ChuyenSangCheDoTungSan();
        var oldHero = TimHienThi(searchTitle);
        var chipLocator = By.XPath($"//div[contains(@class,'sb-sport-chips')]//a[normalize-space()='{tenMon}']");
        Bam(chipLocator);
        ChoTaiLai(oldHero);
        TimHienThi(searchTitle);
        Wait.Until(d => d.FindElements(courtCards).Count > 0 || d.FindElements(emptyState).Count > 0);
        return this;
    }

    public int DemSoSan() => Driver.FindElements(courtCards).Count;

    public bool CoTrangThaiRong() => TonTaiVaHienThi(emptyState);

    public string LayThongBaoRong() => TimHienThi(emptyState).Text.Trim();

    public CourtsPage ChonKhungGioNhanh(int index = 0)
    {
        TimHienThi(quickSlotPanel);
        var rows = Driver.FindElements(quickSlotRows);
        if (index >= 0 && index < rows.Count)
            rows[index].Click();
        return this;
    }

    public (string Time, string Price) LayThongTinKhungGioDangChon()
    {
        TimHienThi(quickSlotPanel);
        return (TimHienThi(quickSlotTime).Text.Trim(), TimHienThi(quickSlotPrice).Text.Trim());
    }

    public CourtDetailsPage MoChiTietSanDauTien()
    {
        ChuyenSangCheDoTungSan();
        Bam(firstCourtDetailsLink);
        return new CourtDetailsPage(Driver, TimeoutSeconds).ChoTaiXong();
    }

    public bool CoMenuLichDat() => TonTaiVaHienThi(bookingsNavLink);

    public bool CoMenuVi() => TonTaiVaHienThi(walletNavLink);

    public bool CoNutDangNhap() => TonTaiVaHienThi(loginNavLink);

    public string LayVaiTro() => TimHienThi(roleLabel).Text.Trim();
}
