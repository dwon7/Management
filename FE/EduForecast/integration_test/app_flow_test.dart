import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:integration_test/integration_test.dart';
import 'package:provider/provider.dart';

import 'package:edu_forecast/main.dart';
import 'package:edu_forecast/models/course_model.dart';
import 'package:edu_forecast/providers/advisor_provider.dart';
import 'package:edu_forecast/providers/student_provider.dart';
import 'package:edu_forecast/views/advisor/report_aggregate_screen.dart';
import 'package:edu_forecast/views/advisor/student_detail_screen.dart';
import 'package:edu_forecast/views/student/student_home_screen.dart';

void main() {
  IntegrationTestWidgetsFlutterBinding.ensureInitialized();

  testWidgets('Luồng Sinh viên: login → S1 → S2 What-if → S3 Roadmap',
      (tester) async {
    await tester.pumpWidget(const EduForecastApp());
    await tester.pumpAndSettle();

    // --- Login: 1-tap demo student ---
    expect(find.textContaining('Sinh viên — Nguyễn Văn A'), findsOneWidget);
    await tester.tap(find.textContaining('Sinh viên — Nguyễn Văn A'));
    await tester.pumpAndSettle();

    // --- S1 Home ---
    expect(find.text('Nguyễn Văn A'), findsWidgets);
    expect(find.text('1.42'), findsWidgets);
    expect(find.textContaining('Nguy cơ Cao'), findsWidgets);
    expect(find.textContaining('Nợ môn tiên quyết'), findsOneWidget);

    // --- S2 What-if ---
    await tester.tap(find.text('Mô phỏng'));
    await tester.pumpAndSettle();
    expect(find.text('Mô phỏng điểm số giả định'), findsOneWidget);
    // Mặc định các slider = 2.0 → CPA dự kiến 1.75 (Vàng)
    expect(find.textContaining('Dự kiến: 1.75'), findsOneWidget);

    // Kéo slider đầu tiên lên A → CPA dự kiến 1.90
    final sliders = find.byType(Slider);
    await tester.drag(sliders.first, const Offset(600, 0));
    await tester.pumpAndSettle();
    expect(find.textContaining('Dự kiến: 1.90'), findsOneWidget);

    // --- S3 Roadmap ---
    await tester.tap(find.text('Lộ trình'));
    await tester.pumpAndSettle();
    expect(find.textContaining('Ưu tiên 1'), findsOneWidget);
    expect(find.text('Lập trình C'), findsWidgets);

    // Tick 1 môn và gửi duyệt
    await tester.tap(find.text('Lập trình C').first);
    await tester.pumpAndSettle();
    await tester.tap(find.text('Gửi CVHT Phê duyệt'));
    await tester.pumpAndSettle();
    expect(find.textContaining('Đã gửi lộ trình'), findsWidgets);
  });

  testWidgets('Luồng khép kín: SV gửi lộ trình → CVHT duyệt → SV thấy kết quả',
      (tester) async {
    await tester.pumpWidget(const EduForecastApp());
    await tester.pumpAndSettle();

    // --- SV: login + gửi lộ trình ---
    await tester.tap(find.textContaining('Sinh viên — Nguyễn Văn A'));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Lộ trình'));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Lập trình C').first);
    await tester.pumpAndSettle();
    await tester.tap(find.text('Gửi CVHT Phê duyệt'));
    await tester.pumpAndSettle();
    // Đợi SnackBar "Đã gửi lộ trình" tự tan để không che nút ở màn sau.
    await tester.pump(const Duration(seconds: 5));
    await tester.pumpAndSettle();

    // --- Logout, CVHT login ---
    await tester.tap(find.byIcon(Icons.logout));
    await tester.pumpAndSettle();
    await tester.tap(find.textContaining('Cố vấn học tập — TS. Trần Văn Bình'));
    await tester.pumpAndSettle();
    expect(find.textContaining('Phân bổ rủi ro'), findsOneWidget);

    // --- A2: filter Đỏ, mở chi tiết SV621001 ---
    await tester.tap(find.text('Sinh viên'));
    await tester.pumpAndSettle();
    await tester.tap(find.textContaining('Mức Đỏ'));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Nguyễn Văn A').first);
    await tester.pumpAndSettle();

    // --- A3: phê duyệt (nút hành động nằm đầu màn sau khi ưu tiên lại) ---
    final approveButton = find.text('Phê duyệt lộ trình');
    await tester.ensureVisible(approveButton);
    await tester.pumpAndSettle();
    await tester.tap(approveButton);
    await tester.pumpAndSettle();
    // Kiểm chứng qua state provider (tránh phụ thuộc vị trí cuộn trên từng máy).
    final detailContext = tester.element(find.byType(StudentDetailScreen));
    final advisor =
        Provider.of<AdvisorProvider>(detailContext, listen: false);
    expect(advisor.selectedDetail!.submission!.status,
        SubmissionStatus.approved);

    // --- A3: biểu đồ radar + CPA (cuộn tới) ---
    final radarTitle = find.text('Chỉ số rủi ro (Radar)');
    await tester.scrollUntilVisible(radarTitle, 300,
        scrollable: find.byType(Scrollable).first);
    expect(radarTitle, findsOneWidget);
    final cpaChartTitle = find.text('Biến động CPA 5 học kỳ');
    await tester.scrollUntilVisible(cpaChartTitle, 300,
        scrollable: find.byType(Scrollable).first);
    expect(cpaChartTitle, findsOneWidget);

    // --- Quay lại, logout, SV login kiểm chứng ---
    await tester.pageBack();
    await tester.pumpAndSettle();
    await tester.tap(find.byIcon(Icons.logout));
    await tester.pumpAndSettle();
    await tester.tap(find.textContaining('Sinh viên — Nguyễn Văn A'));
    await tester.pumpAndSettle();
    expect(find.text('1.42'), findsWidgets);
    final homeContext = tester.element(find.byType(StudentHomeScreen));
    final studentP = Provider.of<StudentProvider>(homeContext, listen: false);
    expect(studentP.submission!.status, SubmissionStatus.approved);
  });

  testWidgets('Luồng CVHT: A5 báo cáo tổng hợp → gửi Nhà trường', (tester) async {
    await tester.pumpWidget(const EduForecastApp());
    await tester.pumpAndSettle();

    // --- Login CVHT ---
    await tester.tap(find.textContaining('Cố vấn học tập — TS. Trần Văn Bình'));
    await tester.pumpAndSettle();

    // --- Mở tab Báo cáo ---
    await tester.tap(find.text('Báo cáo'));
    await tester.pumpAndSettle();
    expect(find.text('Báo cáo tổng hợp lộ trình'), findsOneWidget);

    final ctx = tester.element(find.byType(ReportAggregateScreen));
    final adv = Provider.of<AdvisorProvider>(ctx, listen: false);
    expect(adv.aggregate, isNotNull);
    expect(adv.aggregate!.totalStudents, 70);
    expect(adv.aggregate!.courseDemand, isNotEmpty);

    // --- Gửi Nhà trường ---
    final sendBtn = find.text('Gửi Nhà trường');
    await tester.scrollUntilVisible(sendBtn, 300,
        scrollable: find.byType(Scrollable).first);
    await tester.ensureVisible(sendBtn);
    await tester.pumpAndSettle();
    await tester.tap(sendBtn);
    await tester.pumpAndSettle();
    await tester.tap(find.widgetWithText(FilledButton, 'Gửi'));
    await tester.pumpAndSettle();

    expect(find.text('Đã gửi báo cáo'), findsOneWidget);
    expect(adv.aggregateSentAt, isNotNull);
  });
}
