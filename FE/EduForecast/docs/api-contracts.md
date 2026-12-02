# Hợp đồng API tương lai — API Contracts

Mọi mock data tập trung 1 file `lib/services/mock_data_service.dart`. Mỗi method mock 1 endpoint tương lai, kèm `// TODO(API):` trong code trùng khớp bảng dưới đây.

Nguyên tắc thiết kế:
- **Server tính, app hiển thị**: risk_level, danh sách gợi ý lộ trình server trả sẵn — app không tự chạy thuật toán (trừ What-if, tính client vì real-time).
- **Input tối giản**: chỉ gửi ID và danh sách ID, không gửi object đầy đủ.
- **Không API thừa**: mỗi màn hình chỉ dùng endpoint được liệt kê.

## Endpoints

| # | Method mock | Endpoint tương lai | Input | Output |
|---|---|---|---|---|
| 1 | `login()` | `POST /auth/login` | `{username, password}` | `{role: 'STUDENT'\|'ADVISOR', userId}` |
| 2 | `getStudentSummary()` | `GET /students/{id}/summary` | studentId | `StudentModel` (đã tính sẵn risk_level, is_registration_locked server-side) + `alerts[]` (lý do cảnh báo: môn nợ chặn tiên quyết, nợ TC quá ngưỡng...) |
| 3 | `getCurrentCourses()` | `GET /students/{id}/current-courses` | studentId | `[{course_id, course_name, credits}]` — môn kỳ hiện tại, cho What-if |
| 4 | `getRecommendedCourses()` | `GET /students/{id}/roadmap` | studentId | `[{course_id, course_name, credits, priority_level, reason}]` — server chạy RoadmapEngine |
| 5 | `getPrerequisiteTree()` | `GET /students/{id}/prerequisite-tree` | studentId | Cây môn + trạng thái từng node (passed/failed/locked) |
| 6 | `getTranscriptHistory()` | `GET /students/{id}/transcript` | studentId | Bảng điểm đầy đủ + cpa_history[] |
| 7 | `submitRoadmap()` | `POST /roadmap/{studentId}/submit` | `{course_ids[]}` (danh sách môn SV đã tick) | `{submission_id, status: 'submitted'}` |
| 8 | `getMySubmission()` | `GET /students/{id}/roadmap/submission` | studentId | Submission hiện tại + status + reject_note |
| 9 | `getPendingSubmissions()` | `GET /advisor/{id}/submissions?status=submitted` | advisorId | `[{submission_id, student, courses[], submitted_at}]` |
| 10 | `approveSubmission()` | `POST /roadmap/submissions/{id}/approve` | submissionId | `{status: 'approved'}` — server mở is_registration_locked |
| 11 | `rejectSubmission()` | `POST /roadmap/submissions/{id}/reject` | `{note}` | `{status: 'rejected', note}` |
| 12 | `getStudentsByClass()` | `GET /classes/{id}/students` | classId (`'ALL'` = tất cả lớp phụ trách) | `[StudentModel]` — đã tính risk_level + `advisedStatus: 'NONE'\|'ADVISED'\|'APPROVED'` |
| 13 | `getStudentDetail()` | `GET /students/{id}/detail` | studentId | Hồ sơ + cpa_history[5] + warning_count + submission |
| 14 | `getRiskFactors()` | `GET /students/{id}/risk-factors` | studentId | `{factors: [{key, label, score_0_100, isTrigger}]}` — 5 trục Radar: CPA, TC nợ, Cảnh báo liên tiếp, Tiến độ tích lũy, Chuyên cần LMS (`lmsAttendanceRate`, display-only). `isTrigger` = trục là nguyên nhân xếp mức |
| 15 | `createAppointment()` | `POST /appointments` | `{student_id, advisor_id, date, slot, note}` | `{appointment_id, status: 'confirmed'}` — confirmed ngay, không bước duyệt |
| 16 | `getPendingAppointments()` | `GET /advisor/{id}/appointments?status=confirmed` | advisorId | `[{appointment_id, student, date, slot, note}]` |
| 17 | `sendBulkNotification()` | `POST /notifications/send` | `{audience: 'RED'\|'NO_ROADMAP', channels: ['PUSH'\|'EMAIL'\|'SMS'], template_id, content}` | `{batch_id, recipient_count, log[]}` — server ghi inbox từng SV (endpoint 18) |
| 18 | `getNotifications()` | `GET /users/{id}/notifications` | userId | `[{id, title, body, created_at, is_read}]` |
| 19 | `markNotificationRead()` | `PUT /notifications/{id}/read` | notificationId | `204` |
| 20 | `getRoadmapAggregate()` | `GET /advisor/{id}/roadmap-aggregate?term_id=...` | advisorId | `RoadmapAggregate`: `{report_id, advisor_id, class_ids[], term_id, term_name, generated_at, total_students, roadmap_status{submitted,approved,rejected,notSubmitted}, risk_distribution{red,yellow,green}, total_credit_demand, course_demand[{course_id, course_name, credits, total_demand, by_priority{1,2,3}, by_risk{red,yellow,green}, by_class{className:n}}]}` — server tổng hợp từ lộ trình SV đã duyệt/chờ duyệt, `course_demand` sắp giảm dần theo `total_demand` |
| 21 | `submitRoadmapAggregate()` | `POST /advisor/{id}/roadmap-aggregate/submit` | `{report_id, term_id, class_ids[]}` (server tự dựng lại aggregate, KHÔNG tin số client) | `{report_id, sent_at}` — backend ghi nhận, **admin web** đọc để lên kế hoạch mở lớp/giảng viên |

## Ghi chú
- Endpoint 2 vs 13: 2 cho S1 (nhẹ, kèm `alerts[]` cho Alert Card), 13 cho A3 (đầy đủ). Không gộp — S1 không cần cpa_history.
- Endpoint 14 (risk-factors) riêng biệt vì Radar Chart A3 cần điểm chuẩn hóa 0–100 từng trục + đánh dấu nguyên nhân — không nhét vào 13 để 13 giữ nhẹ.
- `advisedStatus` (endpoint 12): tự cập nhật — approve → `APPROVED`; A4 nhắm SV đó hoặc SV đặt lịch hẹn → `ADVISED`. Không thao tác thủ công.
- What-if KHÔNG có endpoint — tính client-side bằng công thức `docs/business-rules.md` mục 3.
- Endpoint 10: approve là nơi server-side mở khóa đăng ký — app chỉ đọc lại `is_registration_locked` từ endpoint 2.
- **Endpoint 20/21 (A5 — báo cáo tổng hợp):** Nhà trường (admin) là **web-only, ngoài scope app mobile**. Mobile chỉ lo phần CVHT xem trước (20) + bấm gửi (21); admin web tự đọc dữ liệu. Báo cáo **aggregate-only** — KHÔNG gửi danh sách SV/MSSV/điểm/CPA từng người (chỉ số lượng), tránh lộ PII không cần thiết.
- Demo: toàn bộ method trả `Future` với delay giả lập 200–500ms, dữ liệu từ mock in-memory.
