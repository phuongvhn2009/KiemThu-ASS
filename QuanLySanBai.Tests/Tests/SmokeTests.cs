using NUnit.Framework;
using QuanLySanBai.Tests.Core;

namespace QuanLySanBai.Tests.Tests;

[TestFixture]
[Category("Smoke")]
public class SmokeTests : BaseTest
{
    [Test]
    [Description("Mo trang chu quanlysanbai-nhatphuong.xyz, xac nhan dieu huong den /Courts va hien thi tieu de")]
    public void MoTrangChu_HienThiTieuDeTimSan()
    {
        CourtsPage.MoTrang(Config.BaseUrl);

        Assert.That(CourtsPage.Title, Does.Contain("Tieu de sai co chu dich de chung minh CI do"));
        Assert.That(CourtsPage.Url, Does.Contain("/Courts"));
        Assert.That(CourtsPage.LayTieuDeTimSan(), Does.Contain("Chọn sân"));
    }
}
