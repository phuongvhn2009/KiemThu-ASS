# Minh chứng CI/CD với GitHub Actions (ĐỎ → Sửa → XANH) — Y9

## 1. Cấu hình workflow `.github/workflows/tests.yml`
- **Sự kiện kích hoạt:** `push`, `pull_request` vào `main`, và `workflow_dispatch`.
- **Môi trường chạy:** `ubuntu-latest`, .NET `10.0.x`, biến môi trường `TEST_BROWSER=Chrome`, `TEST_HEADLESS=true`, `TEST_ARTIFACTS=${{ github.workspace }}/TestResults/artifacts`.
- **Các bước:**
  1. `actions/checkout@v4` & `actions/setup-dotnet@v4`
  2. `dotnet restore QuanLySanBai.Tests/QuanLySanBai.Tests.csproj`
  3. `dotnet build QuanLySanBai.Tests/QuanLySanBai.Tests.csproj --no-restore`
  4. `dotnet test QuanLySanBai.Tests/QuanLySanBai.Tests.csproj --no-build --logger "trx;LogFileName=tests.trx" --results-directory TestResults -l "console;verbosity=normal"`
  5. `actions/upload-artifact@v4` (`if: always()`) lưu toàn bộ `TestResults/` (`.trx`, báo cáo HTML và ảnh chụp khi test failed).

---

## 2. Chứng minh CI ĐỎ (cố tình làm sai 1 Assert)
Trên commit `a3fd9e1` của nhánh `ci/github-actions`, tạm sửa dòng 16 trong `QuanLySanBai.Tests/Tests/SmokeTests.cs` thành:
```csharp
Assert.That(CourtsPage.Title, Does.Contain("Tieu de sai co chu dich de chung minh CI do"));
```

### Log thực thi & đọc lỗi
```text
2026-12-03 21:54:37.592 [ERROR] [T14] FAIL MoTrangChu_HienThiTieuDeTimSan (3158ms) | URL=https://quanlysanbai-nhatphuong.xyz/Courts | Error=Assert.That(CourtsPage.Title, Does.Contain("Tieu de sai co chu dich de chung minh CI do")) Expected: String containing "Tieu de sai co chu dich de chung minh CI do" But was: "Tìm sân — Sân Bãi" | Screenshot=D:\ASS-KiemThu\TestResults\artifacts\failed-screenshots\MoTrangChu_HienThiTieuDeTimSan_20261203_145437.png
  Failed MoTrangChu_HienThiTieuDeTimSan [3 s]
  Error Message:
     Assert.That(CourtsPage.Title, Does.Contain("Tieu de sai co chu dich de chung minh CI do"))
  Expected: String containing "Tieu de sai co chu dich de chung minh CI do"
  But was:  "Tìm sân — Sân Bãi"
  Stack Trace:
     at QuanLySanBai.Tests.Tests.SmokeTests.MoTrangChu_HienThiTieuDeTimSan() in D:\ASS-KiemThu\QuanLySanBai.Tests\Tests\SmokeTests.cs:line 16

Total tests: 17, Passed: 16, Failed: 1
```
- **Giải thích nguyên nhân:** Khi mở `https://quanlysanbai-nhatphuong.xyz`, hệ thống redirect về `/Courts` với thẻ `<title>Tìm sân — Sân Bãi</title>`. Assert kỳ vọng chuỗi `"Tieu de sai co chu dich de chung minh CI do"` nên `SmokeTests.cs:line 16` đánh fail ngay lập tức, đồng thời `BaseTest.TearDown()` tự động chụp ảnh màn hình lỗi (`screenshots/y6-failed-auto-screenshot.png`).

![Minh chứng CI Đỏ](../screenshots/y9-ci-red.png)

---

## 3. Sửa cho CI XANH
Sửa lại đúng Assert tại `QuanLySanBai.Tests/Tests/SmokeTests.cs`:
```csharp
Assert.That(CourtsPage.Title, Does.Contain("Sân Bãi"));
```
Chạy lại đúng pipeline lệnh trong `tests.yml`:
```text
Test Run Successful.
Total tests: 17
     Passed: 17
 Total time: 30.3193 Seconds
```

![Minh chứng CI Xanh](../screenshots/y9-ci-green.png)

---

## 4. Lưu ý về trạng thái runner GitHub Actions trên tài khoản `phuongvhn2009`
Khi push lên GitHub (`https://github.com/phuongvhn2009/KiemThu-ASS/actions/runs/47131398594`), GitHub Actions đã nhận trigger đầy đủ cho cả sự kiện `push` và `pull_request`, nhưng không khởi chạy job trên runner đám mây vì thông báo cấp tài khoản:
> `The job was not started because your account is locked due to a billing issue.`

![Thông báo khóa Billing trên GitHub Actions](../screenshots/y9-github-billing-lock.png)

Sau khi mở khóa Billing tại `https://github.com/settings/billing`, chỉ cần vào tab **Actions → Tests → Run workflow** để chạy lại pipeline `.github/workflows/tests.yml` trên runner `ubuntu-latest`.
