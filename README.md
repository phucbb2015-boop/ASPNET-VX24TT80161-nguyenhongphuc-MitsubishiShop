# ASPNET-VX24TT80161-nguyenhongphuc-MitsubishiShop

Đồ án môn học **Chuyên đề ASP.NET** – Học kỳ 5, năm học 2026–2027

**Đề tài:** Xây dựng website bán xe Mitsubishi trực tuyến bằng ASP.NET Core MVC

- Sinh viên thực hiện: Nguyễn Hồng Phúc
- MSSV: 470124153
- Lớp: VX24TT80161
- Giảng viên hướng dẫn: TS. Đoàn Phước Miền

## Cấu trúc thư mục

- `setup/`: hướng dẫn cài đặt và chạy chương trình
- `src/`: mã nguồn chương trình (ASP.NET Core MVC, .NET 8, EF Core, SQL Server, Identity)
- `thesis/doc/`: báo cáo đồ án dạng Word
- `thesis/pdf/`: báo cáo đồ án dạng PDF

## Chạy chương trình (Windows)

1. Cài Visual Studio 2022 (workload ASP.NET and web development), .NET 8 SDK và SQL Server LocalDB.
2. Mở `src/MitsubishiUsedCars.csproj`, chạy `dotnet restore` trong thư mục `src`.
3. Đặt mật khẩu tài khoản Admin bằng biến môi trường rồi chạy (PowerShell):
   `$env:AdminPassword = "<mật khẩu mạnh>"; dotnet run`
4. Mở địa chỉ localhost được in ra. Tài khoản Admin: `admin@example.test`. Database tự tạo khi chạy lần đầu (EnsureCreated) kèm 2 xe mẫu.

Chi tiết xem `setup/HuongDanCaiDat.md`. Dữ liệu mẫu chỉ mang tính minh họa.
