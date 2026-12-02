import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../core/utils/grade_utils.dart';
import '../../core/widgets/risk_gauge.dart';
import '../../providers/student_provider.dart';

class WhatIfScreen extends StatelessWidget {
  const WhatIfScreen({super.key});

  @override
  Widget build(BuildContext context) {
    final provider = context.watch<StudentProvider>();

    return ListView(
      padding: const EdgeInsets.all(16),
      children: [
        Text(
          'Mô phỏng điểm số giả định',
          style: Theme.of(context).textTheme.titleLarge,
        ),
        const SizedBox(height: 4),
        Text('Kéo thanh trượt để thử điểm dự kiến từng môn học kỳ này.',
            style: TextStyle(color: Colors.grey.shade600, fontSize: 13)),
        const SizedBox(height: 16),
        _beforeAfter(provider),
        const SizedBox(height: 16),
        for (var i = 0; i < provider.currentCourses.length; i++)
          _courseSlider(context, provider, i),
        const SizedBox(height: 8),
        Text(
          'Kết quả mô phỏng tính toán dựa trên CPA giả định dự kiến. '
          'Cần CPA dự kiến ≥ 2.00 để thoát cảnh báo.',
          textAlign: TextAlign.center,
          style: TextStyle(color: Colors.grey.shade600, fontSize: 12),
        ),
        const SizedBox(height: 80),
      ],
    );
  }

  Widget _beforeAfter(StudentProvider provider) {
    final student = provider.student!;
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          children: [
            RiskGauge(
              value: provider.projectedCpa,
              level: provider.projectedRisk,
              caption: 'CPA dự kiến — Mức ${provider.projectedRisk.label}',
            ),
            const SizedBox(height: 8),
            Row(
              mainAxisAlignment: MainAxisAlignment.center,
              children: [
                Text(
                  'Hiện tại: ${student.cpa.toStringAsFixed(2)}',
                  style: TextStyle(
                    color: student.riskLevel.color,
                    fontWeight: FontWeight.w600,
                  ),
                ),
                const Icon(Icons.arrow_forward, size: 18),
                Text(
                  'Dự kiến: ${provider.projectedCpa.toStringAsFixed(2)}',
                  style: TextStyle(
                    color: provider.projectedRisk.color,
                    fontWeight: FontWeight.w600,
                  ),
                ),
              ],
            ),
          ],
        ),
      ),
    );
  }

  Widget _courseSlider(
      BuildContext context, StudentProvider provider, int index) {
    final course = provider.currentCourses[index];
    final grade = provider.assumedGrades[index];
    return Card(
      child: Padding(
        padding: const EdgeInsets.fromLTRB(16, 12, 16, 8),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                Expanded(
                  child: Text(course.courseName,
                      style: const TextStyle(fontWeight: FontWeight.w600)),
                ),
                if (course.isRetake)
                  Container(
                    padding:
                        const EdgeInsets.symmetric(horizontal: 8, vertical: 2),
                    decoration: BoxDecoration(
                      color: Colors.orange.withValues(alpha: 0.15),
                      borderRadius: BorderRadius.circular(8),
                    ),
                    child: const Text('Học lại',
                        style: TextStyle(color: Colors.orange, fontSize: 11)),
                  ),
                Text(
                  ' ${gradeLabel(grade)} (${grade.toStringAsFixed(1)})',
                  style: TextStyle(
                    fontWeight: FontWeight.bold,
                    color: grade >= 1.0 ? Colors.green : Colors.red,
                  ),
                ),
              ],
            ),
            Text('${course.credits} TC',
                style: TextStyle(fontSize: 12, color: Colors.grey.shade600)),
            Slider(
              value: grade,
              min: 0,
              max: 4,
              divisions: 40,
              label: gradeLabel(grade),
              onChanged: (v) => provider.setGrade(index, v),
            ),
          ],
        ),
      ),
    );
  }
}
