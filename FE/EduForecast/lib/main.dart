import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import 'providers/advisor_provider.dart';
import 'providers/auth_provider.dart';
import 'providers/student_provider.dart';
import 'services/api_data_service.dart';
import 'services/data_service.dart';
import 'services/mock_data_service.dart';
import 'views/auth/login_screen.dart';
import 'views/advisor/advisor_shell.dart';
import 'views/student/student_shell.dart';

/// true  = gọi backend thật (BE/HongHaDSS/HongHaDSS.API, module mobile EduForecast).
/// false = demo offline bằng dữ liệu giả lập (MockDataService), không cần chạy backend.
/// Đổi về false nếu backend chưa chạy (xem lib/config/api_config.dart để chỉnh host/port).
const bool kUseRealApi = true;

void main() {
  runApp(const EduForecastApp());
}

class EduForecastApp extends StatefulWidget {
  const EduForecastApp({super.key});

  @override
  State<EduForecastApp> createState() => _EduForecastAppState();
}

class _EduForecastAppState extends State<EduForecastApp> {
  // 1 instance DataService dùng chung cho cả 2 role —
  // đảm bảo luồng 2 chiều (submit/duyệt/thông báo) thấy cùng state.
  // Tạo 1 lần ở State, KHÔNG trong build() — nếu không mọi rebuild sẽ reset demo.
  final DataService _service = kUseRealApi ? ApiDataService() : MockDataService();

  @override
  Widget build(BuildContext context) {
    return MultiProvider(
      providers: [
        Provider<DataService>.value(value: _service),
        ChangeNotifierProvider(
          create: (c) => AuthProvider(service: c.read<DataService>()),
        ),
        ChangeNotifierProvider(
          create: (c) => StudentProvider(service: c.read<DataService>()),
        ),
        ChangeNotifierProvider(
          create: (c) => AdvisorProvider(service: c.read<DataService>()),
        ),
      ],
      child: MaterialApp(
        title: 'EduForecast',
        debugShowCheckedModeBanner: false,
        theme: ThemeData(
          useMaterial3: true,
          colorScheme: ColorScheme.fromSeed(seedColor: const Color(0xFF1565C0)),
        ),
        home: const RootScreen(),
      ),
    );
  }
}

class RootScreen extends StatelessWidget {
  const RootScreen({super.key});

  @override
  Widget build(BuildContext context) {
    final auth = context.watch<AuthProvider>();
    if (auth.loading) {
      return const Scaffold(body: Center(child: CircularProgressIndicator()));
    }
    if (auth.userId == null) {
      return const LoginScreen();
    }
    if (auth.isStudent) {
      return StudentShell(studentId: auth.userId!);
    }
    return AdvisorShell(advisorId: auth.userId!);
  }
}
