import '../models/course_model.dart';
import '../models/service_models.dart';

/// Dữ liệu tĩnh: khung chương trình CNTT + bảng điểm SV621001.
/// Nguồn số liệu: docs/business-rules.md mục 3.1 (bộ số mock chuẩn).

/// Kỳ đăng ký hiện tại — gắn nhãn báo cáo tổng hợp gửi Nhà trường (A5).
const currentTermId = '2026-1';
const currentTermName = 'Học kỳ 1 — Năm học 2026-2027';

const curriculum = <CurriculumCourse>[
  CurriculumCourse(
      courseId: 'MAT1001',
      courseName: 'Toán cao cấp 1',
      credits: 3,
      frameworkSemester: 1),
  CurriculumCourse(
      courseId: 'MAT1002',
      courseName: 'Toán cao cấp 2',
      credits: 3,
      frameworkSemester: 2,
      prerequisites: ['MAT1001']),
  CurriculumCourse(
      courseId: 'MAT2001',
      courseName: 'Xác suất thống kê',
      credits: 3,
      frameworkSemester: 3,
      prerequisites: ['MAT1002']),
  CurriculumCourse(
      courseId: 'INT1000',
      courseName: 'Nhập môn công nghệ thông tin',
      credits: 3,
      frameworkSemester: 1),
  CurriculumCourse(
      courseId: 'INT1001',
      courseName: 'Lập trình C',
      credits: 3,
      frameworkSemester: 1,
      prerequisites: ['INT1000']),
  CurriculumCourse(
      courseId: 'INT1002',
      courseName: 'Lập trình hướng đối tượng',
      credits: 3,
      frameworkSemester: 2,
      prerequisites: ['INT1001']),
  CurriculumCourse(
      courseId: 'INT1003',
      courseName: 'Cấu trúc dữ liệu và giải thuật',
      credits: 3,
      frameworkSemester: 3,
      prerequisites: ['INT1001']),
  CurriculumCourse(
      courseId: 'INT1004',
      courseName: 'Cơ sở dữ liệu',
      credits: 3,
      frameworkSemester: 3,
      prerequisites: ['INT1000']),
  CurriculumCourse(
      courseId: 'INT2001',
      courseName: 'Mạng máy tính',
      credits: 3,
      frameworkSemester: 4,
      prerequisites: ['INT1003']),
  CurriculumCourse(
      courseId: 'INT2002',
      courseName: 'Hệ điều hành',
      credits: 3,
      frameworkSemester: 4,
      prerequisites: ['INT1003']),
  CurriculumCourse(
      courseId: 'INT2003',
      courseName: 'Lập trình web',
      credits: 3,
      frameworkSemester: 5,
      prerequisites: ['INT1004']),
  CurriculumCourse(
      courseId: 'INT3001',
      courseName: 'Trí tuệ nhân tạo',
      credits: 3,
      frameworkSemester: 6,
      prerequisites: ['INT1003']),
  CurriculumCourse(
      courseId: 'INT3002',
      courseName: 'Đồ án cơ sở',
      credits: 4,
      frameworkSemester: 6,
      prerequisites: ['INT2001', 'INT2002']),
  CurriculumCourse(
      courseId: 'ENG1001', courseName: 'Tiếng Anh 1', credits: 3, frameworkSemester: 1),
  CurriculumCourse(
      courseId: 'ENG1002',
      courseName: 'Tiếng Anh 2',
      credits: 3,
      frameworkSemester: 2,
      prerequisites: ['ENG1001']),
  CurriculumCourse(
      courseId: 'PHY1001', courseName: 'Vật lý đại cương', credits: 3, frameworkSemester: 2),
  CurriculumCourse(
      courseId: 'PHI1001', courseName: 'Triết học Mác - Lênin', credits: 2, frameworkSemester: 1),
  CurriculumCourse(
      courseId: 'PSY1001', courseName: 'Tâm lý học đại cương', credits: 3, frameworkSemester: 2),
  CurriculumCourse(
      courseId: 'SOF1001', courseName: 'Kỹ năng mềm', credits: 2, frameworkSemester: 5),
  CurriculumCourse(
      courseId: 'MAN1001', courseName: 'Kinh tế đại cương', credits: 3, frameworkSemester: 3),
];

/// Bảng điểm SV621001, kỳ 1-4. 38 TC = 20 qua + 18 nợ, 54 điểm → CPA 1.42.
const studentATranscript = <TranscriptEntry>[
  TranscriptEntry(courseId: 'PHI1001', credits: 2, grade: 3.0, semester: 1),
  TranscriptEntry(courseId: 'ENG1001', credits: 3, grade: 3.0, semester: 1),
  TranscriptEntry(courseId: 'INT1000', credits: 3, grade: 2.0, semester: 1),
  TranscriptEntry(courseId: 'MAT1001', credits: 3, grade: 3.0, semester: 1),
  TranscriptEntry(courseId: 'INT1001', credits: 3, grade: 0.0, semester: 1),
  TranscriptEntry(courseId: 'PHY1001', credits: 3, grade: 2.0, semester: 2),
  TranscriptEntry(courseId: 'PSY1001', credits: 3, grade: 3.0, semester: 2),
  TranscriptEntry(courseId: 'MAT1002', credits: 3, grade: 0.0, semester: 2),
  TranscriptEntry(courseId: 'ENG1002', credits: 3, grade: 0.0, semester: 2),
  TranscriptEntry(courseId: 'MAN1001', credits: 3, grade: 3.0, semester: 3),
  TranscriptEntry(courseId: 'INT1003', credits: 3, grade: 0.0, semester: 3),
  TranscriptEntry(courseId: 'INT2002', credits: 3, grade: 0.0, semester: 4),
  TranscriptEntry(courseId: 'INT2001', credits: 3, grade: 0.0, semester: 4),
];

/// CPA tích lũy sau từng kỳ (kỳ 5 = hiện tại).
const studentACpaHistory = [2.14, 1.73, 1.86, 1.54, 1.42];

/// Danh sách môn kỳ 5 SV621001 định học — input What-if Simulator.
/// All A: (54 + 12 + 12 + 8) / 40 = 2.15 đúng tuyệt đối.
const studentACurrentCourses = <SimCourse>[
  SimCourse(
      courseId: 'INT1001',
      courseName: 'Lập trình C',
      credits: 3,
      isRetake: true,
      oldGrade: 0.0),
  SimCourse(
      courseId: 'MAT1002',
      courseName: 'Toán cao cấp 2',
      credits: 3,
      isRetake: true,
      oldGrade: 0.0),
  SimCourse(courseId: 'SOF1001', courseName: 'Kỹ năng mềm', credits: 2),
];

const advisor = AdvisorModel(
  advisorId: 'GV001',
  fullName: 'TS. Trần Văn Bình',
  email: 'binhtv@abc.edu.vn',
  phone: '0901234567',
  classNames: ['CNTT K62A', 'CNTT K62B'],
);

const timeSlots = ['08:30 - 09:15', '10:00 - 10:45', '14:00 - 14:45'];

const notificationTemplates = <NotificationTemplate>[
  NotificationTemplate(
    templateId: 'TPL001',
    title: 'Thông báo mời họp Cố vấn học tập khẩn cấp',
    content:
        'Sinh viên được thông báo: Bạn đang thuộc nhóm nguy cơ học tập cao. '
        'Vui lòng liên hệ Cố vấn học tập trong tuần này để trao đổi kế hoạch học tập.',
  ),
  NotificationTemplate(
    templateId: 'TPL002',
    title: 'Cảnh báo nguy cơ thôi học',
    content:
        'Sinh viên được cảnh báo: Chỉ số học tập hiện tại của bạn đã chạm ngưỡng '
        'xét nguy cơ thôi học. Hãy gặp Cố vấn học tập ngay để được tư vấn lộ trình.',
  ),
];

const demoAccounts = {
  'SV621001': {'password': '123', 'role': 'STUDENT'},
  'GV001': {'password': '123', 'role': 'ADVISOR'},
};
