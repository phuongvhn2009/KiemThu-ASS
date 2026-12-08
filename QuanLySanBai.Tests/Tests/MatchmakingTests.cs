using NUnit.Framework;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Tests;

[TestFixture]
[Category("Matchmaking")]
public class MatchmakingTests : BaseTest
{
    [Test]
    [TestCaseInfo(
        Code = "TC_MATCH_01",
        Module = "Ghép trận",
        Precondition = "Web QuanLySanBai đang chạy.",
        Steps = "Mở /Matchmaking, lọc theo thể loại 'Ghép người lẻ' (GHEP_NGUOI) và trạng thái 'Đang tuyển' (DANG_TUYEN).",
        ExpectedResult = "Hiển thị tiêu đề 'Ghép trận & tìm đồng đội' và xử lý bộ lọc hợp lệ không phát sinh lỗi.")]
    [Description("Luong thuan: Mo va loc danh sach phong ghep tran /Matchmaking")]
    public void XemVaLocDanhSachPhongGhepTran_ThanhCong()
    {
        var page = new MatchmakingPage(Driver, Config.TimeoutSeconds)
            .MoTrang(Config.BaseUrl);

        Assert.That(page.LayTieuDe(), Does.Contain("Ghép trận"));

        page.LocPhong(roomTypeValue: "GHEP_NGUOI", statusValue: "DANG_TUYEN");
        Assert.That(page.Url, Does.Contain("RoomType=GHEP_NGUOI"));
        Assert.That(page.LayTieuDe(), Does.Contain("Ghép trận"));
    }

    [Test]
    [TestCaseInfo(
        Code = "TC_MATCH_02",
        Module = "Ghép trận (Nghịch)",
        Precondition = "Trình duyệt chưa đăng nhập.",
        Steps = "Truy cập trực tiếp /Matchmaking/Create.",
        ExpectedResult = "Bị chặn quyền và chuyển hướng về /Account/Login.")]
    [Description("Luong nghich: Chua dang nhap mo /Matchmaking/Create bi chuyen ve /Account/Login")]
    public void ChuaDangNhapMoTaoPhongGhepTran_ChuyenVeDangNhap()
    {
        new MatchmakingPage(Driver, Config.TimeoutSeconds)
            .MoTrangTaoPhong(Config.BaseUrl);

        Assert.That(LoginPage.DangOTrangDangNhap(), Is.True);
    }

    [Test]
    [TestCaseInfo(
        Code = "TC_MATCH_03",
        Module = "Ghép trận (Ràng buộc)",
        Precondition = "Tài khoản khách hàng đã đăng nhập.",
        Steps = "Mở /Matchmaking/Create để kiểm tra điều kiện chọn buổi đặt sân đã xác nhận.",
        ExpectedResult = "Chỉ cho tạo phòng nếu có đơn Đã xác nhận (#slotSelect); nếu chưa có đơn hợp lệ thì hiển thị thông báo hướng dẫn.")]
    [Description("Kiem tra rang buoc tao phong ghep tran phai gan voi don dat san da xac nhan")]
    public void TaoPhongGhepTran_KiemTraRangBuocDonDaXacNhan()
    {
        LoginPage.MoTrang(Config.BaseUrl)
            .DangNhapThanhCong(Config.CustomerLogin, Config.CustomerPassword);

        var page = new MatchmakingPage(Driver, Config.TimeoutSeconds)
            .MoTrangTaoPhong(Config.BaseUrl);

        Assert.That(page.LayTieuDe(), Does.Contain("Mở phòng ghép trận"));

        if (!page.CoFormChonSlotTaoPhong())
        {
            var msg = page.LayThongBaoKhongDuDieuKienTaoPhong();
            Assert.That(msg, Does.Contain("chưa có buổi đặt sân nào đủ điều kiện").IgnoreCase);
        }
        else
        {
            Assert.Pass("Tai khoan co buoi dat san hop le trong danh sach #slotSelect.");
        }
    }
}
