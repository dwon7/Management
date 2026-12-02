import 'package:flutter/foundation.dart';

import '../models/course_model.dart';
import '../models/risk_level.dart';
import '../models/service_models.dart';
import '../models/student_model.dart';
import '../services/data_service.dart';
import '../services/mock_data_service.dart';

enum RiskFilter { all, red, yellow, debt }

/// State phía CVHT: A1 danh sách lớp, A2 filter/search, A3 chi tiết + duyệt,
/// A4 gửi thông báo, lịch hẹn, notifications.
class AdvisorProvider extends ChangeNotifier {
  final DataService _service;
  String advisorId = '';

  String classId = 'ALL';
  String searchQuery = '';
  RiskFilter filter = RiskFilter.all;

  List<StudentModel> students = [];
  List<RoadmapSubmission> pendingSubmissions = [];
  List<AppointmentModel> appointments = [];
  List<NotificationItem> notifications = [];

  StudentDetailModel? selectedDetail;
  List<RiskFactor> riskFactors = [];
  List<CourseSuggestion> selectedRecommendations = [];
  List<PrerequisiteNode> selectedTree = [];

  // A5 — Báo cáo tổng hợp gửi Nhà trường.
  RoadmapAggregate? aggregate;
  bool loadingAggregate = false;
  DateTime? aggregateSentAt;

  bool loading = false;
  String? error;

  AdvisorProvider({DataService? service})
      : _service = service ?? MockDataService();

  AdvisorProvider.forAdvisor(this.advisorId, {DataService? service})
      : _service = service ?? MockDataService();

  int get unreadCount => notifications.where((n) => !n.isRead).length;

  int countByRisk(RiskLevel level) =>
      students.where((s) => s.riskLevel == level).length;

  List<StudentModel> get filteredStudents {
    var list = students;
    if (filter == RiskFilter.red) {
      list = list.where((s) => s.riskLevel == RiskLevel.red).toList();
    } else if (filter == RiskFilter.yellow) {
      list = list.where((s) => s.riskLevel == RiskLevel.yellow).toList();
    } else if (filter == RiskFilter.debt) {
      list = list.where((s) => s.debtCredits > 15).toList();
    }
    if (searchQuery.isNotEmpty) {
      final q = searchQuery.toLowerCase();
      list = list
          .where((s) =>
              s.fullName.toLowerCase().contains(q) ||
              s.studentId.toLowerCase().contains(q))
          .toList();
    }
    return list;
  }

  Future<void> load(String id) async {
    advisorId = id;
    loading = true;
    notifyListeners();
    try {
      final results = await Future.wait([
        _service.getStudentsByClass(classId),
        _service.getPendingSubmissions(id),
        _service.getPendingAppointments(id),
        _service.getNotifications(id),
      ]);
      students = results[0] as List<StudentModel>;
      pendingSubmissions = results[1] as List<RoadmapSubmission>;
      appointments = results[2] as List<AppointmentModel>;
      notifications = results[3] as List<NotificationItem>;
      loading = false;
      error = null;
    } catch (e) {
      loading = false;
      error = 'Không tải được dữ liệu: $e';
    }
    notifyListeners();
  }

  Future<void> setClass(String id) async {
    classId = id;
    students = await _service.getStudentsByClass(id);
    notifyListeners();
  }

  void setFilter(RiskFilter value) {
    filter = value;
    notifyListeners();
  }

  void setSearch(String value) {
    searchQuery = value;
    notifyListeners();
  }

  Future<void> selectStudent(String studentId) async {
    final results = await Future.wait([
      _service.getStudentDetail(studentId),
      _service.getRiskFactors(studentId),
      _service.getRecommendedCourses(studentId),
      _service.getPrerequisiteTree(studentId),
    ]);
    selectedDetail = results[0] as StudentDetailModel;
    riskFactors = results[1] as List<RiskFactor>;
    selectedRecommendations = results[2] as List<CourseSuggestion>;
    selectedTree = results[3] as List<PrerequisiteNode>;
    notifyListeners();
  }

  Future<void> approveSubmission(String submissionId) async {
    await _service.approveSubmission(submissionId);
    await _reloadStudentsAndSubmissions();
  }

  Future<void> rejectSubmission(String submissionId, String note) async {
    await _service.rejectSubmission(submissionId, note);
    await _reloadStudentsAndSubmissions();
  }

  Future<SendBulkResult> sendBulkNotification({
    required String audience,
    required List<String> channels,
    required String templateId,
    required String content,
  }) async {
    final result = await _service.sendBulkNotification(
      audience: audience,
      channels: channels,
      templateId: templateId,
      content: content,
    );
    await _reloadStudentsAndSubmissions();
    await refreshNotifications();
    return result;
  }

  Future<void> refreshNotifications() async {
    notifications = await _service.getNotifications(advisorId);
    notifyListeners();
  }

  /// A5 — tải báo cáo tổng hợp (xem trước trước khi gửi).
  Future<void> loadAggregate() async {
    loadingAggregate = true;
    notifyListeners();
    aggregate = await _service.getRoadmapAggregate(advisorId);
    loadingAggregate = false;
    notifyListeners();
  }

  /// A5 — gửi báo cáo tổng hợp lên Nhà trường (admin web).
  Future<AggregateSendResult> sendAggregate() async {
    final result = await _service.submitRoadmapAggregate(aggregate!);
    aggregateSentAt = result.sentAt;
    notifyListeners();
    return result;
  }

  Future<void> _reloadStudentsAndSubmissions() async {
    final results = await Future.wait([
      _service.getStudentsByClass(classId),
      _service.getPendingSubmissions(advisorId),
    ]);
    students = results[0] as List<StudentModel>;
    pendingSubmissions = results[1] as List<RoadmapSubmission>;
    notifyListeners();
  }
}
