import 'package:flutter_test/flutter_test.dart';
import 'package:edu_forecast/core/engines/roadmap_engine.dart';
import 'package:edu_forecast/models/course_model.dart';
import 'package:edu_forecast/models/risk_level.dart';
import 'package:edu_forecast/services/mock_curriculum.dart';

void main() {
  group('RoadmapEngine.recommend — SV621001, mức Đỏ, cap 15 TC', () {
    final suggestions = RoadmapEngine.recommend(
      transcript: studentATranscript,
      curriculum: curriculum,
      riskLevel: RiskLevel.red,
    );

    test('P1 = 2 môn F học lại được + chặn môn chưa học (Lập trình C, Toán 2)', () {
      final p1 = suggestions.where((s) => s.priorityLevel == 1).toList();
      expect(p1.map((s) => s.courseId).toSet(), {'INT1001', 'MAT1002'});
    });

    test('P2 = CSDL + Kỹ năng mềm (đủ tiên quyết, đúng khung)', () {
      final p2 = suggestions.where((s) => s.priorityLevel == 2).toList();
      expect(p2.map((s) => s.courseId).toSet(), {'INT1004', 'SOF1001'});
    });

    test('P3 = Tiếng Anh 2 (F không chặn ai, học lại được)', () {
      final p3 = suggestions.where((s) => s.priorityLevel == 3).toList();
      expect(p3.map((s) => s.courseId).toSet(), {'ENG1002'});
    });

    test('Tổng TC gợi ý = 14, không vượt cap 15 của mức Đỏ', () {
      final total = suggestions.fold(0, (sum, s) => sum + s.credits);
      expect(total, 14);
    });

    test('Môn nghẽn (OOP — tiên quyết Lập trình C bị F) bị loại', () {
      expect(suggestions.where((s) => s.courseId == 'INT1002'), isEmpty);
    });

    test('Môn F còn nợ tiên quyết (CTTĐ, HĐH, Mạng) không thể học lại ngay → loại', () {
      expect(suggestions.where((s) => s.courseId == 'INT1003'), isEmpty);
      expect(suggestions.where((s) => s.courseId == 'INT2002'), isEmpty);
      expect(suggestions.where((s) => s.courseId == 'INT2001'), isEmpty);
    });
  });

  group('RoadmapEngine.recommend — mức Xanh, cap 22 TC', () {
    test('Sinh viên qua hết kỳ 1-4 → gợi ý đúng môn khung kỳ 5 còn trống', () {
      final transcript = [
        for (final c in curriculum.where((c) => c.frameworkSemester <= 4))
          TranscriptEntry(
              courseId: c.courseId, credits: c.credits, grade: 3.0, semester: 1),
      ];
      final suggestions = RoadmapEngine.recommend(
        transcript: transcript,
        curriculum: curriculum,
        riskLevel: RiskLevel.green,
      );
      final total = suggestions.fold(0, (sum, s) => sum + s.credits);
      expect(total, lessThanOrEqualTo(22));
      // Kỳ 6 (INT3001, INT3002) không gợi ý cho kỳ kế tiếp; MAT2001 đã học (khung kỳ 3).
      expect(suggestions.map((s) => s.courseId).toSet(),
          {'INT2003', 'SOF1001'});
    });
  });

  group('RoadmapEngine.prerequisiteTree', () {
    test('OOP locked vì Lập trình C bị F; Kỹ năng mềm available', () {
      final tree = RoadmapEngine.prerequisiteTree(
        transcript: studentATranscript,
        curriculum: curriculum,
      );
      final status = {for (final n in tree) n.course.courseId: n.status};
      expect(status['INT1002'], 'locked');
      expect(status['INT1001'], 'failed');
      expect(status['PHI1001'], 'passed');
      expect(status['SOF1001'], 'available');
    });
  });
}
