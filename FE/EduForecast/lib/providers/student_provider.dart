import 'package:flutter/foundation.dart';

import '../core/engines/risk_engine.dart';
import '../core/engines/what_if_engine.dart';
import '../models/course_model.dart';
import '../models/risk_level.dart';
import '../models/service_models.dart';
import '../models/student_model.dart';
import '../services/data_service.dart';
import '../services/mock_data_service.dart';

/// State phía Sinh viên: S1 summary, S2 What-if, S3 roadmap + tick,
/// submission, notifications.
class StudentProvider extends ChangeNotifier {
  final DataService _service;
  String studentId = '';

  StudentModel? student;
  List<StudentAlert> alerts = [];
  List<SimCourse> currentCourses = [];
  List<double> assumedGrades = [];
  List<CourseSuggestion> roadmap = [];
  List<PrerequisiteNode> prerequisiteTree = [];
  List<TranscriptEntry> transcript = [];
  final Set<String> selectedCourseIds = {};
  RoadmapSubmission? submission;
  List<NotificationItem> notifications = [];

  double projectedCpa = 0;
  RiskLevel projectedRisk = RiskLevel.red;
  bool loading = false;
  String? error;

  StudentProvider({DataService? service})
      : _service = service ?? MockDataService();

  StudentProvider.forStudent(this.studentId, {DataService? service})
      : _service = service ?? MockDataService();

  int get unreadCount => notifications.where((n) => !n.isRead).length;

  Future<void> load(String id) async {
    studentId = id;
    loading = true;
    notifyListeners();
    try {
      final results = await Future.wait([
        _service.getStudentSummary(id),
        _service.getCurrentCourses(id),
        _service.getRecommendedCourses(id),
        _service.getMySubmission(id),
        _service.getNotifications(id),
        _service.getPrerequisiteTree(id),
        _service.getTranscriptHistory(id),
      ]);
      final (s, a) = results[0] as (StudentModel, List<StudentAlert>);
      student = s;
      alerts = a;
      currentCourses = results[1] as List<SimCourse>;
      roadmap = results[2] as List<CourseSuggestion>;
      submission = results[3] as RoadmapSubmission?;
      notifications = results[4] as List<NotificationItem>;
      prerequisiteTree = results[5] as List<PrerequisiteNode>;
      transcript = (results[6] as StudentDetailModel).transcript;

      assumedGrades = [for (final _ in currentCourses) 2.0];
      selectedCourseIds
        ..clear()
        ..addAll(submission?.selectedCourseIds ?? {});
      _simulate();
      loading = false;
      error = null;
    } catch (e) {
      loading = false;
      error = 'Không tải được dữ liệu: $e';
    }
    notifyListeners();
  }

  /// Real-time khi kéo slider S2.
  void setGrade(int index, double value) {
    if (index < 0 || index >= assumedGrades.length) return;
    assumedGrades[index] = value;
    _simulate();
    notifyListeners();
  }

  void _simulate() {
    if (student == null || currentCourses.isEmpty) return;
    projectedCpa = WhatIfEngine.simulate(
      cpa: student!.cpa,
      accumulatedCredits: student!.accumulatedCredits,
      courses: currentCourses,
      assumedGrades: assumedGrades,
    );
    projectedRisk = RiskEngine.fromProjectedCpa(projectedCpa);
  }

  /// Tick/bỏ tick môn trong S3.
  void toggleCourse(String courseId) {
    if (selectedCourseIds.contains(courseId)) {
      selectedCourseIds.remove(courseId);
    } else {
      selectedCourseIds.add(courseId);
    }
    notifyListeners();
  }

  bool get allSelected =>
      roadmap.isNotEmpty &&
      selectedCourseIds.length == roadmap.length;

  /// Chọn tất cả / bỏ chọn tất cả môn gợi ý (S3).
  void toggleSelectAll() {
    if (allSelected) {
      selectedCourseIds.clear();
    } else {
      selectedCourseIds
        ..clear()
        ..addAll(roadmap.map((c) => c.courseId));
    }
    notifyListeners();
  }

  Future<void> submitRoadmap() async {
    if (selectedCourseIds.isEmpty) return;
    submission = await _service.submitRoadmap(
        studentId, selectedCourseIds.toList());
    notifyListeners();
  }

  Future<void> refreshSubmission() async {
    submission = await _service.getMySubmission(studentId);
    notifyListeners();
  }

  Future<void> refreshNotifications() async {
    notifications = await _service.getNotifications(studentId);
    notifyListeners();
  }

  Future<void> markNotificationRead(String notificationId) async {
    await _service.markNotificationRead(notificationId);
    await refreshNotifications();
  }

  Future<void> createAppointment({
    required DateTime date,
    required String slot,
    required String note,
  }) async {
    await _service.createAppointment(
      studentId: studentId,
      date: date,
      slot: slot,
      note: note,
    );
    await refreshNotifications();
  }

  Future<void> refreshAll() async {
    await Future.wait([refreshSubmission(), refreshNotifications()]);
    final (s, _) = await _service.getStudentSummary(studentId);
    student = s;
    notifyListeners();
  }
}
