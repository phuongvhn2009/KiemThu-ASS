# Khai thác AI có kiểm soát (AI soạn, Người duyệt) — Y7

- **Tính năng kiểm thử:** Đăng ký tài khoản & kiểm tra ràng buộc dữ liệu (`/Account/Register`) trên `https://quanlysanbai-nhatphuong.xyz/Account/Register`.
- **Nguyên tắc áp dụng:** AI hỗ trợ sinh bộ test case thô và bản nháp Page Object / Test Method; kỹ sư kiểm thử tự đối chiếu trực tiếp DOM thật & code server (`Register.cshtml`, `AccountController.cs`, `AccountModels.cs`) để **chọn lọc (GIỮ/BỎ/SỬA)**, **bắt lỗi AI** và **thẩm định 6 điểm** trước khi đưa vào framework.

---

## 1. Prompt gốc (đủ 4 thành phần)

> **[Vai trò]**
> Bạn là Senior QA Automation Engineer chuyên kiểm thử hệ thống web ASP.NET Core MVC bằng C#, Selenium WebDriver 4 và NUnit 4.
>
> **[Ngữ cảnh framework]**
> Tôi đang phát triển framework `QuanLySanBai.Tests` (.NET 10, NUnit 4, Selenium 4, kiến trúc Page Object Model gồm `BasePage`, `BaseTest`, `TestDataReader`, không sử dụng `Thread.Sleep`, toàn bộ `By` để `private readonly` trong `Pages/`, không viết `Assert` trong `Pages/`) cho hệ thống đặt sân thể thao `https://quanlysanbai-nhatphuong.xyz`.
>
> **[Yêu cầu rõ]**
> Hãy thiết kế bộ gồm 14 test case (đầy đủ 3 nhóm: Ca thường / Happy Path, Ca biên / Boundary, và Ca lỗi / Negative) cho chức năng **Đăng ký tài khoản (`/Account/Register`)**, sau đó đề xuất `RegisterPage.cs` và test method `RegisterValidationTests.cs` tuân thủ chuẩn framework.
>
> **[Định dạng đầu ra]**
> Trình bày bộ test case bằng bảng Markdown 5 cột (`Mã TC | Nhóm | Tên kịch bản | Dữ liệu đầu vào | Kết quả mong đợi`), kèm code C# đề xuất.

---

## 2. Bộ 14 test case AI sinh & Bảng chọn lọc GIỮ / BỎ / SỬA

| Mã TC | Nhóm | Kịch bản AI đề xuất | Dữ liệu & Kỳ vọng AI nêu | Quyết định | Lý do đối chiếu thực tế trên `quanlysanbai-nhatphuong.xyz` |
| :--- | :--- | :--- | :--- | :---: | :--- |
| `TC_REG_01` | Happy Path | Đăng ký tài khoản mới hợp lệ và chuyển về trang đăng nhập | Nhập đủ Họ tên, SĐT `098...`, Gmail, mật khẩu 8 ký tự → Redirect `/Account/Login` | **BỎ** | Tạo tài khoản rác vào DB production mỗi lần chạy CI (`POST /Account/Register` còn bị rate-limit 30 req/phút). Luồng xác thực thật đã được kiểm thử bằng tài khoản demo cố định ở `LoginTests`. |
| `TC_REG_02` | Happy Path | Xác thực mã OTP gửi về SMS khi đăng ký | Nhập OTP 6 số nhận qua SMS → Kích hoạt tài khoản | **BỎ** | Hệ thống **không có** bước xác thực OTP SMS (`AccountController.Register` tạo tài khoản trực tiếp sau validate). AI tự suy đoán theo app thương mại điện tử khác. |
| `TC_REG_03` | Happy Path | Tích chọn checkbox "Tôi đồng ý với Điều khoản sử dụng" | Tích checkbox trước khi bấm nút Đăng ký | **BỎ** | Kiểm tra DOM thật `Register.cshtml`: **không có** checkbox Điều khoản sử dụng trên form `#registerForm`. |
| `TC_REG_04` | Happy Path | Đăng ký bằng email công ty hoặc `@yahoo.com` hợp lệ | Nhập `user@yahoo.com` → Hệ thống chấp nhận | **SỬA → `REG_01`** | **AI hiểu sai nghiệp vụ!** `Register.cshtml` và `ProfileModel.GmailPattern` ép buộc regex `@gmail.com`; nhập `@yahoo.com` bị chặn ngay với lỗi `"Vui lòng nhập địa chỉ Gmail hợp lệ (example@gmail.com)"`. |
| `TC_REG_05` | Negative | Đăng ký khi SĐT đã tồn tại trong hệ thống | Nhập `0991111103` → Hiện thông báo trùng SĐT | **BỎ** | Phụ thuộc trạng thái DB & tốn lượt POST vào endpoint giới hạn rate-limit; không phù hợp chạy lặp song song nhiều lần trên CI tự động. |
| `TC_REG_06` | Negative | Email không phải `@gmail.com` (`nguyenvana@yahoo.com`) | Chuyển thành ca kiểm thử rule Gmail riêng của hệ thống | **GIỮ (`REG_01`)** | Khớp 100% logic JS trong `Register.cshtml` và server validation (`GmailErrorMessage`). |
| `TC_REG_07` | Negative | Email sai định dạng thiếu `@` và tên miền (`khongphaiemail`) | Bị chặn, hiển thị lỗi tại `[data-valmsg-for='Email']` | **GIỮ (`REG_02`)** | Xác minh thực tế hiển thị `"Vui lòng nhập địa chỉ Gmail hợp lệ (example@gmail.com)"`. |
| `TC_REG_08` | Boundary | Số điện thoại 9 chữ số (`091234567`) — biên dưới | Báo lỗi `"Số điện thoại gồm 10 chữ số, bắt đầu bằng 0."` | **GIỮ (`REG_03`)** | Khớp `RegularExpression(@"^0[0-9]{9}$")` ở `AccountModels.cs`. |
| `TC_REG_09` | Boundary | Số điện thoại 10 chữ số nhưng không bắt đầu bằng `0` (`8412345678`) | Báo lỗi yêu cầu bắt đầu bằng `0` | **GIỮ (`REG_04`)** | Kiểm tra chính xác tiền tố `0` của chuẩn SĐT Việt Nam. |
| `TC_REG_10` | Boundary | Mật khẩu 7 ký tự (`Abc@123`) — biên dưới `< 8` | Báo lỗi `"Mật khẩu phải từ 8 đến 128 ký tự."` | **GIỮ (`REG_05`)** | Khớp `StringLength(128, MinimumLength = 8)` trong `RegisterModel`. |
| `TC_REG_11` | Negative | Mật khẩu xác nhận không khớp (`MatKhau@123` vs `MatKhau@999`) | Báo lỗi `"Mật khẩu xác nhận không khớp."` | **GIỮ (`REG_06`)** | Khớp `[Compare(nameof(Password))]` trong `RegisterModel`. |
| `TC_REG_12` | Negative | Bỏ trống trường bắt buộc Họ và tên | Báo lỗi `"Vui lòng nhập họ và tên."` | **GIỮ (`REG_07`)** | Khớp `[Required]` trên `HoVaTen` và jQuery Unobtrusive Validation. |
| `TC_REG_13` | Boundary | Kiểm tra nút ẩn/hiện mật khẩu (icon con mắt) | Bấm icon mắt đổi `type="password"` sang `"text"` | **BỎ** | Trên `Register.cshtml` không có nút toggle hiển thị mật khẩu; thẻ `<input>` chỉ dùng `DataAnnotations` chuẩn. |
| `TC_REG_14` | Negative | Đăng ký bị chặn khi mật khẩu không có ký tự đặc biệt | Yêu cầu ≥ 1 chữ hoa, 1 số, 1 ký tự đặc biệt | **BỎ** | `AccountController.ValidateRegistration` và `RegisterModel` **chỉ kiểm tra độ dài 8–128 ký tự**, không bắt buộc ký tự đặc biệt hay chữ hoa. |

*(Tổng kết chọn lọc: **7 GIỮ/SỬA đưa vào JSON Data-Driven (`REG_01` → `REG_07`), 7 BỎ có lý do đối chiếu DOM/code thật** — vượt mức yêu cầu loại ≥ 3 ca).*

---

## 3. Bắt buộc — Ghi nhận các lần AI trả lời SAI & cách phát hiện

Trong quá trình AI sinh bản nháp `RegisterPage.cs` và test case cho `/Account/Register`, **đã phát hiện 2 lỗi nghiêm trọng** khi đối chiếu với DOM thật và code `QuanLySanBai`:

### Lỗi AI #1: Bịa locator không tồn tại trên DOM thật
- **Đề xuất sai của AI:**
  ```csharp
  private readonly By fullNameInput = By.Id("FullName");
  private readonly By phoneInput = By.Id("Phone");
  private readonly By submitBtn = By.CssSelector("[data-testid='btn-register']");
  ```
- **Vì sao sai:** AI đoán tên biến tiếng Anh phổ biến (`FullName`, `Phone`, `data-testid`) mà không kiểm tra HTML thật do ASP.NET Core `asp-for` TagHelper render từ `ProfileModel`. Trên trang thật `https://quanlysanbai-nhatphuong.xyz/Account/Register`, các `id` thực tế là **`HoVaTen`**, **`SoDienThoai`**, **`Email`**, **`Password`**, **`ConfirmPassword`**, và nút submit là **`#registerForm button[type='submit']`** (không hề có `data-testid`).
- **Cách phát hiện:** Đối chiếu trực tiếp HTML tải từ `/Account/Register` và đọc `Views/Account/Register.cshtml` + `Views/Account/_ProfileFields.cshtml`. Nếu giữ nguyên code AI sẽ bị `WebDriverTimeoutException` ngay bước `Tim(fullNameInput)`.

### Lỗi AI #2: Vi phạm chuẩn không `Thread.Sleep` & Assert sai nghiệp vụ Gmail
- **Đề xuất sai của AI:**
  1. AI chèn `Thread.Sleep(1000);` ngay sau `submitBtn.Click()` với lý do *"đợi JS validation chạy xong rồi mới đọc lỗi"* — vi phạm trực tiếp tiêu chí cấm tuyệt đối `Thread.Sleep` của Y3.
  2. AI xếp kịch bản nhập `user@yahoo.com` vào nhóm **Happy Path (hợp lệ)**. Thực tế đoạn script trong `Register.cshtml` kiểm tra `gmailRegex = /^[a-zA-Z0-9]+([._%+-][a-zA-Z0-9]+)*@gmail\.com$/` và chặn submit ngay ở client với thông báo `"Vui lòng nhập địa chỉ Gmail hợp lệ (example@gmail.com)"`.
- **Cách phát hiện & khắc phục:**
  - Chạy rà soát tĩnh từ khóa `Thread.Sleep` và thay bằng `Wait.Until(d => { var el = d.FindElement(msgLocator); return el.Displayed && !string.IsNullOrWhiteSpace(el.Text) ? el : null; })` trong `RegisterPage.LayLoiTruong(...)`.
  - Đọc logic `validateGmail()` trong `Register.cshtml` và kiểm chứng bằng trình duyệt thật, sửa thành ca lỗi `REG_01_Loi_EmailKhongPhaiGmail` đúng nghiệp vụ.

---

## 4. Checklist thẩm định 6 điểm cho mã nguồn sau duyệt

- [x] **1. Locator thật:** Tất cả 7 locator trong `RegisterPage.cs` (`#registerForm`, `#HoVaTen`, `#SoDienThoai`, `#Email`, `#Password`, `#ConfirmPassword`, `#registerForm button[type='submit']`, `[data-valmsg-for='...']`) khớp 100% DOM thật trên `https://quanlysanbai-nhatphuong.xyz/Account/Register`.
- [x] **2. Assert đúng nghiệp vụ:** Assert ở lại đúng `/Account/Register` (`DangOTrangDangKy()`) và nội dung thông báo lỗi tiếng Việt chính xác từng quy tắc (`Gmail hợp lệ`, `10 chữ số`, `bắt đầu bằng 0`, `8 đến 128 ký tự`, `không khớp`, `họ và tên`).
- [x] **3. Dùng Wait chuẩn:** 100% `WebDriverWait` qua `BasePage.Tim()`, `TimHienThi()`, `Wait.Until(...)`; **0** `Thread.Sleep`.
- [x] **4. Đúng chuẩn khung:** `RegisterPage` kế thừa `BasePage`, mọi `By` là `private readonly`, không chứa `Assert`; `RegisterValidationTests` kế thừa `BaseTest`, dùng `[TestCaseSource]` đọc `Data/register-validation-cases.json`, gắn `[Category("Register")]`.
- [x] **5. Không thừa:** Không dư hàm/biến/using; build sạch **0 Warning, 0 Error**; chạy song song an toàn với 3 Fixture còn lại (`24/24 PASS`).
- [x] **6. Hiểu từng dòng:** `DienThongTinVaGui` sử dụng script `validateGmail` và jQuery Unobtrusive Validation nên các ca lỗi không gửi POST thừa lên production; khi kiểm tra lỗi của các trường khác (`SoDienThoai`, `Password`, `ConfirmPassword`, `HoVaTen`), dữ liệu `Email` phải để hợp lệ dạng `@gmail.com` để không bị hàm `validateGmail()` chặn trước.
