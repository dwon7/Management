import '../../models/course_model.dart';
import '../../models/risk_level.dart';

/// Thuật toán gợi ý lộ trình — docs/business-rules.md mục 2.
/// P1: môn F chặn môn chưa học. P2: môn đúng khung, đủ tiên quyết.
/// P3: môn F không chặn (học lại giảm nợ). Khống chế TC theo mức rủi ro.
class RoadmapEngine {
  static const _creditCaps = {
    RiskLevel.red: 15,
    RiskLevel.yellow: 18,
    RiskLevel.green: 22,
  };

  static List<CourseSuggestion> recommend({
    required List<TranscriptEntry> transcript,
    required List<CurriculumCourse> curriculum,
    required RiskLevel riskLevel,
  }) {
    final taken = <String, TranscriptEntry>{};
    for (final e in transcript) {
      taken[e.courseId] = e;
    }

    final priority1 = <CourseSuggestion>[];
    final priority2 = <CourseSuggestion>[];
    final priority3 = <CourseSuggestion>[];

    for (final course in curriculum) {
      final entry = taken[course.courseId];
      if (entry != null && !entry.isFailed) continue;

      if (entry != null && entry.isFailed) {
        // Môn F mà tiên quyết của chính nó còn nợ → chưa thể học lại ngay,
        // hiển thị ở cây tiên quyết (locked) thay vì gợi ý.
        final retakeable = course.prerequisites
            .every((p) => taken[p] != null && !taken[p]!.isFailed);
        if (!retakeable) continue;
        if (_blocksUntaken(course.courseId, curriculum, taken)) {
          priority1.add(_suggest(course, 1,
              'Môn nợ chặn môn tiên quyết — bắt buộc học lại để mở khóa'));
        } else {
          priority3.add(
              _suggest(course, 3, 'Học lại để giảm tín chỉ nợ, nâng CPA'));
        }
        continue;
      }

      final prerequisitesPassed = course.prerequisites
          .every((p) => taken[p] != null && !taken[p]!.isFailed);
      if (!prerequisitesPassed) continue;
      if (course.frameworkSemester <= 5) {
        priority2.add(_suggest(course, 2, 'Môn bắt buộc đúng khung đào tạo'));
      }
    }

    final cap = _creditCaps[riskLevel]!;
    final result = <CourseSuggestion>[];
    var total = 0;
    for (final s in [...priority1, ...priority2, ...priority3]) {
      if (total + s.credits > cap) continue;
      result.add(s);
      total += s.credits;
    }
    return result;
  }

  static bool _blocksUntaken(
    String courseId,
    List<CurriculumCourse> curriculum,
    Map<String, TranscriptEntry> taken,
  ) {
    return curriculum.any((c) =>
        c.prerequisites.contains(courseId) && !taken.containsKey(c.courseId));
  }

  static CourseSuggestion _suggest(CurriculumCourse course, int priority, String reason) {
    return CourseSuggestion(
      courseId: course.courseId,
      courseName: course.courseName,
      credits: course.credits,
      priorityLevel: priority,
      reason: reason,
    );
  }

  /// Trạng thái từng môn cho tab "Cây môn học Tiên quyết".
  static List<PrerequisiteNode> prerequisiteTree({
    required List<TranscriptEntry> transcript,
    required List<CurriculumCourse> curriculum,
  }) {
    final taken = <String, TranscriptEntry>{};
    for (final e in transcript) {
      taken[e.courseId] = e;
    }
    return curriculum.map((course) {
      final entry = taken[course.courseId];
      if (entry == null) {
        final unlocked = course.prerequisites
            .every((p) => taken[p] != null && !taken[p]!.isFailed);
        return PrerequisiteNode(
          course: course,
          status: unlocked ? 'available' : 'locked',
        );
      }
      return PrerequisiteNode(
        course: course,
        status: entry.isFailed ? 'failed' : 'passed',
      );
    }).toList();
  }
}
