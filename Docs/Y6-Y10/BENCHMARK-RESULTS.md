# Y6 — Kết quả benchmark tuần tự và song song

Nguồn: nội dung `TestResults/Benchmark/execution-comparison.csv` do người học chạy và gửi trong Terminal ngày 15/12/2026.

| Mode | Total | Passed | Failed | Skipped | Duration |
|---|---:|---:|---:|---:|---:|
| Sequential | 20 | 20 | 0 | 0 | 64.84 s |
| Parallel | 20 | 20 | 0 | 0 | 35.25 s |

- Tiết kiệm: 64.84 - 35.25 = **29.59 giây**.
- Tỷ lệ giảm thời gian: 29.59 / 64.84 × 100 = **45.6%**.
- Tỷ số thời gian: 64.84 / 35.25 ≈ **1.84 lần**.

Kết luận: trong lần đo trên máy người học, cả hai chế độ đều PASS 20/20; chế độ song song hoàn thành nhanh hơn khoảng 45.6%. Đây là kết quả của lần chạy cụ thể, không phải bảo đảm rằng parallel luôn nhanh hơn trên mọi máy hoặc mọi lần chạy.
