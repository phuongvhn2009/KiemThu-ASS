using NUnit.Framework;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Tests;

[TestFixture]
[Category("Roles")]
public class RoleUseCaseTests : BaseTest
{
    [Test]
    [Category("CoSo")]
    [TestCaseInfo(
        Code = "TC_COSO_01",
        Module = "Chủ cơ sở (/CoSo)",
        Precondition = "Tài khoản Chủ cơ sở (0991111102) hoạt động và có cơ sở đã duyệt.",
        Steps = "Đăng nhập Chủ cơ sở -> Kiểm tra /CoSo -> Mở Cấu hình cơ sở (5 tab) -> Mở Lịch & Đơn đặt kiểm tra khung quét QR và Đặt tại quầy.",
        ExpectedResult = "Điều hướng về /CoSo, hiển thị đủ 5 tab cấu hình (Sân bãi, Giờ mở cửa, Bảng giá, Chính sách, Khóa sân), có khung quét QR Check-in và nút Đặt tại quầy.")]
    [Description("Luong thuan Chu co so: Quan ly co so, 5 tab cau hinh va man hinh quet QR Check-in")]
    public void ChuCoSoDangNhapVaKiemTraCauHinhVaDonDat_ThanhCong()
    {
        LoginPage.MoTrang(Config.BaseUrl)
            .DangNhapTheoVaiTro(Config.OwnerLogin, Config.OwnerPassword, "/CoSo");

        var coSoPage = new CoSoDashboardPage(Driver, Config.TimeoutSeconds).ChoTaiXong();
        Assert.That(coSoPage.DemSoCoSo(), Is.GreaterThanOrEqualTo(1));

        coSoPage.MoCauHinhCoSoDauTien();
        Assert.That(coSoPage.CoDu5TabCauHinh(), Is.True);

        coSoPage.MoLichVaDonDatTuCauHinh();
        Assert.That(coSoPage.CoKhungQuetQrCheckIn(), Is.True);
        Assert.That(coSoPage.CoNutDatTaiQuay(), Is.True);
    }

    [Test]
    [Category("CoSo")]
    [Category("Security")]
    [TestCaseInfo(
        Code = "TC_COSO_02",
        Module = "Phân quyền (/CoSo)",
        Precondition = "Đăng nhập bằng tài khoản Chủ cơ sở (không có vai trò ADMIN).",
        Steps = "Truy cập trực tiếp URL /Admin/Management/Users.",
        ExpectedResult = "Hệ thống từ chối truy cập (403) và chuyển về /Account/Denied.")]
    [Description("Luong nghich Chu co so: Truy cap khu vuc /Admin bi tu choi quyen")]
    public void ChuCoSoTruyCapTrangAdmin_BiTuChoiQuyen()
    {
        LoginPage.MoTrang(Config.BaseUrl)
            .DangNhapTheoVaiTro(Config.OwnerLogin, Config.OwnerPassword, "/CoSo");

        var deniedPage = new AccessDeniedPage(Driver, Config.TimeoutSeconds)
            .MoTrangAdminNguoiDung(Config.BaseUrl);

        Assert.That(deniedPage.DangBiTuChoiQuyen(), Is.True);
        Assert.That(deniedPage.LayThongDiepTuChoi(), Does.Contain("chưa có quyền"));
    }

    [Test]
    [Category("Admin")]
    [TestCaseInfo(
        Code = "TC_ADMIN_01",
        Module = "Quản trị (/Admin)",
        Precondition = "Tài khoản Admin (0991111101) hoạt động.",
        Steps = "Đăng nhập Admin -> Kiểm tra 4 thẻ KPI trên /Admin -> Tra cứu tài khoản khách hàng trên /Admin/Management/Users -> Kiểm tra Danh mục thể thao /Admin/Catalog.",
        ExpectedResult = "Vào thẳng /Admin với 4 thẻ KPI, tìm thấy tài khoản 0991111103 và hiển thị danh mục môn thể thao/loại sân.")]
    [Description("Luong thuan Admin: Dashboard KPI, quan ly nguoi dung va danh muc the thao")]
    public void AdminDangNhapVaTraCuuNguoiDungVaDanhMuc_ThanhCong()
    {
        LoginPage.MoTrang(Config.BaseUrl)
            .DangNhapTheoVaiTro(Config.AdminLogin, Config.AdminPassword, "/Admin");

        var adminPage = new AdminDashboardPage(Driver, Config.TimeoutSeconds).ChoTaiXong();
        Assert.That(adminPage.DemSoTheKpi(), Is.EqualTo(4));

        adminPage.MoQuanLyNguoiDung(Config.BaseUrl)
            .TimNguoiDung(Config.CustomerLogin, roleValue: "KHACH_HANG");
        Assert.That(adminPage.DemSoDongNguoiDung(), Is.GreaterThanOrEqualTo(1));

        adminPage.MoDanhMucTheThao(Config.BaseUrl);
        Assert.That(adminPage.DemMucDanhMucTheThao(), Is.GreaterThan(0));
    }

    [Test]
    [Category("Admin")]
    [TestCaseInfo(
        Code = "TC_ADMIN_02",
        Module = "Quản trị (/Admin - Nghịch)",
        Precondition = "Tài khoản Admin đã đăng nhập.",
        Steps = "Mở /Admin/Management/Users và tìm từ khóa không tồn tại 'khong_ton_tai_999999_xyz'.",
        ExpectedResult = "Hiển thị trạng thái rỗng 'Không có tài khoản phù hợp bộ lọc'.")]
    [Description("Luong nghich Admin: Tim kiem tai khoan khong ton tai hien thi trang thai rong")]
    public void AdminTimNguoiDungKhongTonTai_HienThiTrangThaiRong()
    {
        LoginPage.MoTrang(Config.BaseUrl)
            .DangNhapTheoVaiTro(Config.AdminLogin, Config.AdminPassword, "/Admin");

        var adminPage = new AdminDashboardPage(Driver, Config.TimeoutSeconds)
            .MoQuanLyNguoiDung(Config.BaseUrl)
            .TimNguoiDung("khong_ton_tai_999999_xyz");

        Assert.That(adminPage.CoTrangThaiRongNguoiDung(), Is.True);
        Assert.That(adminPage.LayThongBaoRongNguoiDung(), Does.Contain("Không tìm thấy tài khoản").Or.Contain("Không có tài khoản phù hợp"));
    }
}
