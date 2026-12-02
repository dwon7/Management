import 'package:dio/dio.dart';

import '../config/api_config.dart';
import '../models/course_model.dart';
import '../models/risk_level.dart';
import '../models/service_models.dart';
import '../models/student_model.dart';
import 'data_service.dart';

/// Bản triển khai [DataService] gọi backend thật (HongHaDSS.API, module mobile
/// EduForecast — BE/HongHaDSS/HongHaDSS.API/Controllers/Mobile). Mỗi method ứng với
/// đúng 1 endpoint trong docs/api-contracts.md, thay cho dữ liệu giả lập của
/// [MockDataService] (xem comment `// TODO(API)` gốc tại từng method bên đó).
class ApiDataService implements DataService {
  final Dio _dio;

  ApiDataService({Dio? dio})
      : _dio = dio ??
            Dio(BaseOptions(
              baseUrl: ApiConfig.baseUrl,
              connectTimeout: const Duration(seconds: 10),
              receiveTimeout: const Duration(seconds: 10),
            ));

  Never _rethrow(DioException e) {
    final data = e.response?.data;
    final message = data is Map && data['message'] != null
        ? data['message'].toString()
        : (e.message ?? 'Lỗi kết nối tới máy chủ');
    throw Exception(message);
  }

  // TODO(API): POST /auth/login
  @override
  Future<(UserRole, String)> login(String username, String password) async {
    try {
      final res = await _dio.post('/auth/login', data: {
        'username': username,
        'password': password,
      });
      final role = res.data['role'] == 'STUDENT' ? UserRole.student : UserRole.advisor;
      return (role, res.data['userId'] as String);
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): GET /students/{id}/summary
  @override
  Future<(StudentModel, List<StudentAlert>)> getStudentSummary(String studentId) async {
    try {
      final res = await _dio.get('/students/$studentId/summary');
      final student = _studentFromJson(res.data['student']);
      final alerts = (res.data['alerts'] as List)
          .map((a) => StudentAlert(title: a['title'], message: a['message']))
          .toList();
      return (student, alerts);
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): GET /students/{id}/current-courses
  @override
  Future<List<SimCourse>> getCurrentCourses(String studentId) async {
    try {
      final res = await _dio.get('/students/$studentId/current-courses');
      return (res.data as List)
          .map((c) => SimCourse(
                courseId: c['courseId'],
                courseName: c['courseName'],
                credits: c['credits'],
                isRetake: c['isRetake'] ?? false,
                oldGrade: (c['oldGrade'] as num?)?.toDouble() ?? 0,
              ))
          .toList();
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): GET /students/{id}/roadmap
  @override
  Future<List<CourseSuggestion>> getRecommendedCourses(String studentId) async {
    try {
      final res = await _dio.get('/students/$studentId/roadmap');
      return (res.data as List).map((e) => _suggestionFromJson(e as Map<String, dynamic>)).toList();
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): GET /students/{id}/prerequisite-tree
  @override
  Future<List<PrerequisiteNode>> getPrerequisiteTree(String studentId) async {
    try {
      final res = await _dio.get('/students/$studentId/prerequisite-tree');
      return (res.data as List)
          .map((n) => PrerequisiteNode(
                course: _curriculumCourseFromJson(n['course']),
                status: n['status'],
              ))
          .toList();
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): GET /students/{id}/transcript
  @override
  Future<StudentDetailModel> getTranscriptHistory(String studentId) => getStudentDetail(studentId);

  // TODO(API): POST /roadmap/{studentId}/submit
  @override
  Future<RoadmapSubmission> submitRoadmap(String studentId, List<String> courseIds) async {
    try {
      final res = await _dio.post('/roadmap/$studentId/submit', data: {'courseIds': courseIds});
      return _submissionFromJson(res.data);
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): GET /students/{id}/roadmap/submission
  @override
  Future<RoadmapSubmission?> getMySubmission(String studentId) async {
    try {
      final res = await _dio.get('/students/$studentId/roadmap-submission');
      if (res.statusCode == 204 || res.data == null) return null;
      return _submissionFromJson(res.data);
    } on DioException catch (e) {
      if (e.response?.statusCode == 204) return null;
      _rethrow(e);
    }
  }

  // TODO(API): GET /advisor/{id}/submissions?status=submitted
  @override
  Future<List<RoadmapSubmission>> getPendingSubmissions(String advisorId) async {
    try {
      final res = await _dio.get('/advisor/$advisorId/submissions');
      return (res.data as List).map((e) => _submissionFromJson(e as Map<String, dynamic>)).toList();
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): POST /roadmap/submissions/{id}/approve
  @override
  Future<void> approveSubmission(String submissionId) async {
    try {
      await _dio.post('/roadmap/submissions/$submissionId/approve');
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): POST /roadmap/submissions/{id}/reject
  @override
  Future<void> rejectSubmission(String submissionId, String note) async {
    try {
      await _dio.post('/roadmap/submissions/$submissionId/reject', data: {'note': note});
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): GET /classes/{id}/students
  @override
  Future<List<StudentModel>> getStudentsByClass(String classId) async {
    try {
      final res = await _dio.get('/classes/$classId/students');
      return (res.data as List).map((e) => _studentFromJson(e as Map<String, dynamic>)).toList();
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): GET /students/{id}/detail
  @override
  Future<StudentDetailModel> getStudentDetail(String studentId) async {
    try {
      final res = await _dio.get('/students/$studentId/detail');
      return _detailFromJson(res.data);
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): GET /students/{id}/risk-factors
  @override
  Future<List<RiskFactor>> getRiskFactors(String studentId) async {
    try {
      final res = await _dio.get('/students/$studentId/risk-factors');
      return (res.data as List)
          .map((f) => RiskFactor(key: f['key'], label: f['label'], score: f['score'], isTrigger: f['isTrigger']))
          .toList();
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): POST /appointments
  @override
  Future<AppointmentModel> createAppointment({
    required String studentId,
    required DateTime date,
    required String slot,
    required String note,
  }) async {
    try {
      final res = await _dio.post('/appointments', data: {
        'studentId': studentId,
        'date': date.toIso8601String(),
        'slot': slot,
        'note': note,
      });
      return _appointmentFromJson(res.data);
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): GET /advisor/{id}/appointments?status=confirmed
  @override
  Future<List<AppointmentModel>> getPendingAppointments(String advisorId) async {
    try {
      final res = await _dio.get('/advisor/$advisorId/appointments');
      return (res.data as List).map((e) => _appointmentFromJson(e as Map<String, dynamic>)).toList();
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): GET /advisor/{id}/roadmap-aggregate
  @override
  Future<RoadmapAggregate> getRoadmapAggregate(String advisorId) async {
    try {
      final res = await _dio.get('/advisor/$advisorId/roadmap-aggregate');
      return _aggregateFromJson(res.data);
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): POST /advisor/{id}/roadmap-aggregate/submit
  @override
  Future<AggregateSendResult> submitRoadmapAggregate(RoadmapAggregate aggregate) async {
    try {
      final res = await _dio.post('/advisor/${aggregate.advisorId}/roadmap-aggregate/submit', data: {
        'reportId': aggregate.reportId,
        'termId': aggregate.termId,
        'classIds': aggregate.classIds,
      });
      return AggregateSendResult(
        reportId: res.data['reportId'],
        sentAt: DateTime.parse(res.data['sentAt']),
        courseCount: res.data['courseCount'],
        totalDemand: res.data['totalDemand'],
      );
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): POST /notifications/send
  @override
  Future<SendBulkResult> sendBulkNotification({
    required String audience,
    required List<String> channels,
    required String templateId,
    required String content,
  }) async {
    try {
      final res = await _dio.post('/notifications/send', data: {
        'audience': audience,
        'channels': channels,
        'templateId': templateId,
        'content': content,
      });
      final log = (res.data['log'] as List)
          .map((l) => SendLogEntry(
                studentId: l['studentId'],
                studentName: l['studentName'],
                channels: List<String>.from(l['channels']),
              ))
          .toList();
      return SendBulkResult(recipientCount: res.data['recipientCount'], log: log);
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): GET /users/{id}/notifications
  @override
  Future<List<NotificationItem>> getNotifications(String userId) async {
    try {
      final res = await _dio.get('/users/$userId/notifications');
      return (res.data as List)
          .map((n) => NotificationItem(
                id: n['id'],
                userId: n['userId'],
                title: n['title'],
                body: n['body'],
                createdAt: DateTime.parse(n['createdAt']),
                isRead: n['isRead'] ?? false,
              ))
          .toList();
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // TODO(API): PUT /notifications/{id}/read
  @override
  Future<void> markNotificationRead(String notificationId) async {
    try {
      await _dio.put('/notifications/$notificationId/read');
    } on DioException catch (e) {
      _rethrow(e);
    }
  }

  // ---------------- JSON mapping helpers ----------------

  StudentModel _studentFromJson(Map<String, dynamic> j) => StudentModel(
        studentId: j['studentId'],
        fullName: j['fullName'],
        className: j['className'],
        major: j['major'],
        cpa: (j['cpa'] as num).toDouble(),
        gpaLastSemester: (j['gpaLastSemester'] as num).toDouble(),
        debtCredits: j['debtCredits'],
        accumulatedCredits: j['accumulatedCredits'],
        riskLevel: RiskLevel.fromString(j['riskLevel']),
        isRegistrationLocked: j['isRegistrationLocked'],
        advisedStatus: _advisedStatusFromString(j['advisedStatus']),
        lmsAttendanceRate: (j['lmsAttendanceRate'] as num).toDouble(),
      );

  AdvisedStatus _advisedStatusFromString(String? v) => switch (v) {
        'APPROVED' => AdvisedStatus.approved,
        'ADVISED' => AdvisedStatus.advised,
        _ => AdvisedStatus.none,
      };

  CourseSuggestion _suggestionFromJson(Map<String, dynamic> c) => CourseSuggestion(
        courseId: c['courseId'],
        courseName: c['courseName'],
        credits: c['credits'],
        priorityLevel: c['priorityLevel'],
        reason: c['reason'],
      );

  CurriculumCourse _curriculumCourseFromJson(Map<String, dynamic> c) => CurriculumCourse(
        courseId: c['courseId'],
        courseName: c['courseName'],
        credits: c['credits'],
        frameworkSemester: c['frameworkSemester'],
        prerequisites: List<String>.from(c['prerequisites'] ?? const []),
      );

  TranscriptEntry _transcriptFromJson(Map<String, dynamic> t) => TranscriptEntry(
        courseId: t['courseId'],
        credits: t['credits'],
        grade: (t['grade'] as num).toDouble(),
        semester: t['semester'],
      );

  RoadmapSubmission _submissionFromJson(Map<String, dynamic> s) => RoadmapSubmission(
        submissionId: s['submissionId'],
        studentId: s['studentId'],
        selectedCourseIds: List<String>.from(s['selectedCourseIds'] ?? const []),
        status: switch (s['status']) {
          'approved' => SubmissionStatus.approved,
          'rejected' => SubmissionStatus.rejected,
          _ => SubmissionStatus.submitted,
        },
        rejectNote: s['rejectNote'] ?? '',
        studentName: s['studentName'] ?? '',
      );

  StudentDetailModel _detailFromJson(Map<String, dynamic> d) => StudentDetailModel(
        student: _studentFromJson(d['student']),
        cpaHistory: (d['cpaHistory'] as List).map((v) => (v as num).toDouble()).toList(),
        warningCount: d['warningCount'],
        transcript: (d['transcript'] as List).map((e) => _transcriptFromJson(e as Map<String, dynamic>)).toList(),
        submission: d['submission'] == null ? null : _submissionFromJson(d['submission']),
      );

  AppointmentModel _appointmentFromJson(Map<String, dynamic> a) => AppointmentModel(
        appointmentId: a['appointmentId'],
        studentId: a['studentId'],
        studentName: a['studentName'],
        advisorId: a['advisorId'],
        date: DateTime.parse(a['date']),
        slot: a['slot'],
        note: a['note'] ?? '',
      );

  Map<int, int> _intMapFromJson(Map<String, dynamic>? j) =>
      {for (final e in (j ?? const {}).entries) int.parse(e.key): e.value as int};

  Map<String, int> _stringMapFromJson(Map<String, dynamic>? j) =>
      {for (final e in (j ?? const {}).entries) e.key: e.value as int};

  RoadmapAggregate _aggregateFromJson(Map<String, dynamic> j) => RoadmapAggregate(
        reportId: j['reportId'],
        advisorId: j['advisorId'],
        classIds: List<String>.from(j['classIds'] ?? const []),
        termId: j['termId'],
        termName: j['termName'],
        generatedAt: DateTime.parse(j['generatedAt']),
        totalStudents: j['totalStudents'],
        roadmapStatus: _stringMapFromJson(j['roadmapStatus']),
        riskDistribution: _stringMapFromJson(j['riskDistribution']),
        totalCreditDemand: j['totalCreditDemand'],
        courseDemand: (j['courseDemand'] as List)
            .map((c) => CourseDemand(
                  courseId: c['courseId'],
                  courseName: c['courseName'],
                  credits: c['credits'],
                  totalDemand: c['totalDemand'],
                  byPriority: _intMapFromJson(c['byPriority']),
                  byRisk: _stringMapFromJson(c['byRisk']),
                  byClass: _stringMapFromJson(c['byClass']),
                ))
            .toList(),
      );
}
