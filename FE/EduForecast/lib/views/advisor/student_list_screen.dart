import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../models/risk_level.dart';
import '../../models/student_model.dart';
import '../../providers/advisor_provider.dart';
import 'student_detail_screen.dart';

class StudentListScreen extends StatelessWidget {
  const StudentListScreen({super.key});

  @override
  Widget build(BuildContext context) {
    final provider = context.watch<AdvisorProvider>();
    return Column(
      children: [
        Padding(
          padding: const EdgeInsets.fromLTRB(16, 12, 16, 4),
          child: TextField(
            decoration: InputDecoration(
              hintText: 'Tìm theo tên hoặc MSSV',
              prefixIcon: const Icon(Icons.search),
              border: OutlineInputBorder(
                  borderRadius: BorderRadius.circular(12)),
              isDense: true,
            ),
            onChanged: provider.setSearch,
          ),
        ),
        _filterChips(provider),
        Expanded(
          child: ListView.builder(
            padding: const EdgeInsets.symmetric(horizontal: 12),
            itemCount: provider.filteredStudents.length,
            itemBuilder: (context, index) =>
                _studentTile(context, provider.filteredStudents[index]),
          ),
        ),
      ],
    );
  }

  Widget _filterChips(AdvisorProvider provider) {
    final chips = [
      (RiskFilter.all, 'Tất cả', null),
      (RiskFilter.red, 'Mức Đỏ', RiskLevel.red.color),
      (RiskFilter.yellow, 'Mức Vàng', RiskLevel.yellow.color),
      (RiskFilter.debt, 'Nợ > 15 TC', Colors.purple),
    ];
    return SingleChildScrollView(
      scrollDirection: Axis.horizontal,
      padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 4),
      child: Row(
        children: [
          for (final (filter, label, color) in chips)
            Padding(
              padding: const EdgeInsets.only(right: 8),
              child: FilterChip(
                selected: provider.filter == filter,
                label: Text('$label (${_count(provider, filter)})'),
                selectedColor: (color ?? Colors.blue).withValues(alpha: 0.2),
                onSelected: (_) => provider.setFilter(filter),
              ),
            ),
        ],
      ),
    );
  }

  int _count(AdvisorProvider provider, RiskFilter filter) {
    switch (filter) {
      case RiskFilter.red:
        return provider.countByRisk(RiskLevel.red);
      case RiskFilter.yellow:
        return provider.countByRisk(RiskLevel.yellow);
      case RiskFilter.debt:
        return provider.students.where((s) => s.debtCredits > 15).length;
      case RiskFilter.all:
        return provider.students.length;
    }
  }

  Widget _studentTile(BuildContext context, StudentModel student) {
    return Card(
      child: ListTile(
        onTap: () {
          context.read<AdvisorProvider>().selectStudent(student.studentId);
          Navigator.push(
            context,
            MaterialPageRoute(builder: (_) => const StudentDetailScreen()),
          );
        },
        leading: CircleAvatar(
          backgroundColor: student.riskLevel.color.withValues(alpha: 0.2),
          child: Text(student.fullName.split(' ').last,
              style: TextStyle(
                  color: student.riskLevel.color, fontWeight: FontWeight.bold)),
        ),
        title: Row(
          children: [
            Expanded(child: Text(student.fullName)),
            _advisedBadge(student),
          ],
        ),
        subtitle: Text(
            '${student.studentId} • CPA ${student.cpa.toStringAsFixed(2)} • Nợ ${student.debtCredits} TC'),
        trailing: Container(
          padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
          decoration: BoxDecoration(
            color: student.riskLevel.color.withValues(alpha: 0.15),
            borderRadius: BorderRadius.circular(8),
          ),
          child: Text(
            _riskName(student.riskLevel),
            style: TextStyle(color: student.riskLevel.color, fontSize: 12),
          ),
        ),
      ),
    );
  }

  Widget _advisedBadge(StudentModel student) {
    final (label, color) = switch (student.advisedStatus) {
      AdvisedStatus.approved => ('Đã duyệt lộ trình', RiskLevel.green.color),
      AdvisedStatus.advised => ('Đã tư vấn', Colors.orange),
      AdvisedStatus.none => ('', Colors.grey),
    };
    if (label.isEmpty) return const SizedBox.shrink();
    return Container(
      margin: const EdgeInsets.only(left: 6),
      padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 1),
      decoration: BoxDecoration(
        border: Border.all(color: color),
        borderRadius: BorderRadius.circular(6),
      ),
      child: Text(label, style: TextStyle(color: color, fontSize: 10)),
    );
  }

  String _riskName(RiskLevel level) =>
      {RiskLevel.red: 'Đỏ', RiskLevel.yellow: 'Vàng', RiskLevel.green: 'Xanh'}[level]!;
}
