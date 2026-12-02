import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../providers/auth_provider.dart';

class LoginScreen extends StatefulWidget {
  const LoginScreen({super.key});

  @override
  State<LoginScreen> createState() => _LoginScreenState();
}

class _LoginScreenState extends State<LoginScreen> {
  final _usernameController = TextEditingController();
  final _passwordController = TextEditingController();

  @override
  void dispose() {
    _usernameController.dispose();
    _passwordController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final auth = context.watch<AuthProvider>();
    return Scaffold(
      body: SafeArea(
        child: Center(
          child: SingleChildScrollView(
            padding: const EdgeInsets.all(24),
            child: Column(
              mainAxisAlignment: MainAxisAlignment.center,
              children: [
                Icon(Icons.school, size: 72, color: Theme.of(context).primaryColor),
                const SizedBox(height: 8),
                const Text('EduForecast',
                    style:
                        TextStyle(fontSize: 28, fontWeight: FontWeight.bold)),
                const Text('Dự báo nguy cơ học tập & tư vấn lộ trình',
                    style: TextStyle(color: Colors.grey)),
                const SizedBox(height: 32),
                TextField(
                  controller: _usernameController,
                  decoration: const InputDecoration(
                    labelText: 'Mã sinh viên / Mã giảng viên',
                    border: OutlineInputBorder(),
                    prefixIcon: Icon(Icons.person),
                  ),
                ),
                const SizedBox(height: 12),
                TextField(
                  controller: _passwordController,
                  obscureText: true,
                  decoration: const InputDecoration(
                    labelText: 'Mật khẩu',
                    border: OutlineInputBorder(),
                    prefixIcon: Icon(Icons.lock),
                  ),
                ),
                if (auth.error != null) ...[
                  const SizedBox(height: 8),
                  Text(auth.error!,
                      style: const TextStyle(color: Colors.red)),
                ],
                const SizedBox(height: 16),
                SizedBox(
                  width: double.infinity,
                  child: FilledButton(
                    onPressed: () => auth.login(
                        _usernameController.text.trim(),
                        _passwordController.text),
                    child: const Text('Đăng nhập'),
                  ),
                ),
                const SizedBox(height: 24),
                const Text('Tài khoản demo (bấm để đăng nhập nhanh)',
                    style: TextStyle(color: Colors.grey, fontSize: 13)),
                const SizedBox(height: 8),
                _demoButton(
                  icon: Icons.person,
                  label: 'Sinh viên — Nguyễn Văn A (SV621001)',
                  username: 'SV621001',
                ),
                const SizedBox(height: 8),
                _demoButton(
                  icon: Icons.supervisor_account,
                  label: 'Cố vấn học tập — TS. Trần Văn Bình (GV001)',
                  username: 'GV001',
                ),
              ],
            ),
          ),
        ),
      ),
    );
  }

  Widget _demoButton(
      {required IconData icon, required String label, required String username}) {
    return OutlinedButton.icon(
      onPressed: () => context.read<AuthProvider>().login(username, '123'),
      icon: Icon(icon),
      label: Text(label),
    );
  }
}
