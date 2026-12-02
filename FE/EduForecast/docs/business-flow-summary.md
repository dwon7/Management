# Tóm tắt luồng nghiệp vụ — EduForecast

Hệ thống DSS dự báo nguy cơ học tập & tư vấn lộ trình (demo Đại học ABC, CNTT K62).

## 1. Mục tiêu
Dự báo sớm sinh viên có nguy cơ học tập, gợi ý lộ trình đăng ký môn phù hợp, và khép kín vòng tư vấn giữa **Sinh viên** ↔ **Cố vấn học tập (CVHT)**; tổng hợp nhu cầu môn gửi **Nhà trường**.

## 2. Vai trò
- **Sinh viên (SV):** xem nguy cơ, mô phỏng điểm, xem/gửi lộ trình, đặt lịch hẹn, nhận thông báo.
- **Cố vấn học tập (CVHT):** xem dashboard lớp, duyệt/từ chối lộ trình, gửi thông báo hàng loạt, gửi báo cáo tổng hợp.
- **Nhà trường (Admin):** chỉ trên **web** (ngoài app mobile) — nhận báo cáo để lên kế hoạch mở lớp/giảng viên.

## 3. Luồng nghiệp vụ chính (end-to-end)
1. SV đăng nhập → S1 hiển thị **mức nguy cơ** (Đỏ/Vàng/Xanh) + lý do cảnh báo; nếu Đỏ thì khóa tự đăng ký.
2. SV có thể **mô phỏng What-if** (S2) để thấy CPA dự kiến thay đổi.
3. SV mở **S3**, xem lộ trình gợi ý 3 mức ưu tiên, tích chọn môn → **gửi CVHT** (trạng thái *Chờ duyệt*).
4. CVHT mở **A3**, so sánh "Đề xuất SV" vs "Khuyến nghị DSS":
   - **Duyệt** → mở khóa đăng ký, SV nhận thông báo.
   - **Từ chối + ghi chú** → SV chỉnh sửa, gửi lại.
5. CVHT có thể **gửi thông báo hàng loạt** (A4) cho nhóm rủi ro Đỏ / chưa gửi lộ trình.
6. CVHT **gửi báo cáo tổng hợp** (A5) nhu cầu môn cho Nhà trường.

## 4. Nghiệp vụ lõi (3 engine)
- **RiskEngine — phân loại nguy cơ:**
  - RED: `CPA < 1.5` HOẶC `nợ > 15 TC` HOẶC `cảnh báo ≥ 2 kỳ liên tiếp`.
  - YELLOW: `1.5 ≤ CPA < 2.0` HOẶC `trượt môn tiên quyết` HOẶC (`CPA ≥ 2.0` nhưng chậm tiến độ).
  - GREEN: còn lại. Thứ tự xét RED → YELLOW → GREEN.
- **RoadmapEngine — gợi ý lộ trình:**
  - P1 môn F chặn môn sau; P2 môn đúng khung đủ tiên quyết; P3 học lại giảm nợ.
  - Loại môn F còn nợ tiên quyết (locked); khống chế TC: Đỏ ≤15 / Vàng ≤18 / Xanh ≤22.
- **WhatIfEngine — mô phỏng:** môn học lại **thay thế** điểm F (bỏ điểm cũ, cộng điểm mới, không thêm TC); môn mới cộng điểm + TC.

## 5. Màn hình
- **Sinh viên:** S1 Tổng quan · S2 What-if · S3 Lộ trình (3 tab) · S4 Đặt lịch hẹn · Thông báo.
- **CVHT:** A1 Dashboard lớp · A2 Danh sách SV (lọc/tìm) · A3 Chi tiết + duyệt · A4 Gửi thông báo · A5 Báo cáo tổng hợp.

## 6. Ngoài scope / tích hợp
- Admin web, gửi SMS/Email thật, backend: **mock** (đánh dấu `//TODO(API)` trong `lib/services/mock_data_service.dart`).
- Báo cáo A5 **aggregate-only**, không gửi PII danh sách SV.

## 7. Dữ liệu demo chính
- 70 SV (K62A + K62B), phân bố **8 Đỏ / 16 Vàng / 46 Xanh**.
- Nhân vật xuyên suốt **SV621001 – Nguyễn Văn A**: CPA 1.42 (Đỏ) → What-if all A = 2.15 (Xanh); roadmap gợi ý 14 TC (cap 15).

> Chi tiết đầy đủ: `docs/business-rules.md`, `docs/screens-and-flows.md`, `docs/api-contracts.md`, `docs/dss-interaction-map.md`. Sơ đồ UML: `diagram/`.
