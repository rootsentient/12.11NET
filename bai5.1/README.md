# Bài 5.1 – Đăng ký tài khoản

## Chạy chương trình
Yêu cầu Windows và .NET 8 SDK có hỗ trợ WinForms. Mở terminal trong thư mục này:

```powershell
dotnet run --project Bai5_1.csproj
```

## Kiểm thử thủ công
- Thử để trống tên/mật khẩu, nhập lại sai, chọn ngày sinh chưa đủ 18 tuổi, bỏ tích điều khoản: ErrorProvider hiện đúng ô.
- Nhập hợp lệ và bấm Đăng ký: MessageBox thông báo thành công.
- Làm mới: xóa thông tin và lỗi. Đây là form thực hành validation, không lưu tài khoản hoặc mật khẩu.

## Cấu trúc
- Program.cs: điểm khởi chạy.
- FormRegister.cs: giao diện và xử lý sự kiện.
- Ui.cs: các hàm tạo giao diện chung.
