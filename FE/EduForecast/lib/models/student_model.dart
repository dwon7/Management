import 'risk_level.dart';

class StudentModel {
  final String studentId;
  final String fullName;
  final String className;
  final String major;
  final double cpa;
  final double gpaLastSemester;
  final int debtCredits;
  final int accumulatedCredits;
  final RiskLevel riskLevel;
  final bool isRegistrationLocked;
  final AdvisedStatus advisedStatus;
  final double lmsAttendanceRate;

  const StudentModel({
    required this.studentId,
    required this.fullName,
    required this.className,
    required this.major,
    required this.cpa,
    required this.gpaLastSemester,
    required this.debtCredits,
    required this.accumulatedCredits,
    required this.riskLevel,
    required this.isRegistrationLocked,
    this.advisedStatus = AdvisedStatus.none,
    this.lmsAttendanceRate = 100,
  });

  StudentModel copyWith({
    RiskLevel? riskLevel,
    bool? isRegistrationLocked,
    AdvisedStatus? advisedStatus,
  }) {
    return StudentModel(
      studentId: studentId,
      fullName: fullName,
      className: className,
      major: major,
      cpa: cpa,
      gpaLastSemester: gpaLastSemester,
      debtCredits: debtCredits,
      accumulatedCredits: accumulatedCredits,
      riskLevel: riskLevel ?? this.riskLevel,
      isRegistrationLocked: isRegistrationLocked ?? this.isRegistrationLocked,
      advisedStatus: advisedStatus ?? this.advisedStatus,
      lmsAttendanceRate: lmsAttendanceRate,
    );
  }
}

class StudentAlert {
  final String title;
  final String message;

  const StudentAlert({required this.title, required this.message});
}
