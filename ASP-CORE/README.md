# Thực hành ASP-CORE

**Môn học:** Phát triển ứng dụng TMĐT  
**Sinh viên thực hiện:** Nguyễn Thị Ánh Hằng  
**MSSV:** 31241027237  
**Link Somee:** [uehptud31241027237.somee.com](http://uehptud31241027237.somee.com)

## Môi trường thực hiện

| Thành phần | Chi tiết |
|------------|----------|
| Hệ điều hành | Windows 11 (Build 26200) |
| Trình soạn thảo | Visual Studio Code 1.148.0 |
| .NET SDK | 10.0.404 |
| Công cụ quản lý CSDL | SQL Server Management Studio (SSMS) |
| Nền tảng hosting | Somee |

Dự án ASP.NET Core MVC (.NET 10) sử dụng Entity Framework Core, xây dựng website mua vé / mua phim trực tuyến đơn giản với giỏ hàng, thanh toán và gửi email xác nhận đơn hàng.

---

## 1. Mục tiêu website

Xây dựng một trang web thương mại điện tử nhỏ cho phép người dùng:

- Duyệt danh sách phim có sắp xếp theo thể loại, giá, ngày chiếu.
- Xem chi tiết từng bộ phim.
- Thêm phim vào giỏ hàng, xem giỏ hàng và xóa sản phẩm khỏi giỏ.
- Đặt hàng bằng form thông tin giao hàng (ShippingDetail).
- Nhận email xác nhận đơn hàng sau khi thanh toán thành công.
- Quản lý phim (Thêm / Sửa / Xóa) từ trang admin cơ bản.

Giao diện đã được xử lý responsive cơ bản để hiển thị tốt trên máy tính và điện thoại.

---

## 2. Công nghệ sử dụng

| Thành phần | Chi tiết |
|------------|----------|
| Framework | ASP.NET Core MVC |
| Phiên bản .NET | .NET 10 (`net10.0`) |
| Ngôn ngữ | C# |
| ORM | Entity Framework Core 10 |
| Cơ sở dữ liệu | Microsoft SQL Server |
| Đối tượng danh tính | ASP.NET Core Identity (`IdentityUser`) |
| Template engine | Razor Views (`.cshtml`) |
| CSS Framework | Bootstrap 5 |
| Gửi email | SMTP qua Gmail (`System.Net.Mail`) |
| Quản lý phiên | ASP.NET Core Session |
| Package manager | NuGet / `dotnet` CLI |

---

## 3. Chức năng chính

### Khách hàng
- **Trang chủ / Danh sách phim** (`Movies/Index`): Xem danh sách phim với ảnh, thể loại, giá, xếp hạng, ngày chiếu.
- **Chi tiết phim** (`Movies/Details`): Xem thông tin chi tiết một bộ phim.
- **Giỏ hàng** (`Movies/AddToCart`): Thêm phim vào giỏ, xem giỏ, xóa mặt hàng khỏi giỏ. Giỏ hàng lưu trong `HttpContext.Session`.
- **Thanh toán** (`Movies/Checkout`): Nhập họ tên, email, địa chỉ, điện thoại và ngày nhận hàng. Sau khi đặt hàng thành công, đơn hàng được lưu vào CSDL và email xác nhận được gửi.

### Quản lý phim (Admin cơ bản)
- **Thêm phim** (`Movies/Create`): Nhập thông tin và upload ảnh bìa.
- **Sửa phim** (`Movies/Edit`): Cập nhật thông tin và/hoặc thay ảnh mới.
- **Xóa phim** (`Movies/Delete`): Xóa phim khỏi danh sách.

### Hệ thống
- Đăng ký / đăng nhập qua ASP.NET Core Identity.
- Giao diện responsive (máy tính và điện thoại).
- Xử lý lỗi tập trung (`ErrorViewModel`, trang lỗi mặc định).

---

## 4. Cấu trúc thư mục

```
ASP-CORE/
└── 31241027237_NguyenThiAnhHang/          # Project root (namespace: _31241027237_NguyenThiAnhHang)
    ├── Controllers/
    │   └── MoviesController.cs            # Các action: Index, Details, Create, Edit, Delete, AddToCart, RemoveFromCart, Checkout, CheckoutCompleted
    ├── Data/
    │   └── ApplicationDbContext.cs        # DbContext kế thừa IdentityDbContext
    ├── Migrations/
    │   └── 20261130032309_HoaDon.cs       # Migration ban đầu (bảng HoaDon và các bảng liên quan)
    ├── Models/
    │   ├── Movie.cs                       # Thông tin phim
    │   ├── Genre.cs                       # Thể loại phim
    │   ├── HoaDon.cs                      # Hóa đơn / đơn hàng
    │   ├── ChiTietHoaDon.cs               # Chi tiết hóa đơn
    │   ├── ShippingDetail.cs              # Thông tin giao hàng khi checkout
    │   └── ErrorViewModel.cs              # Model hiển thị lỗi
    ├── Views/
    │   ├── Movies/
    │   │   ├── Index.cshtml
    │   │   ├── Create.cshtml
    │   │   ├── Edit.cshtml
    │   │   ├── Details.cshtml
    │   │   ├── Delete.cshtml
    │   │   ├── AddToCart.cshtml
    │   │   ├── Checkout.cshtml
    │   │   ├── CheckoutCompleted.cshtml
    │   │   └── Summary.cshtml
    │   └── Shared/
    │       ├── _Layout.cshtml             # Layout chung, Navbar responsive, Footer
    │       └── _LoginPartial.cshtml       # Phần đăng nhập / đăng ký
    ├── wwwroot/
    │   ├── css/site.css                   # Stylesheet tùy chỉnh (bao gồm media queries responsive)
    │   ├── images/                        # Ảnh bìa phim được upload tại runtime
    │   └── lib/                           # Bootstrap, jQuery (client-side libs)
    ├── appsettings.json                   # Cấu hình chuỗi kết nối DB, email, logging
    ├── Program.cs                         # Đăng ký dịch vụ (DbContext, Identity, Session, MVC, Razor Pages)
    └── 31241027237_NguyenThiAnhHang.csproj # File dự án (.NET 10, các NuGet package)
```

---

## 5. Cấu hình cơ sở dữ liệu

### Chuỗi kết nối

Mở file `31241027237_NguyenThiAnhHang/appsettings.json` và chỉnh phần `ConnectionStrings`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tên-server;Database=tên-csdl;User Id=tên-dang-nhap;Password=mat-khau;TrustServerCertificate=True"
  }
}
```

Trong dự án hiện tại, chuỗi kết nối đang trỏ đến SQL Server trên `somee.com` (máy chủ lưu trữ). Nếu bạn chạy cục bộ, hãy thay bằng chuỗi kết nối SQL Server LocalDB / Express của mình, ví dụ:

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MvcMovieDb;Trusted_Connection=True;TrustServerCertificate=True"
```

### Cấu hình DbContext

Trong `Program.cs`, dịch vụ DbContext đã được đăng ký:

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
```

`ApplicationDbContext` kế thừa `IdentityDbContext` và chứa các `DbSet`:

- `Movies`
- `Genres`
- `ChiTietHoaDons`
- `HoaDons`
- `ShippingDetails`

### Khôi phục và cập nhật database

Sau khi sao lấy dự án, chạy các lệnh sau tại thư mục chứa file `.csproj` (ví dụ: `MvcMovie_Core/31241027237_NguyenThiAnhHang`):

```powershell
# Khôi phục các gói NuGet
dotnet restore

# Tạo migration mới (nếu thay đổi model)
dotnet ef migrations add TenMigrationMoi

# Cập nhật database theo migration mới nhất
dotnet ef database update
```

Nếu đã có migration sẵn trong thư mục `Migrations/`, chỉ cần chạy `dotnet ef database update` để tạo cơ sở dữ liệu.

---

## 6. Cách chạy ứng dụng

### Yêu cầu trước khi cài đặt
- [.NET SDK 10.0](https://dotnet.microsoft.com/download) trở lên.
- SQL Server (LocalDB, Express hoặc một instance SQL Server khác).
- Kết nối internet (để tải Bootstrap, jQuery qua CDN / libman và gói NuGet).

### Bước 1: Khôi phục package

Mở terminal tại thư mục dự án chứa file `.csproj`:

```powershell
cd MvcMovie_Core\31241027237_NguyenThiAnhHang
dotnet restore
```

Lệnh này sẽ tải và cài các gói NuGet liệt kê trong `31241027237_NguyenThiAnhHang.csproj` (EF Core, Identity, SQL Server, v.v.).

### Bước 2: Cập nhật cơ sở dữ liệu

```powershell
dotnet ef database update
```

### Bước 3: Chạy ứng dụng

```powershell
dotnet run
```

Ứng dụng sẽ lắng nghe trên cổng mặc định (thường là `http://localhost:5000` hoặc `https://localhost:5001`). Mở trình duyệt và truy cập địa chỉ mà terminal hiển thị.

### Bước 4: Truy cập các trang chính

| Trang | Đường dẫn |
|-------|-----------|
| Danh sách phim | `/Movies` hoặc `/` |
| Thêm phim mới | `/Movies/Create` |
| Giỏ hàng | `/Movies/AddToCart?id={maPhim}` |
| Thanh toán | `/Movies/Checkout` |
| Hoàn tất đặt hàng | `/Movies/CheckoutCompleted` |

---

## 7. Lưu ý cấu hình email

Dự án gửi email xác nhận đơn hàng qua SMTP Gmail. Thông tin cấu hình nằm trong `appsettings.json`:

```json
"Email": {
  "Address": "your-email@gmail.com",
  "AppPassword": "your-app-password"
}
```

**⚠️ Bảo mật:** Không commit `appsettings.json` chứa mật khẩu thật lên GitHub. File này đã được thêm vào `.gitignore`.

Cách cung cấp cấu hình thật (chọn một trong hai):
- **User Secrets (khuyên dùng khi phát triển cục bộ):** tại thư mục chứa `.csproj`, chạy:
  ```powershell
  dotnet user-secrets init
  dotnet user-secrets set "Email:Address" "your-email@gmail.com"
  dotnet user-secrets set "Email:AppPassword" "your-app-password"
  ```
- **Biến môi trường:** thiết lập `Email__Address` và `Email__AppPassword` (hoặc `ConnectionStrings__DefaultConnection`) tại môi trường chạy / hệ thống quản lý secrets của nền tảng hosting.

File mẫu `appsettings.example.json` có sẵn để tham khảo cấu trúc. File cấu hình thật (`appsettings.json`) chỉ tạo cục bộ hoặc đặt trực tiếp trên máy chủ chạy, không đưa lên repository.

Để email gửi thành công, tài khoản Gmail cần bật **Xác thực hai yếu tố** và sử dụng **Mật khẩu ứng dụng (App Password)** thay vì mật khẩu thường. Nếu bạn không muốn gửi email, có thể bỏ qua hoặc cấu hình lại trong `MoviesController` (`EmailServiceNew.SendMailGoogleSmtp`).

---

## 8. Lệnh tiện ích thường dùng

```powershell
# Khôi phục gói NuGet
dotnet restore

# Xây dựng dự án
dotnet build

# Chạy ứng dụng
dotnet run

# Thêm migration mới
dotnet ef migrations add TenMigration

# Cập nhật database
dotnet ef database update

# Xóa migration gần nhất (nếu chưa cập nhật DB)
dotnet ef migrations remove
```

---


