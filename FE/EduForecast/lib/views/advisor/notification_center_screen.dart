import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../models/service_models.dart';
import '../../providers/advisor_provider.dart';
import '../../services/mock_curriculum.dart';

class NotificationCenterScreen extends StatefulWidget {
  const NotificationCenterScreen({super.key});

  @override
  State<NotificationCenterScreen> createState() =>
      _NotificationCenterScreenState();
}

class _NotificationCenterScreenState extends State<NotificationCenterScreen> {
  String _audience = 'RED';
  final _channels = {'PUSH': true, 'EMAIL': false, 'SMS': false};
  String _templateId = notificationTemplates.first.templateId;
  late final _contentController =
      TextEditingController(text: notificationTemplates.first.content);
  bool _sending = false;

  @override
  void dispose() {
    _contentController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final provider = context.watch<AdvisorProvider>();
    return ListView(
      padding: const EdgeInsets.all(16),
      children: [
        const Text('Đối tượng nhận',
            style: TextStyle(fontWeight: FontWeight.bold)),
        const SizedBox(height: 8),
        DropdownButtonFormField<String>(
          value: _audience,
          isExpanded: true,
          decoration: const InputDecoration(border: OutlineInputBorder()),
          items: const [
            DropdownMenuItem(value: 'RED', child: Text('Nhóm rủi ro Đỏ')),
            DropdownMenuItem(
                value: 'NO_ROADMAP', child: Text('Nhóm chưa gửi lộ trình đăng ký')),
          ],
          onChanged: (v) => setState(() => _audience = v ?? 'RED'),
        ),
        const SizedBox(height: 16),
        const Text('Kênh gửi', style: TextStyle(fontWeight: FontWeight.bold)),
        for (final entry in _channels.entries)
          CheckboxListTile(
            dense: true,
            contentPadding: EdgeInsets.zero,
            title: Text(_channelLabel(entry.key)),
            value: entry.value,
            onChanged: (v) => setState(() => _channels[entry.key] = v ?? false),
          ),
        const SizedBox(height: 8),
        const Text('Mẫu thông báo',
            style: TextStyle(fontWeight: FontWeight.bold)),
        const SizedBox(height: 8),
        DropdownButtonFormField<String>(
          value: _templateId,
          isExpanded: true,
          decoration: const InputDecoration(border: OutlineInputBorder()),
          items: [
            for (final t in notificationTemplates)
              DropdownMenuItem(
                value: t.templateId,
                child: Text(t.title,
                    maxLines: 1, overflow: TextOverflow.ellipsis),
              ),
          ],
          onChanged: _onTemplateChanged,
        ),
        const SizedBox(height: 12),
        TextField(
          controller: _contentController,
          maxLines: 4,
          decoration: const InputDecoration(
              labelText: 'Nội dung thông báo',
              border: OutlineInputBorder(),
              alignLabelWithHint: true),
        ),
        const SizedBox(height: 16),
        FilledButton.icon(
          onPressed: _sending ? null : () => _send(provider),
          icon: _sending
              ? const SizedBox(
                  width: 16,
                  height: 16,
                  child: CircularProgressIndicator(strokeWidth: 2))
              : const Icon(Icons.send),
          label: const Text('Gửi thông báo'),
        ),
      ],
    );
  }

  void _onTemplateChanged(String? id) {
    if (id == null) return;
    final template =
        notificationTemplates.firstWhere((t) => t.templateId == id);
    setState(() {
      _templateId = id;
      _contentController.text = template.content;
    });
  }

  String _channelLabel(String key) =>
      {'PUSH': 'In-App Push Notification', 'EMAIL': 'Email Trường', 'SMS': 'Tin nhắn SMS'}[key]!;

  Future<void> _send(AdvisorProvider provider) async {
    final channels = _channels.entries
        .where((e) => e.value)
        .map((e) => e.key)
        .toList();
    if (channels.isEmpty) {
      ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('Chọn ít nhất 1 kênh gửi')));
      return;
    }
    setState(() => _sending = true);
    final result = await provider.sendBulkNotification(
      audience: _audience,
      channels: channels,
      templateId: _templateId,
      content: _contentController.text,
    );
    if (!mounted) return;
    setState(() => _sending = false);
    _showResult(result);
  }

  void _showResult(SendBulkResult result) {
    showDialog(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: const Text('Đã gửi thành công'),
        content: SizedBox(
          width: double.maxFinite,
          child: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text('Số người nhận: ${result.recipientCount}'),
              const SizedBox(height: 8),
              const Text('Log chi tiết:',
                  style: TextStyle(fontWeight: FontWeight.bold)),
              const SizedBox(height: 4),
              SizedBox(
                height: 200,
                child: ListView(
                  children: [
                    for (final log in result.log)
                      Text(
                        '• ${log.studentName} (${log.studentId}) — ${log.channels.join(', ')}',
                        style: const TextStyle(fontSize: 12),
                      ),
                  ],
                ),
              ),
              const SizedBox(height: 8),
              const Text(
                'Đã ghi thông báo vào Inbox của từng sinh viên (badge đỏ xuất hiện '
                'khi chuyển role).',
                style: TextStyle(fontSize: 11, fontStyle: FontStyle.italic),
              ),
            ],
          ),
        ),
        actions: [
          TextButton(
              onPressed: () => Navigator.pop(dialogContext),
              child: const Text('Đóng')),
        ],
      ),
    );
  }
}
