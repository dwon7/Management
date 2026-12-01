# Hệ thống hỗ trợ quyết định dự báo nguy cơ học tập và tư vấn lộ trình cho sinh viên Đại học Hồng Hà

> Bài tiểu luận môn **Quản trị hệ thống thông tin** - đề tài: *"Nghiên cứu Hệ thống hỗ trợ quyết định và
> đề xuất xây dựng hệ thống dự báo nguy cơ học tập và tư vấn lộ trình cho sinh viên Đại học Hồng Hà"*.
>
> Công nghệ: **ASP.NET Core 9 Web API (C#) + MySQL (EF Core/Pomelo)**, kiến trúc kế thừa từ dự án
> `LibrarySystem` (Repository + Service + Controller, JWT, AutoMapper, FluentValidation, Redis,
> Hangfire, Serilog, Swagger) nhưng **thay MongoDB bằng MySQL** để toàn bộ dữ liệu giáo vụ được chuẩn
> hoá quan hệ, phục vụ truy vấn/phân tích phức tạp mà một mô hình DSS cần.

---

## 1. Đề tài & phạm vi (đáp ứng 3 yêu cầu của đề cương môn học)

| Yêu cầu đề cương | Thể hiện trong hệ thống |
|---|---|
| Quản trị và **phân tích dữ liệu** trong hệ thống thông tin quản lý | `RiskAssessmentService` (mô hình chấm điểm nguy cơ đa nhân tố), `ReportService` (dashboard thống kê theo mức nguy cơ/ngành), `StudentService.GetDetailAsync` (hồ sơ học tập 360°) |
| **Quản trị hệ thống thông tin** | Toàn bộ CRUD cơ cấu đào tạo (Khoa/Ngành/Lớp/Môn/CTĐT/Học kỳ/Lớp học phần), quản lý người dùng & phân quyền JWT (Admin/Cố vấn/Sinh viên), audit log |
| **Đánh giá, cải tiến hệ thống thông tin** | `RiskConfigController` cho phép Admin chỉnh trọng số mô hình & ngưỡng phân loại nguy cơ **không cần sửa code**; `AuditLog`; job nền tự quét định kỳ (`RiskScanJob`) |

### Hai "động cơ quyết định" (Model base của DSS)

1. **Risk Engine** (`Services/Risk/RiskAssessmentService.cs`) - tính **điểm nguy cơ học tập 0-100**
   cho mỗi sinh viên/học kỳ từ 5 nhân tố có trọng số cấu hình được (`RiskFactorConfig`):
   - Học lực (GPA 4 thang điểm, 35%)
   - Tiến độ tích lũy tín chỉ - tỷ lệ môn trượt trong kỳ + mức chậm tiến độ so với CTĐT (25%)
   - Chuyên cần - tỷ lệ vắng mặt (15%)
   - Kỷ luật - vi phạm quy chế 12 tháng gần nhất (10%)
   - Tài chính - tỷ lệ học phí nợ/quá hạn (15%)

   Điểm tổng được phân loại theo `RiskLevelThreshold` (Low/Medium/High/Critical) để ra khuyến nghị
   diễn giải minh bạch (Recommendation), đồng thời tự chuyển trạng thái học vụ của sinh viên nguy cơ
   cao sang `Warning`.

2. **Study Path Engine** (`Services/StudyPath/StudyPathService.cs`) - dựa trên chương trình đào tạo
   (`CurriculumItem`), quan hệ môn tiên quyết (`CoursePrerequisite`) và kết quả học tập hiện có, đề
   xuất: môn cần **học lại** (ưu tiên cao nhất), môn mới **đúng tiến độ** (đã đủ môn tiên quyết), và
   **giảm tải tín chỉ** nếu sinh viên đang ở mức nguy cơ cao/rất cao (tối đa 12-20 tín chỉ tuỳ mức).

Cố vấn học tập duyệt (Accept/Reject) các đề xuất qua `StudyPathController`, ghi nhận buổi tư vấn qua
`AdvisingController` - thể hiện DSS "hỗ trợ" chứ không "thay thế" quyết định của con người.

---

## 2. Giai đoạn 1 - Khảo sát

- **Hiện trạng**: Đại học Hồng Hà quản lý điểm, điểm danh, học phí, kỷ luật rời rạc theo từng phòng
  (Đào tạo, CTSV, Tài vụ); Cố vấn học tập phải tự tổng hợp để nhận biết sinh viên có nguy cơ bỏ học/
  buộc dừng học, thường phát hiện muộn (sau khi điểm đã công bố).
- **Mục tiêu**: Xây mới một hệ thống tổng hợp dữ liệu từ các khâu trên, tự động tính điểm nguy cơ và
  đề xuất lộ trình học, cảnh báo sớm trong học kỳ (không chờ kết thúc kỳ).
- **Phạm vi**: 01 Khoa/Ngành thí điểm (CNTT), đủ số liệu demo cho 6 sinh viên đại diện 4 mức nguy cơ.
- **Nguồn lực**: 1 BE Web API (.NET 9), MySQL 8, Redis (cache), chạy Docker Compose; không cần hạ tầng
  AI/ML phức tạp - mô hình là **rule-based có trọng số cấu hình được**, phù hợp năng lực triển khai
  thực tế của một trường đại học quy mô vừa.

## 3. Giai đoạn 2 - Phân tích & thiết kế hệ thống

### 3.1 Tác nhân & chức năng chính

| Tác nhân | Chức năng |
|---|---|
| **Admin** (Phòng Đào tạo/CTSV) | Quản trị cơ cấu đào tạo, tài khoản, cấu hình mô hình DSS, xem báo cáo toàn trường |
| **Cố vấn học tập (Advisor)** | Xem hồ sơ/nguy cơ sinh viên lớp mình phụ trách, chạy lại đánh giá, duyệt đề xuất lộ trình, ghi nhận buổi tư vấn |
| **Sinh viên (Student)** | Tự tra cứu điểm, mức nguy cơ, đề xuất lộ trình học của bản thân |

### 3.2 Mô hình dữ liệu (ERD rút gọn)

```
Faculty 1---n Major 1---n ClassRoom 1---n Student
Major 1---n CurriculumItem n---1 Course n---n CoursePrerequisite
Semester 1---n CourseOffering n---1 Course
Student 1---n Enrollment n---1 CourseOffering ; Enrollment 1---1 GradeRecord
Student 1---n Attendance / Tuition / DisciplinaryRecord
Student 1---n RiskAssessment n---1 Semester           <-- đầu ra Risk Engine
Student 1---n StudyPathRecommendation n---1 Course     <-- đầu ra Study Path Engine
Student 1---n AdvisingSession n---1 User(Advisor)
User 1---1 Student (tài khoản đăng nhập) ; User 1---n RefreshToken / Notification
RiskFactorConfig, RiskLevelThreshold                   <-- "model base" cấu hình được
```

Script đầy đủ (24 bảng, khóa ngoại, index, kiểu dữ liệu) đã được sinh tự động từ EF Core migration:
[`HongHaDSS.API/Database/schema.sql`](HongHaDSS.API/Database/schema.sql).

### 3.3 Kiến trúc hệ thống

```
Controllers (REST API, JWT [Authorize(Roles=...)])
      |
Services  --- Risk Engine / Study Path Engine (model base của DSS)
      |        Academic services (CRUD cơ cấu đào tạo)
      |        Auth / Advising / Report / Notification
      |
Repositories (Generic EF Repository<T> + repo chuyên biệt)
      |
AppDbContext (EF Core, Pomelo.MySql) ---> MySQL 8 (database base của DSS)
      |
Redis (cache refresh-token, có thể cache báo cáo) ; Hangfire+MySQL storage (job nền)
```

So với bản `LibrarySystem` gốc: giữ nguyên style kiến trúc (Repository/Service/Controller, JWT,
AutoMapper, FluentValidation, Serilog, Swagger, health checks, Hangfire), **thay MongoDB bằng MySQL**
(EF Core + Pomelo), Hangfire chuyển sang lưu trữ trên MySQL (`Hangfire.MySqlStorage`) thay vì
`Hangfire.Mongo`.

### 3.4 Thiết kế an toàn hệ thống

- JWT Bearer (access token ngắn hạn + refresh token lưu DB, revoke khi logout).
- Phân quyền theo `[Authorize(Roles = "Admin,Advisor,Student")]` ở từng endpoint.
- Mật khẩu hash bằng BCrypt; FluentValidation chặn dữ liệu đầu vào không hợp lệ.
- `ExceptionMiddleware` tránh lộ stack trace; `AuditLog` ghi nhận thao tác nhạy cảm.

## 4. Giai đoạn 3 - Cài đặt & bảo trì hệ thống

### 4.1 Cài đặt cơ sở dữ liệu

```bash
# 1) Dựng MySQL + Redis + phpMyAdmin bằng Docker
docker compose up -d

# 2) Cách A - để ứng dụng tự migrate khi khởi động (DbSeeder.SeedAsync() gọi Database.MigrateAsync())
# 3) Cách B - hoặc tự chạy SQL thủ công:
mysql -h 127.0.0.1 -P 3306 -u root -proot123 < HongHaDSS.API/Database/schema.sql
```

### 4.2 Chạy ứng dụng

```bash
cd HongHaDSS.API
dotnet restore
dotnet run
# Swagger UI: https://localhost:xxxx/swagger
# Hangfire Dashboard: /hangfire
# Health check: /health
```

Lần chạy đầu tiên, `DbSeeder` tự động:
- Migrate schema MySQL.
- Seed cấu hình mô hình DSS (`RiskFactorConfig`, `RiskLevelThreshold`).
- Seed Khoa CNTT, ngành Công nghệ thông tin, lớp CNTT-K17.01, 10 môn học + CTĐT, 3 học kỳ.
- Seed 6 sinh viên với hồ sơ khác nhau (giỏi, trung bình, yếu/nợ môn, thiếu chuyên cần, vi phạm kỷ
  luật, sinh viên mới) để khi chạy Risk Engine sẽ ra đủ 4 mức nguy cơ phục vụ demo/báo cáo.

**Tài khoản demo** (mật khẩu theo mẫu `Vai_trò@123`):

| Username | Vai trò | Mật khẩu |
|---|---|---|
| `admin` | Admin | `Admin@123` |
| `advisor1` | Advisor (cố vấn lớp CNTT-K17.01) | `Advisor@123` |
| `sv2024001` ... `sv2024006` | Student | `Student@123` |

### 4.3 Chạy mô hình DSS (demo)

```http
POST /api/auth/login                       { "username": "admin", "password": "Admin@123" }
POST /api/risk/run                          { "semesterId": 3 }            # chạy cho toàn trường
GET  /api/risk/distribution                                                # thống kê số SV theo mức nguy cơ
GET  /api/students/3                                                       # hồ sơ chi tiết + mức nguy cơ
POST /api/study-path/generate               { "studentId": 3, "targetSemesterId": 3 }
GET  /api/study-path/student/3/pending                                     # đề xuất lộ trình cho SV nguy cơ cao
GET  /api/reports/dashboard                                                # dashboard tổng hợp
```

`RiskScanJob` (Hangfire recurring job, `Cron.Daily`) tự động lặp lại quy trình trên mỗi ngày cho học
kỳ đang `InProgress`, mô phỏng việc "bảo trì/vận hành" hệ thống không cần can thiệp thủ công.

### 4.4 Bảo trì & cải tiến

- Chỉnh trọng số mô hình không cần sửa code: `PUT /api/risk-config/factors/{id}`.
- Chỉnh ngưỡng phân loại mức nguy cơ: `PUT /api/risk-config/thresholds/{id}`.
- Toàn bộ log ghi ra console + file (`logs/honghadss-*.log`, Serilog) và `AuditLog` trong DB để phục
  vụ việc rà soát, đánh giá hệ thống sau triển khai.

## 5. Danh sách API chính

| Nhóm | Base route |
|---|---|
| Xác thực/Người dùng | `/api/auth` |
| Sinh viên | `/api/students` |
| Cơ cấu đào tạo | `/api/faculties`, `/api/majors`, `/api/classrooms`, `/api/courses`, `/api/curriculum`, `/api/semesters`, `/api/course-offerings` |
| Học tập | `/api/enrollments`, `/api/grades`, `/api/attendance`, `/api/tuition`, `/api/disciplinary` |
| **DSS - Dự báo nguy cơ** | `/api/risk`, `/api/risk-config` |
| **DSS - Tư vấn lộ trình** | `/api/study-path` |
| Tư vấn học tập | `/api/advising` |
| Báo cáo | `/api/reports/dashboard` |

Toàn bộ chi tiết request/response xem Swagger UI khi chạy ứng dụng (`/swagger`).

## 6. Giới hạn & hướng phát triển

- Mô hình hiện tại là **rule-based có trọng số cấu hình được** (minh bạch, dễ giải trình với cố vấn/
  sinh viên) - phù hợp quy mô tiểu luận; có thể nâng cấp bằng mô hình học máy (logistic regression,
  decision tree) huấn luyện trên dữ liệu lịch sử mà không phải đổi kiến trúc (chỉ thay nội dung
  `RiskAssessmentService.AssessOneAsync`).
- Chưa có Frontend - API đã sẵn sàng để nối với một SPA (React/Vue) hoặc ứng dụng di động cho sinh
  viên tra cứu nguy cơ/lộ trình học của bản thân.
