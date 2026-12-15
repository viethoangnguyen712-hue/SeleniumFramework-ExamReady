# Y7 — Gợi ý trả lời vấn đáp

## 1. Em dùng AI vào việc gì?

Em dùng AI để đề xuất test case cho chức năng Shopping Cart và hỗ trợ viết method chờ tên sản phẩm trong `CartPage`. Em không giao toàn bộ quyền quyết định cho AI: em so sánh đề xuất với UI, Page Object, yêu cầu của Assignment và kết quả chạy thực tế.

## 2. Vì sao em chọn Shopping Cart?

Vì project đã tự động hóa được luồng thêm Backpack, cập nhật badge, mở Cart, kiểm tra tên sản phẩm và Remove. Đây là chức năng có code và test thực tế để đối chiếu, phù hợp hơn việc chọn một chức năng chưa có trong project.

## 3. Em phân biệt GIỮ, SỬA và BỎ thế nào?

- GIỮ: ca đúng phạm vi và đã có test thực tế.
- SỬA: ca hữu ích nhưng cần chỉnh điều kiện, expected result hoặc bổ sung test trước khi tuyên bố hoàn thành.
- BỎ: ca yêu cầu control/action chưa có bằng chứng trong UI/Page Object hiện tại, ví dụ coupon input, nhập sửa quantity, Save for Later. Không tự bịa tính năng.

## 4. Page Object có lợi ích gì?

Locator và thao tác được đóng gói trong `CartPage`. Test gọi method như `WaitForProductName()` thay vì tự tìm phần tử. Khi locator đổi, sửa tại Page Object thay vì sửa hàng loạt test.

## 5. Vì sao dùng WebDriverWait?

Vì giao diện cập nhật bất đồng bộ. `WebDriverWait` chờ đến khi điều kiện nghiệp vụ đúng; `Thread.Sleep` chỉ chờ cứng một khoảng thời gian, vừa chậm vừa không đảm bảo phần tử đã sẵn sàng.

## 6. Một lần AI trả lời sai là gì?

AI đề xuất `TestContext.CurrentContext.Result.Duration`, nhưng NUnit báo CS1061 vì `ResultAdapter` không có member `Duration`. Em phát hiện bằng `dotnet build` và sửa bằng `Stopwatch`.

Một ví dụ khác là bản vá Cart chỉ chờ sau khi mở trang Cart nhưng test vẫn báo Expected 1, Actual 0. Em đọc Stack Trace, rồi sửa thứ tự: chờ badge cập nhật trên Inventory trước, sau đó mở Cart và chờ sản phẩm xuất hiện.

## 7. Em chứng minh đã kiểm tra AI như thế nào?

Em lưu prompt, đầu ra, bảng quyết định GIỮ/BỎ/SỬA, checklist 6 điểm, lỗi AI và bằng chứng chạy test. Kết quả cuối local là 20/20 PASS. Benchmark cũng cho thấy tuần tự 20/20 PASS trong 64,84 giây và song song 20/20 PASS trong 35,25 giây.

## 8. Những điều không được nói quá

- Không nói 4 test SỬA đã chạy nếu chưa bổ sung chúng vào code.
- Không nói locator đã Inspect DOM nếu chưa lưu bằng chứng DOM.
- Không nói CI GitHub xanh nếu chưa có workflow run trên repository thật.
- Không nói PR đã merge nếu chưa tạo PR và merge thật.
