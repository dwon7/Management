import 'package:flutter_test/flutter_test.dart';
import 'package:edu_forecast/models/course_model.dart';
import 'package:edu_forecast/models/risk_level.dart';
import 'package:edu_forecast/services/mock_data_service.dart';

void main() {
  late MockDataService service;

  setUp(() {
    service = MockDataService();
  });

  group('MockDataService — luồng nghiệp vụ lõi', () {
    test('Login đúng 2 tài khoản demo', () async {
      final (role1, id1) = await service.login('SV621001', '123');
      expect(role1, UserRole.student);
      expect(id1, 'SV621001');

      final (role2, _) = await service.login('GV001', '123');
      expect(role2, UserRole.advisor);

      expect(() => service.login('SV621001', 'sai'), throwsException);
    });

    test('Sinh 70 SV: 8 Đỏ / 16 Vàng / 46 Xanh, 2 lớp 35 mỗi lớp', () async {
      final students = await service.getStudentsByClass('ALL');
      expect(students.length, 70);
      final k62a = students.where((s) => s.className == 'CNTT K62A').length;
      final k62b = students.where((s) => s.className == 'CNTT K62B').length;
      expect(k62a, 35);
      expect(k62b, 35);
      expect(students.where((s) => s.riskLevel == RiskLevel.red).length, 8);
      expect(students.where((s) => s.riskLevel == RiskLevel.yellow).length, 16);
      expect(students.where((s) => s.riskLevel == RiskLevel.green).length, 46);
    });

    test('SV621001: RED, khóa đăng ký, 2 alert', () async {
      final (student, alerts) = await service.getStudentSummary('SV621001');
      expect(student.riskLevel, RiskLevel.red);
      expect(student.isRegistrationLocked, true);
      expect(alerts.length, 2);
    });

    test('Luồng: submit → approve → mở khóa + nhãn APPROVED + notification', () async {
      final submission = await service.submitRoadmap(
          'SV621001', ['INT1001', 'MAT1002', 'SOF1001']);
      expect(submission.status, SubmissionStatus.submitted);

      final pending = await service.getPendingSubmissions('GV001');
      expect(pending.length, 1);

      await service.approveSubmission(submission.submissionId);

      final mine = await service.getMySubmission('SV621001');
      expect(mine!.status, SubmissionStatus.approved);

      final students = await service.getStudentsByClass('ALL');
      final sv = students.firstWhere((s) => s.studentId == 'SV621001');
      expect(sv.advisedStatus, AdvisedStatus.approved);

      final notifications = await service.getNotifications('SV621001');
      expect(notifications.any((n) => n.title.contains('phê duyệt')), true);
    });

    test('Luồng: reject kèm note → SV nhận notification [Cần điều chỉnh]', () async {
      final submission = await service.submitRoadmap('SV621001', ['INT1001']);
      await service.rejectSubmission(submission.submissionId,
          'Vui lòng thêm môn Cấu trúc dữ liệu và giải thuật.');

      final mine = await service.getMySubmission('SV621001');
      expect(mine!.status, SubmissionStatus.rejected);
      expect(mine.rejectNote, contains('Cấu trúc dữ liệu'));

      final notifications = await service.getNotifications('SV621001');
      expect(notifications.any((n) => n.title.contains('cần điều chỉnh')), true);
    });

    test('A4 gửi nhóm Đỏ → 8 notification vào inbox, advisedStatus ADVISED', () async {
      final result = await service.sendBulkNotification(
        audience: 'RED',
        channels: ['PUSH', 'EMAIL'],
        templateId: 'TPL001',
        content: 'Nội dung nhắc nhở',
      );
      expect(result.recipientCount, 8);
      expect(result.log.length, 8);

      final notifications = await service.getNotifications('SV621001');
      expect(notifications, isNotEmpty);

      final students = await service.getStudentsByClass('ALL');
      final redAdvised = students
          .where((s) =>
              s.riskLevel == RiskLevel.red &&
              s.advisedStatus == AdvisedStatus.advised)
          .length;
      expect(redAdvised, 8);
    });

    test('Đặt lịch hẹn → confirmed ngay + notification cả 2 bên', () async {
      final appointment = await service.createAppointment(
        studentId: 'SV621001',
        date: DateTime(2026, 12, 10),
        slot: '08:30 - 09:15',
        note: 'Tư vấn học lại môn tiên quyết',
      );
      expect(appointment.appointmentId, isNotEmpty);

      final list = await service.getPendingAppointments('GV001');
      expect(list.length, 1);

      final svNotifications = await service.getNotifications('SV621001');
      expect(
          svNotifications.any((n) => n.title.contains('xác nhận')), true);
      final advisorNotifications = await service.getNotifications('GV001');
      expect(advisorNotifications.any((n) => n.title.contains('mới')), true);
    });

    test('A5: báo cáo tổng hợp — 70 SV, nhu cầu môn đầy đủ + sắp xếp giảm dần',
        () async {
      final agg = await service.getRoadmapAggregate('GV001');
      expect(agg.totalStudents, 70);
      expect(agg.classIds, containsAll(['CNTT K62A', 'CNTT K62B']));

      expect(agg.roadmapStatus.values.fold(0, (a, b) => a + b), 70);
      expect(agg.riskDistribution.values.fold(0, (a, b) => a + b), 70);

      expect(agg.courseDemand, isNotEmpty);
      for (var i = 1; i < agg.courseDemand.length; i++) {
        expect(agg.courseDemand[i - 1].totalDemand,
            greaterThanOrEqualTo(agg.courseDemand[i].totalDemand));
      }
      // SV621001 kế hoạch INT1001 + MAT1002 + SOF1001 → phải xuất hiện.
      final ids = agg.courseDemand.map((c) => c.courseId).toSet();
      expect(ids, containsAll(['INT1001', 'MAT1002', 'SOF1001']));
      expect(agg.totalCreditDemand, greaterThan(0));
    });

    test('A5: gửi báo cáo — reportId + số môn + tổng lượt đăng ký khớp', () async {
      final agg = await service.getRoadmapAggregate('GV001');
      final result = await service.submitRoadmapAggregate(agg);
      expect(result.reportId, agg.reportId);
      expect(result.courseCount, agg.courseDemand.length);
      expect(result.totalDemand,
          agg.courseDemand.fold(0, (s, c) => s + c.totalDemand));
    });
  });
}
