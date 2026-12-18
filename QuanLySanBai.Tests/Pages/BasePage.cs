using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace QuanLySanBai.Tests.Pages;

public abstract class BasePage
{
    protected IWebDriver Driver { get; }
    protected WebDriverWait Wait { get; }
    protected int TimeoutSeconds { get; }

    protected BasePage(IWebDriver driver, int timeoutSeconds = 30)
    {
        Driver = driver;
        TimeoutSeconds = timeoutSeconds;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    public string Url => Driver.Url;
    public string Title => Driver.Title;

    public bool DaDangNhap => Wait.Until(d =>
    {
        var body = d.FindElement(By.TagName("body"));
        return body.GetAttribute("data-signed-in") == "true";
    });

    protected IWebElement Tim(By locator) => Wait.Until(d =>
    {
        var element = d.FindElement(locator);
        return element.Displayed && element.Enabled ? element : null;
    })!;

    protected IWebElement TimHienThi(By locator) => Wait.Until(d =>
    {
        var element = d.FindElement(locator);
        return element.Displayed ? element : null;
    })!;

    protected bool TonTaiVaHienThi(By locator)
    {
        var elements = Driver.FindElements(locator);
        return elements.Count > 0 && elements[0].Displayed;
    }

    protected void Nhap(By locator, string giaTri)
    {
        var input = Tim(locator);
        input.Clear();
        if (!string.IsNullOrEmpty(giaTri))
            input.SendKeys(giaTri);
    }

    protected void NhapNgayIso(By locator, string ngayIso)
    {
        var input = Wait.Until(d => d.FindElement(locator));
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].value = arguments[1];", input, ngayIso);
    }

    protected void Bam(By locator)
    {
        BamPhanTu(Tim(locator));
    }

    protected void BamPhanTu(IWebElement el)
    {
        var js = (IJavaScriptExecutor)Driver;
        js.ExecuteScript("arguments[0].scrollIntoView({block:'center', behavior:'instant'});", el);
        try
        {
            el.Click();
        }
        catch (ElementClickInterceptedException)
        {
            js.ExecuteScript("arguments[0].click();", el);
        }
    }

    protected void ChonSelectTheoText(By locator, string tenLuaChon)
    {
        var select = new SelectElement(Tim(locator));
        select.SelectByText(tenLuaChon);
    }

    protected void ChoUrlChua(string phanUrl)
    {
        Wait.Until(d => d.Url.Contains(phanUrl, StringComparison.OrdinalIgnoreCase));
    }

    protected void ChoTaiLai(IWebElement phanTuCu)
    {
        Wait.Until(_ =>
        {
            try
            {
                return !phanTuCu.Displayed;
            }
            catch (StaleElementReferenceException)
            {
                return true;
            }
            catch (WebDriverException ex) when (
                ex.Message.Contains("does not belong to the document", StringComparison.OrdinalIgnoreCase) ||
                ex.Message.Contains("stale", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        });
    }

    protected void ChoModalMo(By modalLocator)
    {
        Wait.Until(d =>
        {
            var modal = d.FindElement(modalLocator);
            var cls = modal.GetAttribute("class") ?? "";
            return modal.Displayed && cls.Contains("show", StringComparison.Ordinal);
        });
    }

    protected void ChoModalDong(By modalLocator)
    {
        Wait.Until(d =>
        {
            var modal = d.FindElement(modalLocator);
            var cls = modal.GetAttribute("class") ?? "";
            return !modal.Displayed && !cls.Contains("show", StringComparison.Ordinal);
        });
    }
}
