# Bài 5.4 – Quản lý phòng ban và nhân viên

## Chạy chương trình
Yêu cầu Windows và .NET 8 SDK có hỗ trợ WinForms. Mở terminal trong thư mục này:

```powershell
dotnet run --project Bai5_4.csproj
```

## Kiểm thử thủ công
- Chọn công ty để xem toàn bộ 8 nhân viên mẫu, chọn phòng để xem các nhóm con, chọn nhóm để lọc riêng.
- Chuyển giữa Details, SmallIcon, LargeIcon, Tile, List. Details có đủ 4 cột.
- Icon tạo bằng code; dữ liệu tổ chức và nhân viên là giả lập. Không truy cập hệ thống tập tin thật.

## Cấu trúc
- Program.cs: điểm khởi chạy.
- FormEmployeeExplorer.cs: giao diện và xử lý sự kiện.
- Ui.cs: các hàm tạo giao diện chung.
