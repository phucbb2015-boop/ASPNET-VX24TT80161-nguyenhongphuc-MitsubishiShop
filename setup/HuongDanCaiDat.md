# Mitsubishi Used Cars — Nguyễn Hồng Phúc (470124153)
## Chạy trên Windows
1. Cài Visual Studio 2022, workload ASP.NET and web development, .NET 8 SDK và SQL Server LocalDB.
2. Mở src/MitsubishiUsedCars.csproj. Trong terminal tại src chạy `dotnet restore`.
3. PowerShell: `$env:AdminPassword = "<mật khẩu mạnh do bạn chọn>"` rồi `dotnet run`. Mở URL localhost được in ra. Admin: admin@example.test. Không commit mật khẩu.
4. EF Core EnsureCreated tự tạo database và bảng Identity, thêm hai xe mẫu. Đăng ký tài khoản khách để thử chức năng.
5. Nếu dùng SQL Server khác, sửa connection string. Dữ liệu mẫu không phải giá bán thực tế.
## Phạm vi
Bản triển khai cơ bản: danh sách, lọc, tài khoản, yêu cầu đặt xe/lái thử/báo giá, quản trị xe và yêu cầu. Chưa có tin tức, khuyến mãi, quản trị tài khoản, ảnh xe thật hoặc kiểm thử runtime. Mô hình code gộp các yêu cầu thành một bảng YeuCau, khác mô hình chi tiết trong báo cáo. Không thanh toán thật.
## GitHub
Tên repo ASPNET-VX24TT80161-nguyenhongphuc-MitsubishiUsedCars. Upload thư mục setup, src, thesis và README; mời antonio86doan@gmail.com làm collaborator.
