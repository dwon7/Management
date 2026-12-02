/// Nhãn điểm chữ theo thang 4.0 của hệ tín chỉ.
String gradeLabel(double grade) {
  if (grade >= 3.6) return 'A';
  if (grade >= 3.2) return 'B+';
  if (grade >= 2.8) return 'B';
  if (grade >= 2.4) return 'C+';
  if (grade >= 2.0) return 'C';
  if (grade >= 1.5) return 'D+';
  if (grade >= 1.0) return 'D';
  return 'F';
}
