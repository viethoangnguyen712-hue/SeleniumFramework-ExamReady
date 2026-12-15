# Y7 — KHAI THÁC AI CÓ KIỂM SOÁT

> Phạm vi được chọn: chức năng Shopping Cart trên SauceDemo. Tài liệu này được viết để người học hiểu và bảo vệ được quyết định của mình; đầu ra AI chỉ là đề xuất, không thay thế việc kiểm tra website, source code và kết quả chạy.

## 1. Quy trình sử dụng AI

1. Mô tả đúng phạm vi: đăng nhập bằng `standard_user`, thêm sản phẩm vào giỏ, mở giỏ, kiểm tra, xóa và chuyển sang checkout.
2. Yêu cầu AI đề xuất test case và nêu rõ tiền điều kiện, bước thực hiện, dữ liệu, expected result.
3. Đối chiếu từng đề xuất với UI, Page Object và test hiện có.
4. Đánh dấu GIỮ / BỎ / SỬA, ghi lý do; không tự thêm locator hay tính năng không có bằng chứng.
5. Chọn một Page Object method để AI đề xuất; soát theo checklist 6 điểm.
6. Chạy test, đọc lỗi compiler/NUnit, sửa khi AI sai và lưu bằng chứng.

## 2. Prompt 1 — yêu cầu AI sinh test case cho Shopping Cart

```text
Bạn là QA Automation Engineer chuyên Selenium C# và NUnit.
Hãy đề xuất 10 test case cho chức năng Shopping Cart của website demo
https://www.saucedemo.com/.

Phạm vi đã biết của project:
- Người dùng đăng nhập bằng standard_user / secret_sauce.
- Inventory có thể thêm hoặc xóa sản phẩm.
- Có biểu tượng giỏ hàng và trang cart.
- Trên cart có thể xem sản phẩm, Remove, Continue Shopping và Checkout.
- Project tổ chức theo Page Object Model: InventoryPage, CartPage, CheckoutPage.
- Chờ phần tử bằng WebDriverWait; không dùng Thread.Sleep.

Với mỗi test case, hãy ghi: ID, mục tiêu, tiền điều kiện, bước thực hiện,
dữ liệu, kết quả mong đợi, và đề xuất GIỮ/BỎ/SỬA.
Ít nhất 3 đề xuất phải được cân nhắc loại bỏ nếu ngoài phạm vi hoặc không
có control thật. Không tự bịa chức năng, locator, nút, input hay URL.
Nếu chưa có bằng chứng về một control, hãy ghi NEEDS VERIFICATION.
Ưu tiên locator ổn định và tách thao tác UI vào Page Object.
```

## 3. Đầu ra test case AI và quyết định của người duyệt

| ID | Đề xuất của AI | Quyết định | Lý do và xử lý |
|---|---|---|---|
| TC-CART-01 | Thêm Sauce Labs Backpack từ Inventory; badge phải hiển thị `1`. | GIỮ | Đúng luồng đang có. Được kiểm tra bởi `AddBackpack_ShouldShowCartBadgeOne`. |
| TC-CART-02 | Mở Cart sau khi thêm Backpack; tên sản phẩm và số lượng phải đúng. | GIỮ | Đúng nghiệp vụ chính. Được kiểm tra bởi `AddBackpackAndOpenCart_ShouldShowBackpack`. |
| TC-CART-03 | Xóa Backpack trong Cart; danh sách phải rỗng. | GIỮ | Đúng thao tác Remove. Được kiểm tra bởi `RemoveBackpackFromCart_ShouldLeaveCartEmpty`. |
| TC-CART-04 | Thêm Backpack từ trang Product Details; badge phải tăng thành `1`. | GIỮ | Đúng luồng thêm từ chi tiết. Được kiểm tra bởi `AddBackpackFromDetails_ShouldUpdateCartBadge`. |
| TC-CART-05 | Thêm hai sản phẩm khác nhau; badge bằng `2` và Cart hiển thị cả hai tên. | SỬA | Hợp lý nhưng chưa có test tương ứng trong suite 20 test hiện tại. Ghi nhận là test mở rộng, không tuyên bố đã triển khai. |
| TC-CART-06 | Không thêm sản phẩm; mở Cart và xác nhận không có `.cart_item`. | SỬA | Là ca biên hữu ích. Cần bổ sung test riêng và xác nhận hành vi empty state khi triển khai. |
| TC-CART-07 | Chọn Continue Shopping; xác nhận quay lại Inventory. | SỬA | `CartPage` có thao tác ContinueShopping, nhưng chưa có test riêng trong suite hiện tại. Cần thêm test nếu mở rộng. |
| TC-CART-08 | Từ Cart có sản phẩm, chọn Checkout; xác nhận vào bước thông tin checkout. | SỬA | Luồng checkout đang có test end-to-end; nên bổ sung assertion điều hướng từ Cart nếu cần kiểm tra riêng điểm vào. |
| TC-CART-09 | Nhập mã coupon/discount trong Cart và xác nhận giảm giá. | BỎ | Trong phạm vi UI/Page Object đang dùng không có coupon input hay locator tương ứng. Không được tự bịa control. Chỉ xem xét lại khi có yêu cầu và bằng chứng UI mới. |
| TC-CART-10 | Sửa số lượng bằng cách nhập số vào ô quantity trong Cart. | BỎ | Page Object hiện tại chỉ đọc số item, tên và thao tác Remove; không có quantity input được xác minh trong source. Không giả định QTY là ô nhập. |
| TC-CART-11 | Chọn Save for Later cho sản phẩm trong Cart. | BỎ | Không có action/locator Save for Later trong Page Object và phạm vi test hiện tại. Ngoài phạm vi đã xác nhận. |

### Kết luận chọn lọc

- GIỮ: 4 ca cốt lõi đã được bao phủ trong test suite.
- SỬA: 4 ca mở rộng có ích nhưng cần được triển khai và chạy riêng trước khi tuyên bố đã đạt.
- BỎ: 3 ca không có control/action được xác minh trong phạm vi hiện tại; lý do loại được ghi rõ, không phải do chúng “không quan trọng”.

**Lưu ý về tính trung thực:** Suite 20 test hiện tại không bao gồm TC-CART-05, TC-CART-06 và TC-CART-07 như các test độc lập. Không đưa các ca SỬA vào con số 20/20 hiện có.

## 4. Prompt 2 — yêu cầu AI sinh một Page Object method

```text
Hãy đề xuất một method cho CartPage trong framework C# Selenium + NUnit này.
Yêu cầu:
- CartPage kế thừa BasePage.
- Locator phải là private readonly field trong CartPage; test không truy cập By/WebElement.
- Method cần chờ một tên sản phẩm cụ thể xuất hiện trong vùng danh sách Cart.
- Dùng WebDriverWait được kế thừa từ BasePage.
- Có xử lý StaleElementReferenceException.
- Không dùng Thread.Sleep.
- Không tự nghĩ selector mới; hãy dùng locator hiện có hoặc đánh dấu cần xác minh.
- Trả về code và giải thích vì sao method ổn định hơn việc đọc Text ngay sau khi điều hướng.
```

## 5. Đầu ra Page Object được thẩm định

Đây là method `WaitForProductName` hiện có trong `Pages/CartPage.cs`. Locator `_names` là field private trong cùng Page Object:

```csharp
private readonly By _names =
    By.CssSelector(".cart_list .cart_item .inventory_item_name");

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

Method không thêm locator công khai. `Wait` đến từ `BasePage`; `_names` được giữ private; `StaleElementReferenceException` được xử lý bằng cách trả về `false` để explicit wait thử lại cho đến khi timeout hoặc điều kiện đúng.

## 6. Checklist thẩm định 6 điểm

| # | Điểm thẩm định | Kết quả đối chiếu | Trạng thái |
|---:|---|---|---|
| 1 | Locator có cơ sở và được đối chiếu với UI/DOM thật. | Source dùng `.cart_list .cart_item .inventory_item_name`; cần chụp bằng chứng Inspect/DOM của chính lần kiểm tra. Việc test chạy xanh không thay thế ảnh DOM. | CẦN ẢNH DOM |
| 2 | Locator nằm trong Page Object; test không truy cập locator trực tiếp. | `_names` và các locator khác là private trong `CartPage`; test gọi `WaitForProductName`. | ĐẠT QUA SOURCE |
| 3 | Có explicit wait; không dùng `Thread.Sleep`. | Method dùng `Wait.Until`; rà soát source C# không có lời gọi `Thread.Sleep`. | ĐẠT QUA SOURCE |
| 4 | Assertion phản ánh nghiệp vụ thật. | Test xác nhận item count = 1 và tên `Sauce Labs Backpack`, không chỉ kiểm tra element tồn tại chung chung. | ĐẠT QUA TEST |
| 5 | Có xét đến DOM cập nhật chậm/stale element. | Method bắt `StaleElementReferenceException`; luồng mở Cart còn chờ URL và sản phẩm xuất hiện. | ĐẠT QUA SOURCE |
| 6 | Đã chạy thực tế và xem kết quả. | Người học cung cấp kết quả 20/20 PASS, 0 failed, 0 skipped; benchmark tuần tự/song song đều 20/20 PASS. Cần lưu ảnh terminal trong `screenshots/`. | ĐẠT QUA KẾT QUẢ; ẢNH CẦN LƯU |

## 7. Ví dụ AI trả lời sai được phát hiện trong chính quá trình làm project

### Lỗi 1 — AI dùng API NUnit không tồn tại

**Đề xuất sai:**

```csharp
TestContext.CurrentContext.Result.Duration
```

**Bằng chứng phát hiện từ compiler:**

```text
error CS1061: 'TestContext.ResultAdapter' does not contain a definition for 'Duration'
```

**Vì sao sai:** Kiểu `TestContext.ResultAdapter` trong phiên bản NUnit của project không có member `Duration`; code không biên dịch nên không thể dựa vào đề xuất này.

**Cách sửa:** Dùng `System.Diagnostics.Stopwatch` do framework .NET cung cấp. `BaseTest` bắt đầu timer ở `[SetUp]`, dừng ở `[TearDown]`, rồi ghi `Elapsed.TotalSeconds` vào log.

### Lỗi 2 — AI đưa ra bản vá Cart chưa đủ

**Đề xuất chưa đủ:** Chỉ gọi `WaitForCartItemCount(1)` sau khi đã điều hướng sang Cart rồi mới Assert.

**Bằng chứng phát hiện từ test:**

```text
Assert.That(cart.GetCartItemCount(), Is.EqualTo(1))
Expected: 1
But was:  0
```

Test: `AddBackpackAndOpenCart_ShouldShowBackpack`.

**Vì sao chưa đủ:** Việc chờ sau khi vào Cart không chứng minh thao tác Add to cart đã được ghi nhận trước khi điều hướng. Trạng thái badge vẫn có thể chưa cập nhật ở bước trước.

**Cách sửa cuối cùng:** Chờ badge bằng `1` ngay sau `AddBackpackToCart()` trên Inventory; xác nhận badge; sau đó mới mở Cart, chờ URL `cart.html`, chờ đúng tên sản phẩm xuất hiện rồi mới Assert. Người học sau đó xác nhận suite đạt 20/20 PASS; benchmark tuần tự và song song cũng đạt 20/20 PASS.

### Bài học

AI có thể tạo code hợp lý về mặt hình thức nhưng vẫn sai API hoặc sai thời điểm đồng bộ. Người kiểm thử phải dùng compiler, locator thực tế, assertion và kết quả chạy để thẩm định. Không chấp nhận code chỉ vì AI giải thích tự tin.

## 8. Ảnh minh chứng cần tự lưu trước khi nộp

Lưu ảnh thật vào thư mục `screenshots/` trong project:

| Tên ảnh gợi ý | Nội dung cần thấy |
|---|---|
| `07-ai-cart-prompt.png` | Prompt yêu cầu AI tạo test case Shopping Cart và phần đầu của đầu ra. |
| `07-ai-selection-table.png` | Bảng GIỮ/BỎ/SỬA và lý do loại ít nhất 3 ca. |
| `07-ai-page-object-prompt-output.png` | Prompt sinh Page Object và method được thẩm định. |
| `07-ai-checklist.png` | Checklist 6 điểm đã rà soát. |
| `07-ai-wrong-nunit-api.png` | Lỗi CS1061 liên quan `Result.Duration` và giải thích sửa. |
| `07-ai-cart-failed-patch.png` | Lần test Cart báo Expected 1 / But was 0. |
| `07-ai-final-20-pass.png` | Kết quả cuối 20/20 PASS sau khi sửa. |

Không tạo ảnh giả hoặc điền ảnh minh chứng không tồn tại. Người học chụp từ lịch sử chat và Terminal thật, sau đó mới đánh dấu checklist đã có ảnh.
