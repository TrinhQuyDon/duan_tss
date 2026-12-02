# SimpleERP — Hệ thống Quản lý Nhân sự (.NET 10 + Angular 21 + SQL Server)

Nhánh nền tảng (`quanlynhanvien`) để cả nhóm tải về chạy thử và tham khảo cấu trúc trước khi phát triển hệ thống tích hợp **Bán đồ công nghệ + CSKH + Quản lý Nhân sự + Chatbot RAG**.

## Cấu trúc thư mục
- `SimpleERP.API/`: Backend C# .NET 10 (Minimal APIs, EF Core, JWT, SignalR, Gemini AI Chatbot, Swagger).
- `angular-intern/`: Frontend Angular 21 (Standalone Components, Signals).
- `Data.sql`: Script SQL Server khởi tạo database `AttendanceDB` và dữ liệu mẫu.

## Hướng dẫn chạy thử nhanh
1. **Khởi tạo Database**: Mở SSMS, chạy file `Data.sql` để tạo database `AttendanceDB`.
2. **Cấu hình kết nối**:
   - Mở `SimpleERP.API/appsettings.json`, sửa `DefaultConnection` theo SQL Server máy bạn.
   - *(Tùy chọn)* Mở `SimpleERP.API/appsettings.Development.json`, điền `Ai:GeminiKey` nếu muốn test Chatbot AI.
3. **Chạy Backend (.NET 10)**:
   ```powershell
   cd SimpleERP.API
   dotnet run
   ```
4. **Chạy Frontend (Angular 21)** *(mở Terminal thứ 2)*:
   ```powershell
   cd angular-intern
   npm install
   npm start
   ```
   Truy cập `http://localhost:4200`.
