using NUnit.Framework;
using QuanLySanBai.Tests.Core;

namespace QuanLySanBai.Tests.Tests;

[TestFixture]
public class SmokeTests : BaseTest
{
    [Test]
    public void MoTrangChu_HienThiTieuDeTimSan()
    {
        CourtsPage.MoTrang(Config.BaseUrl);

        Assert.That(CourtsPage.Title, Does.Contain("Sân Bãi"));
        Assert.That(CourtsPage.Url, Does.Contain("/Courts"));
        Assert.That(CourtsPage.LayTieuDeTimSan(), Does.Contain("Chọn sân"));
    }
}
