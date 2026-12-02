import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../providers/student_provider.dart';
import '../../services/mock_curriculum.dart';

class AppointmentScreen extends StatefulWidget {
  const AppointmentScreen({super.key});

  @override
  State<AppointmentScreen> createState() => _AppointmentScreenState();
}

class _AppointmentScreenState extends State<AppointmentScreen> {
  DateTime? _date;
  String? _slot;
  final _noteController = TextEditingController();
  bool _sending = false;

  @override
  void dispose() {
    _noteController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Đặt lịch tư vấn với CVHT')),
      body: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          Card(
            child: ListTile(
              leading: CircleAvatar(
                backgroundColor: Colors.blue.shade100,
                child: const Icon(Icons.person),
              ),
              title: Text(advisor.fullName,
                  style: const TextStyle(fontWeight: FontWeight.bold)),
              subtitle: Text('${advisor.email}\n${advisor.phone}'),
              isThreeLine: true,
              trailing: IconButton(
                icon: const Icon(Icons.phone),
                onPressed: () {},
              ),
            ),
          ),
          const SizedBox(height: 16),
          Card(
            child: ListTile(
              leading: const Icon(Icons.calendar_month),
              title: Text(_date == null
                  ? 'Chọn ngày hẹn'
                  : 'Ngày ${_date!.day}/${_date!.month}/${_date!.year}'),
              trailing: const Icon(Icons.edit_calendar),
              onTap: () async {
                final picked = await showDatePicker(
                  context: context,
                  initialDate: DateTime.now().add(const Duration(days: 1)),
                  firstDate: DateTime.now(),
                  lastDate: DateTime.now().add(const Duration(days: 30)),
                );
                if (picked != null) setState(() => _date = picked);
              },
            ),
          ),
          const SizedBox(height: 12),
          const Text('Khung giờ tư vấn'),
          const SizedBox(height: 8),
          Wrap(
            spacing: 8,
            children: [
              for (final slot in timeSlots)
                ChoiceChip(
                  label: Text(slot),
                  selected: _slot == slot,
                  onSelected: (_) => setState(() => _slot = slot),
                ),
            ],
          ),
          const SizedBox(height: 16),
          TextField(
            controller: _noteController,
            maxLines: 3,
            decoration: const InputDecoration(
              labelText: 'Ghi chú / thắc mắc gửi CVHT',
              border: OutlineInputBorder(),
            ),
          ),
          const SizedBox(height: 16),
          FilledButton(
            onPressed: _canSubmit && !_sending ? _submit : null,
            child: _sending
                ? const SizedBox(
                    height: 20,
                    width: 20,
                    child: CircularProgressIndicator(strokeWidth: 2),
                  )
                : const Text('Đặt lịch hẹn'),
          ),
        ],
      ),
    );
  }

  bool get _canSubmit => _date != null && _slot != null;

  Future<void> _submit() async {
    setState(() => _sending = true);
    final provider = context.read<StudentProvider>();
    await provider.createAppointment(
      date: _date!,
      slot: _slot!,
      note: _noteController.text,
    );
    if (!mounted) return;
    setState(() => _sending = false);
    showDialog(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: const Text('Đã xác nhận lịch hẹn'),
        content: Text(
            'Lịch tư vấn ngày ${_date!.day}/${_date!.month}/${_date!.year}, '
            'khung giờ $_slot đã được xác nhận. CVHT nhận được thông báo.'),
        actions: [
          TextButton(
            onPressed: () {
              Navigator.pop(dialogContext);
              Navigator.pop(context);
            },
            child: const Text('Đóng'),
          ),
        ],
      ),
    );
  }
}
