import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../core/widgets/charts.dart';
import '../../models/course_model.dart';
import '../../models/risk_level.dart';
import '../../providers/advisor_provider.dart';

class StudentDetailScreen extends StatelessWidget {
  const StudentDetailScreen({super.key});

  @override
  Widget build(BuildContext context) {
    final provider = context.watch<AdvisorProvider>();
    final detail = provider.selectedDetail;
    if (detail == null) {
      return const Scaffold(body: Center(child: CircularProgressIndicator()));
    }
    final student = detail.student;

    return Scaffold(
      appBar: AppBar(title: Text(student.fullName)),
      body: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          // Ưu tiên 1: hồ sơ + trạng thái lộ trình (thấy ngay khi mở).
          _profile(student.fullName, student.studentId, student.className,
              detail.warningCount, detail.submission),
          const SizedBox(height: 12),
          // Ưu tiên 2: hành động chính — duyệt / từ chối lộ trình.
          _actions(context, provider, detail.submission),
          _section('So sánh lộ trình'),
          _comparison(provider),
          // Ưu tiên 3: phân tích nguyên nhân rủi ro (biểu đồ).
          _section('Chỉ số rủi ro (Radar)'),
          Card(
            child: Padding(
              padding: const EdgeInsets.all(12),
              child: Column(
                children: [
                  RiskRadarChart(factors: provider.riskFactors),
                  _triggerLegend(provider),
                ],
              ),
            ),
          ),
          _section('Biến động CPA 5 học kỳ'),
          Card(
            child: Padding(
              padding: const EdgeInsets.fromLTRB(8, 16, 20, 8),
              child: CpaLineChart(history: detail.cpaHistory),
            ),
          ),
          // Ưu tiên 4: chi tiết (danh sách dài) — cuối màn.
          _section('Cây môn học bị tắc nghẽn'),
          ..._blockedCourses(provider),
          const SizedBox(height: 24),
        ],
      ),
    );
  }

  Widget _profile(String name, String id, String className, int warnings,
      RoadmapSubmission? submission) {
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Row(
          children: [
            CircleAvatar(
              radius: 28,
              backgroundColor: Colors.blue.shade100,
              child: Text(name.split(' ').last,
                  style: const TextStyle(fontWeight: FontWeight.bold)),
            ),
            const SizedBox(width: 12),
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(name,
                      style: const TextStyle(
                          fontSize: 18, fontWeight: FontWeight.bold)),
                  Text('$id • $className'),
                  Text('Lịch sử cảnh báo: $warnings kỳ gần nhất',
                      style: TextStyle(
                          color: warnings >= 2 ? Colors.red : Colors.grey,
                          fontSize: 12)),
                  const SizedBox(height: 6),
                  _statusChip(submission),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _statusChip(RoadmapSubmission? submission) {
    final (label, color) = switch (submission?.status) {
      SubmissionStatus.submitted => ('Lộ trình: Chờ duyệt', Colors.orange),
      SubmissionStatus.approved => ('Lộ trình: Đã duyệt', RiskLevel.green.color),
      SubmissionStatus.rejected => ('Lộ trình: Cần sửa', RiskLevel.red.color),
      _ => ('Chưa gửi lộ trình', Colors.grey),
    };
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
      decoration: BoxDecoration(
        color: color.withValues(alpha: 0.12),
        borderRadius: BorderRadius.circular(8),
      ),
      child: Text(label,
          style: TextStyle(
              color: color, fontSize: 11, fontWeight: FontWeight.w600)),
    );
  }

  Widget _section(String title) => Padding(
        padding: const EdgeInsets.fromLTRB(4, 12, 4, 8),
        child: Text(title,
            style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 15)),
      );

  Widget _triggerLegend(AdvisorProvider provider) {
    final triggers = provider.riskFactors.where((f) => f.isTrigger).toList();
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text('Nguyên nhân xếp mức:',
            style: TextStyle(fontSize: 12, color: Colors.grey.shade700)),
        for (final f in triggers)
          Text('• ${f.label} (điểm rủi ro ${f.score}/100)',
              style: const TextStyle(fontSize: 12, color: Colors.red)),
      ],
    );
  }

  List<Widget> _blockedCourses(AdvisorProvider provider) {
    final blocked = provider.selectedTree
        .where((n) => n.status == 'failed' || n.status == 'locked')
        .toList();
    if (blocked.isEmpty) {
      return [const Card(child: ListTile(title: Text('Không có môn tắc nghẽn')))];
    }
    return [
      for (final node in blocked)
        Card(
          child: ListTile(
            leading: Icon(
              node.status == 'failed' ? Icons.cancel : Icons.lock,
              color: node.status == 'failed' ? Colors.red : Colors.grey,
            ),
            title: Text(node.course.courseName),
            subtitle: Text(
              '${node.course.credits} TC • '
              '${node.status == 'failed' ? 'Trượt — chặn môn sau' : 'Chưa đủ tiên quyết'}',
              style: const TextStyle(fontSize: 12),
            ),
          ),
        ),
    ];
  }

  Widget _comparison(AdvisorProvider provider) {
    final submission = provider.selectedDetail!.submission;
    final selected = submission?.selectedCourseIds.toSet() ?? {};
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(12),
        child: Column(
          children: [
            Row(
              children: [
                Expanded(
                    child: Text('Đề xuất của SV',
                        style: TextStyle(
                            fontSize: 12,
                            color: Colors.grey.shade700,
                            fontWeight: FontWeight.bold))),
                Expanded(
                    child: Text('Khuyến nghị DSS',
                        style: TextStyle(
                            fontSize: 12,
                            color: Colors.grey.shade700,
                            fontWeight: FontWeight.bold))),
              ],
            ),
            const Divider(),
            if (submission == null)
              Padding(
                padding: const EdgeInsets.only(bottom: 6),
                child: Text('SV chưa gửi — CVHT có thể tham khảo khuyến nghị DSS:',
                    style: TextStyle(
                        fontSize: 11,
                        fontStyle: FontStyle.italic,
                        color: Colors.grey.shade600)),
              ),
            // Luôn hiển thị khuyến nghị DSS; cột trái phản ánh lựa chọn của SV.
            ...provider.selectedRecommendations.map((c) {
              final chosen = selected.contains(c.courseId);
              return Padding(
                padding: const EdgeInsets.symmetric(vertical: 3),
                child: Row(
                  children: [
                    Expanded(
                      child: Text(
                        submission == null
                            ? '—'
                            : chosen
                                ? '✓ Chọn'
                                : '✗ Bỏ',
                        style: TextStyle(
                            fontSize: 12,
                            fontWeight: FontWeight.w600,
                            color: submission == null
                                ? Colors.grey
                                : chosen
                                    ? Colors.green
                                    : Colors.red),
                      ),
                    ),
                    Expanded(
                      child: Text(c.courseName,
                          style: const TextStyle(fontSize: 12)),
                    ),
                  ],
                ),
              );
            }),
          ],
        ),
      ),
    );
  }

  Widget _actions(BuildContext context, AdvisorProvider provider,
      RoadmapSubmission? submission) {
    // Trạng thái đã hiển thị ở chip hồ sơ; chỉ render nút khi có lộ trình chờ duyệt.
    if (submission == null || submission.status != SubmissionStatus.submitted) {
      return const SizedBox.shrink();
    }
    return Row(
      children: [
        Expanded(
          child: OutlinedButton(
            style: OutlinedButton.styleFrom(
                foregroundColor: Colors.red,
                side: const BorderSide(color: Colors.red)),
            onPressed: () => _reject(context, provider, submission.submissionId),
            child: const Text('Từ chối & Yêu cầu sửa'),
          ),
        ),
        const SizedBox(width: 8),
        Expanded(
          child: FilledButton(
            style: FilledButton.styleFrom(
                backgroundColor: RiskLevel.green.color),
            onPressed: () => _approve(context, provider, submission.submissionId),
            child: const Text('Phê duyệt lộ trình'),
          ),
        ),
      ],
    );
  }

  Future<void> _approve(
      BuildContext context, AdvisorProvider provider, String submissionId) async {
    await provider.approveSubmission(submissionId);
    await provider.selectStudent(provider.selectedDetail!.student.studentId);
    if (context.mounted) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Đã phê duyệt lộ trình — sinh viên được thông báo')),
      );
    }
  }

  Future<void> _reject(
      BuildContext context, AdvisorProvider provider, String submissionId) async {
    final controller = TextEditingController();
    final note = await showDialog<String>(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: const Text('Từ chối lộ trình'),
        content: TextField(
          controller: controller,
          maxLines: 2,
          decoration: const InputDecoration(
              labelText: 'Lý do / yêu cầu chỉnh sửa',
              border: OutlineInputBorder()),
        ),
        actions: [
          TextButton(
              onPressed: () => Navigator.pop(dialogContext),
              child: const Text('Hủy')),
          FilledButton(
              onPressed: () => Navigator.pop(dialogContext, controller.text),
              child: const Text('Gửi')),
        ],
      ),
    );
    if (note == null || note.isEmpty) return;
    await provider.rejectSubmission(submissionId, note);
    await provider.selectStudent(provider.selectedDetail!.student.studentId);
    if (context.mounted) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Đã gửi yêu cầu chỉnh sửa cho sinh viên')),
      );
    }
  }
}
