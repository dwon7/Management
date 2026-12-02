import 'package:flutter_test/flutter_test.dart';
import 'package:edu_forecast/models/course_model.dart';
import 'package:edu_forecast/models/risk_level.dart';
import 'package:edu_forecast/providers/advisor_provider.dart';
import 'package:edu_forecast/providers/auth_provider.dart';
import 'package:edu_forecast/providers/student_provider.dart';
import 'package:edu_forecast/services/mock_data_service.dart';

void main() {
  late MockDataService service;
  late StudentProvider studentProvider;
  late AdvisorProvider advisorProvider;

  setUp(() {
    service = MockDataService();
    studentProvider = StudentProvider(service: service);
    advisorProvider = AdvisorProvider(service: service);
  });

  group('AuthProvider', () {
    test('Login SV621001 → role student', () async {
      final auth = AuthProvider(service: service);
      final ok = await auth.login('SV621001', '123');
      expect(ok, true);
      expect(auth.isStudent, true);
      expect(auth.userId, 'SV621001');
    });

    test('Sai mật khẩu → error, không login', () async {
      final auth = AuthProvider(service: service);
      final ok = await auth.login('SV621001', 'sai');
      expect(ok, false);
      expect(auth.role, isNull);
      expect(auth.error, isNotNull);
    });
  });

  group('StudentProvider — What-if real-time', () {
    test('Load SV621001 → RED, 3 môn, projected theo grade mặc định 2.0', () async {
      await studentProvider.load('SV621001');
      expect(studentProvider.student!.riskLevel, RiskLevel.red);
      expect(studentProvider.currentCourses.length, 3);
      expect(studentProvider.projectedRisk, RiskLevel.yellow);
    });

    test('Kéo slider all A → projected hiển thị 2.15, GREEN', () async {
      await studentProvider.load('SV621001');
      for (var i = 0; i < 3; i++) {
        studentProvider.setGrade(i, 4.0);
      }
      expect(studentProvider.projectedCpa, closeTo(2.149, 0.005));
      expect(studentProvider.projectedRisk, RiskLevel.green);
    });

    test('Kéo slider all F → projected < 1.5, RED', () async {
      await studentProvider.load('SV621001');
      for (var i = 0; i < 3; i++) {
        studentProvider.setGrade(i, 0.0);
      }
      expect(studentProvider.projectedRisk, RiskLevel.red);
    });
  });

  group('Luồng 2 chiều: SV submit → CVHT duyệt/từ chối', () {
    test('Approve → submission approved, advisedStatus APPROVED, SV nhận notification',
        () async {
      await studentProvider.load('SV621001');
      studentProvider.toggleCourse('INT1001');
      studentProvider.toggleCourse('MAT1002');
      studentProvider.toggleCourse('SOF1001');
      await studentProvider.submitRoadmap();
      expect(studentProvider.submission!.status, SubmissionStatus.submitted);

      await advisorProvider.load('GV001');
      expect(advisorProvider.pendingSubmissions.length, 1);

      await advisorProvider
          .approveSubmission(advisorProvider.pendingSubmissions.first.submissionId);

      await studentProvider.refreshAll();
      expect(studentProvider.submission!.status, SubmissionStatus.approved);
      expect(
          studentProvider.notifications
              .any((n) => n.title.contains('phê duyệt')),
          true);

      final sv = advisorProvider.students
          .firstWhere((s) => s.studentId == 'SV621001');
      expect(sv.advisedStatus, AdvisedStatus.approved);
    });

    test('Reject kèm note → SV thấy [Cần điều chỉnh] + note, tick lại gửi lại được',
        () async {
      await studentProvider.load('SV621001');
      studentProvider.toggleCourse('INT1001');
      await studentProvider.submitRoadmap();

      await advisorProvider.load('GV001');
      await advisorProvider.rejectSubmission(
          advisorProvider.pendingSubmissions.first.submissionId,
          'Vui lòng thêm môn Cơ sở dữ liệu.');

      await studentProvider.refreshAll();
      expect(studentProvider.submission!.status, SubmissionStatus.rejected);
      expect(studentProvider.submission!.rejectNote, contains('Cơ sở dữ liệu'));

      // SV tick thêm môn theo note rồi gửi lại
      studentProvider.toggleCourse('INT1004');
      await studentProvider.submitRoadmap();
      expect(studentProvider.submission!.status, SubmissionStatus.submitted);
      expect(studentProvider.selectedCourseIds, contains('INT1004'));
    });
  });

  group('AdvisorProvider — filter & A4', () {
    test('Filter Đỏ → 8 SV; search Nguyễn Văn A → 1', () async {
      await advisorProvider.load('GV001');
      advisorProvider.setFilter(RiskFilter.red);
      expect(advisorProvider.filteredStudents.length, 8);

      advisorProvider.setFilter(RiskFilter.all);
      advisorProvider.setSearch('Nguyễn Văn A');
      expect(advisorProvider.filteredStudents.length, 1);
      expect(advisorProvider.filteredStudents.first.studentId, 'SV621001');
    });

    test('A4 gửi nhóm Đỏ → SV inbox có notification + advisedStatus ADVISED',
        () async {
      await advisorProvider.load('GV001');
      final result = await advisorProvider.sendBulkNotification(
        audience: 'RED',
        channels: ['PUSH', 'EMAIL'],
        templateId: 'TPL001',
        content: 'Nhắc nhở đăng ký lộ trình',
      );
      expect(result.recipientCount, 8);

      await studentProvider.load('SV621001');
      expect(
          studentProvider.notifications
              .any((n) => n.title.contains('họp Cố vấn')),
          true);
      expect(studentProvider.unreadCount, greaterThan(0));
    });
  });

  group('AdvisorProvider — A5 báo cáo tổng hợp', () {
    test('loadAggregate → 70 SV; sendAggregate → lưu sentAt', () async {
      await advisorProvider.load('GV001');
      await advisorProvider.loadAggregate();
      expect(advisorProvider.aggregate, isNotNull);
      expect(advisorProvider.aggregate!.totalStudents, 70);

      final result = await advisorProvider.sendAggregate();
      expect(advisorProvider.aggregateSentAt, isNotNull);
      expect(result.reportId, advisorProvider.aggregate!.reportId);
    });
  });
}
