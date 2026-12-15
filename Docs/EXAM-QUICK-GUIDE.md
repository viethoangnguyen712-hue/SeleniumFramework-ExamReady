# Hướng dẫn ôn thi nhanh — giải thích được project

## 1. Project này dùng để làm gì?

Đây là framework kiểm thử giao diện tự động cho SauceDemo. Selenium điều khiển trình duyệt như người dùng; NUnit tổ chức test và kiểm tra kết quả mong đợi.

## 2. Công nghệ và khái niệm

- **C#/.NET 10:** ngôn ngữ và nền tảng chạy project.
- **Selenium WebDriver:** điều khiển Chrome/Edge/Firefox.
- **Locator:** cách tìm phần tử DOM; source dùng ID, data-test và CSS/class phù hợp.
- **Explicit Wait / WebDriverWait:** chờ điều kiện thật như phần tử hiển thị, URL chuyển trang, badge đổi số hoặc sản phẩm xuất hiện.
- **POM:** tách locator/hành động khỏi test. Test gọi `Login`, `AddBackpackToCart`, `Checkout` thay vì thao tác selector trực tiếp.
- **Data-Driven:** một test method nhận nhiều dữ liệu từ `login-data.json` qua `TestCaseSource`.
- **NUnit Fixture:** nhóm test theo class; các fixture được bật chạy song song.
- **TRX:** định dạng báo cáo test có thể lưu và upload thành artifact.
- **CI/CD:** GitHub Actions tự restore, build và test trên máy ảo mỗi khi push/PR.

## 3. Vì sao không dùng Thread.Sleep?

`Thread.Sleep` chờ cứng dù trang có thể đã sẵn sàng hoặc chưa sẵn sàng. `WebDriverWait` kiểm tra một điều kiện lặp lại, dừng ngay khi đạt hoặc báo timeout. Source hiện không dùng `Thread.Sleep`.

## 4. Vì sao dùng POM?

Mỗi Page giữ locator private và cung cấp hành động nghiệp vụ. Nếu selector nút Add to cart đổi, sửa trong `InventoryPage` thay vì sửa ở nhiều test.

## 5. Cách chạy trên Windows

Mở Terminal đúng tại thư mục có `SeleniumFramework.csproj`:

```powershell
dotnet restore .\SeleniumFramework.csproj
dotnet build .\SeleniumFramework.csproj
dotnet test .\SeleniumFramework.csproj --logger "trx;LogFileName=TestResults.trx" --results-directory .\TestResults
```

Tạo HTML report:

```powershell
.\Scripts\generate-html-report.cmd
```

So sánh tuần tự/song song:

```powershell
.\Scripts\compare-execution.cmd
```

## 6. Cách đọc kết quả

- `Passed`: test thực hiện đúng expected result.
- `Failed`: test hoặc ứng dụng không khớp expected; đọc Error Message và Stack Trace.
- `TRX`: lưu số liệu của lần chạy.
- `Logs`: ghi START/END, browser, status, duration.
- `Screenshots`: framework cố chụp ảnh khi một test fail.

## 7. Câu hỏi vấn đáp thường gặp

**Q: Tại sao ImplicitWait = 0?**  
A: Để dùng Explicit Wait nhất quán, tránh trộn hai loại wait khiến thời gian chờ khó dự đoán.

**Q: Vì sao mỗi test tạo driver riêng?**  
A: Cô lập browser/session, tránh phụ thuộc trạng thái giữa các test và hỗ trợ chạy song song.

**Q: POM giải quyết vấn đề gì?**  
A: Tách locator và thao tác giao diện khỏi test; thay đổi giao diện tập trung ở một Page Object.

**Q: `TestCaseSource` làm gì?**  
A: Cung cấp nhiều bộ dữ liệu cho cùng một test method, ở project này dữ liệu lấy từ JSON.

**Q: NUnit chạy song song ở đâu?**  
A: `Properties/AssemblyInfo.cs` khai báo `Parallelizable(ParallelScope.Fixtures)` và `LevelOfParallelism(4)`; file runsettings chọn một hoặc bốn worker để đo.

**Q: Làm sao chứng minh song song nhanh hơn?**  
A: Chạy cùng suite ở sequential và parallel, lưu thời gian đo thật. Không khẳng định song song nhanh hơn nếu số liệu không chứng minh.

**Q: AI có được tin tuyệt đối không?**  
A: Không. Người kiểm thử đối chiếu selector với DOM, đánh giá expected result, chạy code và lưu bằng chứng AI sai.

**Q: Git branch và Pull Request để làm gì?**  
A: Tách tính năng khỏi main, review diff và chạy CI trước khi merge.

**Q: GitHub Actions làm gì?**  
A: Tự restore, build, chạy Selenium trên Chrome Headless khi push hoặc Pull Request.

## 8. Khi test fail, xử lý theo thứ tự

1. Xác định test và dòng fail.
2. Đọc Expected/Actual và Stack Trace.
3. Mở log mới nhất trong `TestResults` hoặc `FrameworkArtifacts/Logs`.
4. Mở screenshot nếu framework chụp được.
5. Đối chiếu website/DOM trước khi sửa locator hoặc Assert.
6. Chạy lại test riêng, sau đó chạy toàn bộ suite.
