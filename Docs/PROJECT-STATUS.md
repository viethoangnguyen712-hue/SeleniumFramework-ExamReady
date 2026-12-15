# Trạng thái source và bằng chứng

| Yêu cầu | Trong source hiện tại | Bằng chứng đã có / việc còn lại |
|---|---|---|
| Y1 — môi trường và test đầu tiên | NUnit/.NET, smoke test | Người học đã chạy build và suite thành công trên máy. |
| Y2 — luồng Selenium | Login, inventory, cart, details, checkout | Người học đã chạy 20/20 test Passed. |
| Y3 — explicit wait | BasePage/WebDriverWait, không có Thread.Sleep | Đã sửa race condition Cart; cần lưu ảnh chạy 3 lần theo đề. |
| Y4 — OOP/POM | BasePage và các Page Object | Có trong source; cần giải thích ví dụ locator được sửa ở một Page. |
| Y5 — config/data-driven | appsettings, AppConfig, JSON, TestCaseSource | Có 7 dòng dữ liệu đăng nhập. |
| Y6 — runner/report/log/parallel | ParallelScope.Fixtures, Stopwatch, logging, screenshot khi fail, TRX, runsettings, benchmark script, HTML report script | Người học đã xuất TRX 20/20; vẫn cần chạy benchmark sequential/parallel và lưu số liệu/ảnh thật. |
| Y7 — AI có kiểm soát | Prompt, đầu ra đề xuất, bảng GIỮ/BỎ/SỬA, checklist, lỗi AI thực tế | Cần chụp prompt/đầu ra/hội thoại và điền xác nhận kiểm tra DOM. |
| Y8 — Git branch/PR | Hướng dẫn command, Conventional Commits và conflict | Chưa có remote/branch/PR thật trong ZIP; người học phải thực hiện trên GitHub. |
| Y9 — GitHub Actions | Workflow Chrome Headless cho push/PR và artifact | Chưa có CI run của repository người học; cần push và kiểm tra tab Actions. |
| Y10 — README/profile | README, badge template, hướng dẫn profile, checklist ảnh | Cần thay OWNER/REPO, chèn badge/ảnh thật và ghim repo trên profile. |

## Kết quả test local do người học cung cấp

- Build: succeeded.
- Total: 20.
- Passed: 20.
- Failed: 0.
- Skipped: 0.
- Duration: 19.2 seconds.
- TRX path trên máy: `TestResults/TestResults.trx`.

Đây là kết quả terminal người học gửi trong hội thoại ngày 15/12/2026. Nó không thay thế bằng chứng GitHub Actions/CI. File TRX chưa được upload kèm source ZIP nên không được ghi như file đã nằm trong gói nộp.

## Giới hạn cần nói rõ

Không thể tạo Pull Request, lịch sử commit, profile GitHub, CI xanh/đỏ hoặc ảnh màn hình thật nếu chưa thao tác trên tài khoản GitHub của người học. Các nội dung đó được cung cấp dưới dạng workflow và hướng dẫn, không giả lập.
