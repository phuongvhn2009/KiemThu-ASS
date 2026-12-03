# Minh chứng ổn định — Y3 (Chạy 3 lần liên tiếp đều XANH, 0 `Thread.Sleep`)

- **Website kiểm thử:** `https://quanlysanbai-nhatphuong.xyz`
- **Cơ chế chờ:** 100% `WebDriverWait` (cấu hình `IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException))`), **0** `Thread.Sleep` trong toàn bộ mã nguồn.
- **Số ca kiểm thử đầy đủ (4 Fixture):** 24 ca (`SmokeTests` + `LoginTests` + `CourtSearchAndDetailsTests` + `RegisterValidationTests`).

## Kết quả 3 lần chạy liên tiếp (cập nhật bộ hoàn chỉnh 24 ca)

| Lần chạy | Lệnh thực thi | Kết quả | Thời gian |
| :---: | :--- | :---: | :---: |
| Lần 1 | `dotnet test QuanLySanBai.Tests/QuanLySanBai.Tests.csproj --no-build -l "console;verbosity=normal"` | **24 / 24 PASS** | 36.66 s |
| Lần 2 | `dotnet test QuanLySanBai.Tests/QuanLySanBai.Tests.csproj --no-build -l "console;verbosity=normal"` | **24 / 24 PASS** | 35.15 s |
| Lần 3 | `dotnet test QuanLySanBai.Tests/QuanLySanBai.Tests.csproj --no-build -l "console;verbosity=normal"` | **24 / 24 PASS** | 38.39 s |

*(Ở chặng đầu Y2–Y3 với 6 ca cơ bản, 3 lần chạy liên tiếp cũng đạt 6/6 PASS ở 21.01s, 19.20s và 18.19s).*

## Tình huống thực tế đã xử lý bằng Explicit Wait
1. **`StaleElementReferenceException` khi chuyển trang đăng nhập / submit form:** `BasePage` cấu hình bỏ qua `StaleElementReferenceException`, kết hợp `ChoTaiLai(...)` chờ phần tử cũ stale trước khi đọc kết quả trang mới.
2. **Thông báo lỗi có độ trễ sau POST đăng nhập & validation đăng ký:** Đợi `div[role='alert']` hoặc `[data-valmsg-for='...']` hiển thị với nội dung khác rỗng trước khi `Assert`.
3. **Bootstrap Modal động (`#courtLightboxModal`):** Đợi thuộc tính `class` chứa `show` và `Displayed == true` khi mở ảnh phóng to, và đợi `!cls.Contains("show") && !modal.Displayed` khi đóng modal.

![Minh chứng chạy 3 lần liên tiếp đều xanh](../screenshots/y3-3-runs-pass.png)
