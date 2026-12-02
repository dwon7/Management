import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../providers/student_provider.dart';

class NotificationsScreen extends StatelessWidget {
  const NotificationsScreen({super.key});

  @override
  Widget build(BuildContext context) {
    final provider = context.watch<StudentProvider>();
    if (provider.notifications.isEmpty) {
      return const Center(
        child: Text('Chưa có thông báo', style: TextStyle(color: Colors.grey)),
      );
    }
    return ListView.builder(
      padding: const EdgeInsets.all(12),
      itemCount: provider.notifications.length,
      itemBuilder: (context, index) {
        final notification = provider.notifications[index];
        return Card(
          child: ListTile(
            onTap: () {
              if (!notification.isRead) {
                provider.markNotificationRead(notification.id);
              }
            },
            leading: Icon(
              notification.isRead ? Icons.notifications_none : Icons.notifications_active,
              color: notification.isRead ? Colors.grey : Colors.red,
            ),
            title: Text(
              notification.title,
              style: TextStyle(
                fontWeight: notification.isRead ? FontWeight.normal : FontWeight.bold,
              ),
            ),
            subtitle: Text(notification.body, style: const TextStyle(fontSize: 12)),
            trailing: Text(
              '${notification.createdAt.day}/${notification.createdAt.month}',
              style: const TextStyle(fontSize: 11, color: Colors.grey),
            ),
          ),
        );
      },
    );
  }
}
