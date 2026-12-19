# 🖊️ SUNNY — HỆ THỐNG QUẢN LÝ CỬA HÀNG VĂN PHÒNG PHẨM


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
| Nhóm hàng | Xem, thêm, sửa, xóa | Chỉ xem danh sách |
| Khách hàng | Xem, tìm, thêm, sửa, xóa | Không được truy cập |
| Endpoint kiểm tra | `GET /api/categories/admin-dashboard` | `GET /api/categories/staff-pos` |

`Customer` kiểm tra tên, số điện thoại, địa chỉ và điểm bằng Data Annotations. `CustomersController` chỉ cho phép Admin truy cập; Cashier bị chặn ở backend. Dữ liệu hiện vẫn lưu In-Memory nên trở về mẫu khi API khởi động lại.

API dùng HTTPS `https://localhost:7163` theo `MiniSupermarket.API/Properties/launchSettings.json`. Nếu thay đổi cổng, cập nhật `ApiClientService.ApiBaseAddress` trong `MiniSupermarket.WinForms/SessionManager.cs`.

---

## Buổi 3 – SQL Server và Entity Framework Core

Đề tài: **Xây dựng Hệ thống Quản lý Cửa hàng Bán lẻ áp dụng Cơ chế Bảo mật JWT — Cửa hàng Văn phòng phẩm Sunny**.

Buổi 3 thay lưu dữ liệu In-Memory bằng SQL Server và EF Core Code-First. `SupermarketDbContext` ánh xạ đủ sáu bảng `Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`. Các khóa ngoại nối sản phẩm với nhóm hàng, hóa đơn với khách hàng, và chi tiết hóa đơn với hóa đơn/sản phẩm. `Product` có giá vốn, giá bán, tồn kho, đơn vị tính và mã vạch duy nhất.

Cơ sở dữ liệu mặc định là `MiniSupermarketDb` trên `(localdb)\MSSQLLocalDB`. Chuỗi kết nối nằm trong `MiniSupermarket.API/appsettings.json`. Nếu dùng SQL Server Express, đổi `Server=(localdb)\MSSQLLocalDB` thành `Server=.\SQLEXPRESS`.

### Tạo hoặc cập nhật cơ sở dữ liệu

Trong Visual Studio, chọn project `MiniSupermarket.API` làm Default project ở Package Manager Console, rồi chạy:

```powershell
Update-Database
```

Hoặc dùng terminal tại thư mục solution:

```powershell
dotnet tool restore
dotnet ef database update --project MiniSupermarket.API
```

Các migration gồm `InitialCreateDatabase`, `AddCustomersTable` và `AddUsersOrdersOrderDetails`. Sau khi cập nhật, SQL Server có đủ sáu bảng, 15 nhóm hàng văn phòng phẩm Sunny, 3 khách hàng mẫu và hai tài khoản đăng nhập mẫu (`admin / 123456`, `cashier / 123456`). Mật khẩu tài khoản được lưu dưới dạng hash. Cột `Price` cũ được đổi tên thành `SellingPrice` để giữ lại giá đã lưu; `CostPrice` và `Unit` được thêm mới.

Phần Buổi 3 hiện có API EF Core cho Categories và Customers; sáu bảng đã sẵn sàng làm nền cho các phân hệ sản phẩm, nhân viên và đơn hàng trong các bước tiếp theo. Mô tả POS yêu cầu giao dịch ADO.NET có transaction và báo cáo Stored Procedure; đây là nghiệp vụ mở rộng, chưa được tạo chỉ bằng việc thêm sáu bảng.

---

## Buổi 4 – Form Shell, điều hướng động và phân quyền giao diện

WinForms hiện dùng `Form1` làm Single-Form Shell: sidebar cố định, header có thông tin phiên làm việc và vùng `panelMainContent` ảo để nhúng Form con (`TopLevel = false`, bỏ viền, `Dock = Fill`). Form con cũ được đóng trước khi chuyển màn hình; tiêu đề và màu nút menu đồng bộ theo màn hình đang chọn. Đăng xuất xóa token, tên đăng nhập và vai trò rồi quay lại màn hình đăng nhập.

| Vai trò | Màn hình mặc định | Màn hình được phép |
| --- | --- | --- |
| Admin | Quản lý Danh mục | POS, Danh mục, Sản phẩm, Khách hàng, Báo cáo, Tài khoản |
| Cashier | POS | POS, Khách hàng |
| Warehouse | Sản phẩm | Danh mục, Sản phẩm |

Các màn hình Categories và Customers dùng API hiện có. FormUserManagement đọc và ghi trực tiếp bảng `Users` qua API Admin-only: xem danh sách, tạo tài khoản, đặt lại mật khẩu và khóa/mở khóa. FormProductManagement đã nối CRUD/lọc với các bảng `Products` và `Categories`, chỉ cho Admin/Warehouse thao tác. FormPOS và FormQuickReport vẫn là giao diện khung vì API `orders/checkout` và endpoint báo cáo thuộc hướng tích hợp Buổi 5 trong tài liệu thực hành. Báo cáo có kiểm tra quyền Admin ở action ngoài việc ẩn menu theo vai trò.

Tài khoản mẫu đăng nhập theo cơ sở dữ liệu hiện tại là `admin`, `cashier` và `cashier2`; mật khẩu ban đầu là `123456`. Migration `AlignSampleUsernames` đồng bộ ba tài khoản này vào dữ liệu seed của EF Core. Chạy `dotnet ef database update --project MiniSupermarket.API` để áp dụng migration trên cơ sở dữ liệu mới hoặc cập nhật cơ sở dữ liệu hiện có.

---

## 👨‍💻 5. Tác giả
Họ tên sinh viên: Hán Minh Nghiêm

Mã sinh viên: 2124110319

Lớp học phần: CCQ2411E
