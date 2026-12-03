using NUnit.Framework;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Data;
using QuanLySanBai.Tests.Pages;

namespace QuanLySanBai.Tests.Tests;

[TestFixture]
public class CourtSearchAndDetailsTests : BaseTest
{
    [Test, TestCaseSource(typeof(TestDataReader), nameof(TestDataReader.LoadCourtSearchCases))]
    public void TimSan_DataDriven(CourtSearchCase data)
    {
        var ngayIso = data.DaysOffset.HasValue
            ? DateOnly.FromDateTime(DateTime.Today.AddDays(data.DaysOffset.Value)).ToString("yyyy-MM-dd")
            : null;

        CourtsPage.MoTrang(Config.BaseUrl)
            .TimSan(data.SportName, data.Area, ngayIso);

        if (data.ExpectResults)
        {
            Assert.That(CourtsPage.DemSoSan(), Is.GreaterThan(0));
            Assert.That(CourtsPage.CoTrangThaiRong(), Is.False);
        }
        else
        {
            Assert.That(CourtsPage.CoTrangThaiRong(), Is.True);
            Assert.That(CourtsPage.LayThongBaoRong(), Does.Contain("Không có sân phù hợp"));
        }
    }

    [Test]
    public void MoChiTietSanVaPhongToAnh_HienThiModalLightbox()
    {
        var detailsPage = CourtsPage.MoTrang(Config.BaseUrl)
            .MoChiTietSanDauTien();

        Assert.That(detailsPage.LayNoiDungStepper(), Does.Contain("Chọn khung giờ"));
        Assert.That(detailsPage.DemSoKhungGio(), Is.GreaterThan(0));
        Assert.That(detailsPage.MoLightboxAnh(), Is.True);
        Assert.That(detailsPage.DongLightboxAnh(), Is.True);
    }

    [Test]
    public void ChuaDangNhapTruyCapLichDat_ChuyenHuongVeDangNhap()
    {
        new BookingsPage(Driver, Config.TimeoutSeconds).MoTrang(Config.BaseUrl);

        Assert.That(LoginPage.DangOTrangDangNhap(), Is.True);
    }
}
