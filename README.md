# ASPNET-VX24TT80161-nguyenhongphuc-MitsubishiShop

Đồ án môn học **Chuyên đề ASP.NET** – Học kỳ 5, năm học 2026–2027

**Đề tài:** Xây dựng website bán xe Mitsubishi trực tuyến bằng ASP.NET Core MVC

- Sinh viên thực hiện: Nguyễn Hồng Phúc
- MSSV: 470124153
- Lớp: VX24TT80161
- Giảng viên hướng dẫn: TS. Đoàn Phước Miền

## Công nghệ

ASP.NET Core MVC (.NET 8), Entity Framework Core (Code First), SQL Server LocalDB, ASP.NET Core Identity, Bootstrap 5, Chart.js.

## Chức năng

- **Khách:** xem trang chủ, danh sách xe theo dòng, tìm kiếm, lọc theo giá / năm sản xuất / ODO, sắp xếp, phân trang; xem chi tiết xe, khuyến mãi, tin tức, dịch vụ, liên hệ; đăng ký, đăng nhập.
- **Khách hàng:** gửi yêu cầu đặt xe, đăng ký lái thử, yêu cầu báo giá; xem lịch sử và hủy yêu cầu còn chờ; cập nhật hồ sơ, đổi mật khẩu.
- **Quản trị viên:** bảng điều khiển có biểu đồ; quản lý dòng xe, xe đăng bán (kèm tải ảnh), khuyến mãi, tin tức; xử lý đặt xe, lái thử, báo giá; quản lý người dùng (cấp/gỡ quyền, khóa tài khoản).

## Cấu trúc thư mục

- `setup/`: hướng dẫn cài đặt, tài khoản thử nghiệm, kịch bản kiểm thử
- `src/`: mã nguồn (mở `src/MitsubishiShop.sln`)
- `thesis/doc/`: báo cáo đồ án dạng Word
- `thesis/pdf/`: báo cáo đồ án dạng PDF

## Chạy nhanh

1. Cài Visual Studio 2022 với workload **ASP.NET and web development**.
2. Mở `src/MitsubishiShop.sln`, nhấn **F5**. Cơ sở dữ liệu và dữ liệu mẫu được tạo tự động.
3. Tài khoản quản trị: `admin@mitsubishishop.local` / `Admin@123`; khách hàng: `khachhang@mitsubishishop.local` / `Khach@123`.

Chi tiết xem [setup/HuongDanCaiDat.md](setup/HuongDanCaiDat.md). Dữ liệu mẫu chỉ mang tính minh họa.
