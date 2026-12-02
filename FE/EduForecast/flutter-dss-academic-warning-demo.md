# TÀI LIỆU ĐẶC TẢ NGHIỆP VỤ, LUỒNG HOẠT ĐỘNG VÀ THIẾT KẾ ỨNG DỤNG FLUTTER DEMO: HỆ THỐNG DSS DỰ BÁO NGUY CƠ HỌC TẬP VÀ TƯ VẤN LỘ TRÌNH (ĐẠI HỌC ABC)

Tài liệu này đóng vai trò là bản đặc tả kỹ thuật và nghiệp vụ hoàn chỉnh (System Requirements & Architecture Specification) phục vụ việc triển khai ứng dụng di động thử nghiệm (Mobile App Demo) bằng Flutter. Ứng dụng là phân hệ di động của **Hệ hỗ trợ quyết định (DSS) dự báo nguy cơ học tập và tư vấn lộ trình cho sinh viên Đại học ABC**, hỗ trợ trực tiếp hai đối tượng người dùng cốt lõi: **Sinh viên** và **Cố vấn học tập (CVHT)**.

---

## 1. MỤC ĐÍCH VÀ PHẠM VI ỨNG DỤNG FLUTTER DEMO

### 1.1. Bối cảnh và Mục tiêu phát triển
Trong mô hình quản lý đào tạo theo hệ thống tín chỉ tại Đại học ABC, các phần mềm hiện tại (TPS) chỉ lưu trữ bảng điểm lịch sử và rà soát cảnh báo học tập theo chu kỳ cuối học kỳ. Việc thiếu một phân hệ di động trực quan khiến sinh viên không nhận diện được nguy cơ tụt GPA ngay trong kỳ học, đồng thời Cố vấn học tập (CVHT) gặp nhiều khó khăn khi theo dõi danh sách lớp 100–200 sinh viên bằng các file Excel thủ công.

Mục tiêu của ứng dụng Flutter Demo nhằm:
* Trực quan hóa chỉ số rủi ro học tập (*Risk Score*) bằng đồng hồ đo (*Gauge Chart*) và mã màu giao diện (*Red - Yellow - Green*) ngay trên thiết bị di động.
* Cung cấp công cụ mô phỏng điểm số giả định (*What-if Grade Simulator*) giúp sinh viên chủ động tính toán các kịch bản cải thiện GPA.
* Tự động hóa đề xuất Lộ trình học tập (*Roadmap Advisory*) dựa trên thuật toán kiểm tra cây môn học tiên quyết.
* Cung cấp Bảng điều khiển (*Dashboard*) thông minh cho CVHT để lọc nhanh nhóm sinh viên cần can thiệp khẩn cấp và phê duyệt kế hoạch học tập trực tuyến.

### 1.2. Kiến trúc Tổng quan Ứng dụng Flutter Demo
Ứng dụng di động Flutter được thiết kế theo kiến trúc **Clean Architecture** kết hợp với mô hình quản lý trạng thái **Provider / Riverpod** nhằm đảm bảo tính phân lớp rõ ràng, dễ nâng cấp và hỗ trợ cơ chế nạp dữ liệu mẫu (*Mock Data Service*) linh hoạt khi trình chiếu demo.

```
┌────────────────────────────────────────────────────────────────────────┐
│                        FLUTTER PRESENTATION LAYER                      │
│   ┌──────────────────────────────┐   ┌─────────────────────────────┐   │
│   │   Student Views & Widgets    │   │   Advisor Views & Widgets   │   │
│   └──────────────┬───────────────┘   └──────────────┬──────────────┘   │
└──────────────────┼──────────────────────────────────┼──────────────────┘
                   │                                  │
┌──────────────────▼──────────────────────────────────▼──────────────────┐
│                        STATE MANAGEMENT LAYER                          │
│        (StudentProvider / AdvisorProvider / AuthProvider)              │
└──────────────────┬──────────────────────────────────┬──────────────────┘
                   │                                  │
┌──────────────────▼──────────────────────────────────▼──────────────────┐
│                          BUSINESS LOGIC LAYER                          │
│   ┌──────────────────────────────┐   ┌─────────────────────────────┐   │
│   │     Risk Engine Calculator   │   │  Roadmap Algorithm Engine   │   │
│   └──────────────┬───────────────┘   └──────────────┬──────────────┘   │
└──────────────────┼──────────────────────────────────┼──────────────────┘
                   │                                  │
┌──────────────────▼──────────────────────────────────▼──────────────────┐
│                           DATA & SERVICE LAYER                         │
│   ┌──────────────────────────────┐   ┌─────────────────────────────┐   │
│   │   Local Mock Data Service    │   │     REST API Client (Dio)   │   │
│   └──────────────────────────────┘   └─────────────────────────────┘   │
└────────────────────────────────────────────────────────────────────────┘
```

---

## 2. ĐẶC TẢ NGHIỆP VỤ VÀ TẬP LUẬT QUYẾT ĐỊNH (BUSINESS RULES & DECISION ENGINE)

### 2.1. Tập luật phân loại Nguy cơ Học tập (Risk Scoring Rules)
Hệ thống DSS di động tích hợp Bộ quy tắc tính toán điểm nguy cơ học tập (*Rule-based Risk Engine*) dựa trên 3 chỉ số chính: CPA tích lũy ($CPA$), GPA học kỳ gần nhất ($GPA$), và tổng số tín chỉ đang nợ ($TC_{\text{nợ}}$).

| Mức độ Nguy cơ | Mã màu | Điều kiện Kích hoạt Tập luật (Rule Conditions) | Tác động Nghiệp vụ trên App |
| :--- | :---: | :--- | :--- |
| **Mức Đỏ (Nguy cơ Cao)** | `0xFFE53935` | $CPA < 1.50/4.0$ **HOẶC** $TC_{\text{nợ}} > 15$ tín chỉ **HOẶC** Bị cảnh báo học tập 2 kỳ liên tiếp. | Tự động phát thông báo khẩn cấp. **Tạm khóa tính năng tự đăng ký môn học**, bắt buộc sinh viên gửi yêu cầu xác nhận lộ trình tới CVHT. |
| **Mức Vàng (Cần lưu ý)** | `0xFFFB8C00` | $1.50 \le CPA < 2.00$ **HOẶC** Trượt ít nhất 1 môn học tiên quyết cốt lõi ngành ($GPA_{\text{học_kỳ}} < 1.0$). | Hiển thị cảnh báo màu cam. Đề xuất ưu tiên học lại môn nợ và hạn chế đăng ký quá 15 tín chỉ/kỳ. |
| **Mức Xanh (An toàn)** | `0xFF43A047` | $CPA \ge 2.00$ và tiến độ tích lũy tín chỉ đạt chuẩn theo khung đào tạo. | Hiển thị widget xanh lá. Cho phép tự do lập kế hoạch đăng ký môn học và học vượt. |

### 2.2. Thuật toán Tư vấn Lộ trình Học tập (Roadmap Recommendation Algorithm)
Thuật toán gợi ý lộ trình tự động quét CSDL cây môn học tiên quyết (*Prerequisite Dependency Tree*) để tạo ra danh sách môn học khuyến nghị cho học kỳ tiếp theo theo 3 cấp độ ưu tiên:

$$\text{Danh sách môn gợi ý} = \text{Priority}_1 \cup \text{Priority}_2 \cup \text{Priority}_3$$

*   **Priority 1 (Học lại môn nợ / Tiên quyết bị nghẽn)**: Các môn trượt (điểm F) là điều kiện tiên quyết của các môn học kỳ sau.
*   **Priority 2 (Môn bắt buộc theo khung học kỳ)**: Các môn đúng tiến độ khung đào tạo của ngành mà sinh viên đã đủ điều kiện tiên quyết.
*   **Priority 3 (Môn tự chọn / Học cải thiện)**: Các môn tự chọn ngành hoặc môn điểm D/D+ cần học cải thiện để nâng CPA.

### 2.3. Cơ chế Mô phỏng Điểm số Giả định (What-if Analysis Simulator)
Công cụ *What-if Simulator* cho phép sinh viên chọn các môn học trong kỳ hiện tại, điều chỉnh thanh trượt (*Slider*) điểm dự kiến ($0.0 - 4.0$) để tính toán lại chỉ số CPA dự kiến:

$$CPA_{\text{dự kiến}} = \frac{(CPA_{\text{hiện tại}} \times TC_{\text{tích lũy}}) + \sum (GPA_{\text{môn } i} \times TC_{\text{môn } i})}{TC_{\text{tích lũy}} + \sum TC_{\text{môn } i}}$$

Hệ thống lập tức đánh giá lại mức nguy cơ (*Red/Yellow/Green*) tương ứng với $CPA_{\text{dự kiến}}$ để sinh viên nhận biết ngưỡng điểm cần đạt nhằm thoát khỏi danh sách cảnh báo.

---

## 3. LUỒNG NGHIỆP VỤ CHI TIẾT (USER FLOWS & SEQUENCE DIAGRAMS)

### 3.1. Luồng Xác thực & Chuyển đổi Vai trò (Role-based Authentication Flow)
Khi mở ứng dụng, màn hình Đăng nhập cho phép lựa chọn vai trò hoặc tự động nhận diện theo tài khoản SSO của trường:
1. Người dùng nhập Mã SV / Mã Giảng viên và Mật khẩu.
2. Hệ thống kiểm tra vai trò (`Role: Student` hoặc `Role: Advisor`).
3. Nếu là **Sinh viên**: Khởi chạy `StudentHomeScreen` và nạp dữ liệu bảng điểm cá nhân, chỉ số Risk Score.
4. Nếu là **Cố vấn học tập**: Khởi chạy `AdvisorDashboardScreen` và nạp danh sách sinh viên lớp phụ trách cùng biểu đồ phân bổ nguy cơ.

### 3.2. Luồng Nghiệp vụ Sinh viên (Student Experience Flow)

```
[Mở App Sinh viên] ──► [Xem Dashboard Risk Score (Đỏ/Vàng/Xanh)]
                             │
                             ├─► [Sử dụng "What-if Simulator" thử nghiệm điểm số]
                             │
                             ├─► [Xem Lộ trình đề xuất] ──► [Bấm "Gửi CVHT Duyệt"]
                             │
                             └─► [Nhận Cảnh báo Đỏ] ──► [Đặt Lịch hẹn Can thiệp với CVHT]
```

### 3.3. Luồng Nghiệp vụ Cố vấn học tập (Academic Advisor Flow)

```
[Mở App CVHT] ──► [Xem Biểu đồ Phân bổ Rủi ro Lớp]
                       │
                       ├─► [Bấm Lọc danh sách Mức Đỏ] ──► [Chọn SV] ──► [Xem Chi tiết Hồ sơ]
                       │                                                    │
                       │                                                    ├─► [Phê duyệt Lộ trình]
                       │                                                    │
                       │                                                    └─► [Tạo Lịch hẹn Can thiệp]
                       │
                       └─► [Gửi Cảnh báo / SMS Hàng loạt cho nhóm Mức Đỏ]
```

---

## 4. THIẾT KẾ MÀN HÌNH VÀ GIAO DIỆN NGUYÊN MẪU (UI/UX SCREEN BREAKDOWN)

Ứng dụng di động bao gồm 8 màn hình chính được chia đều cho 2 vai trò người dùng:

### 4.1. Phân hệ Cổng Sinh viên (Student App Screens)

#### Màn hình S1: Home Dashboard & Risk Gauge Chart
*   **Mục đích**: Hiển thị tổng quan kết quả học tập và chỉ số rủi ro hiện tại.
*   **Các thành phần UI chính**:
    *   *Header*: Tên sinh viên, Mã SV, Lớp sinh hoạt, Avatar và Chuông thông báo.
    *   *Widget Risk Score*: Đồng hồ đo bán cầu (*Semi-circle Radial Gauge*) hiển thị CPA ($1.42/4.0$) với màu nền Đỏ cảnh báo nổi bật.
    *   *Card Chỉ số*: 3 ô thẻ hiển thị CPA Tích lũy, GPA Kỳ gần nhất, Số Tín chỉ nợ ($18 \text{ TC}$).
    *   *Banner Cảnh báo Khẩn*: Hộp tin nhắn màu đỏ thông báo: *"Bạn đang ở Mức Nguy cơ Cao. Tính năng tự đăng ký môn trực tuyến tạm khóa cho đến khi CVHT phê duyệt lộ trình."*
    *   *Quick Actions*: 3 nút bấm nhanh: *Chạy Mô phỏng What-if*, *Xem Lộ trình đề xuất*, *Liên hệ CVHT*.

#### Màn hình S2: What-if Grade Simulator
*   **Mục đích**: Cung cấp công cụ tương tác kéo-thả để sinh viên tự giả định điểm số.
*   **Các thành phần UI chính**:
    *   *Header*: Tóm tắt $CPA_{\text{hiện tại}} = 1.42$.
    *   *Danh sách Môn học kỳ này*: Các thẻ môn học (`Toán cao cấp 2`, `Lập trình hướng đối tượng`, `Cơ sở dữ liệu`).
    *   *Slider tương tác*: Thanh trượt chọn điểm dự kiến cho từng môn (từ $0.0$ đến $4.0$ tương ứng $F \rightarrow A$).
    *   *Widget Kết quả Mô phỏng Real-time*: Biểu đồ Gauge động tự chuyển từ **Đỏ** ($CPA = 1.42$) sang **Vàng** ($CPA = 1.85$) hoặc **Xanh** ($CPA = 2.15$) ngay khi người dùng thay đổi giá trị thanh trượt.

#### Màn hình S3: Tree-based Roadmap Advisory Screen
*   **Mục đích**: Hiển thị danh sách môn học được gợi ý theo thuật toán ưu tiên.
*   **Các thành phần UI chính**:
    *   *Tab Bar*: `Kỳ kế tiếp (Gợi ý)`, `Cây môn học Tiên quyết`, `Lịch sử Đã học`.
    *   *Danh sách Môn gợi ý*: Nhóm theo 3 thẻ màu:
        *   *Thẻ Đỏ (Ưu tiên 1)*: Môn nợ phải học lại (`Lập trình C` - 3 TC).
        *   *Thẻ Vàng (Ưu tiên 2)*: Môn tiên quyết bắt buộc (`Cấu trúc dữ liệu` - 3 TC).
        *   *Thẻ Xanh (Ưu tiên 3)*: Môn đúng tiến độ (`Mạng máy tính` - 3 TC).
    *   *Nút chức năng Bottom Bar*: Nút *"Gửi Lộ trình này cho CVHT Phê duyệt"* (Elevated Button màu xanh lá đậm).

#### Màn hình S4: Advisor Contact & Appointment Scheduler
*   **Mục đích**: Hỗ trợ sinh viên mức nguy cơ cao đặt lịch tư vấn trực tiếp với CVHT.
*   **Các thành phần UI chính**:
    *   *Card Thông tin CVHT*: Ảnh đại diện, Họ tên giảng viên, Email, Số điện thoại.
    *   *Calendar Picker*: Lịch chọn ngày hẹn tư vấn.
    *   *Time Slot Grid*: Chọn ca tư vấn khả dụng (`08:30 - 09:15`, `14:00 - 14:45`).
    *   *TextField Ghi chú*: Nhập thắc mắc/nguyện vọng gửi tới CVHT.

---

### 4.2. Phân hệ Cổng Cố vấn học tập (Academic Advisor App Screens)

#### Màn hình A1: Class Risk Summary Dashboard
*   **Mục đích**: Cung cấp bức tranh tổng thể về rủi ro học tập của toàn bộ lớp sinh hoạt phụ trách.
*   **Các thành phần UI chính**:
    *   *Header Switcher*: Dropdown chọn Lớp phụ trách (`CNTT K62 - 120 SV`).
    *   *Biểu đồ Tròn (Pie Chart / Donut Chart)*: Thể hiện tỷ lệ sinh viên theo 3 màu: **Mức Đỏ (12 SV - 10%)**, **Mức Vàng (28 SV - 23%)**, **Mức Xanh (80 SV - 67%)**.
    *   *Metric Cards*: Số sinh viên mới bị rơi vào Mức Đỏ trong kỳ, Số lộ trình đang chờ phê duyệt ($8 \text{ yêu cầu}$).
    *   *Nút thao tác nhanh*: *"Gửi thông báo nhắc nhở toàn bộ nhóm Mức Đỏ"*.

#### Màn hình A2: Student Risk Management & Filter Screen
*   **Mục đích**: Quản lý chi tiết danh sách sinh viên, hỗ trợ lọc và tìm kiếm thông minh.
*   **Các thành phần UI chính**:
    *   *Search Bar & Filter Chips*: Thanh tìm kiếm theo tên/MSSV và các nút lọc nhanh: `Tất cả`, `Mức Đỏ (12)`, `Mức Vàng (28)`, `Nợ > 15 TC`.
    *   *Danh sách Sinh viên (ListView)*: Mỗi item hiển thị:
        *   Avatar, Họ tên, Mã SV.
        *   Badge màu nguy cơ (`Đỏ / Vàng / Xanh`).
        *   Chỉ số $CPA$, $TC_{\text{nợ}}$.
        *   Nút bấm nhanh: Gọi điện, Gửi Email, Xem Bảng điểm.

#### Màn hình A3: Student Detail & Roadmap Approval Screen
*   **Mục đích**: Đánh giá chi tiết hồ sơ học tập của 1 sinh viên bị cảnh báo và duyệt lộ trình.
*   **Các thành phần UI chính**:
    *   *Header Hồ sơ*: Thông tin cá nhân, Lịch sử cảnh báo học tập ($2 \text{ kỳ}$).
    *   *Biểu đồ Tiến trình CPA*: Biểu đồ đường (*Line Chart*) thể hiện biến động CPA qua 5 học kỳ.
    *   *Bảng so sánh Lộ trình*: So sánh danh sách môn sinh viên tự chọn vs. Danh sách môn DSS khuyến nghị.
    *   *Action Sheet Footer*: 2 nút bấm chính: *"Từ chối & Yêu cầu sửa"* (Màu đỏ outline) và *"Phê duyệt Lộ trình"* (Màu xanh lá fill).

#### Màn hình A4: Intervention & Push Notification Center
*   **Mục đích**: Soạn thảo và phát thông báo can thiệp hàng loạt tới nhóm sinh viên nguy cơ cao.
*   **Các thành phần UI chính**:
    *   *Target Audience Selector*: Lựa chọn đối tượng nhận (`Gửi nhóm Mức Đỏ`, `Gửi sinh viên chưa đăng ký môn`).
    *   *Channel Options*: Checkbox chọn kênh gửi (`In-App Push Notification`, `Email Trường`, `Tin nhắn SMS`).
    *   *Template Selector*: Chọn mẫu thông báo chuẩn (*"Thông báo mời họp Cố vấn học tập khẩn cấp"*, *"Cảnh báo nguy cơ thôi học"*).
    *   *TextField Content*: Chỉnh sửa nội dung thông báo.

---

## 5. MÔ HÌNH DỮ LIỆU DART VÀ DỮ LIỆU MẪU (MOCK DATA & DATA MODELS)

Để phục việc xây dựng bản Flutter Demo nhanh chóng và độc lập với Backend, dưới đây là các cấu trúc Model Class bằng ngôn ngữ Dart và file Dữ liệu mẫu JSON chuẩn hóa.

### 5.1. Mô hình Cấu trúc Dart Classes (`lib/models/`)

```dart
// Student Model Class
class StudentModel {
  final String studentId;
  final String fullName;
  final String className;
  final String major;
  final double cpa;
  final double gpaLastSemester;
  final int debtCredits;
  final String riskLevel; // 'RED', 'YELLOW', 'GREEN'
  final bool isRegistrationLocked;

  StudentModel({
    required this.studentId,
    required this.fullName,
    required this.className,
    required this.major,
    required this.cpa,
    required this.gpaLastSemester,
    required this.debtCredits,
    required this.riskLevel,
    required this.isRegistrationLocked,
  });

  factory StudentModel.fromJson(Map<String, dynamic> json) {
    return StudentModel(
      studentId: json['student_id'],
      fullName: json['full_name'],
      className: json['class_name'],
      major: json['major'],
      cpa: (json['cpa'] as num).toDouble(),
      gpaLastSemester: (json['gpa_last_semester'] as num).toDouble(),
      debtCredits: json['debt_credits'],
      riskLevel: json['risk_level'],
      isRegistrationLocked: json['is_registration_locked'],
    );
  }
}

// Course Model Class
class CourseModel {
  final String courseId;
  final String courseName;
  final int credits;
  final int priorityLevel; // 1: Retake, 2: Prerequisite, 3: Normal
  final String reason;

  CourseModel({
    required this.courseId,
    required this.courseName,
    required this.credits,
    required this.priorityLevel,
    required this.reason,
  });

  factory CourseModel.fromJson(Map<String, dynamic> json) {
    return CourseModel(
      courseId: json['course_id'],
      courseName: json['course_name'],
      credits: json['credits'],
      priorityLevel: json['priority_level'],
      reason: json['reason'],
    );
  }
}
```

### 5.2. File Dữ liệu mẫu Local Test (`assets/mock_data.json`)

```json
{
  "students": [
    {
      "student_id": "SV621001",
      "full_name": "Nguyen Van A",
      "class_name": "CNTT K62A",
      "major": "Cong nghe Thong tin",
      "cpa": 1.42,
      "gpa_last_semester": 1.10,
      "debt_credits": 18,
      "risk_level": "RED",
      "is_registration_locked": true
    },
    {
      "student_id": "SV621002",
      "full_name": "Tran Thi B",
      "class_name": "CNTT K62A",
      "major": "Cong nghe Thong tin",
      "cpa": 1.85,
      "gpa_last_semester": 1.70,
      "debt_credits": 6,
      "risk_level": "YELLOW",
      "is_registration_locked": false
    },
    {
      "student_id": "SV621003",
      "full_name": "Le Hoang C",
      "class_name": "CNTT K62B",
      "major": "Cong nghe Thong tin",
      "cpa": 2.85,
      "gpa_last_semester": 3.10,
      "debt_credits": 0,
      "risk_level": "GREEN",
      "is_registration_locked": false
    }
  ],
  "recommended_courses": [
    {
      "course_id": "INT1001",
      "course_name": "Lap trinh C (Hoc lai)",
      "credits": 3,
      "priority_level": 1,
      "reason": "Mon no bat buoc phai hoc lai de mo khoa Mon Tien quyet"
    },
    {
      "course_id": "INT2003",
      "course_name": "Cau truc Du lieu va Giai thuat",
      "credits": 3,
      "priority_level": 2,
      "reason": "Mon Tien quyet cot loi cua Nganh"
    },
    {
      "course_id": "INT2005",
      "course_name": "Mang May tinh",
      "credits": 3,
      "priority_level": 3,
      "reason": "Mon theo dung tien do Khung dao tao"
    }
  ]
}
```

---

## 6. HƯỚNG DẪN TRIỂN KHAI VÀ XÂY DỰNG ỨNG DỤNG FLUTTER DEMO

Dưới đây là các bước chi tiết để nhóm phát triển bắt tay vào triển khai dự án Flutter Demo thực tế:

### 6.1. Khởi tạo Dự án & Cấu trúc Thư mục Clean Architecture
Chạy lệnh khởi tạo ứng dụng Flutter trên Terminal:

```bash
flutter create --org com.dss.abc_university --template=app dss_academic_warning_demo
cd dss_academic_warning_demo
```

Tổ chức cấu trúc cây thư mục mã nguồn theo chuẩn mô hình Clean Architecture:

```
lib/
├── main.dart
├── core/
│   ├── constants/        # Colors, TextStyles, RiskLevels
│   ├── utils/            # RiskCalculator, GPAUtils
│   └── widgets/          # CustomGaugeWidget, CustomButton
├── models/               # StudentModel, CourseModel, AlertModel
├── providers/            # StudentProvider, AdvisorProvider, AuthProvider
└── views/
    ├── auth/             # LoginScreen, RoleSelectionScreen
    ├── student/          # StudentHomeScreen, WhatIfSimulatorScreen, RoadmapScreen
    └── advisor/          # AdvisorDashboardScreen, StudentListScreen, ApprovalScreen
```

### 6.2. Danh sách Packages UI & Utility Khuyên dùng
Khai báo các thư viện hỗ trợ trong file `pubspec.yaml`:

```yaml
dependencies:
  flutter:
    sdk: flutter
  
  # State Management
  provider: ^6.1.1
  
  # UI & Chart Libraries
  fl_chart: ^0.66.0            # Ve Bieu do Pie Chart & Line Chart
  syncfusion_flutter_gauges: ^24.2.7 # Ve Bieu do Dong ho Gauge Risk Score
  flutter_animate: ^4.5.0      # Hieu ung chuyen dong muot ma cho UI
  google_fonts: ^6.1.0         # Font chu hoc thuat (Roboto / Inter)
  
  # Utilities
  intl: ^0.19.0
  flutter_svg: ^2.0.9
```

### 6.3. Lộ trình Triển khai Code Demo theo 4 Bước

```
┌────────────────────────────────────────────────────────────────────────┐
│                        LỘ TRÌNH 4 BƯỚC CODE DEMO                       │
├────────────────────────────────────────────────────────────────────────┤
│ Bước 1: Dựng Core Logic & Utility Class (Risk Score Engine & Models)   │
│ Bước 2: Dựng Mock Data Service & State Management (Providers)          │
│ Bước 3: Dựng UI Màn hình Sinh viên (Dashboard, Simulator, Roadmap)     │
│ Bước 4: Dựng UI Màn hình Cố vấn học tập (Dashboard Class, Approval)    │
└────────────────────────────────────────────────────────────────────────┘
```

1.  **Bước 1 - Dựng Core Logic & Utility Class**: Viết class `RiskEngineCalculator` có hàm `calculateRiskLevel(double cpa, int debtCredits)` trả về chuỗi `'RED'`, `'YELLOW'`, hoặc `'GREEN'` cùng mã màu tương ứng (`0xFFE53935`, `0xFFFB8C00`, `0xFF43A047`).
2.  **Bước 2 - Dựng Mock Data Service & State Management**: Khởi tạo `StudentProvider` nạp file `mock_data.json` từ thư mục `assets/` để giả lập các thao tác đọc dữ liệu, bấm chuyển nút, kéo thanh trượt Simulator và bấm Phê duyệt lộ trình.
3.  **Bước 3 - Dựng UI Màn hình Sinh viên**: Tập trung hoàn thiện Màn hình Dashboard với biểu đồ Gauge (`SfRadialGauge`) và Màn hình *What-if Simulator* có thanh trượt `Slider` cập nhật trạng thái màu sắc theo thời gian thực.
4.  **Bước 4 - Dựng UI Màn hình Cố vấn học tập**: Hoàn thiện Màn hình Dashboard Cố vấn với biểu đồ Pie Chart phân bổ nguy cơ của lớp (`PieChart` từ gói `fl_chart`) và Màn hình danh sách lọc sinh viên Mức Đỏ.

---

Bản đặc tả kỹ thuật này cung cấp đầy đủ nền tảng nghiệp vụ, luồng xử lý và hướng dẫn lập trình giúp nhóm phát triển tự tin hoàn thiện phần mềm di động Flutter Demo chất lượng cao, phục vụ ấn tượng cho buổi báo cáo đồ án và thuyết trình môn học Quản trị Hệ thống Thông tin.
