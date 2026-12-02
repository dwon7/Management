import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../core/widgets/charts.dart';
import '../../models/risk_level.dart';
import '../../providers/advisor_provider.dart';

class AdvisorDashboardScreen extends StatelessWidget {
  final VoidCallback onGoToNotifications;

  const AdvisorDashboardScreen({super.key, required this.onGoToNotifications});

  @override
  Widget build(BuildContext context) {
    final provider = context.watch<AdvisorProvider>();
    return ListView(
      padding: const EdgeInsets.all(16),
      children: [
        _classSelector(context, provider),
        const SizedBox(height: 16),
        Card(
          child: Padding(
            padding: const EdgeInsets.all(16),
            child: Column(
              children: [
                const Text('Phân bổ rủi ro',
                    style: TextStyle(fontWeight: FontWeight.bold)),
                DonutRiskChart(
                  redCount: provider.countByRisk(RiskLevel.red),
                  yellowCount: provider.countByRisk(RiskLevel.yellow),
                  greenCount: provider.countByRisk(RiskLevel.green),
                ),
                _legend(provider),
              ],
            ),
          ),
        ),
        const SizedBox(height: 12),
        _metrics(provider),
        const SizedBox(height: 12),
        Card(
          child: ListTile(
            leading: const Icon(Icons.campaign, color: Colors.orange),
            title: const Text('Gửi thông báo nhắc nhở nhóm Mức Đỏ'),
            trailing: const Icon(Icons.chevron_right),
            onTap: onGoToNotifications,
          ),
        ),
      ],
    );
  }

  Widget _classSelector(BuildContext context, AdvisorProvider provider) {
    return Card(
      child: Padding(
        padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 4),
        child: DropdownButton<String>(
          value: provider.classId,
          isExpanded: true,
          underline: const SizedBox(),
          items: const [
            DropdownMenuItem(value: 'ALL', child: Text('Tất cả lớp phụ trách — 70 SV')),
            DropdownMenuItem(value: 'CNTT K62A', child: Text('Lớp CNTT K62A (35 SV)')),
            DropdownMenuItem(value: 'CNTT K62B', child: Text('Lớp CNTT K62B (35 SV)')),
          ],
          onChanged: (v) {
            if (v != null) provider.setClass(v);
          },
        ),
      ),
    );
  }

  Widget _legend(AdvisorProvider provider) {
    return Wrap(
      spacing: 16,
      children: [
        _legendItem('Đỏ', provider.countByRisk(RiskLevel.red), RiskLevel.red.color),
        _legendItem(
            'Vàng', provider.countByRisk(RiskLevel.yellow), RiskLevel.yellow.color),
        _legendItem(
            'Xanh', provider.countByRisk(RiskLevel.green), RiskLevel.green.color),
      ],
    );
  }

  Widget _legendItem(String label, int count, Color color) {
    return Row(
      mainAxisSize: MainAxisSize.min,
      children: [
        Container(width: 12, height: 12, color: color),
        const SizedBox(width: 4),
        Text('$label ($count)'),
      ],
    );
  }

  Widget _metrics(AdvisorProvider provider) {
    final red = provider.countByRisk(RiskLevel.red);
    return Row(
      children: [
        Expanded(
          child: _metricCard('Sinh viên Mức Đỏ', '$red',
              RiskLevel.red.color, Icons.warning_amber),
        ),
        const SizedBox(width: 8),
        Expanded(
          child: _metricCard('Lộ trình chờ duyệt',
              '${provider.pendingSubmissions.length}', Colors.orange, Icons.pending_actions),
        ),
        const SizedBox(width: 8),
        Expanded(
          child: _metricCard('Lịch hẹn', '${provider.appointments.length}',
              Colors.blue, Icons.event),
        ),
      ],
    );
  }

  Widget _metricCard(String title, String value, Color color, IconData icon) {
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(12),
        child: Column(
          children: [
            Icon(icon, color: color),
            const SizedBox(height: 4),
            Text(value,
                style: TextStyle(
                    fontSize: 20, fontWeight: FontWeight.bold, color: color)),
            Text(title,
                textAlign: TextAlign.center,
                style: TextStyle(fontSize: 11, color: Colors.grey.shade600)),
          ],
        ),
      ),
    );
  }
}
