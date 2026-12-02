class AdvisorModel {
  final String advisorId;
  final String fullName;
  final String email;
  final String phone;
  final List<String> classNames;

  const AdvisorModel({
    required this.advisorId,
    required this.fullName,
    required this.email,
    required this.phone,
    required this.classNames,
  });
}

class AppointmentModel {
  final String appointmentId;
  final String studentId;
  final String studentName;
  final String advisorId;
  final DateTime date;
  final String slot;
  final String note;

  const AppointmentModel({
    required this.appointmentId,
    required this.studentId,
    required this.studentName,
    required this.advisorId,
    required this.date,
    required this.slot,
    required this.note,
  });
}

class NotificationItem {
  final String id;
  final String userId;
  final String title;
  final String body;
  final DateTime createdAt;
  bool isRead;

  NotificationItem({
    required this.id,
    required this.userId,
    required this.title,
    required this.body,
    required this.createdAt,
    this.isRead = false,
  });
}

class NotificationTemplate {
  final String templateId;
  final String title;
  final String content;

  const NotificationTemplate({
    required this.templateId,
    required this.title,
    required this.content,
  });
}

class SendLogEntry {
  final String studentId;
  final String studentName;
  final List<String> channels;

  const SendLogEntry({
    required this.studentId,
    required this.studentName,
    required this.channels,
  });
}

class SendBulkResult {
  final int recipientCount;
  final List<SendLogEntry> log;

  const SendBulkResult({required this.recipientCount, required this.log});
}

/// Dòng nhu cầu của 1 môn trong báo cáo tổng hợp (A5).
class CourseDemand {
  /// Mã môn (khóa chính).
  final String courseId;

  /// Tên môn hiển thị.
  final String courseName;

  /// Số tín chỉ của môn.
  final int credits;

  /// Tổng số SV dự kiến đăng ký môn này (cơ sở tính số lớp cần mở).
  final int totalDemand;

  /// Phân rã theo mức ưu tiên: {1: n, 2: n, 3: n} (P1 = bắt buộc học lại).
  final Map<int, int> byPriority;

  /// Phân rã theo mức rủi ro SV đăng ký: {red, yellow, green}.
  final Map<String, int> byRisk;

  /// Phân rã theo lớp: {className: n} (điều phối giảng viên giữa lớp).
  final Map<String, int> byClass;

  const CourseDemand({
    required this.courseId,
    required this.courseName,
    required this.credits,
    required this.totalDemand,
    required this.byPriority,
    required this.byRisk,
    required this.byClass,
  });
}

/// Báo cáo tổng hợp lộ trình CVHT gửi Nhà trường (admin web) — A5.
class RoadmapAggregate {
  /// Mã báo cáo, duy nhất theo CVHT + kỳ.
  final String reportId;

  /// Mã cố vấn gửi báo cáo (nguồn dữ liệu).
  final String advisorId;

  /// Danh sách lớp CVHT phụ trách (phạm vi báo cáo).
  final List<String> classIds;

  /// Mã kỳ đăng ký (admin cộng dồn nhiều kỳ).
  final String termId;

  /// Tên kỳ hiển thị.
  final String termName;

  /// Thời điểm chốt số liệu.
  final DateTime generatedAt;

  /// Tổng số SV trong phạm vi báo cáo.
  final int totalStudents;

  /// Trạng thái lộ trình: {submitted, approved, rejected, notSubmitted}.
  final Map<String, int> roadmapStatus;

  /// Phân bố rủi ro: {red, yellow, green}.
  final Map<String, int> riskDistribution;

  /// Tổng tín chỉ SV dự kiến đăng ký (tải đăng ký).
  final int totalCreditDemand;

  /// Bảng nhu cầu môn học, sắp xếp giảm dần theo totalDemand.
  final List<CourseDemand> courseDemand;

  const RoadmapAggregate({
    required this.reportId,
    required this.advisorId,
    required this.classIds,
    required this.termId,
    required this.termName,
    required this.generatedAt,
    required this.totalStudents,
    required this.roadmapStatus,
    required this.riskDistribution,
    required this.totalCreditDemand,
    required this.courseDemand,
  });
}

/// Kết quả gửi báo cáo tổng hợp lên Nhà trường.
class AggregateSendResult {
  /// Mã báo cáo đã gửi.
  final String reportId;

  /// Thời điểm gửi thành công.
  final DateTime sentAt;

  /// Số môn có trong báo cáo.
  final int courseCount;

  /// Tổng lượt đăng ký (dùng cho log tóm tắt).
  final int totalDemand;

  const AggregateSendResult({
    required this.reportId,
    required this.sentAt,
    required this.courseCount,
    required this.totalDemand,
  });
}
