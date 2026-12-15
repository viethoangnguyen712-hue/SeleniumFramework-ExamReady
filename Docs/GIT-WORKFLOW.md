# Y8 — Git nâng cao: branch, commit, Pull Request và conflict

> Các lệnh tạo lịch sử Git thật trong repository của người học. Chúng không thể tạo PR nếu chưa có repository GitHub và remote hợp lệ.

## 1. Kiểm tra Git và cấu hình danh tính

Trong Terminal tại thư mục có `SeleniumFramework.csproj`:

```powershell
git --version
git status
git config user.name
git config user.email
```

Nếu chưa cấu hình, dùng tên/email GitHub của chính bạn:

```powershell
git config --global user.name "TEN_CUA_BAN"
git config --global user.email "EMAIL_GITHUB_CUA_BAN"
```

## 2. Khởi tạo repository local nếu chưa có

Chỉ chạy `git init` nếu `git status` báo đây chưa phải repository:

```powershell
git init
git branch -M main
git add .
git commit -m "feat: initialize selenium test framework"
```

Không commit `bin/`, `obj/`, `TestResults/`, `.env`, token hoặc mật khẩu. `.gitignore` đã có quy tắc loại các thư mục/file này.

## 3. Tạo repository GitHub public và đẩy main

1. Đăng nhập GitHub trên trình duyệt.
2. Chọn New repository; đặt tên ví dụ `SeleniumFramework-Exam`.
3. Chọn Public. Không tạo README/.gitignore/license tự động nếu local đã có các file đó.
4. Sao chép HTTPS URL repository và thay `<OWNER>/<REPO>` bằng URL thật:

```powershell
git remote -v
$repoUrl = "https://github.com/YOUR-USERNAME/YOUR-REPO.git"
git remote add origin $repoUrl
git push -u origin main
```

Nếu `origin` đã có, không thêm lại; kiểm tra bằng `git remote -v` và dùng `git remote set-url origin $repoUrl` nếu URL sai.

## 4. Tạo feature branch và commit sạch

```powershell
git switch -c feature/assignment-y6-y10
# Sau khi cập nhật tài liệu/script, kiểm tra diff:
git status
git diff --stat
git diff

git add README.md Docs Scripts .github screenshots
# Nếu có thay đổi file khác đã rà soát, add các file đó một cách có chủ đích.
git commit -m "docs: complete assignment evidence and ci workflow"
git push -u origin feature/assignment-y6-y10
```

## 5. Tạo Pull Request thật

1. Mở repository GitHub; chọn Compare & pull request.
2. Base: `main`; Compare: `feature/assignment-y6-y10`.
3. Tiêu đề gợi ý: `Complete Y6-Y10 assignment documentation and CI`.
4. Mô tả: tóm tắt thay đổi, lệnh test đã chạy và kết quả thực tế. Không ghi CI xanh trước khi workflow thực sự xanh.
5. Chờ tab Checks chạy; đọc log nếu đỏ.
6. Review diff, chọn Merge pull request và xác nhận.
7. Chụp ảnh PR trạng thái Merged vào `screenshots/05-pull-request-merged.png`.

## 6. Mô phỏng conflict an toàn trên branch riêng

Chỉ làm sau khi `main` đã push và sạch. Các lệnh dưới tạo hai thay đổi khác nhau trên cùng dòng tiêu đề README:

```powershell
git switch main
git pull origin main
git switch -c practice/conflict-a
(Get-Content .\README.md -Raw).Replace('# SeleniumFramework — SauceDemo UI Automation (.NET)', '# SeleniumFramework — Branch A') | Set-Content .\README.md -Encoding UTF8
git add README.md
git commit -m "docs: change readme title from branch a"

git switch main
git switch -c practice/conflict-b
(Get-Content .\README.md -Raw).Replace('# SeleniumFramework — SauceDemo UI Automation (.NET)', '# SeleniumFramework — Branch B') | Set-Content .\README.md -Encoding UTF8
git add README.md
git commit -m "docs: change readme title from branch b"

git merge practice/conflict-a
```

Git sẽ báo conflict tại `README.md`. Mở file, chọn một tiêu đề cuối cùng và xóa các dấu `<<<<<<<`, `=======`, `>>>>>>>`:

```powershell
git status
# Sửa README.md trong VS Code rồi:
git add README.md
git commit -m "chore: resolve readme merge conflict"
```

Chụp terminal có conflict và kết quả đã resolve. Không merge các branch practice vào main; đây chỉ là bài mô phỏng.

## 7. Conventional Commits

- `feat:` thêm tính năng.
- `fix:` sửa lỗi.
- `test:` thêm/sửa kiểm thử.
- `docs:` tài liệu.
- `refactor:` tái cấu trúc không đổi hành vi.
- `chore:` cấu hình/công cụ.

Lịch sử cần dễ đọc; không commit một lần tất cả thay đổi với một message chung chung.
