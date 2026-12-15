# Checklist đóng gói nộp Assignment

## Source và chạy local

- [ ] Giải nén ZIP vào thư mục mới.
- [ ] Đọc README và chạy đúng lệnh.
- [ ] `dotnet restore` thành công.
- [ ] `dotnet build` thành công.
- [ ] `dotnet test` chạy 20/20 hoặc ghi rõ mọi test skip/fail có lý do.
- [ ] Chạy suite 3 lần liên tiếp, lưu 3 ảnh/3 TRX hoặc ảnh terminal phù hợp.
- [ ] Lưu TRX, HTML report, log vào thư mục minh chứng ngoài Git nếu cần.
- [ ] Chạy benchmark sequential/parallel; điền số liệu thực tế vào báo cáo.

## Y7 — AI

- [ ] Lưu ảnh prompt và đầu ra AI tạo test case.
- [ ] Lưu bảng GIỮ/BỎ/SỬA, có ít nhất 3 ca BỎ cùng lý do.
- [ ] Lưu prompt sinh Page Object/test method.
- [ ] Hoàn thành checklist 6 điểm sau khi tự kiểm tra.
- [ ] Lưu một lần AI trả lời sai, compiler/test phát hiện và cách sửa.

## Y8 — Git

- [ ] Repository GitHub Public có toàn bộ source.
- [ ] `main` đang xanh và chạy được.
- [ ] Có ít nhất 1 feature branch.
- [ ] Có ít nhất 1 Pull Request thật đã Merged.
- [ ] Commit message theo Conventional Commits.
- [ ] Có mô tả và ảnh mô phỏng/giải quyết conflict.

## Y9 — CI/CD

- [ ] Workflow `.github/workflows/tests.yml` chạy khi push và PR vào `main`.
- [ ] Workflow dùng Chrome Headless trên GitHub-hosted runner.
- [ ] Lần chạy gần nhất xanh.
- [ ] Có ảnh CI xanh.
- [ ] Có ảnh/log CI đỏ do test sai có chủ đích và ảnh/log xanh sau sửa.
- [ ] Đã tải artifact TRX/report/log từ GitHub Actions.

## Y10 — README và profile

- [ ] README có mô tả, badge thật, công nghệ, cấu trúc, cách chạy, ảnh.
- [ ] Hướng dẫn đã thử trên thư mục sạch.
- [ ] Profile đã có bio/mô tả và repository được ghim.
- [ ] Không có token/password/secret trong source hoặc Git history.

## Các ảnh dự kiến trong `screenshots/`

1. `01-dotnet-test-3-runs.png`
2. `02-trx-report.png`
3. `03-ci-green.png`
4. `04-ci-red-fixed.png`
5. `05-pull-request-merged.png`
6. `06-github-profile.png`
7. `07-ai-review.png`

Không tạo ảnh giả để đánh dấu hoàn thành. Nếu chưa làm thao tác trên GitHub, để checklist ở trạng thái chưa hoàn thành.
