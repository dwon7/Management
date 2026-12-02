import 'package:flutter_test/flutter_test.dart';
import 'package:edu_forecast/core/engines/what_if_engine.dart';
import 'package:edu_forecast/models/course_model.dart';
import 'package:edu_forecast/services/mock_curriculum.dart';

void main() {
  group('WhatIfEngine — bộ số chuẩn SV621001 (business-rules.md mục 3.1)', () {
    // Engine nhận CPA đã làm tròn 1.42 (điểm thật 54/38 = 1.4211),
    // nên sai số ~0.001 so với tính tay bằng 54 điểm. Hiển thị làm tròn 2 số lẻ.
    test('CPA 1.42 + 2 học lại (A) + Kỹ năng mềm mới 2TC (A) → hiển thị 2.15', () {
      final result = WhatIfEngine.simulate(
        cpa: 1.42,
        accumulatedCredits: 38,
        courses: studentACurrentCourses,
        assumedGrades: [4.0, 4.0, 4.0],
      );
      expect(result, closeTo(2.149, 0.005));
    });

    test('Điểm F cũ bị thay thế: học lại từ F(0) lên A(4) tại 3TC tăng 12 điểm tử số, mẫu số giữ nguyên', () {
      final result = WhatIfEngine.simulate(
        cpa: 1.42,
        accumulatedCredits: 38,
        courses: [
          const SimCourse(
              courseId: 'INT1001',
              courseName: 'Lập trình C',
              credits: 3,
              isRetake: true,
              oldGrade: 0.0),
        ],
        assumedGrades: [4.0],
      );
      // (53.96 + 12) / 38 = 1.7358
      expect(result, closeTo(1.7358, 0.005));
    });

    test('Môn mới cộng dồn cả tử số lẫn mẫu số', () {
      final result = WhatIfEngine.simulate(
        cpa: 1.42,
        accumulatedCredits: 38,
        courses: [
          const SimCourse(courseId: 'SOF1001', courseName: 'Kỹ năng mềm', credits: 2),
        ],
        assumedGrades: [4.0],
      );
      // (53.96 + 8) / 40 = 1.549
      expect(result, closeTo(1.549, 0.005));
    });

    test('Học lại môn D (không phải F): điểm cũ bị trừ đúng', () {
      final result = WhatIfEngine.simulate(
        cpa: 2.0,
        accumulatedCredits: 40,
        courses: [
          const SimCourse(
              courseId: 'X',
              courseName: 'Môn học lại điểm D',
              credits: 3,
              isRetake: true,
              oldGrade: 1.0),
        ],
        assumedGrades: [4.0],
      );
      // (80 - 3 + 12) / 40 = 2.225
      expect(result, closeTo(2.225, 0.005));
    });

    test('Slider 0 điểm môn mới kéo CPA xuống', () {
      final result = WhatIfEngine.simulate(
        cpa: 1.42,
        accumulatedCredits: 38,
        courses: studentACurrentCourses,
        assumedGrades: [0.0, 0.0, 0.0],
      );
      // 53.96 / 40 = 1.349
      expect(result, closeTo(1.349, 0.005));
    });
  });
}
