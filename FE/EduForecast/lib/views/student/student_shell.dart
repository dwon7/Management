import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../providers/auth_provider.dart';
import '../../providers/student_provider.dart';
import 'appointment_screen.dart';
import 'notifications_screen.dart';
import 'roadmap_screen.dart';
import 'student_home_screen.dart';
import 'what_if_screen.dart';

class StudentShell extends StatefulWidget {
  final String studentId;

  const StudentShell({super.key, required this.studentId});

  @override
  State<StudentShell> createState() => _StudentShellState();
}

class _StudentShellState extends State<StudentShell> {
  var _index = 0;

  @override
  void initState() {
    super.initState();
    WidgetsBinding.instance.addPostFrameCallback((_) {
      context.read<StudentProvider>().load(widget.studentId);
    });
  }

  @override
  Widget build(BuildContext context) {
    final student = context.watch<StudentProvider>();
    if (student.loading || student.student == null) {
      return const Scaffold(body: Center(child: CircularProgressIndicator()));
    }

    final screens = [
      const StudentHomeScreen(),
      const WhatIfScreen(),
      const RoadmapScreen(),
      const NotificationsScreen(),
    ];

    return Scaffold(
      appBar: AppBar(
        title: const Text('EduForecast'),
        actions: [
          IconButton(
            onPressed: () => setState(() => _index = 3),
            icon: Badge(
              isLabelVisible: student.unreadCount > 0,
              label: Text('${student.unreadCount}'),
              child: const Icon(Icons.notifications),
            ),
          ),
          IconButton(
            onPressed: () => context.read<AuthProvider>().logout(),
            icon: const Icon(Icons.logout),
          ),
        ],
      ),
      body: IndexedStack(index: _index, children: screens),
      bottomNavigationBar: NavigationBar(
        selectedIndex: _index,
        onDestinationSelected: (i) => setState(() => _index = i),
        destinations: const [
          NavigationDestination(icon: Icon(Icons.home), label: 'Trang chủ'),
          NavigationDestination(
              icon: Icon(Icons.calculate), label: 'Mô phỏng'),
          NavigationDestination(icon: Icon(Icons.map), label: 'Lộ trình'),
          NavigationDestination(
              icon: Icon(Icons.notifications), label: 'Thông báo'),
        ],
      ),
      floatingActionButton: _index == 0
          ? FloatingActionButton.extended(
              onPressed: () => Navigator.push(
                context,
                MaterialPageRoute(builder: (_) => const AppointmentScreen()),
              ),
              icon: const Icon(Icons.event),
              label: const Text('Liên hệ CVHT'),
            )
          : null,
    );
  }
}
