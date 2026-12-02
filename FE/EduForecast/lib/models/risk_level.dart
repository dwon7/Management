import 'package:flutter/material.dart';

enum RiskLevel {
  red,
  yellow,
  green;

  String get label {
    switch (this) {
      case RiskLevel.red:
        return 'Nguy cơ cao';
      case RiskLevel.yellow:
        return 'Cần lưu ý';
      case RiskLevel.green:
        return 'An toàn';
    }
  }

  Color get color {
    switch (this) {
      case RiskLevel.red:
        return const Color(0xFFE53935);
      case RiskLevel.yellow:
        return const Color(0xFFFB8C00);
      case RiskLevel.green:
        return const Color(0xFF43A047);
    }
  }

  static RiskLevel fromString(String value) {
    switch (value) {
      case 'RED':
        return RiskLevel.red;
      case 'YELLOW':
        return RiskLevel.yellow;
      default:
        return RiskLevel.green;
    }
  }
}

enum AdvisedStatus { none, advised, approved }

enum UserRole { student, advisor }
