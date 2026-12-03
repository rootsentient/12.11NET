# Bài 5.3 – Quản lý sản phẩm

## Chạy chương trình
Yêu cầu Windows và .NET 8 SDK có hỗ trợ WinForms. Mở terminal trong thư mục này:

```powershell
dotnet run --project Bai5_3.csproj
```

## Kiểm thử thủ công
- Thêm sản phẩm, chọn dòng để sửa, xác nhận xóa, tìm theo tên không phân biệt hoa thường.
- Mã sản phẩm không trùng, giá không âm, số lượng không âm; Làm mới để xóa lọc và nhập mới.
- Dữ liệu List<Product> trong RAM, không lưu sau khi thoát.

## Cấu trúc
- Program.cs: điểm khởi chạy.
- FormProductManager.cs: giao diện và xử lý sự kiện.
- Ui.cs: các hàm tạo giao diện chung.
