import '../../models/course_model.dart';

/// Mô phỏng What-if — docs/business-rules.md mục 3.
/// Môn học lại THAY THẾ điểm cũ: bỏ đóng góp điểm cũ, cộng điểm giả định,
/// KHÔNG cộng thêm TC (đã nằm trong TC tích lũy).
class WhatIfEngine {
  /// [cpa], [accumulatedCredits]: chỉ số hiện tại.
  /// [courses]: danh sách môn kỳ hiện tại kèm điểm giả định.
  static double simulate({
    required double cpa,
    required int accumulatedCredits,
    required List<SimCourse> courses,
    required List<double> assumedGrades,
  }) {
    var numerator = cpa * accumulatedCredits;
    var denominator = accumulatedCredits + 0.0;

    for (var i = 0; i < courses.length; i++) {
      final course = courses[i];
      final grade = assumedGrades[i];
      if (course.isRetake) {
        numerator -= course.oldGrade * course.credits;
        numerator += grade * course.credits;
      } else {
        numerator += grade * course.credits;
        denominator += course.credits;
      }
    }
    return denominator == 0 ? 0 : numerator / denominator;
  }
}
