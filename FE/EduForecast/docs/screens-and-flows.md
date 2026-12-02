# Màn hình & Luồng thao tác — Screens & User Flows

8 màn spec + 1 màn bổ sung (Notifications) + 1 màn bổ sung (A5 Báo cáo tổng hợp). Mỗi màn: mục đích, thành phần UI, thao tác, luồng đi.

## Luồng tổng

```
Login (2 tài khoản demo 1-tap)
├─ Student → S1 Home
│   ├─ S2 What-if Simulator
│   ├─ S3 Roadmap Advisory → gửi duyệt
│   ├─ S4 Đặt lịch hẹn CVHT
│   └─ Notifications (danh sách thông báo)
└─ Advisor → A1 Class Dashboard
    ├─ A2 Danh sách SV (filter)
    ├─ A3 Chi tiết SV → duyệt/từ chối lộ trình
    ├─ A4 Gửi thông báo hàng loạt (fake, log chi tiết)
    └─ A5 Báo cáo tổng hợp → gửi Nhà trường (admin web)
```

## Phân hệ Sinh viên

### S1 — Home Dashboard & Risk Gauge
- Header: tên, MSSV, lớp, avatar, chuông thông báo (→ Notifications).
- Gauge bán cầu CPA (CustomPainter), màu theo RiskEngine.
- 3 StatCard: CPA tích lũy, GPA kỳ gần nhất, TC nợ.
- Banner đỏ khi RED: "Bạn đang ở Mức Nguy cơ Cao. Tính năng tự đăng ký môn trực tuyến tạm khóa cho đến khi CVHT phê duyệt lộ trình."
- Banner trạng thái lộ trình: Chờ duyệt / Đã duyệt / Bị từ chối (kèm note).
- Quick actions: Mô phỏng What-if, Xem lộ trình, Liên hệ CVHT.

### S2 — What-if Grade Simulator
- Header: CPA hiện tại.
- Danh sách môn kỳ hiện tại (gồm cả môn học lại — đánh dấu badge "Học lại" + điểm cũ), mỗi môn 1 Slider 0.0–4.0.
- Gauge real-time đổi màu theo CPA dự kiến (WhatIfEngine + RiskEngine, chỉ theo CPA).
- Nhãn phụ bắt buộc: "Kết quả mô phỏng tính toán dựa trên CPA giả định dự kiến".
- Hiển thị ngưỡng: "Cần CPA dự kiến ≥ 2.00 để thoát cảnh báo".

### S3 — Roadmap Advisory
- 3 tab: `Kỳ kế tiếp (Gợi ý)`, `Cây môn học Tiên quyết`, `Lịch sử Đã học`.
- Gợi ý nhóm 3 thẻ màu: Đỏ (P1 học lại), Vàng (P2 tiên quyết), Xanh (P3 đúng tiến độ). Mỗi thẻ: tên môn, TC, lý do. Tổng gợi ý khống chế theo mức rủi ro (Đỏ ≤ 15 TC, Vàng ≤ 18 TC, Xanh ≤ 22 TC).
- **Checkbox tích chọn/bỏ chọn từng môn** — danh sách đã tick = "Đề xuất của SV" (hiển thị ở A3).
- Trạng thái lộ trình: Chưa gửi / Chờ duyệt / [Cần điều chỉnh] (kèm note CVHT) / Đã duyệt.
- Tab Cây tiên quyết: môn bị nghẽn hiển thị tiên quyết chưa qua.
- Bottom bar: "Gửi Lộ trình này cho CVHT Phê duyệt" (hoặc "Gửi lại lộ trình" khi bị từ chối) — disabled nếu đang chờ duyệt.

### S4 — Advisor Contact & Appointment
- Card CVHT: ảnh, họ tên, email, SĐT.
- Calendar Picker chọn ngày.
- Time Slot: 3 khung giờ cố định/ngày hiển thị dạng Chip: `08:30–09:15`, `10:00–10:45`, `14:00–14:45`.
- TextField ghi chú. Nút đặt lịch → tạo `AppointmentModel` **status = confirmed ngay** (không bước duyệt), SV + CVHT nhận notification.

### Notifications (bổ sung)
- ListView thông báo: cảnh báo rủi ro, kết quả duyệt lộ trình (kèm note khi từ chối), thông báo hàng loạt từ A4, xác nhận lịch hẹn.
- Đọc/đã đọc, badge số chưa đọc trên chuông S1. A4 gửi → badge đỏ xuất hiện ngay khi chuyển role.

## Phân hệ CVHT

### A1 — Class Risk Summary Dashboard
- Dropdown chọn phạm vi: `Tất cả lớp phụ trách — 70 SV`, `Lớp K62A-CNTT (35 SV)`, `Lớp K62B-CNTT (35 SV)`.
- Donut Chart phân bổ rủi ro theo phạm vi chọn (toàn bộ: Đỏ 8 / Vàng 16 / Xanh 46).
- Metric Cards: số SV mới rơi vào Đỏ trong kỳ, số lộ trình chờ duyệt, số lịch hẹn gần nhất.
- Nút: "Gửi thông báo nhắc nhở nhóm Mức Đỏ" (→ A4).

### A2 — Student Risk Management
- Search bar theo tên/MSSV.
- Filter chips: `Tất cả`, `Mức Đỏ`, `Mức Vàng`, `Nợ > 15 TC`.
- ListView item: avatar, tên, MSSV, badge màu, CPA, TC nợ, nút: gọi, email, xem chi tiết (→ A3).

### A3 — Student Detail & Roadmap Approval
- Header hồ sơ: thông tin SV, lịch sử cảnh báo (2 kỳ).
- Line Chart CPA 5 học kỳ (`fl_chart`).
- Bảng so sánh: **"Đề xuất của SV"** (danh sách môn SV đã tick ở S3) vs **"Khuyến nghị DSS"** (danh sách đầy đủ) — khớp/lệch từng dòng.
- Footer: "Từ chối & Yêu cầu sửa" (đỏ outline, hiện dialog nhập note) và "Phê duyệt Lộ trình" (xanh fill).
- Duyệt/từ chối → cập nhật state, SV nhận notification kèm kết quả + note, approve mở khóa đăng ký.

### A4 — Intervention & Notification Center
- Target dropdown: `Nhóm rủi ro Đỏ` / `Nhóm chưa gửi Lộ trình đăng ký`.
- Channel checkboxes: In-App Push, Email, SMS.
- Template selector: "Mời họp CVHT khẩn cấp", "Cảnh báo nguy cơ thôi học".
- TextField nội dung (pre-fill theo template).
- Gửi → **fake gửi dịch vụ ngoài, NHƯNG ghi notification thật vào Inbox từng SV** thuộc audience (badge đỏ + danh sách). Dialog "Đã gửi thành công" + log chi tiết (danh sách người nhận, kênh, thời gian).

### A5 — Báo cáo tổng hợp gửi Nhà trường (bổ sung)
- **Mục đích:** CVHT gửi thống kê lộ trình của SV cho Nhà trường (admin **web**, ngoài scope mobile) để nắm số lượng + lên kế hoạch mở lớp/giảng viên.
- Header: mã báo cáo, học kỳ (`currentTermName`), lớp phụ trách, tổng SV, tổng TC dự kiến, thời điểm chốt số liệu.
- Phân bố rủi ro: Donut Chart (Đỏ/Vàng/Xanh).
- Trạng thái lộ trình: chip đếm `Chờ duyệt / Đã duyệt / Cần sửa / Chưa gửi`.
- **Bảng nhu cầu môn học** (sắp giảm dần theo `totalDemand`): mỗi môn hiển thị tên, TC, `N SV`; phân rã P1/P2/P3 + Đỏ/Vàng/Xanh. Đây là cơ sở tính số lớp cần mở.
- Nút "Gửi Nhà trường" → dialog xác nhận → fake gửi (POST endpoint 21) → dialog log (mã báo cáo, thời điểm, số môn, tổng lượt đăng ký). Sau khi gửi hiện banner "Đã gửi lúc ...".
- Nguyên tắc dữ liệu: **aggregate-only**, không gửi danh sách SV/điểm (xem `api-contracts.md` endpoint 20/21).

## Quy ước chung UI
- Màu nguy cơ: RED `0xFFE53935`, YELLOW `0xFFFB8C00`, GREEN `0xFF43A047`.
- Font hệ thống, Material 3.
- Gauge: CustomPainter bán cầu, không dùng syncfusion.
