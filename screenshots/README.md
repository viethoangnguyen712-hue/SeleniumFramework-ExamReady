# Screenshots cần chụp từ kết quả thật

Không có ảnh minh chứng giả trong ZIP. Sau khi chạy thực tế, lưu các ảnh sau:

1. `01-dotnet-test-3-runs.png` — 3 lần chạy liên tiếp đều xanh; thể hiện số lượng Passed/Failed.
2. `02-trx-report.png` — TestResults.trx hoặc HTML report đã tạo từ TRX.
3. `03-ci-green.png` — GitHub Actions xanh trên repository thật.
4. `04-ci-red-fixed.png` — lần CI đỏ do test sai có chủ đích và lần sửa xanh, kèm log giải thích.
5. `05-pull-request-merged.png` — Pull Request thật đã merge.
6. `06-github-profile.png` — profile đã chỉnh bio và ghim repository.
7. `07-ai-review.png` — prompt, đầu ra AI, bảng chọn lọc và ví dụ AI sai/cách phát hiện.

Screenshot tự động khi test thất bại được lưu mặc định tại `TestResults/Screenshots/` hoặc thư mục `TEST_ARTIFACTS_DIR` nếu biến môi trường được thiết lập.
