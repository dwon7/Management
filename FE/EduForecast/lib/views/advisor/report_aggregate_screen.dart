import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../core/widgets/charts.dart';
import '../../models/risk_level.dart';
import '../../models/service_models.dart';
import '../../providers/advisor_provider.dart';

/// A5 — CVHT xem báo cáo tổng hợp nhu cầu môn học và gửi Nhà trường (admin web).
class ReportAggregateScreen extends StatefulWidget {
  const ReportAggregateScreen({super.key});

  @override
  State<ReportAggregateScreen> createState() => _ReportAggregateScreenState();
}

class _ReportAggregateScreenState extends State<ReportAggregateScreen> {
  bool _sending = false;

  @override
  void initState() {
    super.initState();
    WidgetsBinding.instance.addPostFrameCallback((_) {
      context.read<AdvisorProvider>().loadAggregate();
    });
  }

  @override
  Widget build(BuildContext context) {
    final provider = context.watch<AdvisorProvider>();
    final aggregate = provider.aggregate;
    if (aggregate == null) {
      return const Center(child: CircularProgressIndicator());
    }
    return ListView(
      padding: const EdgeInsets.all(16),
      children: [
        _header(aggregate),
        const SizedBox(height: 12),
        _riskOverview(aggregate),
        const SizedBox(height: 12),
        _statusOverview(aggregate),
        const SizedBox(height: 16),
        Text('Nhu cầu môn học (${aggregate.courseDemand.length} môn)',
            style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 15)),
        const SizedBox(height: 4),
        for (final c in aggregate.courseDemand) _courseRow(c),
        const SizedBox(height: 16),
        _sendArea(provider),
      ],
    );
  }

  Widget _header(RoadmapAggregate a) {
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                const Icon(Icons.assessment, color: Colors.blue),
                const SizedBox(width: 8),
                Expanded(
                  child: Text('Báo cáo tổng hợp lộ trình',
                      style: const TextStyle(
                          fontWeight: FontWeight.bold, fontSize: 16)),
                ),
                Text(a.reportId,
                    style: TextStyle(fontSize: 11, color: Colors.grey.shade600)),
              ],
            ),
            const SizedBox(height: 8),
            _kv('Học kỳ', a.termName),
            _kv('Lớp phụ trách', a.classIds.join(', ')),
            _kv('Tổng sinh viên', '${a.totalStudents} SV'),
            _kv('Tổng tín chỉ dự kiến', '${a.totalCreditDemand} TC'),
            _kv('Chốt số liệu', _fmt(a.generatedAt)),
          ],
        ),
      ),
    );
  }

  Widget _kv(String k, String v) => Padding(
        padding: const EdgeInsets.symmetric(vertical: 2),
        child: Row(
          children: [
            SizedBox(
                width: 130,
                child: Text(k, style: TextStyle(color: Colors.grey.shade600))),
            Expanded(
                child: Text(v,
                    style: const TextStyle(fontWeight: FontWeight.w600))),
          ],
        ),
      );

  Widget _riskOverview(RoadmapAggregate a) {
    final red = a.riskDistribution['red'] ?? 0;
    final yellow = a.riskDistribution['yellow'] ?? 0;
    final green = a.riskDistribution['green'] ?? 0;
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          children: [
            const Text('Phân bố rủi ro',
                style: TextStyle(fontWeight: FontWeight.bold)),
            DonutRiskChart(
                redCount: red, yellowCount: yellow, greenCount: green),
          ],
        ),
      ),
    );
  }

  Widget _statusOverview(RoadmapAggregate a) {
    final s = a.roadmapStatus;
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            const Text('Trạng thái lộ trình',
                style: TextStyle(fontWeight: FontWeight.bold)),
            const SizedBox(height: 8),
            Wrap(
              spacing: 8,
              runSpacing: 8,
              children: [
                _chip('Chờ duyệt', s['submitted'] ?? 0, Colors.orange),
                _chip('Đã duyệt', s['approved'] ?? 0, RiskLevel.green.color),
                _chip('Cần sửa', s['rejected'] ?? 0, RiskLevel.red.color),
                _chip('Chưa gửi', s['notSubmitted'] ?? 0, Colors.grey),
              ],
            ),
          ],
        ),
      ),
    );
  }

  Widget _chip(String label, int count, Color color) => Container(
        padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 5),
        decoration: BoxDecoration(
          color: color.withValues(alpha: 0.12),
          borderRadius: BorderRadius.circular(10),
        ),
        child: Text('$label: $count',
            style: TextStyle(
                color: color, fontSize: 12, fontWeight: FontWeight.w600)),
      );

  Widget _courseRow(CourseDemand c) {
    return Card(
      margin: const EdgeInsets.only(top: 6),
      child: Padding(
        padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 10),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                Expanded(
                  child: Text(c.courseName,
                      maxLines: 1,
                      overflow: TextOverflow.ellipsis,
                      style: const TextStyle(fontWeight: FontWeight.w600)),
                ),
                const SizedBox(width: 8),
                Container(
                  padding:
                      const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
                  decoration: BoxDecoration(
                    color: Colors.blue.withValues(alpha: 0.12),
                    borderRadius: BorderRadius.circular(8),
                  ),
                  child: Text('${c.totalDemand} SV',
                      style: const TextStyle(
                          color: Colors.blue,
                          fontSize: 12,
                          fontWeight: FontWeight.bold)),
                ),
              ],
            ),
            const SizedBox(height: 2),
            Text('${c.credits} TC',
                style: TextStyle(fontSize: 11, color: Colors.grey.shade600)),
            const SizedBox(height: 4),
            Wrap(
              spacing: 6,
              runSpacing: 4,
              children: [
                if ((c.byPriority[1] ?? 0) > 0)
                  _mini('P1: ${c.byPriority[1]}', Colors.orange),
                if ((c.byPriority[2] ?? 0) > 0)
                  _mini('P2: ${c.byPriority[2]}', Colors.blue),
                if ((c.byPriority[3] ?? 0) > 0)
                  _mini('P3: ${c.byPriority[3]}', Colors.grey),
                _mini('Đỏ ${c.byRisk['red'] ?? 0}', RiskLevel.red.color),
                _mini('Vàng ${c.byRisk['yellow'] ?? 0}', RiskLevel.yellow.color),
                _mini('Xanh ${c.byRisk['green'] ?? 0}', RiskLevel.green.color),
              ],
            ),
          ],
        ),
      ),
    );
  }

  Widget _mini(String text, Color color) => Text(text,
      style: TextStyle(fontSize: 11, color: color, fontWeight: FontWeight.w500));

  Widget _sendArea(AdvisorProvider provider) {
    final sentAt = provider.aggregateSentAt;
    return Column(
      children: [
        if (sentAt != null)
          Container(
            width: double.infinity,
            margin: const EdgeInsets.only(bottom: 8),
            padding: const EdgeInsets.all(10),
            decoration: BoxDecoration(
              color: RiskLevel.green.color.withValues(alpha: 0.12),
              borderRadius: BorderRadius.circular(8),
            ),
            child: Row(
              children: [
                Icon(Icons.check_circle, color: RiskLevel.green.color, size: 18),
                const SizedBox(width: 8),
                Expanded(
                  child: Text('Đã gửi Nhà trường lúc ${_fmt(sentAt)}',
                      style: TextStyle(
                          color: RiskLevel.green.color,
                          fontWeight: FontWeight.w600)),
                ),
              ],
            ),
          ),
        SizedBox(
          width: double.infinity,
          child: FilledButton.icon(
            onPressed: _sending ? null : () => _send(provider),
            icon: _sending
                ? const SizedBox(
                    width: 16,
                    height: 16,
                    child: CircularProgressIndicator(strokeWidth: 2))
                : const Icon(Icons.send),
            label: Text(sentAt == null
                ? 'Gửi Nhà trường'
                : 'Gửi lại Nhà trường'),
          ),
        ),
      ],
    );
  }

  Future<void> _send(AdvisorProvider provider) async {
    final confirmed = await showDialog<bool>(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: const Text('Gửi báo cáo tổng hợp'),
        content: const Text(
            'Gửi báo cáo nhu cầu môn học của lớp phụ trách lên Nhà trường '
            '(admin web) để lên kế hoạch mở lớp và phân công giảng viên?'),
        actions: [
          TextButton(
              onPressed: () => Navigator.pop(dialogContext, false),
              child: const Text('Hủy')),
          FilledButton(
              onPressed: () => Navigator.pop(dialogContext, true),
              child: const Text('Gửi')),
        ],
      ),
    );
    if (confirmed != true) return;

    setState(() => _sending = true);
    final result = await provider.sendAggregate();
    if (!mounted) return;
    setState(() => _sending = false);
    _showResult(result);
  }

  void _showResult(AggregateSendResult result) {
    showDialog(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: const Text('Đã gửi báo cáo'),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text('Mã báo cáo: ${result.reportId}'),
            Text('Thời điểm: ${_fmt(result.sentAt)}'),
            Text('Số môn: ${result.courseCount}'),
            Text('Tổng lượt đăng ký: ${result.totalDemand}'),
            const SizedBox(height: 8),
            const Text(
              'Nhà trường (admin web) đã nhận báo cáo để lên kế hoạch tổ chức lớp.',
              style: TextStyle(fontSize: 11, fontStyle: FontStyle.italic),
            ),
          ],
        ),
        actions: [
          TextButton(
              onPressed: () => Navigator.pop(dialogContext),
              child: const Text('Đóng')),
        ],
      ),
    );
  }

  String _fmt(DateTime d) {
    String two(int n) => n.toString().padLeft(2, '0');
    return '${two(d.day)}/${two(d.month)}/${d.year} ${two(d.hour)}:${two(d.minute)}';
  }
}
