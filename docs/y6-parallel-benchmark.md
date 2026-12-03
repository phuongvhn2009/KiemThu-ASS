# So sánh chạy tuần tự vs song song & Báo cáo — Y6

- **Cấu hình song song (`QuanLySanBai.Tests/Tests/AssemblyInfo.cs`):**
  ```csharp
  [assembly: Parallelizable(ParallelScope.Fixtures)]
  [assembly: LevelOfParallelism(3)]
  ```
- **Logging & Báo cáo:**
  - `Utilities/Log.cs`: ghi log có timestamp, mức (`INFO`/`ERROR`) và Thread ID (`[T13]`, `[T14]`, `[T15]`).
  - `Core/BaseTest.cs`: đo `Stopwatch` từng test, tự động chụp ảnh qua `ScreenshotHelper.Capture` và đính kèm `TestContext.AddTestAttachment` khi test rớt (`TestStatus.Failed`).
  - `Core/TestSuiteHooks.cs` + `Utilities/HtmlReportWriter.cs`: tổng hợp thread-safe bằng `ConcurrentBag<TestRunRecord>` và xuất báo cáo `ketqua-baocao.html` kèm `.trx` (`--logger "trx;LogFileName=ketqua.trx"`).

## Bảng so sánh thời gian chạy (17 test cases trên 3 Fixture)

| Chế độ chạy | Lệnh thực thi | Kết quả | Thời gian (`dotnet test` đo thực tế) | Mức cải thiện |
| :--- | :--- | :---: | :---: | :---: |
| **Tuần tự** (`1` worker) | `dotnet test QuanLySanBai.Tests/QuanLySanBai.Tests.csproj --no-build -- NUnit.NumberOfTestWorkers=1` | **17 / 17 PASS** | **58.23 s** (Test duration: 56 s) | Baseline |
| **Song song theo class** (`ParallelScope.Fixtures`, `LevelOfParallelism = 3`) | `dotnet test QuanLySanBai.Tests/QuanLySanBai.Tests.csproj --no-build --logger "trx;LogFileName=ketqua.trx" --results-directory TestResults` | **17 / 17 PASS** | **31.97 s** (Test duration: 31.25 s) | **Nhanh hơn 45.1%** |

![Báo cáo HTML kết quả kiểm thử song song](../screenshots/y6-html-report.png)
