import 'risk_level.dart';
import 'student_model.dart';

class CurriculumCourse {
  final String courseId;
  final String courseName;
  final int credits;
  final int frameworkSemester;
  final List<String> prerequisites;

  const CurriculumCourse({
    required this.courseId,
    required this.courseName,
    required this.credits,
    required this.frameworkSemester,
    this.prerequisites = const [],
  });
}

class TranscriptEntry {
  final String courseId;
  final int credits;
  final double grade;
  final int semester;

  const TranscriptEntry({
    required this.courseId,
    required this.credits,
    required this.grade,
    required this.semester,
  });

  bool get isFailed => grade < 1.0;
}

class CourseSuggestion {
  final String courseId;
  final String courseName;
  final int credits;
  final int priorityLevel;
  final String reason;

  const CourseSuggestion({
    required this.courseId,
    required this.courseName,
    required this.credits,
    required this.priorityLevel,
    required this.reason,
  });
}

class SimCourse {
  final String courseId;
  final String courseName;
  final int credits;
  final bool isRetake;
  final double oldGrade;

  const SimCourse({
    required this.courseId,
    required this.courseName,
    required this.credits,
    this.isRetake = false,
    this.oldGrade = 0,
  });
}

class PrerequisiteNode {
  final CurriculumCourse course;
  final String status;

  const PrerequisiteNode({required this.course, required this.status});
}

class RoadmapSubmission {
  final String submissionId;
  final String studentId;
  final List<String> selectedCourseIds;
  final SubmissionStatus status;
  final String rejectNote;
  final String studentName;

  const RoadmapSubmission({
    required this.submissionId,
    required this.studentId,
    required this.selectedCourseIds,
    required this.status,
    this.rejectNote = '',
    this.studentName = '',
  });

  RoadmapSubmission copyWith({SubmissionStatus? status, String? rejectNote}) {
    return RoadmapSubmission(
      submissionId: submissionId,
      studentId: studentId,
      selectedCourseIds: selectedCourseIds,
      status: status ?? this.status,
      rejectNote: rejectNote ?? this.rejectNote,
      studentName: studentName,
    );
  }
}

enum SubmissionStatus { submitted, approved, rejected }

class StudentDetailModel {
  final StudentModel student;
  final List<double> cpaHistory;
  final int warningCount;
  final List<TranscriptEntry> transcript;
  final RoadmapSubmission? submission;

  const StudentDetailModel({
    required this.student,
    required this.cpaHistory,
    required this.warningCount,
    required this.transcript,
    this.submission,
  });
}

class RiskFactor {
  final String key;
  final String label;
  final int score;
  final bool isTrigger;

  const RiskFactor({
    required this.key,
    required this.label,
    required this.score,
    required this.isTrigger,
  });
}

const riskLevelName = {
  RiskLevel.red: 'Đỏ',
  RiskLevel.yellow: 'Vàng',
  RiskLevel.green: 'Xanh',
};
