# For Her OMS – Hệ thống Thương mại Điện tử & Quản lý Đơn hàng Đa Chi nhánh

Đồ án Học kỳ Doanh nghiệp – Xây dựng hệ thống bán lẻ trực tuyến (Storefront) và quản trị đơn hàng tập trung (Admin OMS) cho chuỗi thời trang nữ **For Her** (Showroom Quận 3 & Showroom Quận 6).

---

## 1. Công nghệ sử dụng

- **Nền tảng:** ASP.NET Core 10.0 MVC (`net10.0`)
- **Cơ sở dữ liệu & ORM:** SQL Server / SQL Server LocalDB + Entity Framework Core 10.0 (Code-First Migrations)
- **Xác thực & Phân quyền:** ASP.NET Core Identity (RBAC 3 vai trò: `Admin`, `Staff`, `Customer`)
- **Giao diện:** Razor Views, Bootstrap 5, Bootstrap Icons, Chart.js

---

## 2. Hướng dẫn cài đặt và chạy dự án (Tự động 100%)

Dự án đã được cấu hình **tự động khởi tạo CSDL (`Database.Migrate()`) và tự động nạp dữ liệu mẫu (`DbSeeder.SeedAsync()`)** ngay khi khởi chạy lần đầu. Không cần chạy script SQL hay lệnh migration thủ công.

### Yêu cầu môi trường
- **.NET 10.0 SDK** (hoặc Visual Studio 2022 / 2026 có cài workload ASP.NET and web development)
- **SQL Server LocalDB** (đi kèm mặc định khi cài Visual Studio)

### Cách 1: Chạy bằng Visual Studio
1. Mở file `ForHer.sln` (hoặc `ForHer.Web.slnx`).
2. Nhấn **F5** (hoặc nút **Run / https / http**).
3. Hệ thống tự động tạo CSDL `ForHerDb_New` trên `(localdb)\mssqllocaldb`, nạp sẵn danh mục, sản phẩm, biến thể tồn kho Quận 3/Quận 6, đơn hàng mẫu và các tài khoản bên dưới.

### Cách 2: Chạy bằng dòng lệnh (.NET CLI)
```bash
dotnet run --project ForHer.Web
```
Sau đó mở trình duyệt tại địa chỉ hiển thị trên màn hình console (ví dụ `http://localhost:5222`).

> **Lưu ý nếu dùng SQL Server Express / Developer thay vì LocalDB:**
> Chỉnh lại chuỗi kết nối `DefaultConnection` trong `ForHer.Web/appsettings.json` (ví dụ đổi `Server=(localdb)\\mssqllocaldb` thành `Server=.\\SQLEXPRESS` hoặc `Server=localhost`).

---

## 3. Tài khoản đăng nhập mẫu (Tự động khởi tạo)

| Vai trò | Tên đăng nhập / Email | Mật khẩu | Phạm vi truy cập |
|---|---|---|---|
| **Quản trị viên (Admin)** | `admin` hoặc `admin@forher.vn` | `Admin@123` | Toàn quyền hệ thống, Dashboard doanh thu, Quản lý tài khoản (`/Admin`) |
| **Nhân viên (Staff)** | `staff` hoặc `staff@forher.vn` | `Staff@123` | Xử lý đơn hàng OMS, cập nhật sản phẩm & tồn kho (`/Admin/Orders`) |
| **Khách hàng (Customer)** | `customer@forher.vn` (SĐT: `0901234567`) | `Customer@123` | Mua sắm Storefront, sổ địa chỉ, lịch sử đơn hàng |

---

## 4. Cấu trúc thư mục chính

```text
ForHer/
├── ForHer.sln                  # Solution Visual Studio
├── ForHer.Web.slnx             # Solution định dạng mới
└── ForHer.Web/
    ├── Areas/Admin/            # Phân hệ Quản trị OMS (Dashboard, Orders, Products, Categories, Users, Banners, Policies)
    ├── Controllers/            # Phân hệ Storefront (Home, Product, Cart, Orders, Account)
    ├── Data/                   # ApplicationDbContext, Repositories, DbSeeder (dữ liệu mẫu)
    ├── Migrations/             # EF Core Code-First Migrations
    ├── Models/                 # Entities (13 bảng CSDL) & ViewModels
    ├── Services/               # Tầng nghiệp vụ (OrderService, CartService, ProductService, CategoryService, FileStorageService)
    ├── Views/                  # Giao diện khách hàng Storefront
    └── wwwroot/                # Tài nguyên tĩnh (CSS, JS, Hình ảnh sản phẩm & banner)
```
