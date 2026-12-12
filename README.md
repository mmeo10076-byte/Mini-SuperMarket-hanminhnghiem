# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)


> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1 – Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)


---


## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 9.0) chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (GET, POST, PUT, DELETE, Search).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 9.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`.


---


## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ lập trình:** C# (.NET 9.0)
* **Backend:** ASP.NET Core Web API, Controllers, In-Memory Data, LINQ
* **Frontend:** Windows Forms App (.NET 9.0), `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`)
* **Môi trường phát triển:** Visual Studio 2022 / 2026


---


## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-hotensinhvien/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết
│   ├── Controllers/
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng
│   │   └── CustomersController.cs      # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT
│   └── Program.cs                      # Cấu hình dịch vụ & Swagger UI
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── frmLogin.cs                        # Đăng nhập JWT
│   ├── SessionManager.cs               # JWT token, role và ApiClientService
│   ├── Form1.cs                        # Menu điều hướng theo vai trò
│   ├── Program.cs                     # Khởi chạy màn hình đăng nhập
│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (CRUD & Search)
│   └── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (CRUD & Search)
│
└── README.md                           # Tài liệu mô tả dự án

```
---


## 🚀 4. Hướng dẫn Chạy và Kiểm thử Dự án
Cách chạy đồng thời cả 2 Project trên Visual Studio
Mở tệp .sln bằng Visual Studio.

Nhấp chuột phải vào tên Solution (trên cùng) → chọn Properties.

Chọn mục Startup Project → tích chọn Multiple startup projects.

Thiết lập cột Action cho cả 2 project thành Start:

MiniSupermarket.API → Start

MiniSupermarket.WinForms → Start

Nhấn Apply → OK, sau đó nhấn F5 để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms.

> Lưu ý: Đảm bảo số cổng (Port) trong Địa chỉ `ApiClientService.ApiBaseAddress` trong `MiniSupermarket.WinForms/SessionManager.cs` phải khớp cổng HTTPS của API (mặc định `https://localhost:7163/api/`).

---

## Buổi 2 – JWT, phân quyền và validation

Bạn có thể bấm **Đăng xuất / Đổi tài khoản** ở menu chính để về màn hình đăng nhập; hoặc mở thêm một tiến trình WinForms để giữ Cashier và đăng nhập Admin song song. Mỗi tiến trình giữ phiên JWT riêng.

Dự án đã tích hợp đăng nhập JWT cho hai tài khoản thực hành: `admin / 123456` và `cashier / 123456`. `frmLogin` lưu token và role trong `SessionManager`; `ApiClientService` đính kèm Bearer Token vào request. Sau đăng nhập, menu WinForms hiển thị chức năng theo vai trò.

| Chức năng | Admin | Cashier |
| --- | --- | --- |
| Nhóm hàng | Xem, thêm, sửa, xóa | Không được mở; API chỉ cho Admin ghi |
| Khách hàng | Xem, tìm, thêm, sửa, xóa | Xem, tìm, thêm, sửa; không được xóa |
| Endpoint kiểm tra | `GET /api/categories/admin-dashboard` | `GET /api/categories/staff-pos` |

`Customer` kiểm tra tên, số điện thoại, địa chỉ và điểm bằng Data Annotations. `CustomersController` yêu cầu JWT cho toàn bộ endpoint và role Admin riêng cho lệnh xóa. Dữ liệu hiện vẫn lưu In-Memory nên trở về mẫu khi API khởi động lại.

API dùng HTTPS `https://localhost:7163` theo `MiniSupermarket.API/Properties/launchSettings.json`. Nếu thay đổi cổng, cập nhật `ApiClientService.ApiBaseAddress` trong `MiniSupermarket.WinForms/SessionManager.cs`.

---

## 👨‍💻 5. Tác giả
Họ tên sinh viên: Hán Minh Nghiêm

Mã sinh viên: 2124110319

Lớp học phần: CCQ2411E