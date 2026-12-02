# Nhật ký quyết định — Decision Log

Mỗi quyết định chốt ghi 1 mục: bối cảnh, các phương án, quyết định, lý do. Không xóa mục cũ khi đổi quyết định — ghi mục mới ghi đè tham chiếu.

## D01 — Mock data 120 SV: sinh procedural
- **Phương án**: viết tay JSON / sinh procedural bằng code.
- **Quyết định**: Sinh procedural, seed cố định, phân bổ đúng 12 Đỏ / 28 Vàng / 80 Xanh. Toàn bộ mock tập trung 1 file `mock_data_service.dart`, mỗi method kèm `// TODO(API):` mô tả input/output (chi tiết `docs/api-contracts.md`).
- **Lý do**: nhất quán, nhanh, hợp đồng API rõ cho backend sau này, tối ưu input tránh API thừa.

## D02 — What-if: môn học lại xử lý thế nào
- **Phương án**: công thức cộng dồn theo spec / thay thế điểm thực tế / cả hai có toggle.
- **Quyết định (bản đầu)**: Theo công thức spec (cộng dồn).
- **GHI ĐÈ (2026-12-02, confirm nghiệp vụ 2.2)**: Môn học lại **THAY THẾ điểm F** — bỏ đóng góp điểm cũ, thay điểm giả định mới, TC không cộng thêm. Đúng quy chế tín chỉ; thể hiện rõ việc gỡ F kéo CPA tăng vọt. Công thức mới: `docs/business-rules.md` mục 3.

## D03 — Luồng duyệt lộ trình
- **Quyết định**: State hai chiều in-memory. SV **tích chọn từng môn** trong danh sách DSS gợi ý (S3) → gửi → CVHT thấy hàng chờ + bảng so sánh "Đề xuất của SV" vs "Khuyến nghị DSS" (A3) → duyệt/từ chối kèm note → SV nhận notification, trạng thái S3 chuyển [Cần điều chỉnh] khi bị từ chối → SV tích lại, gửi lại. Approve mở khóa đăng ký.
- **Lý do**: đúng bản chất DSS — hệ thống khuyến nghị, con người quyết định.

## D04 — Gửi SMS/Email hàng loạt (A4)
- **Quyết định**: Fake gửi dịch vụ ngoài — NHƯNG ghi notification thật vào Inbox từng SV thuộc audience (badge đỏ xuất hiện ngay khi chuyển role). Dialog thành công + log chi tiết. Audience: `RED` / `NO_ROADMAP` (chưa gửi lộ trình).
- **Lý do**: demo không backend, không phí, không rủi ro key; loop thông báo khép kín sống động khi demo 2 role.

## D05 — Gauge chart
- **Quyết định**: CustomPainter bán cầu (~60 dòng).
- **Lý do**: khỏi license dependency, kiểm soát hoàn toàn màu/animation.

## D06 — Packages
- **Quyết định (đã chốt)**: chỉ thêm `provider`, `fl_chart`, `intl`. Bỏ `flutter_animate`, `flutter_svg`, `google_fonts` — font hệ thống, animation tự viết nhẹ.
- **Lý do**: ít dependency, build nhanh, demo không cần hiệu ứng nặng.

## D12 — Kỹ thuật vòng confirm cuối
- **Platform demo**: cả Android + iOS — build và verify cả hai trước buổi báo cáo.
- **Tên app**: EduForecast (app label + branding UI + màn login).
- **Ngôn ngữ**: tiếng Việt có dấu toàn bộ — UI lẫn mock data ("Nguyễn Văn A", "Công nghệ Thông tin").
- **Test**: unit test 3 engines + luồng state duyệt lộ trình. Không widget test.

## D07 — Phân loại rủi ro chi tiết (confirm nghiệp vụ 1.x)
- **Quyết định**: (a) F môn tiên quyết là đủ → Vàng. CPA ≥ 2.00 nhưng chậm tiến độ → Vàng. "Cảnh báo 2 kỳ liên tiếp" = rơi vào Đỏ/Vàng 2 kỳ liền, tính từ `cpaHistory`.
- **Lý do**: thuật toán tự tính từ dữ liệu chuỗi thời gian, không hard-code quy chế hành chính.

## D08 — Giới hạn TC gợi ý theo mức rủi ro (confirm 3.3)
- **Quyết định**: Đỏ ≤ 15 TC/kỳ (100% môn nợ + tiên quyết), Vàng ≤ 16–18 TC/kỳ, Xanh 18–22 TC/kỳ. Engine lấp theo priority đến chạm ngưỡng.

## D09 — Lớp & dữ liệu (confirm 5.x)
- **Quyết định**: 2 lớp K62A-CNTT + K62B-CNTT, 35 SV/lớp, 70 SV tổng (Đỏ 8 / Vàng 16 / Xanh 46). Dropdown A1: Tất cả / K62A / K62B. Nhân vật chính: SV621001 xuyên suốt demo. Time slot S4: 3 khung giờ cố định (08:30–09:15, 10:00–10:45, 14:00–14:45), hiển thị Chip. Ngưỡng tiến độ: K62 kỳ 5 ≥ 60 TC.
- **Lưu ý**: số liệu ví dụ trong bổ sung UI-trigger (3 Đỏ/8 Vàng/25 Xanh) mâu thuẫn — dùng 8/16/46 đã chốt.

## D10 — Lịch hẹn (confirm 4.2)
- **Quyết định**: Đặt xong = confirmed ngay, không bước duyệt trung gian. SV + CVHT nhận notification.

## D11 — Radar Chart, LMS, nhãn tư vấn (confirm vòng 3)
- **Radar Chart A3 — 5 trục**: CPA, TC nợ, Cảnh báo liên tiếp, Tiến độ tích lũy, Chuyên cần LMS. Thêm field `lmsAttendanceRate` vào mock. **Chỉ hiển thị radar — KHÔNG tham gia logic phân loại rủi ro.**
- **Lý do**: luật phân loại giữ nguyên 100% như đã chốt (CPA, TC nợ, môn tiên quyết, lịch sử cảnh báo) — backend đơn giản, minh bạch, dễ bảo vệ.
- **Nhãn [Đã tư vấn]/[Đã duyệt lộ trình] — tự động**: approve trên A3 → [Đã duyệt lộ trình]; A4 nhắm SV đó hoặc SV đặt lịch hẹn → [Đã tư vấn]. Không nút bấm thủ công.
- **Số liệu nhất quán demo**: A1 dùng 8 Đỏ / 16 Vàng / 46 Xanh (70 SV, K62A + K62B). What-if dùng 1.42 Đỏ → 2.15 Xanh cho SV621001 — nhân vật duy nhất xuyên suốt.

## D13 — A5 Báo cáo tổng hợp gửi Nhà trường (confirm 2026-12-02)
- **Bối cảnh**: CVHT cần gửi thống kê lộ trình SV cho Nhà trường để lên kế hoạch mở lớp/giảng viên.
- **Phạm vi**: Nhà trường (admin) là **web-only, ngoài scope app mobile**. Mobile chỉ làm phía CVHT: xem trước (endpoint 20) + bấm gửi (endpoint 21). Không build role/màn admin trong app.
- **Nội dung gửi**: aggregate-only — `course_demand` (tổng SV đăng ký mỗi môn + phân rã P1/P2/P3, Đỏ/Vàng/Xanh, theo lớp), trạng thái lộ trình, phân bố rủi ro, tổng TC dự kiến. **KHÔNG gửi danh sách SV/MSSV/điểm** (PII) — admin chỉ cần số lượng.
- **Lý do**: dữ liệu nhỏ, đủ để tính số lớp (÷sĩ số chuẩn) + phân công giảng viên; tránh lộ PII.
- **Bỏ field `received`** khỏi `AggregateSendResult`: fake send luôn thành công, cờ này vô nghĩa.
