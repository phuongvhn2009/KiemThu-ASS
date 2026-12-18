[![Tests](https://github.com/phuongvhn2009/KiemThu-ASS/actions/workflows/tests.yml/badge.svg)](https://github.com/phuongvhn2009/KiemThu-ASS/actions/workflows/tests.yml)

# QuanLySanBai.Tests — Framework Kiểm thử Tự động (C#, Selenium 4, NUnit 4)

Framework kiểm thử tự động End-to-End chuẩn **Page Object Model + Data-Driven** cho hệ thống đặt sân thể thao thực tế [`https://quanlysanbai-nhatphuong.xyz`](https://quanlysanbai-nhatphuong.xyz) (source web: [`phuongvhn2009/QuanLySanBai`](https://github.com/phuongvhn2009/QuanLySanBai)), được xây dựng tăng dần qua trọn vẹn 10 yêu cầu (Y1 → Y10) của học phần **Kiểm thử nâng cao cùng AI (.NET)**.

## Công nghệ sử dụng

- **.NET 10 SDK** (`net10.0`)
- **NUnit 4.3.2** & **NUnit3TestAdapter 5.0.0**
- **Selenium WebDriver 4.52.0** & **Selenium.Support 4.52.0** (Chrome / Firefox / Edge, Selenium Manager tự động tải driver)
- **Microsoft.Extensions.Configuration.Json / Binder 10.0.0**
- **GitHub Actions** (CI/CD trên `ubuntu-latest` chạy Chrome headless)

## Cấu trúc thư mục

```text
KiemThu-ASS/
├── .github/workflows/tests.yml           # Workflow CI tự chạy khi push & PR vào main
├── QuanLySanBai.Tests/
│   ├── AI/
│   │   ├── AiAssistantModels.cs          # Model lệnh & kết quả thực thi AI
│   │   ├── AiIntentParser.cs             # Phân tích yêu cầu tiếng Việt (Gemini API + NLP nội bộ)
│   │   └── AiTestAssistant.cs            # AI thực thi quét slot, đặt giữ chỗ, kiểm tra Admin/CoSo
│   ├── Config/
│   │   ├── appsettings.json              # BaseUrl, Browser, Timeout, DataSource, Role accounts
│   │   ├── TestConfig.cs
│   │   └── ConfigReader.cs               # Đọc cấu hình + hỗ trợ override qua biến môi trường
│   ├── Core/
│   │   ├── DriverFactory.cs              # Khởi tạo Chrome / Firefox / Edge (headless & incognito)
│   │   ├── BaseTest.cs                   # SetUp/TearDown, auto screenshot cả PASS và FAIL
│   │   └── TestSuiteHooks.cs             # [SetUpFixture] xuất HTML, PDF, XLSX, LOG sau mỗi lượt chạy
│   ├── Data/
│   │   ├── LoginCase.cs / login-cases.json                   # 7 ca (thường, biên, lỗi)
│   │   ├── CourtSearchCase.cs / court-search-cases.json      # 6 ca (thường, biên, lỗi)
│   │   ├── RegisterValidationCase.cs / register-validation-cases.json # 7 ca thẩm định AI
│   │   ├── SqlServerDataReader.cs / setup-testdata.sql       # Hỗ trợ đọc test data từ SQL Server
│   │   └── TestDataReader.cs
│   ├── Pages/
│   │   ├── BasePage.cs                   # WebDriverWait wrappers (0 Thread.Sleep)
│   │   ├── LoginPage.cs / RegisterPage.cs / AccessDeniedPage.cs
│   │   ├── CourtsPage.cs / CourtDetailsPage.cs
│   │   ├── BookingsPage.cs / BookingDetailsPage.cs / PaymentPage.cs
│   │   ├── MatchmakingPage.cs / CoSoDashboardPage.cs / AdminDashboardPage.cs
│   ├── Tests/
│   │   ├── AssemblyInfo.cs               # ParallelScope.Fixtures, LevelOfParallelism(3)
│   │   ├── SmokeTests.cs                 # [Category("Smoke")]
│   │   ├── LoginTests.cs                 # [Category("Login")], [Category("Security")]
│   │   ├── CourtSearchAndDetailsTests.cs # [Category("Courts")], [Category("Details")]
│   │   ├── RegisterValidationTests.cs    # [Category("Register")] — bộ test Y7 sau thẩm định AI
│   │   ├── BookingWorkflowTests.cs       # [Category("Booking")] — E2E Đặt sân/Thanh toán/Hủy/Chống trùng
│   │   ├── MatchmakingTests.cs           # [Category("Matchmaking")] — Ghép trận thuận/nghịch
│   │   ├── RoleUseCaseTests.cs           # [Category("Roles")], [Category("CoSo")], [Category("Admin")]
│   │   ├── AiAssistantTests.cs           # [Category("AI")] — Trợ lý AI xử lý yêu cầu thuận/nghịch
│   │   └── DefectDetectionTests.cs       # [Category("DemoFail")], [Category("BugReport")] — 2 ca phát hiện bug (Failed)
│   ├── Utilities/
│   │   ├── Log.cs                        # Logging theo timestamp + ThreadId + xuất NhatKy_*.log
│   │   ├── ScreenshotHelper.cs           # Chụp ảnh lỗi, ảnh PASS, ảnh quét slot (.png)
│   │   ├── TestCaseInfoAttribute.cs      # Metadata Mã TC, Phần, Điều kiện trước, Các bước, Mong đợi
│   │   ├── TestReportCollector.cs        # Thu thập kết quả thread-safe (ConcurrentBag)
│   │   ├── HtmlReportWriter.cs           # Xuất TestReport.html
│   │   ├── PdfReportWriter.cs            # Xuất TestReport.pdf (QuestPDF)
│   │   └── ExcelReportWriter.cs          # Xuất TestReport.xlsx (ClosedXML, 11 cột)
│   └── QuanLySanBai.Tests.csproj
├── run-tests.ps1                         # Script 1 lệnh chạy test + xuất đủ báo cáo
├── ai-assistant.ps1                      # CLI tương tác Trợ lý AI tiếng Việt
├── docs/                                 # Tài liệu minh chứng Y3–Y10 & báo cáo tổng hợp
├── screenshots/                          # Ảnh chụp minh chứng thực tế
└── README.md
```

## Yêu cầu môi trường & Cách chạy

### 1. Yêu cầu
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Google Chrome (hoặc Firefox / Microsoft Edge)

### 2. Chạy kiểm thử tại máy cá nhân

```powershell
# Clone repository
git clone https://github.com/phuongvhn2009/KiemThu-ASS.git
cd KiemThu-ASS

# Khôi phục gói & build (0 Warning, 0 Error)
dotnet restore QuanLySanBai.Tests/QuanLySanBai.Tests.csproj
dotnet build QuanLySanBai.Tests/QuanLySanBai.Tests.csproj --no-restore

# Chạy toàn bộ 39 test cases qua script (37 Passed + 2 ca phát hiện Bug Failed, xuất đủ HTML, PDF, XLSX, LOG, PNG)
.\run-tests.ps1

# Hoặc chạy chỉ các ca PASS (37/37 Xanh) / chỉ các ca phát hiện Bug (2 ca Đỏ)
.\run-tests.ps1 -OnlyPass
.\run-tests.ps1 -OnlyFail

# Hoặc chạy lọc theo Category / mã ca
.\run-tests.ps1 -Filter "Category=Booking"
.\run-tests.ps1 -Filter "Category=Roles"
.\run-tests.ps1 -Filter "Category=AI"

# Khởi chạy Trợ lý AI tương tác (hoặc truyền prompt trực tiếp)
.\ai-assistant.ps1 -Prompt "Quét tìm sân Cầu lông trống sau 22 ngày ở Hồ Chí Minh" -ShowBrowser

# Chạy trực tiếp bằng dotnet test
dotnet test QuanLySanBai.Tests/QuanLySanBai.Tests.csproj --no-build --logger "trx;LogFileName=ketqua.trx" --results-directory TestResults -l "console;verbosity=normal"
```

### 3. Ghi đè cấu hình qua biến môi trường (tùy chọn)

```powershell
$env:TEST_BROWSER = "Chrome"      # Chrome | Firefox | Edge
$env:TEST_HEADLESS = "true"       # true | false
$env:TEST_BASE_URL = "https://quanlysanbai-nhatphuong.xyz"
$env:TEST_ARTIFACTS = "$PWD\TestResults\artifacts"
$env:TEST_DATA_SOURCE = "Json"    # Json | SqlServer
$env:TEST_SQL_CONNECTION_STRING = "Server=.;Database=...;Trusted_Connection=True;TrustServerCertificate=True;"
$env:GEMINI_API_KEY = ""          # Tùy chọn: bật phân tích NLP qua Gemini API
```

## Tổng hợp 10 yêu cầu Assignment (Y1 → Y10)

| YC | Nội dung | Minh chứng trong repo |
| :-: | :--- | :--- |
| **Y1** | Khởi tạo dự án NUnit + Selenium (.NET 10), mở trang & assert tiêu đề | `SmokeTests.cs`, commit `1454910` |
| **Y2** | Tự động hóa luồng đăng nhập & tìm sân/chi tiết sân, locator `#id` ổn định | `LoginTests.cs`, `CourtSearchAndDetailsTests.cs`, PR #1 |
| **Y3** | 100% `WebDriverWait`, **0 `Thread.Sleep`**, chạy 3 lần liên tiếp 24/24 XANH | [docs/y3-stability-proof.md](docs/y3-stability-proof.md) |
| **Y4** | Page Object Model (`BasePage` + 11 Page riêng), đổi locator chỉ sửa 1 chỗ | [docs/y4-pom-proof.md](docs/y4-pom-proof.md), PR #2 |
| **Y5** | `appsettings.json`, `DriverFactory`, `BaseTest`, Data-Driven JSON (`≥ 6` ca mỗi bộ) | `Config/`, `Data/*.json`, PR #3 |
| **Y6** | Song song `ParallelScope.Fixtures`, logging, `.trx` + HTML report, auto screenshot | [docs/y6-parallel-benchmark.md](docs/y6-parallel-benchmark.md), PR #4 |
| **Y7** | Khai thác AI có kiểm soát: Prompt, bảng GIỮ/BỎ/SỬA (loại 7 ca), bắt 2 lỗi AI, 6-point checklist | [docs/y7-ai-audit.md](docs/y7-ai-audit.md), PR #6 |
| **Y8** | Git nâng cao: 7 Pull Request thật đã merge + mô phỏng & xử lý Merge Conflict | [docs/y8-git-conflict.md](docs/y8-git-conflict.md) |
| **Y9** | GitHub Actions `.github/workflows/tests.yml` + chứng minh CI ĐỎ → sửa → CI XANH | [docs/y9-ci-proof.md](docs/y9-ci-proof.md), PR #5 |
| **Y10** | Đóng gói nghề nghiệp: `README.md`, badge CI, profile, báo cáo tổng hợp, kiểm chứng clone sạch | [docs/bao-cao-tong-hop.md](docs/bao-cao-tong-hop.md) |

## Ảnh minh họa thực tế

### Chạy ổn định 3 lần liên tiếp đều XANH (24/24 PASS)
![3 lần chạy liên tiếp xanh](screenshots/y3-3-runs-pass.png)

### Báo cáo HTML tự động (39 test cases · chạy song song 3 luồng)
![Báo cáo HTML](screenshots/y6-html-report.png)

### Minh chứng Pipeline ĐỎ → Sửa → XANH & Tự chụp ảnh khi Fail
![CI Đỏ](screenshots/y9-ci-red.png)
![CI Xanh](screenshots/y9-ci-green.png)
![GitHub Actions chạy thực tế](screenshots/y9-github-actions.png)
![Tự chụp ảnh khi Fail](screenshots/y6-failed-auto-screenshot.png)

### Pull Request thật đã Merge (Closed 7) & GitHub Profile
![Pull Request](screenshots/y8-pull-request.png)
![GitHub Profile](screenshots/y10-profile.png)
