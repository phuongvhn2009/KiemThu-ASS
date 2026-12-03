# Minh chứng ổn định — Y3 (Chạy 3 lần liên tiếp đều XANH, 0 `Thread.Sleep`)

- **Website kiểm thử:** `https://quanlysanbai-nhatphuong.xyz`
- **Cơ chế chờ:** 100% `WebDriverWait` (cấu hình `IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException))`), **0** `Thread.Sleep` trong toàn bộ mã nguồn.
- **Số ca kiểm thử ở chặng Y2–Y3:** 6 ca (`SmokeTests` + `LoginTests` + `CourtSearchAndDetailsTests`).

## Kết quả 3 lần chạy liên tiếp

| Lần chạy | Lệnh thực thi | Kết quả | Thời gian |
| :---: | :--- | :---: | :---: |
| Lần 1 | `dotnet test QuanLySanBai.Tests/QuanLySanBai.Tests.csproj --no-build --verbosity normal` | **6 / 6 PASS** | 21.01 s |
| Lần 2 | `dotnet test QuanLySanBai.Tests/QuanLySanBai.Tests.csproj --no-build --verbosity normal` | **6 / 6 PASS** | 19.20 s |
| Lần 3 | `dotnet test QuanLySanBai.Tests/QuanLySanBai.Tests.csproj --no-build --verbosity normal` | **6 / 6 PASS** | 18.19 s |

## Tình huống thực tế đã xử lý bằng Explicit Wait
1. **`StaleElementReferenceException` khi chuyển trang đăng nhập:** Khi submit form `/Account/Login`, trình duyệt chuyển sang `/Courts`; `WebDriverWait` cấu hình bỏ qua `StaleElementReferenceException` để chờ ổn định `body[data-signed-in='true']` trên trang đích.
2. **Thông báo lỗi có độ trễ sau POST đăng nhập:** Đợi `div[role='alert']` hiển thị với nội dung khác rỗng trước khi `Assert`.
3. **Bootstrap Modal động (`#courtLightboxModal`):** Đợi thuộc tính `class` chứa `show` và `Displayed == true` khi mở ảnh phóng to, và đợi `!cls.Contains("show") && !modal.Displayed` khi đóng modal.

![Minh chứng chạy 3 lần liên tiếp đều xanh](../screenshots/y3-3-runs-pass.png)
