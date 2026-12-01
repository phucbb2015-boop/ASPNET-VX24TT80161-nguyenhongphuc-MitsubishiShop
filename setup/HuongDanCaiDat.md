# Hướng dẫn cài đặt và chạy chương trình

Đồ án môn học Chuyên đề ASP.NET – Website bán xe Mitsubishi trực tuyến
Sinh viên: Nguyễn Hồng Phúc – MSSV 470124153 – Lớp VX24TT80161

## 1. Yêu cầu phần mềm

| Thành phần | Phiên bản |
|---|---|
| Hệ điều hành | Windows 10/11 |
| Visual Studio 2022 | Workload **ASP.NET and web development** (đã gồm .NET 8 SDK và SQL Server LocalDB) |
| Trình duyệt | Chrome / Edge (cần kết nối Internet để tải Bootstrap, Bootstrap Icons, Chart.js từ CDN) |

Kiểm tra .NET: mở PowerShell, gõ `dotnet --list-sdks`, phải có dòng bắt đầu bằng `8.`.

## 2. Chạy bằng Visual Studio

1. Mở file `src/MitsubishiShop.sln`.
2. Visual Studio tự khôi phục các gói NuGet (Entity Framework Core, Identity).
3. Nhấn **F5** (hoặc nút ▶ `https`).
4. Lần chạy đầu tiên, chương trình tự tạo cơ sở dữ liệu `MitsubishiCarsDb` trên LocalDB và thêm dữ liệu mẫu.

## 3. Chạy bằng dòng lệnh

```powershell
cd src/MitsubishiShop
dotnet run
```

Mở địa chỉ `http://localhost:5180` (hoặc địa chỉ được in ra trong cửa sổ lệnh).

## 4. Tài khoản thử nghiệm

| Vai trò | Email | Mật khẩu |
|---|---|---|
| Quản trị viên | admin@mitsubishishop.local | Admin@123 |
| Khách hàng | khachhang@mitsubishishop.local | Khach@123 |

Trang quản trị: `/Admin` (đăng nhập bằng tài khoản quản trị sẽ tự chuyển đến).

> Đây là mật khẩu dùng cho môi trường thử nghiệm. Khi triển khai thật phải đổi mật khẩu và không dùng tài khoản mẫu.

## 5. Dữ liệu mẫu

- 7 dòng xe: Xpander, Xpander Cross, Xforce, Attrage, Triton, Outlander, Destinator
- 11 xe đăng bán (1 xe ở trạng thái đã bán), mỗi xe có ảnh minh họa
- 2 chương trình khuyến mãi, 3 bài tin tức

Giá và thông tin xe chỉ mang tính minh họa, không phải giá bán chính thức của Mitsubishi.

## 6. Cấu hình cơ sở dữ liệu

Chuỗi kết nối nằm trong `src/MitsubishiShop/appsettings.json`:

```
Server=(localdb)\mssqllocaldb;Database=MitsubishiCarsDb;Trusted_Connection=True;...
```

Nếu dùng SQL Server Express, đổi `Server=(localdb)\\mssqllocaldb` thành `Server=.\\SQLEXPRESS`.

**Tạo lại dữ liệu từ đầu:** trong Visual Studio mở *View → SQL Server Object Explorer*, tìm database `MitsubishiCarsDb` trong `(localdb)\MSSQLLocalDB`, bấm chuột phải → *Delete*, rồi chạy lại chương trình.

## 7. Cấu trúc mã nguồn

| Thư mục | Trách nhiệm |
|---|---|
| `Controllers` | Xử lý request phía khách: trang chủ, xe, tin tức, khuyến mãi, tài khoản, yêu cầu |
| `Areas/Admin` | Controller và View khu vực quản trị (chỉ vai trò Admin) |
| `Models` | Thực thể: DongXe, PhienBanXe, HinhAnhXe, DatXe, LaiThu, BaoGia, KhuyenMai, TinTuc, ApplicationUser |
| `ViewModels` | Dữ liệu đầu vào / đầu ra cho giao diện |
| `Data` | `ApplicationDbContext` (Fluent API, ràng buộc CHECK, khóa ngoại Restrict) và `SeedData` |
| `Services` | `YeuCauService` (quy tắc QT01–QT09), `AnhXeService` (kiểm tra ảnh tải lên) |
| `Views` | Razor View, Layout, Partial View |
| `wwwroot` | CSS, JavaScript, ảnh minh họa; ảnh tải lên được lưu vào `wwwroot/uploads/xe` |

## 8. Gợi ý kiểm thử (đối chiếu Bảng 3.1 trong báo cáo)

| Mã | Cách thử |
|---|---|
| TC01–TC02 | Đăng ký tài khoản mới; đăng ký lại cùng email → báo "Email này đã được sử dụng" |
| TC03–TC04 | Đăng nhập đúng / sai mật khẩu; sai 5 lần → tài khoản bị khóa 5 phút |
| TC05–TC06 | Trang Xe đang bán: tìm "Xpander", lọc giá 500–700 triệu |
| TC07 | Admin ẩn một xe, khách mở lại đường dẫn chi tiết xe đó → trang 404 |
| TC08–TC09 | Khách đặt xe → yêu cầu ở trạng thái Chờ xử lý, giá lưu theo giá trong CSDL |
| TC10 | Đăng ký lái thử với thời gian trong quá khứ → bị từ chối |
| TC11 | Gửi yêu cầu báo giá |
| TC12 | Đổi số Id trên đường dẫn `/YeuCau/ChiTietDatXe/{id}` sang yêu cầu của người khác → 404 |
| TC13 | Hủy yêu cầu đang Chờ xử lý trong Lịch sử yêu cầu |
| TC14 | Tài khoản khách truy cập `/Admin` → trang "Không có quyền truy cập" |
| TC15 | Admin thêm xe với giá âm → không lưu, hiện thông báo lỗi |
| TC16 | Admin xóa xe đã có yêu cầu → xe chỉ bị ẩn, không xóa |
| TC17 | Mọi form POST đều có Anti-forgery token (bộ lọc AutoValidateAntiforgeryToken) |
| TC18 | Thu nhỏ trình duyệt / chế độ điện thoại (F12) → giao diện không tràn ngang |
