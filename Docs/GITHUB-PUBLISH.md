# Y9–Y10 — Public repository, GitHub Actions và profile

## A. Đưa project lên GitHub

1. Truy cập GitHub, tạo repository **Public** mới, ví dụ `SeleniumFramework-Exam`.
2. Không thêm README tự động nếu project đã có README.
3. Từ thư mục project, kiểm tra `git remote -v`.
4. Nếu chưa có remote, thêm URL HTTPS thật:

```powershell
$repoUrl = "https://github.com/YOUR-USERNAME/YOUR-REPO.git"
git remote add origin $repoUrl
git branch -M main
git push -u origin main
```

5. Tạo feature branch/PR theo `Docs/GIT-WORKFLOW.md`.

## B. Bật và kiểm tra GitHub Actions

Workflow đã nằm ở `.github/workflows/tests.yml`. Nó được cấu hình để chạy khi:

- push lên `main`;
- mở/cập nhật Pull Request vào `main`;
- người dùng bấm Run workflow.

Job cài .NET 10, Chrome và ChromeDriver; đặt `TEST_HEADLESS=true`; restore, build, test; tạo HTML report từ TRX nếu file tồn tại; upload `TestResults/` thành artifact.

Sau lần push đầu:

1. Vào tab **Actions** của repository.
2. Chọn workflow **Selenium NUnit Tests**.
3. Mở lần chạy mới nhất.
4. Nếu xanh, chụp ảnh toàn bộ job và tên commit/branch vào `screenshots/03-ci-green.png`.
5. Mở phần Artifacts, tải `selenium-test-artifacts-...` về để lưu TRX, HTML report, log/screenshot (nếu có).

## C. Chứng minh CI đỏ rồi sửa xanh (bắt buộc phần nâng cao)

Thực hiện trong branch riêng, không làm hỏng main:

1. Tạo branch `practice/ci-red-demo`.
2. Tạm thay một expected value của một test bằng giá trị sai có chủ đích, ví dụ expected title không khớp thực tế.
3. Commit và push branch; tạo PR vào main để workflow chạy.
4. Khi job đỏ, mở test log, ghi tên test, Expected/Actual và nguyên nhân; chụp `screenshots/04-ci-red-fixed.png` (phần CI đỏ).
5. Hoàn nguyên expected value đúng, chạy `dotnet test` local, commit fix và push lại.
6. Chờ workflow chạy xanh; chụp ảnh lần chạy xanh sau sửa và ghi giải thích trong báo cáo.
7. Không merge phiên bản test cố tình sai. Chỉ merge khi test đã được sửa và CI xanh.

Không dùng secret để tạo lỗi; chỉ thay expected result của test trên branch thử nghiệm.

## D. Badge CI trong README

Sau khi repository tồn tại, thay `OWNER` và `REPOSITORY` bằng tên thật trong badge:

```markdown
[![Selenium NUnit Tests](https://github.com/OWNER/REPOSITORY/actions/workflows/tests.yml/badge.svg)](https://github.com/OWNER/REPOSITORY/actions/workflows/tests.yml)
```

Badge chỉ có ý nghĩa sau khi workflow chạy trên repo thật.

## E. GitHub Profile

1. Trên GitHub, chọn **Your profile** → **Edit profile**.
2. Điền Bio ngắn, ví dụ: `Software Development student | C# | .NET | Selenium QA Automation`.
3. Thêm website/LinkedIn nếu có và muốn công khai.
4. Tạo repository mới có tên trùng chính xác username GitHub để làm Profile README; thêm mô tả kỹ năng, project và mục tiêu học tập.
5. Trở về profile → **Customize your pins** → ghim `SeleniumFramework-Exam` lên đầu.
6. Chụp profile đã cập nhật vào `screenshots/06-github-profile.png`.

Không cần đăng thông tin cá nhân nhạy cảm, số điện thoại, địa chỉ nhà, token hoặc mật khẩu trong README/profile.
