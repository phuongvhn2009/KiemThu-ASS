# Báo cáo tổng hợp Assignment — Kiểm thử nâng cao cùng AI (.NET)

- **Sinh viên / GitHub:** `phuongvhn2009` ([`https://github.com/phuongvhn2009/KiemThu-ASS`](https://github.com/phuongvhn2009/KiemThu-ASS))
- **Website kiểm thử (SUT):** [`https://quanlysanbai-nhatphuong.xyz`](https://quanlysanbai-nhatphuong.xyz) (Hệ thống Quản lý & Đặt sân thể thao ASP.NET Core MVC)
- **Công nghệ:** .NET 10, NUnit 4.3.2, Selenium WebDriver 4.52.0, GitHub Actions

---

## Tổng quan kết quả đạt được (10 / 10 Yêu cầu)

| Yêu cầu | Trạng thái | Tóm tắt kết quả & Bằng chứng |
| :--- | :---: | :--- |
| **Y1 — Thiết lập môi trường & test đầu tiên** | Đạt | Khởi tạo `QuanLySanBai.Tests` trên .NET 10 + NUnit + Selenium, khởi tạo Git ngay từ đầu với Conventional Commits (`1454910`), kiểm tra mở trang chủ chuyển sang `/Courts` và `<title>` chứa `"Sân Bãi"`. |
| **Y2 — Tự động hóa luồng với Selenium** | Đạt | Tự động hóa luồng đăng nhập (`/Account/Login`) và luồng tìm sân / mở chi tiết sân (`/Courts` → `/Courts/Details/1`), dùng locator ổn định (`#Login`, `#Password`, `#filterSport`, `#filterArea`, `#courtGalleryZoomTrigger`), tránh XPath dài dễ vỡ. |
| **Y3 — Tình huống thực tế & WebDriverWait** | Đạt | **0 `Thread.Sleep`** toàn dự án. Xử lý `StaleElementReferenceException` khi chuyển trang (`ChoTaiLai`), độ trễ thông báo lỗi `div[role='alert']`, và Bootstrap modal động `#courtLightboxModal.show`. Chạy **3 lần liên tiếp đều 24/24 PASS** (`36.66s`, `35.15s`, `38.39s`) — xem [y3-stability-proof.md](y3-stability-proof.md). |
| **Y4 — OOP & Page Object Model** | Đạt | Refactor hoàn chỉnh sang `BasePage` và 6 Page riêng (`LoginPage`, `RegisterPage`, `CourtsPage`, `CourtDetailsPage`, `BookingsPage`, `AccessDeniedPage`). Mọi `By` để `private readonly`, `Tests/` không có `By.`, `Pages/` không có `Assert.`. Minh chứng đổi locator chỉ sửa 1 chỗ tại [y4-pom-proof.md](y4-pom-proof.md). |
| **Y5 — Cấu hình & Data-Driven JSON** | Đạt | Tách cấu hình ra `Config/appsettings.json` (`ConfigReader` hỗ trợ override qua biến môi trường), `DriverFactory` đa trình duyệt, `BaseTest`, Data-Driven JSON qua `[TestCaseSource]` phủ đủ ca thường/biên/lỗi (`login-cases.json`: 7 ca, `court-search-cases.json`: 6 ca, `register-validation-cases.json`: 7 ca). |
| **Y6 — Song song, Logging & Báo cáo** | Đạt | Bật `ParallelScope.Fixtures` (`LevelOfParallelism = 3`), log có timestamp & ThreadId (`[T13]..[T16]`), xuất `.trx` + `ketqua-baocao.html`, tự chụp ảnh khi fail (`screenshots/y6-failed-auto-screenshot.png`). Đo thực tế: tuần tự **58.23s** → song song **31.97s** (**nhanh hơn 45.1%**) — xem [y6-parallel-benchmark.md](y6-parallel-benchmark.md). |
| **Y7 — Khai thác AI có kiểm soát** | Đạt | Thực hành quy trình **AI soạn, Người duyệt** cho `/Account/Register`: lưu Prompt 4 phần, chọn lọc **14 ca** (giữ/sửa 7 ca, loại 7 ca có lý do đối chiếu DOM thật), bắt **2 lỗi AI nghiêm trọng** (bịa locator `#FullName`/`#Phone` và dùng `Thread.Sleep` + Assert sai quy tắc Gmail), chấm checklist 6 điểm — xem chi tiết tại [y7-ai-audit.md](y7-ai-audit.md). |
| **Y8 — Git nâng cao & Merge Conflict** | Đạt | Lịch sử repo có **6 Pull Request thật đã được merge** vào `main`, commit sạch chuẩn Conventional Commits, đã mô phỏng và giải quyết thành công xung đột giữa `docs/conflict-a` và `docs/conflict-b` — xem [y8-git-conflict.md](y8-git-conflict.md). |
| **Y9 — CI/CD GitHub Actions** | Đạt | Tạo `.github/workflows/tests.yml` tự chạy khi push & PR vào `main` (Chrome headless, upload artifacts `.trx`, HTML, ảnh lỗi). Đã thực hiện quy trình chứng minh **ĐỎ (16 Pass / 1 Fail tại `SmokeTests.cs:16`) → đọc log → sửa thành XANH (17/17 PASS)** — xem [y9-ci-proof.md](y9-ci-proof.md) (kèm ghi chú trạng thái khóa Billing trên tài khoản GitHub). |
| **Y10 — Đóng gói nghề nghiệp** | Đạt | Hoàn thiện `README.md` đủ mục + badge CI + ảnh minh họa, rà soát không lọt mật khẩu Admin/Owner hay token, kiểm chứng clone repo ra thư mục trống build & chạy **24/24 PASS** theo đúng `README.md`. |

---

## Kiểm tra tĩnh & Bảo mật trước khi nộp

- Tìm `Thread.Sleep` trong `QuanLySanBai.Tests/` → **0 kết quả**
- Tìm `By.` trong `QuanLySanBai.Tests/Tests/` → **0 kết quả**
- Tìm `Assert.` trong `QuanLySanBai.Tests/Pages/` → **0 kết quả**
- Rà soát mật khẩu nhạy cảm (Admin/Chủ cơ sở), connection string SQL Server, GitHub PAT → **0 kết quả**
- Build `QuanLySanBai.Tests.csproj` → **0 Warning(s), 0 Error(s)**
- Kết quả chạy cuối cùng toàn bộ bộ kiểm thử → **24 / 24 PASS**
