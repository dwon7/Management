import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../providers/advisor_provider.dart';
import '../../providers/auth_provider.dart';
import 'advisor_dashboard_screen.dart';
import 'notification_center_screen.dart';
import 'report_aggregate_screen.dart';
import 'student_list_screen.dart';

class AdvisorShell extends StatefulWidget {
  final String advisorId;

  const AdvisorShell({super.key, required this.advisorId});

  @override
  State<AdvisorShell> createState() => _AdvisorShellState();
}

class _AdvisorShellState extends State<AdvisorShell> {
  var _index = 0;

  @override
  void initState() {
    super.initState();
    WidgetsBinding.instance.addPostFrameCallback((_) {
      context.read<AdvisorProvider>().load(widget.advisorId);
    });
  }

  @override
  Widget build(BuildContext context) {
    final advisor = context.watch<AdvisorProvider>();
    if (advisor.loading && advisor.students.isEmpty) {
      return const Scaffold(body: Center(child: CircularProgressIndicator()));
    }

    final screens = [
      AdvisorDashboardScreen(onGoToNotifications: () => setState(() => _index = 2)),
      const StudentListScreen(),
      const NotificationCenterScreen(),
      const ReportAggregateScreen(),
    ];

    return Scaffold(
      appBar: AppBar(
        title: Text(switch (_index) {
          0 => 'Tổng quan lớp phụ trách',
          1 => 'Quản lý sinh viên',
          2 => 'Trung tâm thông báo',
          _ => 'Báo cáo tổng hợp',
        }),
        actions: [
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
          NavigationDestination(icon: Icon(Icons.dashboard), label: 'Tổng quan'),
          NavigationDestination(icon: Icon(Icons.people), label: 'Sinh viên'),
          NavigationDestination(icon: Icon(Icons.campaign), label: 'Gửi TB'),
          NavigationDestination(
              icon: Icon(Icons.assessment), label: 'Báo cáo'),
        ],
      ),
    );
  }
}
