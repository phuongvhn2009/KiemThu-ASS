using NUnit.Framework;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Tests;

[TestFixture]
[Category("Booking")]
public class BookingWorkflowTests : BaseTest
{
    [Test]
    [TestCaseInfo(
        Code = "TC_BOOK_01",
        Module = "Đặt sân & Thanh toán",
        Precondition = "Khách hàng đăng nhập hợp lệ; Sân demo còn khung giờ trống trong 4–20 ngày tới.",
        Steps = "Đăng nhập khách -> Mở chi tiết sân -> Quét & chụp ảnh slot trống -> Đặt giữ chỗ tại quầy -> Mở trang Thanh toán -> Kiểm tra /Bookings -> Hủy đơn giữ chỗ.",
        ExpectedResult = "Tạo đơn thành công (Chờ thanh toán, có đồng hồ giữ chỗ), vào được /ThanhToan, đơn hiện trong /Bookings và hủy đơn trả lại slot thành công.")]
    [Description("Luong thuan E2E: Dat san giu cho -> Thanh toan -> Lich dat /Bookings -> Huy don")]
    public void DatSanVaThanhToanVaHuyDon_LuongThuanE2E()
    {
        LoginPage.MoTrang(Config.BaseUrl)
            .DangNhapThanhCong(Config.CustomerLogin, Config.CustomerPassword);

        var details = CourtsPage.MoTrang(Config.BaseUrl)
            .MoChiTietSanDauTien();

        var found = details.TimNgayCoSlotTrong(Config.BaseUrl, startOffsetDays: 4, maxOffsetDays: 20);
        Assert.That(found, Is.Not.Null, "Can it nhat 1 khung gio trong trong 4-20 ngay toi de kiem thu.");

        var bookingDetails = details.DatSlotTrongDauTienTaiQuay("Test E2E tu dong dat va huy");
        var orderId = bookingDetails.LayOrderIdTuUrl();
        var maDatSan = bookingDetails.LayMaDatSan();
        var daHuy = false;

        try
        {
            Assert.That(maDatSan, Is.Not.Empty);
            Assert.That(bookingDetails.LayTrangThaiDon(), Does.Contain("Chờ thanh toán"));
            Assert.That(bookingDetails.CoDongHoGiuCho(), Is.True);

            var paymentPage = bookingDetails.MoTrangThanhToan();
            Assert.That(paymentPage.LayTieuDe(), Does.Contain(maDatSan));
            Assert.That(paymentPage.CoPhuongThuc("QR"), Is.True);
            Assert.That(paymentPage.CoPhuongThuc("VI"), Is.True);

            bookingDetails = paymentPage.ThucHienBuocThanhToanHoacGiuQuay();
            Assert.That(bookingDetails.LayMaDatSan(), Is.EqualTo(maDatSan));

            var bookingsPage = new BookingsPage(Driver, Config.TimeoutSeconds)
                .MoTrang(Config.BaseUrl)
                .ChoTaiXong();
            Assert.That(bookingsPage.DemSoDon(), Is.GreaterThan(0));
            Assert.That(bookingsPage.CoMaDon(maDatSan), Is.True);

            bookingDetails.MoTrangTheoId(Config.BaseUrl, orderId)
                .HuyDonChuaThuTien("Don du lieu kiem thu tu dong E2E");
            daHuy = true;
            Assert.That(bookingDetails.LayTrangThaiDon(), Does.Contain("Đã hủy"));
        }
        finally
        {
            if (!daHuy)
            {
                try
                {
                    bookingDetails.MoTrangTheoId(Config.BaseUrl, orderId)
                        .HuyDonChuaThuTien("Don du lieu kiem thu khi co loi");
                }
                catch { }
            }
        }
    }

    [Test]
    [TestCaseInfo(
        Code = "TC_BOOK_02",
        Module = "Đặt sân (Nghịch)",
        Precondition = "Trình duyệt ẩn danh chưa đăng nhập; có khung giờ trống trên hệ thống.",
        Steps = "Mở chi tiết sân -> Tìm ngày có slot trống -> Kiểm tra nút đặt sân -> Bấm 'Đăng nhập để đặt sân'.",
        ExpectedResult = "Không hiển thị nút mở modal đặt sân; bấm nút bị chuyển hướng sang /Account/Login kèm returnUrl.")]
    [Description("Luong nghich: Khach chua dang nhap bam dat san bi chuyen huong ve /Account/Login")]
    public void ChuaDangNhapBamDatSan_ChuyenHuongVeDangNhap()
    {
        var details = CourtsPage.MoTrang(Config.BaseUrl)
            .MoChiTietSanDauTien();

        var found = details.TimNgayCoSlotTrong(Config.BaseUrl, startOffsetDays: 4, maxOffsetDays: 20);
        Assert.That(found, Is.Not.Null, "Can it nhat 1 khung gio trong de kiem tra nut dang nhap.");

        Assert.That(details.CoNutDangNhapDeDat(), Is.True);
        var loginPage = details.BamDangNhapDeDatDauTien();
        Assert.That(loginPage.DangOTrangDangNhap(), Is.True);
        Assert.That(loginPage.Url, Does.Contain("returnUrl=").IgnoreCase);
    }

    [Test]
    [TestCaseInfo(
        Code = "TC_BOOK_03",
        Module = "Đặt sân (Nghịch)",
        Precondition = "Khách hàng đã đăng nhập.",
        Steps = "Mở chi tiết sân với ngày hôm qua -> Quét toàn bộ danh sách khung giờ và chụp ảnh.",
        ExpectedResult = "Tất cả khung giờ ngày quá khứ đều không cho phép đặt (CanBook = false), trạng thái hiển thị 'Đã qua giờ'.")]
    [Description("Luong nghich: Chon ngay trong qua khu khong cho phep dat khung gio nao")]
    public void ChonNgayQuaKhu_KhongChoPhepDatKhungGio()
    {
        LoginPage.MoTrang(Config.BaseUrl)
            .DangNhapThanhCong(Config.CustomerLogin, Config.CustomerPassword);

        var details = CourtsPage.MoTrang(Config.BaseUrl)
            .MoChiTietSanDauTien();
        var courtId = details.LayCourtIdTuUrl();
        var yesterday = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));

        details.MoTheoNgay(Config.BaseUrl, courtId, yesterday);
        var slots = details.QuetDanhSachSlot("NgayQuaKhu");

        Assert.That(slots.Count, Is.GreaterThan(0));
        Assert.That(slots.All(s => !s.CanBook), Is.True);
        Assert.That(slots.Any(s => s.Status.Contains("Đã qua giờ", StringComparison.OrdinalIgnoreCase)), Is.True);
    }

    [Test]
    [TestCaseInfo(
        Code = "TC_BOOK_04",
        Module = "Đặt sân (Chống đặt trùng)",
        Precondition = "Khách hàng 1 đặt giữ chỗ thành công 1 khung giờ trống.",
        Steps = "Khách 1 đặt giữ chỗ -> Mở trình duyệt ẩn danh thứ 2 vào cùng sân/ngày -> Quét trạng thái khung giờ đó -> Hủy đơn của Khách 1.",
        ExpectedResult = "Trình duyệt thứ 2 thấy đúng khung giờ đó hiển thị 'Đang giữ chỗ' và bị khóa không cho đặt trùng.")]
    [Description("Luong nghich: Khung gio dang giu cho bi khoa chong nguoi thu 2 dat trung")]
    public void KhungGioDangGiuCho_KhoaChongNguoiThuHaiDatTrung()
    {
        LoginPage.MoTrang(Config.BaseUrl)
            .DangNhapThanhCong(Config.CustomerLogin, Config.CustomerPassword);

        var details = CourtsPage.MoTrang(Config.BaseUrl)
            .MoChiTietSanDauTien();
        var courtId = details.LayCourtIdTuUrl();

        var found = details.TimNgayCoSlotTrong(Config.BaseUrl, startOffsetDays: 5, maxOffsetDays: 21);
        Assert.That(found, Is.Not.Null, "Can it nhat 1 khung gio trong de kiem thu chong dat trung.");

        var (targetDate, targetSlot) = found!.Value;
        var bookingDetails = details.DatSlotTrongDauTienTaiQuay("Test chong dat trung");
        var orderId = bookingDetails.LayOrderIdTuUrl();

        try
        {
            using var secondDriver = DriverFactory.Create(Config);
            try
            {
                var secondDetails = new CourtDetailsPage(secondDriver, Config.TimeoutSeconds)
                    .MoTheoNgay(Config.BaseUrl, courtId, targetDate);
                var guestSlots = secondDetails.QuetDanhSachSlot($"ChongDatTrung_{targetDate:yyyyMMdd}");

                var matched = guestSlots.FirstOrDefault(s => s.TimeRange == targetSlot.TimeRange);
                Assert.That(matched, Is.Not.Null);
                Assert.That(matched!.CanBook, Is.False);
                Assert.That(matched.Status, Does.Contain("Đang giữ chỗ"));
            }
            finally
            {
                secondDriver.Quit();
            }
        }
        finally
        {
            try
            {
                bookingDetails.MoTrangTheoId(Config.BaseUrl, orderId)
                    .HuyDonChuaThuTien("Don du lieu kiem thu chong dat trung");
            }
            catch { }
        }
    }
}
