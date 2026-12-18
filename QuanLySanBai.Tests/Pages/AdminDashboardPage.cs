using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace QuanLySanBai.Tests.Pages;

public class AdminDashboardPage : BasePage
{
    private readonly By pageHeading = By.CssSelector("main h1");
    private readonly By kpiCards = By.CssSelector(".sb-kpi-card");
    private readonly By searchInput = By.Id("search");
    private readonly By roleSelect = By.Id("role");
    private readonly By filterSubmitButton = By.CssSelector("main form button[type='submit']");
    private readonly By userRows = By.CssSelector("main table tbody tr");
    private readonly By emptyState = By.CssSelector("main .empty-state");
    private readonly By catalogSections = By.CssSelector("main .card, main details.editor-section");

    public AdminDashboardPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds) { }

    public AdminDashboardPage ChoTaiXong()
    {
        ChoUrlChua("/Admin");
        TimHienThi(pageHeading);
        return this;
    }

    public int DemSoTheKpi() => Driver.FindElements(kpiCards).Count;

    public IReadOnlyList<(string Label, string Value)> DocThongKeKpi()
    {
        var list = new List<(string, string)>();
        foreach (var card in Driver.FindElements(kpiCards))
        {
            var label = card.FindElements(By.CssSelector(".small")).FirstOrDefault()?.Text.Trim() ?? "";
            var value = card.FindElements(By.CssSelector(".sb-kpi-value")).FirstOrDefault()?.Text.Trim() ?? "";
            list.Add((label, value));
        }
        return list;
    }

    public AdminDashboardPage MoQuanLyNguoiDung(string baseUrl)
    {
        Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Admin/Management/Users");
        ChoUrlChua("/Admin/Management/Users");
        Tim(searchInput);
        return this;
    }

    public AdminDashboardPage TimNguoiDung(string tuKhoa, string? roleValue = null)
    {
        var oldHeading = TimHienThi(pageHeading);
        Nhap(searchInput, tuKhoa);

        if (!string.IsNullOrWhiteSpace(roleValue))
            new SelectElement(Tim(roleSelect)).SelectByValue(roleValue);

        Bam(filterSubmitButton);
        ChoTaiLai(oldHeading);
        Tim(searchInput);
        return this;
    }

    public int DemSoDongNguoiDung() => Driver.FindElements(userRows).Count;

    public bool CoTrangThaiRongNguoiDung() => TonTaiVaHienThi(emptyState);

    public string LayThongBaoRongNguoiDung() => TimHienThi(emptyState).Text.Trim();

    public AdminDashboardPage MoDanhMucTheThao(string baseUrl)
    {
        Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/Admin/Catalog");
        ChoUrlChua("/Admin/Catalog");
        TimHienThi(pageHeading);
        return this;
    }

    public int DemMucDanhMucTheThao() => Driver.FindElements(catalogSections).Count;
}
