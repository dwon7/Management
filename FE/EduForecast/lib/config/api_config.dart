import 'dart:io' show Platform;

import 'package:flutter/foundation.dart' show kIsWeb;

/// Cấu hình kết nối backend thật (HongHaDSS.API, module mobile EduForecast).
/// Xem BE/HongHaDSS/HongHaDSS.API/Controllers/Mobile — route prefix `/api/mobile`.
class ApiConfig {
  /// Cổng API chạy `dotnet run` mặc định (Properties/launchSettings.json).
  static const int _port = 5094;

  /// Base URL tự chọn theo nền tảng đang chạy:
  /// - Android emulator: `localhost` của máy host phải gọi qua `10.0.2.2` (địa chỉ loopback
  ///   đặc biệt Android dành cho máy host, KHÔNG phải `localhost` của chính emulator).
  /// - iOS simulator / Web / Desktop: `localhost` trỏ thẳng về máy host, dùng được luôn.
  /// - Thiết bị thật (điện thoại thật qua USB/WiFi): phải đổi thành IP LAN của máy chạy
  ///   backend (ví dụ 192.168.x.x), vì "localhost" lúc này là chính điện thoại.
  static String get baseUrl {
    if (!kIsWeb && Platform.isAndroid) {
      return 'http://10.0.2.2:$_port/api/mobile';
    }
    return 'http://localhost:$_port/api/mobile';
  }
}
