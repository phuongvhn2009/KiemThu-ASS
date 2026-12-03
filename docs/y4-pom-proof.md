# Minh chứng tái cấu trúc OOP & Page Object Model — Y4

## 1. Kiến trúc POM đã áp dụng

- **`BasePage`** (`QuanLySanBai.Tests/Pages/BasePage.cs`): đóng gói `IWebDriver`, `WebDriverWait` (bỏ qua `NoSuchElementException`, `StaleElementReferenceException`) và các helper dùng chung (`Tim`, `TimHienThi`, `TonTaiVaHienThi`, `Nhap`, `Bam`, `ChonSelectTheoText`, `ChoUrlChua`, `ChoModalMo`, `ChoModalDong`).
- **Các Page riêng biệt:** `LoginPage`, `CourtsPage`, `CourtDetailsPage`, `BookingsPage`, `AccessDeniedPage`.
- **Nguyên tắc đóng gói & tách biệt tầng:**
  - Mọi `By` locator đều khai báo `private readonly` bên trong từng Page class.
  - Thư mục `Tests/` **không** tham chiếu `By.` và **không** thao tác trực tiếp với `IWebElement`.
  - Thư mục `Pages/` **không** chứa `Assert.` hay `using NUnit`.
  - Áp dụng Method Chaining: `new LoginPage(Driver).MoTrang(url).DangNhapThanhCong(u, p)` trả về `CourtsPage`; `courtsPage.MoChiTietSanDauTien()` trả về `CourtDetailsPage`.

## 2. Chứng minh lợi ích POM: Đổi giao diện chỉ sửa ở MỘT chỗ

Giả sử trong phiên bản UI mới của `QuanLySanBai`, ô tìm kiếm khu vực trên `/Courts` đổi `id` từ `filterArea` sang `searchLocation` hoặc nút đăng nhập trên `/Account/Login` đổi sang `data-test="login-submit"`:

- **Trước khi có POM (ở chặng Y2–Y3):** Phải rà và sửa lại locator ở mọi test method có thao tác với phần tử đó trong `LoginTests.cs`, `CourtSearchAndDetailsTests.cs` và các file test tương lai.
- **Sau khi áp dụng POM (Y4):**
  - Toàn bộ locator của ô khu vực nằm duy nhất tại 1 dòng trong `QuanLySanBai.Tests/Pages/CourtsPage.cs`:
    ```csharp
    private readonly By filterArea = By.Id("filterArea");
    ```
    Chỉ cần đổi thành `By.Id("searchLocation")` tại **đúng 1 dòng này**; tất cả các ca test lọc khu vực trong `CourtSearchAndDetailsTests.cs` giữ nguyên 100% không cần chạm tới.
  - Tương tự, toàn bộ locator nút đăng nhập nằm duy nhất tại 1 dòng trong `QuanLySanBai.Tests/Pages/LoginPage.cs`:
    ```csharp
    private readonly By submitButton = By.CssSelector("main form button[type='submit']");
    ```
    Chỉ sửa 1 chỗ duy nhất trong `LoginPage.cs`, cả `DangNhapThanhCong` và `DangNhapSaiMatKhau` (và mọi ca Data-Driven sau này) đều tự động dùng locator mới.
