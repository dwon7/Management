# Tiến độ triển khai — Progress Tracker

Cập nhật file này sau mỗi bước. Đánh dấu `[x]` khi xong, ghi chú vấn đề phát sinh.

## Bước 1 — Models + MockDataService + Engines ✅ (2026-12-02)
- [x] Models: Student, StudentDetail, Course, RoadmapSubmission, Appointment, Advisor, NotificationTemplate, NotificationItem, RiskFactor
- [x] MockDataService: 19 method theo `docs/api-contracts.md`, mỗi method kèm `// TODO(API):`
- [x] Sinh procedural 70 SV (2 lớp K62A/K62B × 35, seed cố định, Đỏ 8 / Vàng 16 / Xanh 46)
- [x] Khung chương trình CNTT 20 môn + bảng điểm SV621001 (business-rules.md mục 3.1)
- [x] RiskEngine + unit test (biên 1.50/2.00, TC nợ 15/16, warningCount, CPA ≥ 2.00 chậm tiến độ → Vàng)
- [x] RoadmapEngine + unit test (P1/P2/P3, khống chế TC: Đỏ ≤ 15 / Vàng ≤ 18 / Xanh ≤ 22, môn F còn nợ tiên quyết bị loại)
- [x] WhatIfEngine + unit test (thay thế điểm F; 1.42 + 2 học lại + KNSM 2TC all A → hiển thị 2.15)
- [x] Alert Card data: sinh lý do cảnh báo từ môn F chặn tiên quyết
- [x] Test luồng service: login, submit→approve→mở khóa, reject→[Cần điều chỉnh], A4→inbox 8 SV, đặt lịch confirmed
- Kết quả: `flutter analyze` sạch, 33/33 test pass. File: `lib/models/`, `lib/core/engines/`, `lib/services/`, `test/`

## Bước 2 — Providers + state ✅ (2026-12-02)
- [x] AuthProvider (login 2 role, error state)
- [x] StudentProvider (summary + alerts, what-if state real-time, tick selection, submission, notifications, unreadCount)
- [x] AdvisorProvider (danh sách lớp + advisedStatus, filter chips + search, hàng chờ duyệt, approve/reject, risk factors, bulk send, lịch hẹn)
- [x] Test luồng: submit → approve → advisedStatus APPROVED + notification
- [x] Test luồng: reject kèm note → [Cần điều chỉnh] → tick lại gửi lại
- [x] Test luồng: A4 gửi → SV inbox + badge unreadCount
- [x] Test What-if provider: slider all A → 2.15 GREEN, all F → RED
- Thêm `accumulatedCredits` vào StudentModel (input What-if, TODO(API) #2)
- Kết quả: analyze sạch, 42/42 test pass. File: `lib/providers/`, `test/provider_test.dart`

## Bước 3 — Student app (S1-S4 + Notifications) ✅ (2026-12-02)
- [x] LoginScreen (2 tài khoản demo 1-tap + đăng nhập thủ công)
- [x] S1 Home: gauge CustomPainter, stat cards, Alert Card lý do, banner khóa, trạng thái lộ trình
- [x] S2 What-if: slider real-time + gauge, so sánh Trước → Sau, nhãn phụ
- [x] S3 Roadmap: 3 tab (Gợi ý checkbox / Cây tiên quyết / Lịch sử), 3 nhóm priority, gửi/gửi lại duyệt
- [x] S4 Appointment: calendar, 3 chip khung giờ, ghi chú, confirmed ngay
- [x] Notifications: list, badge chưa đọc, tap đánh dấu đã đọc
- [x] StudentShell bottom nav 4 tab + FAB Liên hệ CVHT
- [x] RiskGauge CustomPainter (bán cầu + vạch ngưỡng 1.5/2.0), GradeUtils
- [x] Integration test trên iOS simulator: login → S1 (1.42, Nguy cơ Cao) → S2 (1.75, drag→1.90) → S3 (tick + gửi duyệt) — PASS
- Kết quả: analyze sạch, 42 unit test + 2 integration test pass.
- Lưu ý verify: đã chạy iOS simulator; Android emulator verify để bước cuối (D12).

## Bước 4 — Advisor app (A1-A4) ✅ (2026-12-02)
- [x] AdvisorShell bottom nav (Tổng quan / Sinh viên / Gửi TB) + logout
- [x] A1: dropdown lớp (Tất cả 70 / K62A / K62B), Donut chart (fl_chart), legend, metric cards (SV Đỏ / chờ duyệt / lịch hẹn), nút → A4
- [x] A2: search tên/MSSV, filter chips có count (Tất cả/Đỏ/Vàng/Nợ>15), list item + badge risk + nhãn [Đã tư vấn]/[Đã duyệt lộ trình]
- [x] A3: line chart CPA 5 kỳ, Radar 5 trục (fl_chart), cây môn nghẽn, bảng so sánh Đề xuất SV vs Khuyến nghị DSS, duyệt/từ chối kèm note
- [x] A4: audience (Nhóm Đỏ / Chưa gửi lộ trình), channel checkboxes, template, content, fake gửi + dialog log + ghi inbox SV
- [x] charts.dart: DonutRiskChart, CpaLineChart, RiskRadarChart
- [x] Fix bug: MockDataService tạo 1 lần trong State (không trong build) — tránh reset demo state khi rebuild
- [x] Integration test iOS: luồng khép kín SV gửi → CVHT filter Đỏ → chi tiết (radar/line) → duyệt → SV thấy "đã được phê duyệt" — PASS
- Kết quả: analyze sạch, 42 unit + 2 integration test pass (iOS simulator).

## Bước 5 — A5 Báo cáo tổng hợp gửi Nhà trường ✅ (2026-12-02)
- [x] Models: `CourseDemand`, `RoadmapAggregate`, `AggregateSendResult` (kèm comment từng trường)
- [x] Service: `getRoadmapAggregate()` (endpoint 20) + `submitRoadmapAggregate()` (endpoint 21), kèm `//TODO(API)`
- [x] Dữ liệu nhu cầu môn sinh xác định (seeded theo MSSV); merge submission thật nếu có; SV621001 cố định INT1001/MAT1002/SOF1001
- [x] Provider: `loadAggregate()` + `sendAggregate()` + `aggregateSentAt`
- [x] A5 screen: header, Donut rủi ro, chip trạng thái, bảng nhu cầu môn (sort `totalDemand` desc, phân rã P1/P2/P3 + Đỏ/Vàng/Xanh), gửi + log dialog
- [x] AdvisorShell: thêm tab "Báo cáo" (4 tab)
- [x] Admin **web-only, ngoài scope mobile** — mobile chỉ xem trước + gửi; báo cáo aggregate-only (không PII)
- Kết quả: analyze sạch, 45 unit test pass (+3 A5).

## Hoàn thiện
- [x] `flutter analyze` sạch
- [x] 45 unit test pass
- [x] Integration test pass cả **iOS simulator** và **Android (máy thật 2510DRA23E + emulator)** — luồng khép kín (D12 đạt). Bổ sung 3 integration test (SV flow, luồng khép kín duyệt, A5 gửi Nhà trường) — pass trên iOS 18.6 simulator (iPhone 16 Pro)
- [x] UI polish (2026-12-02, verify trực quan trên Android):
  - Fix gauge CustomPainter tràn khung (rect height sai) → tách value text ra ngoài cung tròn
  - S3: tab label ngắn (Gợi ý/Tiên quyết/Lịch sử), item card gọn + chip trạng thái + tên môn tiên quyết thay vì mã
  - A4: fix RenderFlex overflow 18px dropdown mẫu (isExpanded + ellipsis)
- [ ] Demo script: kịch bản thuyết trình từng màn (storytelling SV621001 xuyên suốt)
