import 'package:flutter/foundation.dart';

import '../models/risk_level.dart';
import '../services/data_service.dart';
import '../services/mock_data_service.dart';

class AuthProvider extends ChangeNotifier {
  final DataService _service;
  UserRole? role;
  String? userId;
  String? error;
  bool loading = false;

  AuthProvider({DataService? service})
      : _service = service ?? MockDataService();

  bool get isStudent => role == UserRole.student;

  Future<bool> login(String username, String password) async {
    loading = true;
    error = null;
    notifyListeners();
    try {
      final (userRole, id) = await _service.login(username, password);
      role = userRole;
      userId = id;
      loading = false;
      notifyListeners();
      return true;
    } catch (e) {
      loading = false;
      error = 'Sai tài khoản hoặc mật khẩu';
      notifyListeners();
      return false;
    }
  }

  void logout() {
    role = null;
    userId = null;
    error = null;
    notifyListeners();
  }
}
