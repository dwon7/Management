import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../core/widgets/risk_gauge.dart';
import '../../models/course_model.dart';
import '../../models/risk_level.dart';
import '../../models/student_model.dart';
import '../../providers/student_provider.dart';

class StudentHomeScreen extends StatelessWidget {
  const StudentHomeScreen({super.key});

  @override
  Widget build(BuildContext context) {
    final provider = context.watch<StudentProvider>();
    final student = provider.student!;

    return ListView(
      padding: const EdgeInsets.all(16),
      children: [
        _header(student),
        const SizedBox(height: 16),
        RiskGauge(
          value: student.cpa,
          level: student.riskLevel,
          caption: 'Mức ${_riskName(student.riskLevel)} — ${student.riskLevel.label}',
        ),
        const SizedBox(height: 16),
        _statCards(student),
        const SizedBox(height: 16),
        if (student.isRegistrationLocked) _lockBanner(context),
        ..._alertCards(provider.alerts),
        _submissionStatus(context, provider.submission),
        const SizedBox(height: 80),
      ],
    );
  }

  Widget _header(StudentModel student) {
    return Row(
      children: [
        CircleAvatar(
          radius: 28,
          backgroundColor: Colors.blue.shade100,
          child: Text(
            student.fullName.split(' ').last,
            style: const TextStyle(fontWeight: FontWeight.bold),
          ),
        ),
        const SizedBox(width: 12),
        Expanded(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(student.fullName,
                  style: const TextStyle(
                      fontSize: 18, fontWeight: FontWeight.bold)),
              Text('${student.studentId} • ${student.className} • ${student.major}',
                  style: TextStyle(color: Colors.grey.shade600, fontSize: 13)),
            ],
          ),
        ),
      ],
    );
  }

  Widget _statCards(StudentModel student) {
    return Row(
      children: [
        Expanded(
          child: _statCard('CPA tích lũy', student.cpa.toStringAsFixed(2),
              student.riskLevel.color, Icons.grade),
        ),
        const SizedBox(width: 8),
        Expanded(
          child: _statCard('GPA kỳ gần nhất',
              student.gpaLastSemester.toStringAsFixed(2), Colors.blue,
              Icons.trending_up),
        ),
        const SizedBox(width: 8),
        Expanded(
          child: _statCard('Tín chỉ nợ', '${student.debtCredits} TC',
              student.debtCredits > 15 ? RiskLevel.red.color : Colors.blue,
              Icons.warning),
        ),
      ],
    );
  }

  Widget _statCard(String title, String value, Color color, IconData icon) {
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(12),
        child: Column(
          children: [
            Icon(icon, color: color, size: 28),
            const SizedBox(height: 4),
            Text(value,
                style: TextStyle(
                    fontSize: 18, fontWeight: FontWeight.bold, color: color)),
            Text(title,
                textAlign: TextAlign.center,
                style: TextStyle(fontSize: 12, color: Colors.grey.shade600)),
          ],
        ),
      ),
    );
  }

  Widget _lockBanner(BuildContext context) {
    return Card(
      color: RiskLevel.red.color.withValues(alpha: 0.1),
      child: Padding(
        padding: const EdgeInsets.all(12),
        child: Row(
          children: [
            Icon(Icons.lock, color: RiskLevel.red.color),
            const SizedBox(width: 8),
            Expanded(
              child: Text(
                'Bạn đang ở Mức Nguy cơ Cao. Tính năng tự đăng ký môn trực tuyến '
                'tạm khóa cho đến khi CVHT phê duyệt lộ trình.',
                style: TextStyle(color: RiskLevel.red.color, fontSize: 13),
              ),
            ),
          ],
        ),
      ),
    );
  }

  List<Widget> _alertCards(List<StudentAlert> alerts) {
    return [
      for (final alert in alerts) ...[
        Card(
          child: ListTile(
            leading: const Icon(Icons.error_outline, color: Colors.orange),
            title:
                Text(alert.title, style: const TextStyle(fontWeight: FontWeight.w600)),
            subtitle: Text(alert.message, style: const TextStyle(fontSize: 13)),
          ),
        ),
        const SizedBox(height: 4),
      ],
    ];
  }

  Widget _submissionStatus(BuildContext context, RoadmapSubmission? submission) {
    final (label, color, icon) = switch (submission?.status) {
      SubmissionStatus.submitted => ('Chờ CVHT phê duyệt', Colors.orange, Icons.hourglass_top),
      SubmissionStatus.approved => ('Lộ trình đã được phê duyệt — đăng ký đã mở khóa', RiskLevel.green.color, Icons.verified),
      SubmissionStatus.rejected => ('Cần điều chỉnh: ${submission!.rejectNote}', RiskLevel.red.color, Icons.edit_note),
      _ => ('Chưa gửi lộ trình cho CVHT', Colors.grey, Icons.info_outline),
    };
    return Card(
      child: ListTile(
        leading: Icon(icon, color: color),
        title: Text(label, style: TextStyle(color: color, fontSize: 14)),
      ),
    );
  }

  String _riskName(RiskLevel level) =>
      {RiskLevel.red: 'Đỏ', RiskLevel.yellow: 'Vàng', RiskLevel.green: 'Xanh'}[level]!;
}
