import '../models/course_model.dart';
import '../models/risk_level.dart';
import '../models/service_models.dart';
import '../models/student_model.dart';

/// Hợp đồng chung cho nguồn dữ liệu của app — [MockDataService] (demo offline, có sẵn)
/// và [ApiDataService] (gọi backend thật — xem docs/api-contracts.md) đều implement
/// interface này, để Provider dùng được cả hai mà không cần sửa code.
abstract class DataService {
  Future<(UserRole, String)> login(String username, String password);

  Future<(StudentModel, List<StudentAlert>)> getStudentSummary(String studentId);

  Future<List<SimCourse>> getCurrentCourses(String studentId);

  Future<List<CourseSuggestion>> getRecommendedCourses(String studentId);

  Future<List<PrerequisiteNode>> getPrerequisiteTree(String studentId);

  Future<StudentDetailModel> getTranscriptHistory(String studentId);

  Future<RoadmapSubmission> submitRoadmap(String studentId, List<String> courseIds);

  Future<RoadmapSubmission?> getMySubmission(String studentId);

  Future<List<RoadmapSubmission>> getPendingSubmissions(String advisorId);

  Future<void> approveSubmission(String submissionId);

  Future<void> rejectSubmission(String submissionId, String note);

  Future<List<StudentModel>> getStudentsByClass(String classId);

  Future<StudentDetailModel> getStudentDetail(String studentId);

  Future<List<RiskFactor>> getRiskFactors(String studentId);

  Future<AppointmentModel> createAppointment({
    required String studentId,
    required DateTime date,
    required String slot,
    required String note,
  });

  Future<List<AppointmentModel>> getPendingAppointments(String advisorId);

  Future<RoadmapAggregate> getRoadmapAggregate(String advisorId);

  Future<AggregateSendResult> submitRoadmapAggregate(RoadmapAggregate aggregate);

  Future<SendBulkResult> sendBulkNotification({
    required String audience,
    required List<String> channels,
    required String templateId,
    required String content,
  });

  Future<List<NotificationItem>> getNotifications(String userId);

  Future<void> markNotificationRead(String notificationId);
}
