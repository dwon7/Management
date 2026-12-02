# Nghiệp vụ DSS Dự báo Nguy cơ Học tập — Business Rules

Nguồn: `flutter-dss-academic-warning-demo.md` mục 2. File này là nguồn sự thật duy nhất cho logic tính toán. Code engine phải khớp file này.

## 1. Phân loại Nguy cơ Học tập (RiskEngine)

Input: `cpa` (double 0-4), `debtCredits` (int), `warningCount` (int, số kỳ liên tiếp rơi vào Đỏ/Vàng, tính từ `cpaHistory`), `failedPrerequisite` (bool, trượt F ít nhất 1 môn tiên quyết cốt lõi), `onTrack` (bool, tiến độ TC đạt chuẩn).

| Mức | Mã màu | Điều kiện (OR) | Tác động app |
|---|---|---|---|
| RED | `0xFFE53935` | `cpa < 1.50` HOẶC `debtCredits > 15` HOẶC `warningCount >= 2` | Thông báo khẩn. Khóa tự đăng ký môn. Bắt buộc gửi lộ trình cho CVHT duyệt. Giới hạn gợi ý ≤ 15 TC/kỳ. |
| YELLOW | `0xFFFB8C00` | `1.50 <= cpa < 2.00` HOẶC `failedPrerequisite == true` HOẶC (`cpa >= 2.00` VÀ `onTrack == false`) | Cảnh báo cam. Đề xuất học lại môn nợ, giới hạn gợi ý 16–18 TC/kỳ. |
| GREEN | `0xFF43A047` | `cpa >= 2.00` VÀ `onTrack == true` | Tự do lập kế hoạch, được học vượt. Gợi ý theo tiến độ chuẩn 18–22 TC/kỳ. |

Thứ tự đánh giá: RED → YELLOW → GREEN (RED thắng nếu nhiều điều kiện cùng khớp).

Định nghĩa "cảnh báo học tập 2 kỳ liên tiếp": rơi vào Đỏ hoặc Vàng trong 2 học kỳ liên tiếp, tính trực tiếp từ `cpaHistory` — không cần field quy chế riêng.

Điều kiện "tiến độ TC đạt chuẩn" (`onTrack`): K62 kỳ 5 ≥ 60 TC tích lũy (trung bình 15 TC/kỳ × 4 kỳ). `// TODO(API)`: lấy ngưỡng từ backend.

Edge cases bắt buộc test:
- `cpa = 1.50` → YELLOW (không phải RED)
- `cpa = 2.00` → GREEN (nếu tiến độ đạt)
- `debtCredits = 15` → không phải RED (điều kiện là `> 15`)
- `debtCredits = 16` → RED

## 2. Thuật toán Lộ trình (RoadmapEngine)

Input: bảng điểm sinh viên + cây tiên quyết ngành. Output: danh sách môn gợi ý 3 priority.

- **Priority 1 — Học lại môn nợ**: môn điểm F là tiên quyết của môn kỳ sau. Lý do hiển thị: "Môn nợ bắt buộc học lại để mở khóa môn tiên quyết".
- **Priority 2 — Môn bắt buộc đúng khung**: môn đúng tiến độ khung đào tạo, đã đủ điều kiện tiên quyết.
- **Priority 3 — Môn tự chọn / cải thiện**: môn tự chọn ngành hoặc môn điểm D/D+ cần cải thiện CPA.

Quy tắc quét:
1. Lấy danh sách môn F từ bảng điểm → nếu tiên quyết của chính môn đó còn nợ → loại (chưa thể học lại ngay, hiển thị locked ở cây tiên quyết). F còn lại: chặn môn chưa học → Priority 1; không chặn ai → Priority 3 (học lại giảm nợ).
2. Với mỗi môn chưa học trong khung: nếu mọi `prerequisites` đều đã qua → Priority 2. Môn có tiên quyết chưa qua → loại khỏi gợi ý, hiển thị locked.
3. Môn đã qua (không F) không gợi ý lại.

**Khống chế giới hạn TC theo phân mức rủi ro** (enforce trong engine, lấp theo thứ tự priority cho đến chạm ngưỡng):
- RED: ≤ 15 TC/kỳ — 100% tập trung môn nợ + môn tiên quyết.
- YELLOW: ≤ 16–18 TC/kỳ.
- GREEN: 18–22 TC/kỳ (tiến độ chuẩn).

## 3. Mô phỏng What-if (WhatIfEngine)

Tính client-side (real-time slider, không gọi API).

**Quy tắc môn học lại — THAY THẾ điểm F** (đúng quy chế tín chỉ, ghi đè công thức cộng dồn trong đặc tả gốc):

```
Tử số   = CPA_hiện_tại × TC_tích_lũy
         − Σ(điểm_F_cũ × TC_môn_học_lại)          // bỏ đóng góp điểm cũ
         + Σ(điểm_giả_định × TC_môn_học_lại)       // thay bằng điểm mới
         + Σ(điểm_giả_định × TC_môn_mới)
Mẫu số  = TC_tích_lũy + Σ TC_môn_mới               // môn học lại KHÔNG cộng thêm TC (đã tính trong TC_tích_lũy)
```

Input: CPA hiện tại, TC tích lũy, danh sách môn kỳ hiện tại (mã, TC, `isRetake`, điểm cũ nếu học lại) + điểm giả định 0.0–4.0 mỗi môn.
Output: CPA dự kiến + mức nguy cơ re-eval (dùng RiskEngine, **chỉ xét điều kiện CPA**).

UI bắt buộc hiển thị nhãn phụ: *"Kết quả mô phỏng tính toán dựa trên CPA giả định dự kiến"* — vì TC nợ không thay đổi trong mô phỏng.

Ví dụ chuẩn (spec): CPA 1.42, 3 môn 3 TC mỗi môn, điểm A cả ba → CPA dự kiến ≈ 2.15 → GREEN.

## 3.1. Bộ số mock chuẩn SV621001 (bắt buộc khớp — nguồn cho generator + test)

Để demo ra đúng mạch "1.42 Đỏ → 2.15 Xanh", bộ số thiết kế như sau:

- **Bảng điểm kỳ 1–4**: 38 TC đã học = 20 TC qua (7 môn) + 18 TC nợ (6 môn F).
- **Điểm tích lũy**: 54 điểm → CPA = 54/38 = 1.4211 → hiển thị **1.42**.
- **Môn qua (7)**: Triết học Mác-Lênin (2TC, B), Tiếng Anh 1 (3TC, B), Nhập môn CNTT (3TC, C), Vật lý đại cương (3TC, C), Tâm lý học (3TC, B), Toán cao cấp 1 (3TC, B), Kinh tế đại cương (3TC, B). Tổng điểm = 6+9+6+6+9+9+9 = 54 ✓.
- **Môn F (6, mỗi môn 3TC)**: Lập trình C, Toán cao cấp 2, Cấu trúc dữ liệu và giải thuật, Hệ điều hành, Mạng máy tính, Tiếng Anh 2. Tổng nợ 18 TC ✓.
- **CPA theo kỳ**: [2.14, 1.73, 1.86, 1.54, 1.42] (kỳ 5 = hiện tại). warningCount = 4 (kỳ 2–5 liên tiếp < 2.00).
- **Danh sách môn mô phỏng kỳ 5 (3 môn, 8 TC)**: Lập trình C (học lại, F cũ), Toán cao cấp 2 (học lại, F cũ), Kỹ năng mềm (mới, 2TC).
- **Kết quả all A**: (54 − 0×6 + 4×3 + 4×3 + 4×2) / (38 + 2) = 86/40 = **2.15 đúng tuyệt đối** → GREEN.
- **Roadmap gợi ý (mức Đỏ, cap 15 TC, tổng 14 TC)**: P1 = Lập trình C, Toán cao cấp 2 (6 TC — F học lại được + chặn môn chưa học); P2 = Cơ sở dữ liệu, Kỹ năng mềm (5 TC); P3 = Tiếng Anh 2 (3 TC — F không chặn ai, học lại giảm nợ). Cấu trúc dữ liệu, Hệ điều hành, Mạng máy tính bị loại vì tiên quyết của chính chúng (Lập trình C / CTTĐ) còn nợ — chưa thể học lại ngay, hiển thị locked ở cây tiên quyết.
- **Kịch bản demo**: SV tick 3/5 (Lập trình C, Toán cao cấp 2, Kỹ năng mềm — bỏ Cơ sở dữ liệu) → CVHT từ chối "thiếu Cơ sở dữ liệu" → SV tick thêm, gửi lại → duyệt, mở khóa.

## 4. Luồng khóa/mở đăng ký & lộ trình

- RED → `isRegistrationLocked = true`.
- Sinh viên **tích chọn/bỏ chọn từng môn** trong danh sách DSS gợi ý (S3) → gửi → `RoadmapSubmission(status: submitted, selectedCourseIds)`. Danh sách đã tick = "Đề xuất của SV" hiển thị ở A3.
- CVHT approve → `status: approved`, `isRegistrationLocked = false`. SV nhận notification.
- CVHT reject kèm note → `status: rejected`, SV nhận notification kèm note. Trạng thái lộ trình trên S3 chuyển **[Cần điều chỉnh]**. SV mở lại S3, xem ghi chú CVHT, tích chọn lại, bấm "Gửi lại lộ trình".

## 5. Luồng thông báo & lịch hẹn

- A4 gửi thông báo (fake send) → **ghi notification thật vào Inbox SV** (badge đỏ + danh sách). Audience: `RED` (nhóm rủi ro Đỏ) hoặc `NO_ROADMAP` (nhóm chưa gửi lộ trình).
- SV đặt lịch hẹn (S4) → **confirmed ngay**, không bước duyệt trung gian. SV + CVHT nhận notification xác nhận.

## 6. Báo cáo tổng hợp gửi Nhà trường (A5)

- **Mục đích**: CVHT gửi thống kê lộ trình của lớp phụ trách cho Nhà trường (admin **web**, ngoài scope mobile) để lên kế hoạch mở lớp + phân công giảng viên.
- **Phạm vi dữ liệu**: các SV thuộc lớp CVHT phụ trách (K62A + K62B), trong kỳ đăng ký hiện tại.
- **Nhu cầu môn học** (`course_demand`): với mỗi môn, đếm số SV dự kiến đăng ký = hợp các môn trong lộ trình của SV (đã duyệt + chờ duyệt). Phân rã:
  - `by_priority` (P1/P2/P3): P1 bắt buộc phải mở lớp, P3 có thể gộp.
  - `by_risk` (Đỏ/Vàng/Xanh): ưu tiên xếp lớp cho SV rủi ro cao.
  - `by_class`: mức tập trung theo từng lớp.
- **Công thức gợi ý cho admin**: số lớp ≈ `ceil(total_demand / sĩ số chuẩn)`; tổng giảng viên theo số lớp.
- **Nguyên tắc**: báo cáo **aggregate-only** — chỉ gửi số lượng/tổng hợp, **KHÔNG gửi** danh sách SV/MSSV/điểm/CPA từng người (tránh lộ PII). Admin web nhận và tự cộng dồn nhiều CVHT.
- Nguồn số liệu demo: sinh xác định (seeded) theo mức rủi ro cho các SV chưa có submission; SV621001 cố định INT1001/MAT1002/SOF1001. Khi có submission thật thì dùng đúng lựa chọn của SV (xem `mock_data_service.dart` `_planFor`, `//TODO(API)`).
