# SeleniumFramework — SauceDemo UI Automation (.NET)

[![Selenium NUnit Tests](https://github.com/OWNER/REPOSITORY/actions/workflows/tests.yml/badge.svg)](https://github.com/OWNER/REPOSITORY/actions/workflows/tests.yml)

Framework kiểm thử giao diện tự động cho website demo [SauceDemo](https://www.saucedemo.com/) bằng C#, Selenium WebDriver và NUnit. Dự án được chuẩn bị cho Assignment **Kiểm thử nâng cao cùng AI (.NET)**.

> **Trạng thái minh bạch:** người học đã cung cấp kết quả chạy local 20/20 test Passed (0 Failed, 19,2 giây) và file TRX đã được tạo trên máy cá nhân. Workflow, branch/PR và GitHub Profile vẫn cần được thực hiện trên repository thật; badge ở trên cần thay `OWNER/REPOSITORY` trước khi public.

## Công nghệ

- .NET 10 / C#
- Selenium WebDriver + Selenium Support 4.54.0
- NUnit 4.3.2 + NUnit3TestAdapter 5.0.0
- JSON Data-Driven + `TestCaseSource`
- PowerShell scripts tạo HTML report và benchmark tuần tự/song song
- GitHub Actions + Chrome Headless

## Bắt đầu trên Windows

Yêu cầu: .NET 10 SDK, Google Chrome và Internet ở lần đầu Selenium Manager cần chuẩn bị driver.

Giải nén ZIP. Mở Windows Terminal/PowerShell **ngay tại thư mục có `SeleniumFramework.csproj`**. File project nằm ở thư mục gốc của ZIP, không phải trong thư mục con lồng nhau.

```powershell
dotnet --version
dotnet restore .\SeleniumFramework.csproj
dotnet build .\SeleniumFramework.csproj
dotnet test .\SeleniumFramework.csproj --logger "trx;LogFileName=TestResults.trx" --results-directory .\TestResults
```

Hoặc chạy cả restore/build/test bằng CMD:

```powershell
.\Scripts\run-tests.cmd
```

### Chạy headless

```powershell
$env:TEST_HEADLESS = 'true'
dotnet test .\SeleniumFramework.csproj
Remove-Item Env:TEST_HEADLESS
```

### Chạy riêng nhóm test

```powershell
dotnet test --filter "FullyQualifiedName~LoginTests"
dotnet test --filter "FullyQualifiedName~ShoppingCartTests"
dotnet test --filter "FullyQualifiedName~CheckoutTests"
```

## Phạm vi kiểm thử

**20 test case logic** (7 dòng dữ liệu đăng nhập được cung cấp bởi một method `[TestCaseSource]`):

| Nhóm | Số ca | Nội dung |
|---|---:|---|
| Smoke | 1 | Tiêu đề website và form login |
| Login data-driven | 7 | Hợp lệ, bị khóa, sai user, sai password, username/password trống |
| Inventory | 5 | Số sản phẩm, sort tên A–Z/Z–A, sort giá tăng/giảm |
| Shopping cart | 3 | Thêm sản phẩm, mở cart, xóa sản phẩm |
| Product details | 2 | Xem chi tiết, thêm sản phẩm từ trang chi tiết |
| Checkout | 2 | Hoàn tất đơn, validation thiếu First Name |
| **Tổng** | **20** | |

Tài khoản demo: `standard_user`, `locked_out_user`; mật khẩu: `secret_sauce`. Đây là tài khoản công khai của website demo, không phải thông tin cá nhân.

## Cấu hình

`Config/appsettings.json`:

```json
{
  "BaseUrl": "https://www.saucedemo.com/",
  "Browser": "Chrome",
  "TimeoutSeconds": 15,
  "Headless": false,
  "EnvironmentName": "QA"
}
```

Biến môi trường ghi đè cấu hình:

| Biến | Ví dụ | Ý nghĩa |
|---|---|---|
| `TEST_BASE_URL` | `https://www.saucedemo.com/` | URL kiểm thử |
| `TEST_BROWSER` | `Chrome` / `Edge` / `Firefox` | Browser |
| `TEST_TIMEOUT` | `20` | Explicit wait, giây |
| `TEST_HEADLESS` | `true` | Chạy ẩn |
| `TEST_ENV` | `QA` / `CI` | Môi trường |
| `TEST_ARTIFACTS_DIR` | `TestResults/Artifacts` | Nơi lưu log/screenshot |

## Kiến trúc

```text
SeleniumFramework/
├── .github/workflows/tests.yml
├── Config/                  # AppConfig + appsettings.json
├── Core/                    # BaseTest, DriverFactory, TestArtifacts
├── Pages/                   # BasePage, Login, Inventory, Cart, Details, Checkout
├── Tests/                   # 20 test case logic
├── TestData/                # JSON Data-Driven
├── RunSettings/             # Sequential / Parallel
├── Scripts/                 # test runner, HTML report, benchmark
├── Docs/                    # Y6-Y10, AI review, Git/GitHub, ôn thi
├── screenshots/             # vị trí ảnh minh chứng thật
└── SeleniumFramework.csproj
```

## Kỹ thuật chính

- **Explicit Wait:** implicit wait bằng 0; thao tác chờ qua `WebDriverWait`; không có `Thread.Sleep` trong source C#.
- **POM:** locator `private readonly` trong Page Object; test gọi hành động nghiệp vụ.
- **Data-driven:** `TestData/login-data.json` qua `[TestCaseSource]`.
- **Lifecycle:** mỗi test tạo/đóng WebDriver độc lập; `Stopwatch` đo thời lượng.
- **Failure evidence:** framework cố chụp screenshot khi test Failed; log lưu START/END và thời lượng.
- **TRX + HTML:** xuất TRX bằng `dotnet test`; chuyển thành HTML bằng script.
- **Parallel:** `ParallelScope.Fixtures`; runsettings worker 1/4.

## Y6 — báo cáo và benchmark

Xuất HTML từ TRX:

```powershell
.\Scripts\generate-html-report.cmd
```

Đo tuần tự/song song:

```powershell
.\Scripts\compare-execution.cmd
```

Script lưu CSV và HTML trong `TestResults/Benchmark/`. Chỉ sử dụng số liệu đo được từ máy người học; không điền số liệu mẫu.

## Y7 — AI có kiểm soát

Xem `Docs/AI-REVIEW.md` để có prompt, bảng GIỮ/BỎ/SỬA, checklist 6 điểm và hai lỗi AI thực tế đã phát hiện trong quá trình làm project. Cần lưu ảnh prompt/đầu ra/hội thoại và tự kiểm tra DOM trước khi nộp.

## Y8 — Git và Pull Request

Xem `Docs/GIT-WORKFLOW.md` để tạo branch, dùng Conventional Commits, push, mở/merge PR thật và mô phỏng conflict trên branch riêng. ZIP không chứa lịch sử Git/PR giả.

## Y9 — GitHub Actions

Workflow `.github/workflows/tests.yml` chạy khi push hoặc Pull Request vào `main`, sử dụng .NET 10 và Chrome Headless, xuất TRX/HTML và upload artifacts. Xem `Docs/GITHUB-PUBLISH.md` để kiểm tra CI xanh và thực hiện bài CI đỏ/sửa xanh. Workflow mới chỉ là source cho tới khi chạy trên repository GitHub thật.

## Y10 — README và Profile

Thay `OWNER/REPOSITORY` trong badge bằng repository thật. Làm theo `Docs/GITHUB-PUBLISH.md` để cập nhật Bio, tạo Profile README nếu cần và ghim repository. Ảnh minh chứng cần lưu trong `screenshots/`.

## Tài liệu

- `Docs/Y6-RUNBOOK.md` — logging, TRX, HTML, benchmark.
- `Docs/AI-REVIEW.md` — prompt, lọc test case, checklist và lỗi AI.
- `Docs/GIT-WORKFLOW.md` — branch, PR, conflict.
- `Docs/GITHUB-PUBLISH.md` — publish, CI/CD, profile.
- `Docs/PROFILE-README-TEMPLATE.md` — mẫu Profile README để cá nhân hóa.
- `.github/pull_request_template.md` — checklist khi mở Pull Request.
- `Docs/SUBMISSION-CHECKLIST.md` — checklist nộp bài.
- `Docs/EXAM-QUICK-GUIDE.md` — giải thích source và câu hỏi vấn đáp.
- `Docs/PROJECT-STATUS.md` — trạng thái thực tế từng yêu cầu.

## Trước khi nộp

- [ ] Clone repository vào thư mục sạch và làm đúng README.
- [ ] Chạy test xanh 3 lần liên tiếp và lưu bằng chứng.
- [ ] Chạy benchmark sequential/parallel và đưa số liệu thật vào báo cáo.
- [ ] Có prompt/đầu ra AI, bảng chọn lọc, checklist và ví dụ AI sai.
- [ ] Có feature branch, PR thật đã merge và ảnh conflict được giải quyết.
- [ ] GitHub Actions xanh; có ảnh CI đỏ/sửa xanh.
- [ ] Badge, README, screenshots và profile đã cập nhật.
- [ ] Không để lọt token, mật khẩu cá nhân hoặc file bí mật lên repository.
