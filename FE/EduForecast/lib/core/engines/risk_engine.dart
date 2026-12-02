import '../../models/risk_level.dart';

/// Tập luật phân loại nguy cơ học tập — docs/business-rules.md mục 1.
class RiskEngine {
  static const double redCpaThreshold = 1.50;
  static const double greenCpaThreshold = 2.00;
  static const int redDebtThreshold = 15;
  static const int redWarningCount = 2;
  static const int onTrackCredits = 60;

  static RiskLevel calculate({
    required double cpa,
    required int debtCredits,
    required int warningCount,
    required bool failedPrerequisite,
    required bool onTrack,
  }) {
    if (cpa < redCpaThreshold ||
        debtCredits > redDebtThreshold ||
        warningCount >= redWarningCount) {
      return RiskLevel.red;
    }
    if (cpa < greenCpaThreshold || failedPrerequisite || !onTrack) {
      return RiskLevel.yellow;
    }
    return RiskLevel.green;
  }

  /// Re-eval cho What-if: chỉ theo CPA giả định (business-rules.md mục 3).
  static RiskLevel fromProjectedCpa(double cpa) {
    if (cpa < redCpaThreshold) return RiskLevel.red;
    if (cpa < greenCpaThreshold) return RiskLevel.yellow;
    return RiskLevel.green;
  }

  /// Số kỳ liên tiếp gần nhất rơi vào Đỏ/Vàng (CPA < 2.00).
  /// ponytail: chỉ xét CPA — failedPrerequisite không có trong chuỗi thời gian,
  /// nếu cần chính xác tuyệt đối thì thêm field cảnh báo theo kỳ từ backend.
  static int warningCountFromHistory(List<double> cpaHistory) {
    var count = 0;
    for (final cpa in cpaHistory.reversed) {
      if (cpa < greenCpaThreshold) {
        count++;
      } else {
        break;
      }
    }
    return count;
  }

  /// K62 kỳ 5: đạt chuẩn khi tích lũy >= 60 TC.
  static bool isOnTrack(int passedCredits) => passedCredits >= onTrackCredits;
}
