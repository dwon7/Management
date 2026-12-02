import 'package:flutter_test/flutter_test.dart';
import 'package:edu_forecast/core/engines/risk_engine.dart';
import 'package:edu_forecast/models/risk_level.dart';

void main() {
  group('RiskEngine.calculate — luật 3 mức (business-rules.md mục 1)', () {
    RiskLevel run({
      double cpa = 3.0,
      int debt = 0,
      int warning = 0,
      bool failedPrereq = false,
      bool onTrack = true,
    }) {
      return RiskEngine.calculate(
        cpa: cpa,
        debtCredits: debt,
        warningCount: warning,
        failedPrerequisite: failedPrereq,
        onTrack: onTrack,
      );
    }

    test('CPA biên 1.50 → YELLOW (không phải RED)', () {
      expect(run(cpa: 1.50), RiskLevel.yellow);
    });

    test('CPA 1.49 → RED', () {
      expect(run(cpa: 1.49), RiskLevel.red);
    });

    test('CPA biên 2.00 + đạt tiến độ → GREEN', () {
      expect(run(cpa: 2.00), RiskLevel.green);
    });

    test('CPA 1.99 → YELLOW', () {
      expect(run(cpa: 1.99), RiskLevel.yellow);
    });

    test('TC nợ 15 → không RED; 16 → RED', () {
      expect(run(debt: 15), RiskLevel.green);
      expect(run(debt: 16), RiskLevel.red);
    });

    test('Cảnh báo 2 kỳ liên tiếp → RED', () {
      expect(run(warning: 2), RiskLevel.red);
      expect(run(warning: 1), RiskLevel.green);
    });

    test('F môn tiên quyết → YELLOW dù CPA >= 2.00', () {
      expect(run(cpa: 2.5, failedPrereq: true), RiskLevel.yellow);
    });

    test('CPA >= 2.00 nhưng chậm tiến độ → YELLOW (D07)', () {
      expect(run(cpa: 2.5, onTrack: false), RiskLevel.yellow);
    });

    test('RED thắng khi nhiều điều kiện cùng khớp', () {
      expect(run(cpa: 1.2, debt: 20, warning: 3), RiskLevel.red);
    });
  });

  group('RiskEngine.warningCountFromHistory', () {
    test('SV621001: [2.14, 1.73, 1.86, 1.54, 1.42] → 4 kỳ liên tiếp', () {
      expect(
        RiskEngine.warningCountFromHistory([2.14, 1.73, 1.86, 1.54, 1.42]),
        4,
      );
    });

    test('Toàn GREEN → 0', () {
      expect(RiskEngine.warningCountFromHistory([2.5, 3.0, 3.2]), 0);
    });

    test('Chuỗi đứt giữa → đếm từ cuối', () {
      expect(RiskEngine.warningCountFromHistory([1.8, 3.0, 1.9]), 1);
    });
  });

  group('RiskEngine.fromProjectedCpa — What-if chỉ theo CPA', () {
    test('1.42 → RED, 1.85 → YELLOW, 2.15 → GREEN', () {
      expect(RiskEngine.fromProjectedCpa(1.42), RiskLevel.red);
      expect(RiskEngine.fromProjectedCpa(1.85), RiskLevel.yellow);
      expect(RiskEngine.fromProjectedCpa(2.15), RiskLevel.green);
    });
  });
}
