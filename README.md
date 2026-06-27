# FlowClick — Desktop Workflow Automation Engine

[![.NET 10](https://img.shields.io/badge/.NET-10.0-blue.svg)](https://dotnet.microsoft.com/)
[![WPF](https://img.shields.io/badge/UI-WPF%20%2F%20MVVM-orange.svg)](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/)
[![Platform](https://img.shields.io/badge/Platform-Windows-lightgrey.svg)](https://microsoft.com/windows)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

**FlowClick** là một ứng dụng Desktop tự động hóa quy trình trực quan (Visual Workflow Automation) hiệu năng cao, được thiết kế chuyên biệt để hỗ trợ điền giftcode hàng loạt (Bulk processing) hoặc tự động hóa các thao tác lặp đi lặp lại trên Windows thông qua mô phỏng chuột và bàn phím (Win32 API).

Ứng dụng được xây dựng trên nền tảng **.NET 10**, **WPF (Windows Presentation Foundation)** theo chuẩn mô hình kiến trúc **MVVM** và các nguyên lý thiết kế bền vững (**SOLID**).

---

## ⚡ Các tính năng chính (Key Features)

* **Nhập mã hàng loạt (Bulk Giftcode Input):** Hỗ trợ nhập danh sách hàng ngàn giftcode (mỗi dòng một mã) nhanh chóng bằng cách dán thủ công hoặc tải trực tiếp từ file (`.txt`, `.csv`).
* **Lọc trùng lặp thông minh (Deduplication):** Tự động phát hiện và loại bỏ các mã giftcode trùng lặp trước khi thực thi, đồng thời hiển thị thống kê trực quan theo thời gian thực.
* **Xây dựng quy trình tự động hóa linh hoạt:** Cho phép kéo thả, thêm, xóa, sắp xếp thứ tự thực thi của các hành động (Steps):
  * 🖱 **Click Step:** Click chuột trái, click đúp hoặc click phải tại tọa độ `(X, Y)` tùy chỉnh.
  * ⏱ **Delay Step:** Độ trễ cố định hoặc độ trễ ngẫu nhiên (Min - Max ms) để mô phỏng giống thao tác của người thật nhất.
  * 📋 **Clipboard Step:** Tự động gán clipboard bằng chuỗi định nghĩa sẵn, có hỗ trợ placeholder `{code}` để tự động thay thế bằng giftcode hiện tại.
  * ⌨ **KeyPress Step:** Giả lập bấm tổ hợp phím (ví dụ: `ctrl+a`, `ctrl+v`, `enter`, `tab`...).
* **Lấy tọa độ thông minh (Coordinate Picker Overlay):** Giao diện overlay trong suốt bao phủ màn hình cho phép người dùng click trực tiếp vào vị trí mong muốn để tự động bắt tọa độ `(X, Y)`.
* **Workflow Engine mạnh mẽ:**
  * Hỗ trợ cơ chế **Pause (Tạm dừng) / Resume (Tiếp tục) / Stop (Dừng hẳn)** an toàn và tức thì thông qua `CancellationToken`.
  * Đảm bảo tính nhất quán của luồng UI và luồng giả lập bằng cách thực thi các tác vụ nền trên `Task.Run` và đồng bộ STA Thread cho Clipboard.
* **Quản lý Profile:** Lưu trữ và tải nhanh cấu hình các bước của quy trình dưới dạng tệp tin JSON bằng cơ chế Polymorphic Serialization chuẩn.
* **Giao diện Modern Light & Responsive:** Giao diện tối giản, hiện đại với tông màu Deep Teal chủ đạo dịu mắt, hỗ trợ thanh cuộn chống tràn/ẩn khung khi co giãn thu nhỏ cửa sổ.
* **Nhật ký thời gian thực (Execution Logs):** Bảng log chi tiết cập nhật liên tục tiến trình thực thi, phân biệt rõ thông tin chạy thành công và lỗi (INFO/ERROR).

---

## 🏗 Kiến trúc Solution (Clean Architecture)

Dự án được phân tách rõ ràng thành 5 layers độc lập để dễ dàng bảo trì và viết Unit Tests:

1. **FlowClick.Core:** Chứa các Model (`Profile`, `WorkflowStep`), Enum và các Interface trừu tượng cốt lõi (`IInputSimulator`, `IExecutionContext`...).
2. **FlowClick.Infrastructure:** Triển khai các dịch vụ hệ thống cấp thấp sử dụng Windows P/Invoke (`SendInput`, `SetCursorPos`...) để giả lập hành vi chuột/phím thật.
3. **FlowClick.Engine:** Động cơ thực thi vòng lặp quy trình tự động hóa và quản lý trạng thái (`WorkflowEngine`, `ExecutionContext`).
4. **FlowClick.UI:** Giao diện người dùng WPF hiện đại, tích hợp Microsoft DI Container để quản lý Dependency Injection và MVVM CommunityToolkit.
5. **FlowClick.Tests:** Unit Tests sử dụng xUnit để đảm bảo tính đúng đắn cho Engine, cơ chế Tạm dừng và Serialization của Profile.

---

## 🛠 Hướng dẫn sử dụng nhanh (Quick Start)

### Tạo Workflow điền Giftcode tự động vào Notepad:
1. **Khởi chạy ứng dụng:** Mở FlowClick lên.
2. **Chuẩn bị môi trường:** Mở phần mềm Notepad và kéo sang một góc màn hình dễ nhìn.
3. **Lấy tọa độ:**
   * Chọn bước **`1. Click vào Notepad`** trên danh sách.
   * Tại bảng chi tiết bên phải, nhấn nút **`🎯 Lấy tọa độ màn hình`**.
   * Di chuột và click chuột trái trực tiếp vào vùng soạn thảo văn bản của ứng dụng Notepad. Tọa độ X, Y sẽ tự động được cập nhật.
4. **Thiết lập Giftcodes:**
   * Click **`Tải File`** để nạp file `.txt` chứa danh sách giftcode của bạn, hoặc dán trực tiếp danh sách mã vào khung bên trái.
   * Tích chọn **`Bỏ trùng tự động`** để tối ưu hóa quy trình.
5. **Chạy ứng dụng:**
   * Nhấn nút **`▶ Bắt đầu`** để xem hệ thống thực hiện tự động: *Click vào Notepad -> Chọn tất cả (Ctrl+A) -> Gán clipboard bằng code hiện tại -> Dán (Ctrl+V) -> Xuống dòng (Enter)*.
   * Có thể nhấn **`⏸ Tạm dừng`** hoặc **`⏹ Dừng hẳn`** bất cứ lúc nào.

---

## 💻 Cách cài đặt và chạy mã nguồn (Installation & Run)

### Yêu cầu hệ thống (Prerequisites)
* Windows OS (vì phần mềm sử dụng Win32 API để mô phỏng chuột bàn phím).
* [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) trở lên.

### Các lệnh cơ bản

**1. Khôi phục dependencies:**
```powershell
dotnet restore
```

**2. Biên dịch Solution:**
```powershell
dotnet build
```

**3. Chạy ứng dụng giao diện (UI):**
```powershell
dotnet run --project FlowClick.UI/FlowClick.UI.csproj
```

**4. Chạy Unit Tests:**
```powershell
dotnet test
```

---

## 📝 Quy chuẩn Viết Commit (Conventional Commits)

Mã nguồn tuân thủ quy chuẩn thông điệp commit quốc tế:
* `feat`: Thêm tính năng mới (ví dụ: `feat: implement random delay step`)
* `fix`: Sửa lỗi (ví dụ: `fix: resolve combobox text color in dark mode`)
* `docs`: Cập nhật tài liệu (ví dụ: `docs: add installation instructions to readme`)
* `refactor`: Tái cấu trúc mã nguồn không làm thay đổi tính năng (ví dụ: `refactor: clean input simulator interfaces`)

---

## 📄 Bản quyền (License)
Dự án được phân phối dưới giấy phép **MIT License**. Xem file `LICENSE` để biết thêm chi tiết.

---
*Phát triển và bảo trì bởi **DTlabs***.
