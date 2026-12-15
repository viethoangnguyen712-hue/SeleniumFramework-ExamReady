# Y6 — Test Runner, báo cáo, logging và chạy song song

## 1. Yêu cầu của đề

- Chạy song song theo class bằng `ParallelScope.Fixtures`.
- Ghi log tiến trình của từng test.
- Xuất `.trx` và/hoặc HTML.
- Tự chụp screenshot khi test thất bại.
- Nâng cao: đo và so sánh thời gian tuần tự với song song, lưu số liệu thật.

## 2. Những phần đã có trong source

| Thành phần | Vị trí | Vai trò |
|---|---|---|
| Parallel theo fixture | `Properties/AssemblyInfo.cs` | `Parallelizable(ParallelScope.Fixtures)` và tối đa 4 worker |
| Base lifecycle | `Core/BaseTest.cs` | Tạo/đóng một WebDriver cho mỗi test; đo thời lượng bằng `Stopwatch` |
| Log | `Core/TestArtifacts.cs` | Ghi START/END, tên test, trạng thái, thời gian và lỗi chụp ảnh |
| Screenshot fail | `Core/BaseTest.cs` | Tự chụp PNG nếu NUnit báo test Failed |
| TRX | `dotnet test --logger trx` | Kết quả máy đọc được |
| HTML report | `Scripts/Generate-TrxHtmlReport.ps1` | Chuyển TRX đã có thành báo cáo HTML dễ đọc |
| Runsettings | `RunSettings/Sequential.runsettings`, `Parallel.runsettings` | Worker 1 và worker 4 |
| Benchmark | `Scripts/compare-execution.ps1` | Chạy cả hai chế độ và lưu CSV + HTML |

## 3. Xuất TRX cho lần chạy thường

Mở PowerShell ở thư mục có `SeleniumFramework.csproj`:

```powershell
dotnet test .\SeleniumFramework.csproj --logger "trx;LogFileName=TestResults.trx" --results-directory .\TestResults
```

Kết quả dự kiến được ghi tại `TestResults/TestResults.trx`. Đường dẫn cụ thể được in ở cuối lệnh.

## 4. Tạo báo cáo HTML từ TRX

```powershell
.\Scripts\Generate-TrxHtmlReport.ps1 -TrxPath .\TestResults\TestResults.trx
```

Hoặc chạy wrapper CMD không phụ thuộc Execution Policy:

```powershell
.\Scripts\generate-html-report.cmd
```

Mở file HTML do script báo đã tạo bằng trình duyệt. HTML chỉ chuyển đổi dữ liệu từ TRX; nó không tự tạo kết quả kiểm thử mới.

## 5. Đo tuần tự và song song

Chỉ chạy benchmark khi website SauceDemo truy cập được và Chrome hoạt động bình thường:

```powershell
.\Scripts\compare-execution.cmd
```

Script tự restore/build một lần, sau đó chạy cả hai chế độ Chrome Headless. Kết quả được lưu tại:

- `TestResults/Benchmark/execution-comparison.csv`
- `TestResults/Benchmark/execution-comparison.html`
- `TestResults/Benchmark/Sequential/Sequential.trx`
- `TestResults/Benchmark/Parallel/Parallel.trx`
- `TestResults/Benchmark/<mode>/FrameworkArtifacts/Logs/`
- `TestResults/Benchmark/<mode>/FrameworkArtifacts/Screenshots/` nếu có test lỗi.

**Không điền số liệu mẫu vào báo cáo.** Chép thời gian thực tế từ CSV/HTML. Chạy tuần tự và song song trên cùng máy, cùng browser/headless, gần cùng điều kiện mạng. Nếu song song không nhanh hơn trong lần đo, hãy báo đúng số liệu và giải thích tác động của khởi tạo nhiều browser, CPU, RAM, mạng và tải website.

## 6. Cách đọc log và screenshot

- `START`: tên đầy đủ test, browser và chế độ headless.
- `END`: trạng thái và thời lượng.
- `SCREENSHOT`: đường dẫn ảnh khi test fail.
- `WARN`: lỗi phụ lúc ghi log hoặc đóng WebDriver.

Khi test pass, không bắt buộc tạo screenshot. Screenshot được tạo tự động khi test fail.

## 7. Minh chứng cần chụp

1. Terminal với tổng số Passed/Failed.
2. File `.trx` hoặc cửa sổ xem report HTML.
3. `execution-comparison.csv`/HTML thể hiện hai lần đo.
4. Một log có START/END. Screenshot lỗi chỉ có khi thực sự có test lỗi; không tạo lỗi giả ngoài kịch bản kiểm soát của Y9.
