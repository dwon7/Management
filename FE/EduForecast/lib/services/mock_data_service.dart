import 'dart:math';

import '../core/engines/risk_engine.dart';
import '../core/engines/roadmap_engine.dart';
import '../models/course_model.dart';
import '../models/risk_level.dart';
import '../models/service_models.dart';
import '../models/student_model.dart';
import 'data_service.dart';
import 'mock_curriculum.dart';
import 'mock_data_generator.dart';

/// Toàn bộ mock data của demo — 1 file duy nhất.
/// Mỗi method tương ứng 1 endpoint tương lai, đánh dấu // TODO(API).
/// Chi tiết hợp đồng: docs/api-contracts.md.
/// Dùng khi demo offline không có backend — xem [ApiDataService] cho bản gọi API thật.
class MockDataService implements DataService {
  final _students = MockDataGenerator.generate();
  final _submissions = <RoadmapSubmission>[];
  final _appointments = <AppointmentModel>[];
  final _notifications = <NotificationItem>[];
  final _advisedStatus = <String, AdvisedStatus>{};
  var _seq = 0;

  String _nextId(String prefix) => '$prefix${(++_seq).toString().padLeft(4, '0')}';

  Future<T> _delay<T>(T value) async {
    await Future.delayed(const Duration(milliseconds: 250));
    return value;
  }

  // TODO(API): POST /auth/login — input {username, password}
  // → output {role: 'STUDENT'|'ADVISOR', userId}
  @override
  Future<(UserRole, String)> login(String username, String password) async {
    final account = demoAccounts[username];
    if (account == null || account['password'] != password) {
      throw Exception('Sai tài khoản hoặc mật khẩu');
    }
    final role = account['role'] == 'STUDENT' ? UserRole.student : UserRole.advisor;
    return _delay((role, username));
  }

  // TODO(API): GET /students/{id}/summary — trả StudentModel (risk_level,
  // is_registration_locked server-side) + alerts[] (lý do cảnh báo)
  @override
  Future<(StudentModel, List<StudentAlert>)> getStudentSummary(
      String studentId) async {
    final student = _student(studentId);
    final alerts = _buildAlerts(studentId);
    return _delay((student, alerts));
  }

  // TODO(API): GET /students/{id}/current-courses — môn kỳ hiện tại cho What-if
  @override
  Future<List<SimCourse>> getCurrentCourses(String studentId) async {
    return _delay(
        studentId == 'SV621001' ? studentACurrentCourses : <SimCourse>[]);
  }

  // TODO(API): GET /students/{id}/roadmap — server chạy RoadmapEngine
  @override
  Future<List<CourseSuggestion>> getRecommendedCourses(String studentId) async {
    if (studentId != 'SV621001') return _delay(<CourseSuggestion>[]);
    final detail = _detailOf(studentId);
    return _delay(RoadmapEngine.recommend(
      transcript: detail.transcript,
      curriculum: curriculum,
      riskLevel: detail.student.riskLevel,
    ));
  }

  // TODO(API): GET /students/{id}/prerequisite-tree — cây môn + trạng thái node
  @override
  Future<List<PrerequisiteNode>> getPrerequisiteTree(String studentId) async {
    final detail = _detailOf(studentId);
    return _delay(RoadmapEngine.prerequisiteTree(
      transcript: detail.transcript,
      curriculum: curriculum,
    ));
  }

  // TODO(API): GET /students/{id}/transcript — bảng điểm + cpa_history[]
  @override
  Future<StudentDetailModel> getTranscriptHistory(String studentId) async {
    return _delay(_detailOf(studentId));
  }

  // TODO(API): POST /roadmap/{studentId}/submit — input {course_ids[]}
  // (danh sách môn SV đã tick) → output {submission_id, status: 'submitted'}
  @override
  Future<RoadmapSubmission> submitRoadmap(
      String studentId, List<String> courseIds) async {
    final student = _student(studentId);
    final submission = RoadmapSubmission(
      submissionId: _nextId('SUB'),
      studentId: studentId,
      selectedCourseIds: courseIds,
      status: SubmissionStatus.submitted,
      studentName: student.fullName,
    );
    _submissions.removeWhere((s) => s.studentId == studentId);
    _submissions.add(submission);
    return _delay(submission);
  }

  // TODO(API): GET /students/{id}/roadmap/submission — submission + reject_note
  @override
  Future<RoadmapSubmission?> getMySubmission(String studentId) async {
    return _delay(_submissions
        .where((s) => s.studentId == studentId)
        .cast<RoadmapSubmission?>()
        .firstOrNull);
  }

  // TODO(API): GET /advisor/{id}/submissions?status=submitted — hàng chờ duyệt
  @override
  Future<List<RoadmapSubmission>> getPendingSubmissions(String advisorId) async {
    return _delay(_submissions
        .where((s) => s.status == SubmissionStatus.submitted)
        .toList());
  }

  // TODO(API): POST /roadmap/submissions/{id}/approve — server mở
  // is_registration_locked, advisedStatus → APPROVED, push notification cho SV
  @override
  Future<void> approveSubmission(String submissionId) async {
    final index = _submissions.indexWhere((s) => s.submissionId == submissionId);
    if (index == -1) throw Exception('Không tìm thấy yêu cầu');
    final submission = _submissions[index];
    _submissions[index] = submission.copyWith(status: SubmissionStatus.approved);
    _advisedStatus[submission.studentId] = AdvisedStatus.approved;
    _notify(submission.studentId, 'Lộ trình đã được phê duyệt',
        'Cố vấn học tập đã phê duyệt lộ trình của bạn. Tính năng đăng ký môn học đã được mở khóa.');
  }

  // TODO(API): POST /roadmap/submissions/{id}/reject — input {note}
  @override
  Future<void> rejectSubmission(String submissionId, String note) async {
    final index = _submissions.indexWhere((s) => s.submissionId == submissionId);
    if (index == -1) throw Exception('Không tìm thấy yêu cầu');
    final submission = _submissions[index];
    _submissions[index] =
        submission.copyWith(status: SubmissionStatus.rejected, rejectNote: note);
    _advisedStatus[submission.studentId] = AdvisedStatus.advised;
    _notify(submission.studentId, 'Lộ trình cần điều chỉnh',
        'Cố vấn học tập yêu cầu sửa lộ trình. Ghi chú: $note');
  }

  // TODO(API): GET /classes/{id}/students — classId 'ALL' = tất cả.
  // Trả list đã tính risk_level + advisedStatus
  @override
  Future<List<StudentModel>> getStudentsByClass(String classId) async {
    final list = _students.map((s) {
      final status = _advisedStatus[s.studentId] ?? AdvisedStatus.none;
      return s.copyWith(advisedStatus: status);
    }).toList();
    if (classId == 'ALL') return _delay(list);
    return _delay(list.where((s) => s.className == classId).toList());
  }

  // TODO(API): GET /students/{id}/detail — hồ sơ + cpa_history[5] + submission
  @override
  Future<StudentDetailModel> getStudentDetail(String studentId) async {
    final detail = _detailOf(studentId);
    final submission = _submissions
        .where((s) => s.studentId == studentId)
        .cast<RoadmapSubmission?>()
        .firstOrNull;
    return _delay(StudentDetailModel(
      student: detail.student,
      cpaHistory: detail.cpaHistory,
      warningCount: detail.warningCount,
      transcript: detail.transcript,
      submission: submission,
    ));
  }

  // TODO(API): GET /students/{id}/risk-factors — 5 trục Radar (0-100,
  // cao = rủi ro cao), isTrigger = trục là nguyên nhân xếp mức.
  // LMS display-only — không tham gia phân loại (decisions.md D11).
  @override
  Future<List<RiskFactor>> getRiskFactors(String studentId) async {
    final detail = _detailOf(studentId);
    final student = detail.student;
    final cpaScore = student.cpa < 1.5
        ? 90
        : student.cpa < 2.0
            ? 60
            : 20;
    final debtScore = min(100, student.debtCredits * 100 ~/ 20);
    final warningScore = min(100, detail.warningCount * 25);
    final progressScore = max(0, 100 - 100 * _passedCredits(studentId) ~/ 60);
    final lmsScore = (100 - student.lmsAttendanceRate).round();

    return _delay([
      RiskFactor(
          key: 'cpa',
          label: 'CPA tích lũy',
          score: cpaScore,
          isTrigger: student.cpa < 1.5),
      RiskFactor(
          key: 'debt',
          label: 'Tín chỉ nợ',
          score: debtScore,
          isTrigger: student.debtCredits > 15),
      RiskFactor(
          key: 'warning',
          label: 'Cảnh báo liên tiếp',
          score: warningScore,
          isTrigger: detail.warningCount >= 2),
      RiskFactor(
          key: 'progress',
          label: 'Tiến độ tích lũy',
          score: progressScore,
          isTrigger: !RiskEngine.isOnTrack(_passedCredits(studentId))),
      RiskFactor(
          key: 'lms',
          label: 'Chuyên cần LMS',
          score: lmsScore,
          isTrigger: false),
    ]);
  }

  // TODO(API): POST /appointments — input {student_id, advisor_id, date,
  // slot, note} → status 'confirmed' ngay (không bước duyệt — D10)
  @override
  Future<AppointmentModel> createAppointment({
    required String studentId,
    required DateTime date,
    required String slot,
    required String note,
  }) async {
    final student = _student(studentId);
    final appointment = AppointmentModel(
      appointmentId: _nextId('APT'),
      studentId: studentId,
      studentName: student.fullName,
      advisorId: advisor.advisorId,
      date: date,
      slot: slot,
      note: note,
    );
    _appointments.add(appointment);
    _advisedStatus[studentId] = AdvisedStatus.advised;
    _notify(studentId, 'Lịch hẹn đã được xác nhận',
        'Lịch tư vấn với ${advisor.fullName} ngày ${date.day}/${date.month}/${date.year}, khung giờ $slot.');
    _notify(advisor.advisorId, 'Lịch hẹn mới',
        'Sinh viên ${student.fullName} đặt lịch tư vấn ngày ${date.day}/${date.month}/${date.year}, khung giờ $slot.');
    return _delay(appointment);
  }

  // TODO(API): GET /advisor/{id}/appointments?status=confirmed
  @override
  Future<List<AppointmentModel>> getPendingAppointments(String advisorId) async {
    return _delay(
        _appointments.where((a) => a.advisorId == advisorId).toList());
  }

  // TODO(API): GET /advisor/{id}/roadmap-aggregate — server tổng hợp báo cáo
  // nhu cầu môn học từ lộ trình SV (đã duyệt + chờ duyệt) để CVHT xem trước
  // khi gửi Nhà trường (endpoint 20). Trả RoadmapAggregate.
  @override
  Future<RoadmapAggregate> getRoadmapAggregate(String advisorId) async {
    final classIds = advisor.classNames;
    final scope = _students.where((s) => classIds.contains(s.className)).toList();
    final realByStudent = {for (final s in _submissions) s.studentId: s};

    final statusCounts = {
      'submitted': 0,
      'approved': 0,
      'rejected': 0,
      'notSubmitted': 0,
    };
    final riskCounts = {'red': 0, 'yellow': 0, 'green': 0};
    final demand = <String, _DemandAcc>{};
    var totalCredit = 0;

    for (final s in scope) {
      final riskKey = _riskKey(s.riskLevel);
      riskCounts[riskKey] = riskCounts[riskKey]! + 1;
      final plan = _planFor(s, realByStudent[s.studentId]);
      if (plan.courses.isEmpty) {
        statusCounts['notSubmitted'] = statusCounts['notSubmitted']! + 1;
        continue;
      }
      statusCounts[plan.status] = statusCounts[plan.status]! + 1;
      for (final pc in plan.courses) {
        final course = _courseById(pc.courseId);
        final acc = demand.putIfAbsent(pc.courseId, () => _DemandAcc(course));
        acc.total++;
        acc.byPriority[pc.priority] = (acc.byPriority[pc.priority] ?? 0) + 1;
        acc.byRisk[riskKey] = (acc.byRisk[riskKey] ?? 0) + 1;
        acc.byClass[s.className] = (acc.byClass[s.className] ?? 0) + 1;
        totalCredit += course.credits;
      }
    }

    final courseDemand = demand.values
        .map((a) => CourseDemand(
              courseId: a.course.courseId,
              courseName: a.course.courseName,
              credits: a.course.credits,
              totalDemand: a.total,
              byPriority: a.byPriority,
              byRisk: a.byRisk,
              byClass: a.byClass,
            ))
        .toList()
      ..sort((a, b) => b.totalDemand.compareTo(a.totalDemand));

    return _delay(RoadmapAggregate(
      reportId: 'RPT-$advisorId-$currentTermId',
      advisorId: advisorId,
      classIds: classIds,
      termId: currentTermId,
      termName: currentTermName,
      generatedAt: DateTime.now(),
      totalStudents: scope.length,
      roadmapStatus: statusCounts,
      riskDistribution: riskCounts,
      totalCreditDemand: totalCredit,
      courseDemand: courseDemand,
    ));
  }

  // TODO(API): POST /advisor/{id}/roadmap-aggregate/submit — backend ghi nhận
  // báo cáo, admin web đọc được (endpoint 21). Input RoadmapAggregate →
  // output {report_id, sent_at, received}.
  @override
  Future<AggregateSendResult> submitRoadmapAggregate(
      RoadmapAggregate aggregate) async {
    final sentAt = DateTime.now();
    return _delay(AggregateSendResult(
      reportId: aggregate.reportId,
      sentAt: sentAt,
      courseCount: aggregate.courseDemand.length,
      totalDemand:
          aggregate.courseDemand.fold(0, (sum, c) => sum + c.totalDemand),
    ));
  }

  // TODO(API): POST /notifications/send — input {audience: 'RED'|'NO_ROADMAP',
  // channels[], template_id, content} → server ghi inbox từng SV (endpoint 18)
  @override
  Future<SendBulkResult> sendBulkNotification({
    required String audience,
    required List<String> channels,
    required String templateId,
    required String content,
  }) async {
    final template = notificationTemplates
        .firstWhere((t) => t.templateId == templateId, orElse: () => notificationTemplates.first);
    final recipients = audience == 'RED'
        ? _students.where((s) => s.riskLevel == RiskLevel.red).toList()
        : _students.where((s) => !_hasSubmission(s.studentId)).toList();

    final log = <SendLogEntry>[];
    for (final s in recipients) {
      _notify(s.studentId, template.title, content);
      _advisedStatus.update(s.studentId,
          (v) => v == AdvisedStatus.approved ? v : AdvisedStatus.advised,
          ifAbsent: () => AdvisedStatus.advised);
      log.add(SendLogEntry(
          studentId: s.studentId,
          studentName: s.fullName,
          channels: channels));
    }
    return _delay(SendBulkResult(recipientCount: recipients.length, log: log));
  }

  // TODO(API): GET /users/{id}/notifications
  @override
  Future<List<NotificationItem>> getNotifications(String userId) async {
    return _delay(
        _notifications.where((n) => n.userId == userId).toList().reversed.toList());
  }

  // TODO(API): PUT /notifications/{id}/read
  @override
  Future<void> markNotificationRead(String notificationId) async {
    final index = _notifications.indexWhere((n) => n.id == notificationId);
    if (index != -1) _notifications[index].isRead = true;
  }

  // ---- Helpers (không phải endpoint) ----

  StudentModel _student(String studentId) {
    return _students.firstWhere((s) => s.studentId == studentId,
        orElse: () => throw Exception('Không tìm thấy sinh viên $studentId'));
  }

  bool _hasSubmission(String studentId) =>
      _submissions.any((s) => s.studentId == studentId);

  StudentDetailModel _detailOf(String studentId) {
    final student = _student(studentId);
    if (studentId != 'SV621001') {
      return StudentDetailModel(
        student: student,
        cpaHistory: [student.cpa, student.cpa, student.cpa, student.cpa, student.cpa],
        warningCount: student.riskLevel == RiskLevel.red ? 2 : 0,
        transcript: const [],
      );
    }
    final warningCount =
        RiskEngine.warningCountFromHistory(studentACpaHistory);
    return StudentDetailModel(
      student: student,
      cpaHistory: studentACpaHistory,
      warningCount: warningCount,
      transcript: studentATranscript,
    );
  }

  int _passedCredits(String studentId) {
    if (studentId != 'SV621001') return 60;
    return studentATranscript
        .where((e) => !e.isFailed)
        .fold(0, (sum, e) => sum + e.credits);
  }

  CurriculumCourse _courseById(String id) =>
      curriculum.firstWhere((c) => c.courseId == id);

  String _riskKey(RiskLevel level) => switch (level) {
        RiskLevel.red => 'red',
        RiskLevel.yellow => 'yellow',
        RiskLevel.green => 'green',
      };

  /// Seed xác định từ MSSV (băm chuỗi) — để dữ liệu sinh ra ổn định mỗi lần chạy.
  int _seedOf(String id) {
    var h = 7;
    for (final c in id.codeUnits) {
      h = (h * 31 + c) & 0x7fffffff;
    }
    return h;
  }

  /// Kế hoạch môn SV dự kiến đăng ký kỳ tới. Nếu có submission thật thì dùng
  /// đúng lựa chọn của SV; ngược lại sinh xác định theo mức rủi ro.
  /// TODO(API): server lấy từ lộ trình SV đã duyệt/chờ duyệt, không sinh giả.
  _Plan _planFor(StudentModel student, RoadmapSubmission? real) {
    if (real != null) {
      final status = switch (real.status) {
        SubmissionStatus.submitted => 'submitted',
        SubmissionStatus.approved => 'approved',
        SubmissionStatus.rejected => 'rejected',
      };
      return _Plan(
        status,
        [for (final id in real.selectedCourseIds) _PlannedCourse(id, 2)],
      );
    }
    if (student.studentId == 'SV621001') {
      return const _Plan('approved', [
        _PlannedCourse('INT1001', 1),
        _PlannedCourse('MAT1002', 1),
        _PlannedCourse('SOF1001', 3),
      ]);
    }

    final rng = Random(_seedOf(student.studentId));
    final count = switch (student.riskLevel) {
      RiskLevel.red => 3 + rng.nextInt(2),
      RiskLevel.yellow => 2 + rng.nextInt(2),
      RiskLevel.green => rng.nextInt(5) < 2 ? 1 : 0,
    };
    if (count == 0) return const _Plan('notSubmitted', []);

    // Pool có trọng số: môn kỳ sớm (nền tảng) dễ bị học lại hơn.
    final weighted = <String>[];
    for (final c in curriculum) {
      final w = max(1, 7 - c.frameworkSemester);
      for (var i = 0; i < w; i++) {
        weighted.add(c.courseId);
      }
    }
    weighted.shuffle(rng);
    final seen = <String>{};
    final chosen = <String>[];
    for (final id in weighted) {
      if (seen.add(id)) {
        chosen.add(id);
        if (chosen.length == count) break;
      }
    }

    final courses = <_PlannedCourse>[
      for (final id in chosen) _PlannedCourse(id, 1 + rng.nextInt(3)),
    ];
    if (student.riskLevel != RiskLevel.green &&
        !courses.any((c) => c.priority == 1)) {
      courses[0] = _PlannedCourse(courses[0].courseId, 1);
    }

    final r = rng.nextDouble();
    final status = r < 0.7 ? 'approved' : (r < 0.85 ? 'submitted' : 'rejected');
    return _Plan(status, courses);
  }

  List<StudentAlert> _buildAlerts(String studentId) {
    if (studentId != 'SV621001') return const [];
    return const [
      StudentAlert(
        title: 'Nợ môn tiên quyết',
        message:
            'Bạn đang nợ môn Lập trình C (môn tiên quyết). Hãy đăng ký học lại '
            'ở học kỳ tới để không bị nghẽn tiến độ các môn sau.',
      ),
      StudentAlert(
        title: 'Vượt ngưỡng tín chỉ nợ',
        message:
            'Bạn đang nợ 18 tín chỉ (ngưỡng cảnh báo: 15). Tính năng tự đăng ký '
            'môn học tạm khóa cho đến khi CVHT phê duyệt lộ trình.',
      ),
    ];
  }

  void _notify(String userId, String title, String body) {
    _notifications.add(NotificationItem(
      id: _nextId('NTF'),
      userId: userId,
      title: title,
      body: body,
      createdAt: DateTime.now(),
    ));
  }
}

/// Môn SV dự kiến đăng ký + mức ưu tiên (dựng báo cáo A5).
class _PlannedCourse {
  final String courseId;
  final int priority;
  const _PlannedCourse(this.courseId, this.priority);
}

/// Kế hoạch đăng ký của 1 SV: trạng thái lộ trình + danh sách môn.
class _Plan {
  final String status;
  final List<_PlannedCourse> courses;
  const _Plan(this.status, this.courses);
}

/// Bộ tích lũy nhu cầu theo từng môn.
class _DemandAcc {
  final CurriculumCourse course;
  int total = 0;
  final byPriority = <int, int>{};
  final byRisk = <String, int>{};
  final byClass = <String, int>{};
  _DemandAcc(this.course);
}
