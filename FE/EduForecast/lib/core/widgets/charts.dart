import 'package:fl_chart/fl_chart.dart';
import 'package:flutter/material.dart';

import '../../models/course_model.dart';
import '../../models/risk_level.dart';

/// Donut phân bổ rủi ro lớp (A1).
class DonutRiskChart extends StatelessWidget {
  final int redCount;
  final int yellowCount;
  final int greenCount;

  const DonutRiskChart({
    super.key,
    required this.redCount,
    required this.yellowCount,
    required this.greenCount,
  });

  @override
  Widget build(BuildContext context) {
    final total = redCount + yellowCount + greenCount;
    return SizedBox(
      height: 220,
      child: PieChart(
        PieChartData(
          sectionsSpace: 2,
          centerSpaceRadius: 60,
          sections: [
            _section(redCount, total, RiskLevel.red.color, 'Đỏ'),
            _section(yellowCount, total, RiskLevel.yellow.color, 'Vàng'),
            _section(greenCount, total, RiskLevel.green.color, 'Xanh'),
          ],
        ),
      ),
    );
  }

  PieChartSectionData _section(int count, int total, Color color, String label) {
    final percent = total == 0 ? 0 : count * 100 / total;
    return PieChartSectionData(
      value: count.toDouble(),
      color: color,
      radius: 40,
      title: total == 0 ? '' : '$count\n${percent.toStringAsFixed(0)}%',
      titleStyle: const TextStyle(
          fontSize: 12, fontWeight: FontWeight.bold, color: Colors.white),
    );
  }
}

/// Biểu đồ đường CPA 5 học kỳ (A3).
class CpaLineChart extends StatelessWidget {
  final List<double> history;

  const CpaLineChart({super.key, required this.history});

  @override
  Widget build(BuildContext context) {
    return SizedBox(
      height: 180,
      child: LineChart(
        LineChartData(
          minY: 0,
          maxY: 4,
          gridData: const FlGridData(show: true, drawVerticalLine: false),
          borderData: FlBorderData(show: false),
          titlesData: FlTitlesData(
            topTitles: const AxisTitles(),
            rightTitles: const AxisTitles(),
            leftTitles: const AxisTitles(
              sideTitles: SideTitles(showTitles: true, reservedSize: 28, interval: 1),
            ),
            bottomTitles: AxisTitles(
              sideTitles: SideTitles(
                showTitles: true,
                interval: 1,
                getTitlesWidget: (value, meta) => Text(
                  'K${value.toInt() + 1}',
                  style: const TextStyle(fontSize: 10),
                ),
              ),
            ),
          ),
          lineBarsData: [
            LineChartBarData(
              isCurved: true,
              color: Colors.blue,
              barWidth: 3,
              dotData: const FlDotData(show: true),
              spots: [
                for (var i = 0; i < history.length; i++)
                  FlSpot(i.toDouble(), history[i]),
              ],
            ),
          ],
        ),
      ),
    );
  }
}

/// Radar 5 trục chỉ số rủi ro (A3) — thang 0-100, cao = rủi ro cao.
class RiskRadarChart extends StatelessWidget {
  final List<RiskFactor> factors;

  const RiskRadarChart({super.key, required this.factors});

  @override
  Widget build(BuildContext context) {
    return SizedBox(
      height: 240,
      child: RadarChart(
        RadarChartData(
          radarShape: RadarShape.polygon,
          tickCount: 4,
          ticksTextStyle:
              const TextStyle(fontSize: 8, color: Colors.transparent),
          tickBorderData: const BorderSide(color: Colors.black12),
          gridBorderData: const BorderSide(color: Colors.black12),
          titleTextStyle: const TextStyle(fontSize: 10),
          getTitle: (index, angle) =>
              RadarChartTitle(text: factors[index].label),
          dataSets: [
            RadarDataSet(
              fillColor: Colors.red.withValues(alpha: 0.2),
              borderColor: Colors.red,
              borderWidth: 2,
              entryRadius: 3,
              dataEntries: [
                for (final f in factors)
                  RadarEntry(value: f.score.toDouble()),
              ],
            ),
          ],
        ),
      ),
    );
  }
}
