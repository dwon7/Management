# Bản đồ tương tác DSS — UI Triggers → Engine/API → UI Results

Mỗi dòng: thao tác người dùng → phân hệ DSS được gọi (engine client hoặc API mock) → kết quả hiển thị. Nguồn cho việc implement provider + gắn API.

Quy ước: `[API #n]` tham chiếu endpoint trong `docs/api-contracts.md`. `[Engine]` = tính client-side.

## Vai trò Sinh viên

### SV-1. Mở app / vào Trang chủ (tự động)
- **Trigger**: đăng nhập xong, `StudentHomeScreen` mount.
- **Gọi**: [API #2] `getStudentSummary()` (Risk Scoring Service) + [API #17] `getNotifications()`.
- **Hiển thị**:
  - Gauge CPA + màu + nhãn trạng thái: Đỏ (nguy cơ cao), Vàng (cần lưu ý), Xanh (an toàn).
  - **Alert Card cảnh báo sớm** (mới): lý do cụ thể sinh ra từ dữ liệu, ví dụ *"Bạn đang nợ môn Toán cao cấp 1 (môn tiên quyết). Hãy đăng ký học lại ở học kỳ tới để không bị nghẽn tiến độ."* — lấy từ danh sách môn F chặn tiên quyết.
  - Banner khóa nếu RED + trạng thái lộ trình.
  - Badge số notification chưa đọc trên chuông.

### SV-2. Bấm "Xem Lộ trình gợi ý" (tab/nav)
- **Trigger**: tap nút Quick Action hoặc tab.
- **Gọi**: [API #4] `getRecommendedCourses()` (Roadmap Engine, server-side) + [API #5] `getPrerequisiteTree()`.
- **Hiển thị**: danh sách môn gợi ý, sắp xếp theo priority, badge từng môn:
  - [Bắt buộc học lại] — P1, thẻ Đỏ.
  - [Môn tiên quyết] — P2, thẻ Vàng.
  - [Đúng tiến độ] — P3, thẻ Xanh.
  - Tổng TC gợi ý khống chế theo mức rủi ro (business-rules.md mục 2).
  - Checkbox tích chọn từng môn + nút gửi duyệt.

### SV-3. Kéo Slider / bấm "Chạy mô phỏng" (What-if)
- **Trigger**: thay đổi slider điểm giả định từng môn; bấm "Chạy mô phỏng" để chốt kết quả.
- **Gọi**: [Engine] WhatIfEngine — tính client-side real-time, KHÔNG gọi API (slider kéo liên tục).
- **Hiển thị**:
  - **So sánh Trước → Sau**: `CPA hiện tại (1.42 — Đỏ) → CPA giả định (2.15 — Xanh)`, kèm mũi tên chuyển màu.
  - Gauge động đổi màu theo từng lần kéo.
  - Nhãn phụ: "Kết quả mô phỏng tính toán dựa trên CPA giả định dự kiến".
  - Ngưỡng: "Cần CPA dự kiến ≥ 2.00 để thoát cảnh báo".

### SV-4. Gửi lộ trình / nhận kết quả duyệt
- **Trigger**: bấm "Gửi CVHT duyệt" (hoặc "Gửi lại lộ trình" sau khi bị từ chối).
- **Gọi**: [API #7] `submitRoadmap()`. Kết quả duyệt về qua [API #17] notifications.
- **Hiển thị**: trạng thái lộ trình trên S1/S3: Chờ duyệt → [Cần điều chỉnh] (kèm note CVHT) / Đã duyệt (banner khóa mở lại).

### SV-5. Đặt lịch hẹn
- **Trigger**: chọn ngày + chip khung giờ + bấm đặt lịch.
- **Gọi**: [API #14] `createAppointment()` — status = confirmed ngay.
- **Hiển thị**: dialog xác nhận + notification cho cả SV và CVHT.

## Vai trò CVHT

### CV-1. Vào Dashboard lớp (tự động)
- **Trigger**: đăng nhập xong, `AdvisorDashboardScreen` mount; hoặc đổi lựa chọn dropdown lớp.
- **Gọi**: [API #12] `getStudentsByClass()` (classId hoặc ALL) + [API #9] `getPendingSubmissions()`.
- **Hiển thị**:
  - Donut Chart tỷ lệ rủi ro theo phạm vi (toàn bộ: Đỏ 8 / Vàng 16 / Xanh 46).
  - Metric cards: SV mới rơi Đỏ, lộ trình chờ duyệt, lịch hẹn gần nhất.
  - Filter chips có count: [Đỏ (8)] [Vàng (16)]...

### CV-2. Bấm chip lọc / search
- **Trigger**: tap filter chip hoặc gõ tên/MSSV.
- **Gọi**: không gọi thêm — lọc client-side trên danh sách đã tải (tối ưu: 70 SV, không cần API filter).
- **Hiển thị**: ListView lọc đúng nhóm, mỗi item: badge màu, CPA, TC nợ, nhãn trạng thái tương tác **[Đã tư vấn] / [Đã duyệt lộ trình]** (mới — xem confirm CV-4).

### CV-3. Bấm chọn 1 sinh viên
- **Trigger**: tap thẻ SV.
- **Gọi**: [API #13] `getStudentDetail()` + [API #14] `getRiskFactors()`.
- **Hiển thị**:
  - Line Chart CPA 5 kỳ.
  - **Radar Chart chỉ số rủi ro (RS_i)** — 5 trục: CPA, TC nợ, Cảnh báo liên tiếp, Tiến độ tích lũy, Chuyên cần LMS (`lmsAttendanceRate`, chỉ hiển thị — không ảnh hưởng phân loại). Trục là nguyên nhân xếp mức được highlight.
  - Cây môn học bị tắc nghẽn: môn nợ đang chặn môn sau.
  - Bảng so sánh "Đề xuất của SV" vs "Khuyến nghị DSS".

### CV-4. Bấm "Phê duyệt" / "Từ chối" / "Gửi nhắc nhở"
- **Trigger**: tap nút duyệt/từ chối trên A3, hoặc gửi thông báo A4.
- **Gọi**: [API #10/#11] approve/reject, hoặc [API #16] `sendBulkNotification()`.
- **Hiển thị**:
  - Notification đẩy tới app SV (inbox + badge đỏ).
  - Thẻ SV trên dashboard CVHT **tự động** chuyển nhãn: approve → [Đã duyệt lộ trình]; A4 nhắm SV đó hoặc SV đặt lịch hẹn → [Đã tư vấn]. Không nút bấm thủ công.
  - Dialog thành công + log chi tiết (A4).

### CV-5. Mở tab "Báo cáo" + gửi Nhà trường (A5)
- **Trigger**: tap tab "Báo cáo" (mount `ReportAggregateScreen`); sau đó bấm "Gửi Nhà trường".
- **Gọi**: [API #20] `getRoadmapAggregate()` khi mở tab (xem trước); [API #21] `submitRoadmapAggregate()` khi gửi.
- **Hiển thị**:
  - Header: kỳ đăng ký, lớp phụ trách, tổng SV, tổng TC dự kiến, thời điểm chốt.
  - Donut phân bố rủi ro + chip trạng thái lộ trình (Chờ duyệt/Đã duyệt/Cần sửa/Chưa gửi).
  - **Bảng nhu cầu môn học** sort `totalDemand` giảm dần; mỗi môn: số SV + phân rã P1/P2/P3 + Đỏ/Vàng/Xanh (cơ sở Nhà trường tính số lớp + phân công giảng viên).
  - Gửi → dialog xác nhận → dialog log (mã báo cáo, thời điểm, số môn, tổng lượt đăng ký) + banner "Đã gửi lúc ...".
  - Nhà trường (admin) **web-only, ngoài scope mobile**; báo cáo **aggregate-only**, không gửi PII danh sách SV.

## Đã chốt (xem decisions.md D11)
1. Alert Card S1: `alerts[]` trong [API #2] — lý do từ môn F chặn tiên quyết. ✅
2. Radar Chart: 5 trục, LMS display-only, không ảnh hưởng phân loại. ✅
3. Nhãn [Đã tư vấn]/[Đã duyệt lộ trình]: tự suy ra từ thao tác. ✅
