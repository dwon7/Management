import 'dart:math' as math;

import 'package:flutter/material.dart';

import '../../models/risk_level.dart';

/// Đồng hồ bán cầu CPA — CustomPainter (decisions.md D05).
class RiskGauge extends StatelessWidget {
  final double value;
  final RiskLevel level;
  final String caption;

  const RiskGauge({
    super.key,
    required this.value,
    required this.level,
    required this.caption,
  });

  @override
  Widget build(BuildContext context) {
    return Column(
      children: [
        SizedBox(
          width: 220,
          height: 118,
          child: CustomPaint(painter: _GaugePainter(value, level.color)),
        ),
        Text(
          value.toStringAsFixed(2),
          style: TextStyle(
            fontSize: 34,
            fontWeight: FontWeight.bold,
            color: level.color,
          ),
        ),
        Text('/ 4.0', style: TextStyle(color: Colors.grey.shade600)),
        const SizedBox(height: 6),
        Container(
          padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 4),
          decoration: BoxDecoration(
            color: level.color.withValues(alpha: 0.15),
            borderRadius: BorderRadius.circular(12),
          ),
          child: Text(
            caption,
            style: TextStyle(color: level.color, fontWeight: FontWeight.w600),
          ),
        ),
      ],
    );
  }
}

class _GaugePainter extends CustomPainter {
  final double value;
  final Color color;

  _GaugePainter(this.value, this.color);

  @override
  void paint(Canvas canvas, Size size) {
    // Rect vuông, tâm ở đáy khung → nửa cung trên nằm gọn (bán kính = side/2).
    final side = size.width - 20;
    final rect = Rect.fromLTWH(10, 10, side, side);
    final trackPaint = Paint()
      ..style = PaintingStyle.stroke
      ..strokeWidth = 14
      ..strokeCap = StrokeCap.round
      ..color = Colors.grey.shade300;
    canvas.drawArc(rect, math.pi, math.pi, false, trackPaint);

    final progressPaint = Paint()
      ..style = PaintingStyle.stroke
      ..strokeWidth = 14
      ..strokeCap = StrokeCap.round
      ..color = color;
    canvas.drawArc(rect, math.pi, math.pi * (value / 4).clamp(0.0, 1.0), false,
        progressPaint);

    // Vạch ngưỡng 1.50 (Đỏ/Vàng) và 2.00 (Vàng/Xanh) — tick căn giữa vành cung.
    final center = rect.center;
    final radius = side / 2;
    const halfStroke = 7.0; // strokeWidth 14 / 2
    for (final threshold in [1.5, 2.0]) {
      final angle = math.pi + math.pi * threshold / 4;
      final marker = Paint()
        ..strokeWidth = 2
        ..strokeCap = StrokeCap.round
        ..color = Colors.grey.shade700;
      canvas.drawLine(
        center +
            Offset(math.cos(angle) * (radius + halfStroke),
                math.sin(angle) * (radius + halfStroke)),
        center +
            Offset(math.cos(angle) * (radius - halfStroke),
                math.sin(angle) * (radius - halfStroke)),
        marker,
      );
    }
  }

  @override
  bool shouldRepaint(_GaugePainter old) =>
      old.value != value || old.color != color;
}
