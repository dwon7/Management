import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../core/utils/grade_utils.dart';
import '../../models/course_model.dart';
import '../../models/risk_level.dart';
import '../../providers/student_provider.dart';

class RoadmapScreen extends StatelessWidget {
  const RoadmapScreen({super.key});

  @override
  Widget build(BuildContext context) {
    final provider = context.watch<StudentProvider>();
    return DefaultTabController(
      length: 3,
      child: Column(
        children: [
          const TabBar(
            labelColor: Colors.blue,
            unselectedLabelColor: Colors.grey,
            indicatorColor: Colors.blue,
            tabs: [
              Tab(text: 'Gợi ý'),
              Tab(text: 'Tiên quyết'),
              Tab(text: 'Lịch sử'),
            ],
          ),
          Expanded(
            child: TabBarView(
              children: [
                _suggestionTab(context, provider),
                _prerequisiteTab(provider),
                _historyTab(provider),
              ],
            ),
          ),
        ],
      ),
    );
  }

  Widget _suggestionTab(BuildContext context, StudentProvider provider) {
    final groups = {
      1: (RiskLevel.red.color, 'Ưu tiên 1 — Bắt buộc học lại'),
      2: (RiskLevel.yellow.color, 'Ưu tiên 2 — Môn tiên quyết bắt buộc'),
      3: (RiskLevel.green.color, 'Ưu tiên 3 — Học lại / cải thiện'),
    };
    final canSubmit = provider.selectedCourseIds.isNotEmpty &&
        provider.submission?.status != SubmissionStatus.submitted;

    return Column(
      children: [
        Align(
          alignment: Alignment.centerRight,
          child: Padding(
            padding: const EdgeInsets.fromLTRB(12, 8, 12, 0),
            child: TextButton.icon(
              onPressed: provider.roadmap.isEmpty
                  ? null
                  : provider.toggleSelectAll,
              icon: Icon(
                  provider.allSelected
                      ? Icons.check_box
                      : Icons.check_box_outline_blank,
                  size: 18),
              label: Text(
                  provider.allSelected ? 'Bỏ chọn tất cả' : 'Chọn tất cả'),
            ),
          ),
        ),
        Expanded(
          child: ListView(
            padding: const EdgeInsets.fromLTRB(12, 0, 12, 12),
            children: [
              for (final entry in groups.entries) ..._priorityGroup(
                context,
                provider,
                entry.key,
                entry.value.$1,
                entry.value.$2,
              ),
            ],
          ),
        ),
        _submitBar(context, provider, canSubmit),
      ],
    );
  }

  List<Widget> _priorityGroup(
    BuildContext context,
    StudentProvider provider,
    int priority,
    Color color,
    String title,
  ) {
    final items =
        provider.roadmap.where((s) => s.priorityLevel == priority).toList();
    if (items.isEmpty) return [];
    return [
      Padding(
        padding: const EdgeInsets.fromLTRB(4, 8, 4, 4),
        child: Text(title,
            style: TextStyle(
                color: color, fontWeight: FontWeight.bold, fontSize: 13)),
      ),
      for (final s in items)
        Card(
          child: CheckboxListTile(
            value: provider.selectedCourseIds.contains(s.courseId),
            onChanged: (_) => provider.toggleCourse(s.courseId),
            title: Text(s.courseName,
                maxLines: 1,
                overflow: TextOverflow.ellipsis,
                style: const TextStyle(fontWeight: FontWeight.w600)),
            subtitle: Text(s.reason,
                maxLines: 2,
                overflow: TextOverflow.ellipsis,
                style: const TextStyle(fontSize: 12)),
            secondary: Text('${s.credits} TC',
                style: TextStyle(color: color, fontWeight: FontWeight.bold)),
          ),
        ),
      const SizedBox(height: 4),
    ];
  }

  Widget _submitBar(
      BuildContext context, StudentProvider provider, bool canSubmit) {
    final totalCredits = provider.roadmap
        .where((s) => provider.selectedCourseIds.contains(s.courseId))
        .fold(0, (sum, s) => sum + s.credits);
    final isRejected = provider.submission?.status == SubmissionStatus.rejected;
    final isPending =
        provider.submission?.status == SubmissionStatus.submitted;

    return Container(
      padding: const EdgeInsets.all(12),
      decoration: BoxDecoration(
        color: Theme.of(context).scaffoldBackgroundColor,
        boxShadow: [BoxShadow(color: Colors.grey.shade300, blurRadius: 4)],
      ),
      child: Column(
        mainAxisSize: MainAxisSize.min,
        children: [
          if (isRejected)
            Padding(
              padding: const EdgeInsets.only(bottom: 8),
              child: Text(
                'CVHT yêu cầu sửa: ${provider.submission!.rejectNote}',
                style: TextStyle(color: RiskLevel.red.color, fontSize: 13),
              ),
            ),
          Row(
            children: [
              Expanded(
                child: Text('Đã chọn ${provider.selectedCourseIds.length} môn '
                    '($totalCredits TC)'),
              ),
              FilledButton(
                onPressed: canSubmit
                    ? () async {
                        await provider.submitRoadmap();
                        if (context.mounted) {
                          ScaffoldMessenger.of(context).showSnackBar(
                            const SnackBar(
                                content:
                                    Text('Đã gửi lộ trình cho CVHT phê duyệt')),
                          );
                        }
                      }
                    : null,
                child: Text(isPending
                    ? 'Đang chờ phê duyệt'
                    : isRejected
                        ? 'Gửi lại lộ trình'
                        : 'Gửi CVHT Phê duyệt'),
              ),
            ],
          ),
        ],
      ),
    );
  }

  Widget _prerequisiteTab(StudentProvider provider) {
    final nameById = {
      for (final n in provider.prerequisiteTree) n.course.courseId: n.course.courseName
    };
    return ListView.builder(
      padding: const EdgeInsets.all(12),
      itemCount: provider.prerequisiteTree.length,
      itemBuilder: (context, index) =>
          _courseNodeCard(provider.prerequisiteTree[index], nameById),
    );
  }

  Widget _courseNodeCard(
      PrerequisiteNode node, Map<String, String> nameById) {
    final (icon, color, label) = switch (node.status) {
      'passed' => (Icons.check_circle, RiskLevel.green.color, 'Đã qua'),
      'failed' => (Icons.cancel, RiskLevel.red.color, 'Học lại'),
      'locked' => (Icons.lock, Colors.grey, 'Bị chặn'),
      _ => (Icons.circle_outlined, Colors.blue, 'Mở'),
    };
    final prereqNames = node.course.prerequisites
        .map((id) => nameById[id] ?? id)
        .join(', ');
    return Card(
      margin: const EdgeInsets.symmetric(vertical: 4),
      child: Padding(
        padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 10),
        child: Row(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Icon(icon, color: color, size: 22),
            const SizedBox(width: 12),
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(node.course.courseName,
                      maxLines: 2,
                      overflow: TextOverflow.ellipsis,
                      style: const TextStyle(fontWeight: FontWeight.w600)),
                  const SizedBox(height: 2),
                  Text('${node.course.credits} TC • Kỳ ${node.course.frameworkSemester}',
                      style:
                          TextStyle(fontSize: 12, color: Colors.grey.shade600)),
                  if (prereqNames.isNotEmpty)
                    Text('Tiên quyết: $prereqNames',
                        maxLines: 1,
                        overflow: TextOverflow.ellipsis,
                        style: TextStyle(
                            fontSize: 11, color: Colors.grey.shade500)),
                ],
              ),
            ),
            const SizedBox(width: 8),
            Container(
              padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
              decoration: BoxDecoration(
                color: color.withValues(alpha: 0.12),
                borderRadius: BorderRadius.circular(8),
              ),
              child: Text(label,
                  style: TextStyle(
                      color: color,
                      fontSize: 11,
                      fontWeight: FontWeight.w600)),
            ),
          ],
        ),
      ),
    );
  }

  Widget _historyTab(StudentProvider provider) {
    final bySemester = <int, List<TranscriptEntry>>{};
    for (final e in provider.transcript) {
      bySemester.putIfAbsent(e.semester, () => []).add(e);
    }
    final semesters = bySemester.keys.toList()..sort();
    return ListView(
      padding: const EdgeInsets.all(12),
      children: [
        for (final sem in semesters) ...[
          Text('Học kỳ $sem',
              style: const TextStyle(fontWeight: FontWeight.bold)),
          for (final e in bySemester[sem]!)
            Card(
              child: ListTile(
                dense: true,
                title: Text(_courseName(provider, e.courseId)),
                trailing: Text(
                  '${gradeLabel(e.grade)} (${e.grade.toStringAsFixed(1)})',
                  style: TextStyle(
                    color: e.isFailed ? RiskLevel.red.color : Colors.green,
                    fontWeight: FontWeight.bold,
                  ),
                ),
                subtitle: Text('${e.credits} TC',
                    style: const TextStyle(fontSize: 12)),
              ),
            ),
          const SizedBox(height: 8),
        ],
      ],
    );
  }

  String _courseName(StudentProvider provider, String courseId) {
    final match = provider.prerequisiteTree
        .where((n) => n.course.courseId == courseId)
        .firstOrNull;
    return match?.course.courseName ?? courseId;
  }
}
