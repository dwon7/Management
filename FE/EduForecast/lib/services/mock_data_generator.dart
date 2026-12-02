import 'dart:math';

import '../core/engines/risk_engine.dart';
import '../models/risk_level.dart';
import '../models/student_model.dart';

/// Sinh procedural 70 SV (seed cố định): K62A 35 + K62B 35,
/// phân bổ 8 Đỏ / 16 Vàng / 46 Xanh. riskLevel tính bằng RiskEngine
/// (server-side mock) để nhất quán logic.
class MockDataGenerator {
  static List<StudentModel> generate() {
    final random = Random(621001);
    final students = <StudentModel>[];

    // SV621001 — nhân vật chính, số liệu theo business-rules.md mục 3.1.
    students.add(StudentModel(
      studentId: 'SV621001',
      fullName: 'Nguyễn Văn A',
      className: 'CNTT K62A',
      major: 'Công nghệ Thông tin',
      cpa: 1.42,
      gpaLastSemester: 1.10,
      debtCredits: 18,
      accumulatedCredits: 38,
      riskLevel: RiskLevel.red,
      isRegistrationLocked: true,
      lmsAttendanceRate: 62,
    ));

    final rest = <(RiskLevel, int)>[
      for (var i = 0; i < 7; i++) (RiskLevel.red, 3),
      for (var i = 0; i < 16; i++) (RiskLevel.yellow, 2),
      for (var i = 0; i < 46; i++) (RiskLevel.green, 1),
    ]..shuffle(random);

    var seq = 2;
    for (final (level, _) in rest) {
      final isK62A = students.where((s) => s.className == 'CNTT K62A').length < 35;
      final className = isK62A ? 'CNTT K62A' : 'CNTT K62B';
      students.add(_makeStudent(
          'SV6210${seq.toString().padLeft(3, '0')}', className, level, random));
      seq++;
    }
    return students;
  }

  static StudentModel _makeStudent(
      String id, String className, RiskLevel level, Random random) {
    double cpa;
    int debt;
    int warningCount;
    double lms;
    int attempted;

    switch (level) {
      case RiskLevel.red:
        cpa = 0.8 + random.nextDouble() * 0.65; // 0.8 - 1.45
        debt = 10 + random.nextInt(11); // 10 - 20
        warningCount = 2 + random.nextInt(3);
        lms = 45 + random.nextDouble() * 30;
        attempted = 30 + random.nextInt(16); // 30 - 45
        break;
      case RiskLevel.yellow:
        // ponytail: nửa dưới 1.5-1.99, nửa trên CPA >= 2.0 nhưng chậm tiến độ
        if (random.nextBool()) {
          cpa = 1.5 + random.nextDouble() * 0.49;
          warningCount = 1;
          attempted = 45 + random.nextInt(11);
        } else {
          cpa = 2.0 + random.nextDouble() * 0.4;
          warningCount = 0;
          attempted = 40 + random.nextInt(11); // chậm tiến độ: ít TC đã học
        }
        debt = 1 + random.nextInt(8);
        lms = 65 + random.nextDouble() * 20;
        break;
      case RiskLevel.green:
        cpa = 2.2 + random.nextDouble() * 1.4;
        debt = random.nextInt(5);
        warningCount = 0;
        lms = 85 + random.nextDouble() * 15;
        attempted = 60 + random.nextInt(21); // 60 - 80, đúng tiến độ
        break;
    }

    final computed = RiskEngine.calculate(
      cpa: cpa,
      debtCredits: debt,
      warningCount: warningCount,
      failedPrerequisite: false,
      onTrack: level == RiskLevel.green,
    );

    return StudentModel(
      studentId: id,
      fullName: _makeName(random),
      className: className,
      major: 'Công nghệ Thông tin',
      cpa: _round2(cpa),
      gpaLastSemester: _round2((cpa + (random.nextDouble() - 0.5) * 0.6)
          .clamp(0, 4.0)),
      debtCredits: debt,
      accumulatedCredits: attempted,
      riskLevel: computed,
      isRegistrationLocked: computed == RiskLevel.red,
      lmsAttendanceRate: _round2(lms),
    );
  }

  static String _makeName(Random random) {
    const surnames = [
      'Nguyễn', 'Trần', 'Lê', 'Phạm', 'Hoàng', 'Huỳnh', 'Phan', 'Vũ', 'Đặng', 'Bùi'
    ];
    const middles = ['Văn', 'Thị', 'Hữu', 'Minh', 'Quang', 'Thu', 'Ngọc', 'Thanh'];
    const givens = [
      'An', 'Bình', 'Chi', 'Dũng', 'Đức', 'Giang', 'Hà', 'Hùng', 'Khanh', 'Lan',
      'Linh', 'Mai', 'Nam', 'Nhi', 'Phúc', 'Quân', 'Sơn', 'Thảo', 'Trang',
      'Tuấn', 'Vy', 'Yến', 'Tú', 'Kỳ', 'Long'
    ];
    return '${surnames[random.nextInt(surnames.length)]} '
        '${middles[random.nextInt(middles.length)]} '
        '${givens[random.nextInt(givens.length)]}';
  }

  static double _round2(double v) => (v * 100).round() / 100;
}
