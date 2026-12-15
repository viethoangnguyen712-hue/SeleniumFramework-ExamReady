# Y7 — Khai thác AI có kiểm soát

Tài liệu này lưu prompt, đầu ra đề xuất, quyết định GIỮ/BỎ/SỬA và ví dụ AI sai đã phát sinh trong quá trình hoàn thiện project. Người làm bài phải đọc, hiểu và đối chiếu lại với source/website; không coi nội dung AI là chân lý.

## 1. Prompt sinh test case

Prompt dùng để tạo bộ test cho chức năng đăng nhập SauceDemo:

```text
Bạn là QA Automation Engineer. Hãy đề xuất test case cho chức năng đăng nhập
trên https://www.saucedemo.com/. Bao gồm ca thành công, tài khoản bị khóa,
sai tài khoản, sai mật khẩu, username trống, password trống và cả hai trống.
Với mỗi ca, ghi mục tiêu, dữ liệu, bước thực hiện và kết quả mong đợi.
Không tự bịa locator. Nếu tính năng không tồn tại trên website, hãy đánh dấu
cần xác minh thay vì giả định.
```

## 2. Đầu ra test case AI và quyết định của người duyệt

Các đề xuất dưới đây là đầu ra AI được tạo cho bài thực hành này; bảng đánh giá được đối chiếu với phạm vi trang đăng nhập SauceDemo và 7 dòng JSON đang có trong `TestData/login-data.json`.

| # | Đề xuất test case | Quyết định | Lý do / xử lý |
|---:|---|---|---|
| 1 | `standard_user` + `secret_sauce` đăng nhập thành công | GIỮ | Ca happy path; xác nhận URL inventory và tiêu đề Products. Đã có trong JSON. |
| 2 | `locked_out_user` bị chặn | GIỮ | Kiểm tra thông báo user bị khóa. Đã có trong JSON. |
| 3 | Tên đăng nhập không tồn tại | GIỮ | Kiểm tra thông báo sai thông tin đăng nhập. Đã có trong JSON. |
| 4 | Mật khẩu sai với tài khoản hợp lệ | GIỮ | Phủ ca sai password. Đã có trong JSON. |
| 5 | Username trống | GIỮ | Kiểm tra validation “Username is required”. Đã có trong JSON. |
| 6 | Password trống | GIỮ | Kiểm tra validation “Password is required”. Đã có trong JSON. |
| 7 | Cả username và password trống | SỬA | Không giả định hai lỗi cùng xuất hiện. Expected hiện tại là ưu tiên “Username is required”; đã có trong JSON và cần giữ đúng thông báo thực tế. |
| 8 | Kiểm tra CAPTCHA sau khi nhập sai nhiều lần | BỎ | Không thuộc tính năng đăng nhập đang có trên SauceDemo; không tự thêm nghiệp vụ không tồn tại. |
| 9 | Nhấn “Forgot password” để reset mật khẩu | BỎ | Không có luồng quên mật khẩu trên form đăng nhập của website mục tiêu. |
| 10 | Tài khoản Admin vào trang quản trị | BỎ | Không có luồng role Admin trong phạm vi SauceDemo được chọn; không bịa quyền và trang quản trị. |

Ba ca bị loại là CAPTCHA, forgot password và Admin portal. Lý do loại: ngoài phạm vi chức năng website, không có UI/điểm vào thực tế để kiểm thử. Người nộp cần lưu ảnh prompt/đầu ra trong phiên AI và ảnh trang được đối chiếu vào `screenshots/07-ai-review.png`.

## 3. Prompt sinh Page Object

```text
Hãy viết một Page Object cho trang Cart của SauceDemo bằng C# Selenium.
Yêu cầu: kế thừa BasePage, locator là private readonly, không để test truy cập
trực tiếp locator, sử dụng WebDriverWait/explicit wait, xử lý StaleElementReferenceException,
không dùng Thread.Sleep. Không được tự bịa selector; chỉ dùng id/data-test/class đã
xác minh trên trang thật hoặc ghi chú cần xác minh.
```

## 4. Đoạn Page Object cần thẩm định

Ví dụ method chờ tên sản phẩm có trong giỏ; logic tương ứng nằm trong `Pages/CartPage.cs`:

```csharp
public void WaitForProductName(string productName)
{
    Wait.Until(driver => driver.FindElements(_names).Any(element =>
    {
        try
        {
            return element.Displayed && string.Equals(
                element.Text.Trim(), productName, StringComparison.Ordinal);
        }
        catch (StaleElementReferenceException)
        {
            return false;
        }
    }));
}
```

Đây là đoạn code minh họa cách chờ trạng thái nghiệp vụ; locator `_names` phải nằm private trong Page Object. Không copy một locator chưa xác minh từ phản hồi AI.

## 5. Checklist thẩm định 6 điểm

- [ ] Locator đã được mở trang thật/DOM thật đối chiếu; ghi rõ selector nào dùng `id`, `data-test` hoặc CSS.
- [ ] Locator nằm trong Page Object; test không thao tác `By`/WebElement trực tiếp.
- [ ] Chờ bằng `WebDriverWait`; toàn bộ source không có `Thread.Sleep`.
- [ ] Assert kiểm tra đúng hành vi và thông báo thực tế của website.
- [ ] Có xử lý trạng thái tải chậm/stale element; không chỉ chờ một khoảng thời gian cố định.
- [ ] Test được chạy thực tế; đọc kết quả, log và screenshot nếu fail.

Kết quả local do người dùng cung cấp: 20/20 test Passed, 0 Failed, 19,2 giây; TRX được xuất tại `TestResults/TestResults.trx`. Đây là xác nhận chạy trong môi trường máy người học, không phải kết quả CI GitHub.

## 6. Ví dụ AI trả lời sai đã phát hiện trong quá trình làm project

### Sai lầm A — dùng API NUnit không tồn tại

AI từng đề xuất đọc thời lượng bằng đoạn:

```csharp
TestContext.CurrentContext.Result.Duration
```

Compiler trên máy người học báo:

```text
error CS1061: 'TestContext.ResultAdapter' does not contain a definition for 'Duration'
```

**Cách phát hiện:** chạy `dotnet build`; compiler không tìm thấy member `Duration` trên `ResultAdapter`.

**Cách sửa đã đưa vào source hiện tại:** dùng `System.Diagnostics.Stopwatch` trong `Core/BaseTest.cs` để đo thời gian của từng test; không phụ thuộc API không tồn tại.

### Sai lầm B — bản vá chỉ thêm chờ sau khi mở Cart vẫn chưa đủ

AI từng đề xuất gọi `WaitForCartItemCount(1)` sau `OpenCart()`. Người học chạy test nhưng kết quả vẫn là `Expected: 1, But was: 0`.

**Cách phát hiện:** chạy riêng `AddBackpackAndOpenCart_ShouldShowBackpack`; xem Expected/Actual và Stack Trace ở `ShoppingCartTests.cs`.

**Cách xử lý cuối cùng:** xác nhận badge `1` ngay sau hành động Add to cart trên Inventory trước khi điều hướng; sau đó chờ URL `cart.html` và tên sản phẩm xuất hiện trong vùng `.cart_list` trước khi Assert. Sau lần sửa, người học cung cấp kết quả 20/20 Passed.

Hai ví dụ này là lỗi thật trong chuỗi hỗ trợ project, không phải lỗi được dựng lên để lấy điểm. Chụp lại đoạn hội thoại/terminal cũ có lỗi và kết quả sửa cuối cùng, lưu bằng chứng vào `screenshots/07-ai-review.png`.

## 7. Lưu ý khi nộp

- Giữ nguyên prompt, đầu ra và lý do chọn lọc.
- Chụp bằng chứng từ phiên AI và terminal thật.
- Không ghi một locator là “đã xác minh bằng DOM” nếu chưa tự mở Inspect/DOM để xem.
- Người học phải giải thích được vì sao loại ba ca, vì sao lỗi API bị compiler bắt và vì sao luồng Cart cần chờ trạng thái trước/sau điều hướng.
