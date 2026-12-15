# Trạng thái source và bằng chứng — cập nhật 15/12/2026

| Yêu cầu | Trạng thái source / kết quả | Minh chứng còn phải lưu hoặc làm |
|---|---|---|
| Y1–Y5 | Framework Selenium .NET 10/NUnit; người học xác nhận 20/20 PASS. | Lưu ảnh 3 lần chạy xanh theo yêu cầu nâng cao Y3; ảnh DOM locator khi làm Y7. |
| Y6 | TRX và HTML report đã tạo; benchmark Sequential 20/20 PASS trong 64.84s; Parallel 20/20 PASS trong 35.25s; giảm 45.6%. | Lưu CSV, HTML và ảnh terminal/report vào screenshots. |
| Y7 | Đã có prompt test case Cart, bảng GIỮ/BỎ/SỬA với 3 ca BỎ, prompt + method Page Object, checklist 6 điểm, 2 lỗi AI thực tế. | Chụp prompt/đầu ra, checklist, lỗi CS1061, lỗi Cart Expected 1/Actual 0 và kết quả cuối 20/20. Đối chiếu DOM bằng Inspect và chụp ảnh. |
| Y8 | Có hướng dẫn branch/PR/conflict. | Tạo feature branch thật, PR thật đã merge; lưu ảnh. |
| Y9 | Có GitHub Actions workflow Chrome Headless. | Push repo và kiểm tra run xanh; thực hiện minh chứng CI đỏ rồi sửa xanh trên branch thực hành. |
| Y10 | Có README, badge template, profile guide. | Thay OWNER/REPO, thêm ảnh thật, chỉnh profile và pin repo. |

## Kết quả do người học gửi

### Local test
- Build: Succeeded.
- Total: 20; Passed: 20; Failed: 0; Skipped: 0.
- Duration trong lần chạy TRX: 19.2 giây.
- TRX: `TestResults/TestResults.trx`.

### Benchmark
- Sequential: 20/20 PASS, 64.84 giây.
- Parallel: 20/20 PASS, 35.25 giây.
- CSV: `TestResults/Benchmark/execution-comparison.csv`.

Các thông tin trên phản ánh output Terminal người học đã gửi. PR, workflow GitHub và profile chưa được xác minh trên tài khoản thật.
