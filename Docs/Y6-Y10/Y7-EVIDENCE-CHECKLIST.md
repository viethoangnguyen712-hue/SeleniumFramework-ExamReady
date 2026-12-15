# Checklist minh chứng Y7 trước khi nộp

| # | Bằng chứng | Tên file đề xuất | Đã có trong ZIP? |
|---:|---|---|---|
| 1 | Prompt AI sinh test case Shopping Cart + đầu ra | `screenshots/07-ai-cart-prompt.png` | Chưa — cần chụp thật |
| 2 | Bảng GIỮ/BỎ/SỬA và lý do loại ít nhất 3 ca | `screenshots/07-ai-selection-table.png` | Nội dung có trong `Docs/AI-REVIEW.md`; ảnh cần chụp |
| 3 | Prompt AI sinh Page Object + code method | `screenshots/07-ai-page-object-prompt-output.png` | Nội dung có trong `Docs/AI-REVIEW.md`; ảnh cần chụp |
| 4 | Checklist thẩm định 6 điểm | `screenshots/07-ai-checklist.png` | Nội dung có trong `Docs/AI-REVIEW.md`; ảnh cần chụp |
| 5 | AI sai API NUnit và lỗi CS1061 | `screenshots/07-ai-wrong-nunit-api.png` | Có log được trích trong tài liệu; ảnh cần chụp từ Terminal/chat |
| 6 | AI đưa bản vá Cart chưa đủ; Expected 1 / Actual 0 | `screenshots/07-ai-cart-failed-patch.png` | Có log được trích trong tài liệu; ảnh cần chụp từ Terminal/chat |
| 7 | Kết quả cuối 20/20 PASS | `screenshots/07-ai-final-20-pass.png` | Người học đã gửi kết quả; cần lưu ảnh vào project |

## Cách lưu ảnh

1. Mở đúng lịch sử ChatGPT có prompt và câu trả lời liên quan.
2. Chụp ảnh màn hình bằng `Win + Shift + S`.
3. Lưu đúng tên trong bảng vào thư mục `screenshots` ở root project.
4. Mở ảnh kiểm tra nội dung đọc được; không cắt mất prompt, lỗi hoặc kết quả.
5. Không đánh dấu hoàn thành chỉ vì file ảnh có tên đúng; ảnh phải chứa bằng chứng thực tế.

## Trạng thái trung thực hiện tại

- Nội dung prompt, đầu ra đề xuất, bảng lọc, Page Object và checklist đã được soạn trong `Docs/AI-REVIEW.md`.
- Hai lỗi AI được ghi nhận dựa trên lỗi build và lỗi test thực tế phát sinh trong quá trình làm project.
- Ảnh chụp màn hình từ phiên chat/terminal vẫn do người học lưu trên máy.
