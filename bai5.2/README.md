# Bài 5.2 – Tính tiền dịch vụ

## Chạy chương trình
Yêu cầu Windows và .NET 8 SDK có hỗ trợ WinForms. Mở terminal trong thư mục này:

```powershell
dotnet run --project Bai5_2.csproj
```

## Kiểm thử thủ công
- Chọn một trong bốn danh mục, dùng > hoặc double click để chuyển dịch vụ, < để bỏ chọn, << để xóa toàn bộ.
- Tổng tiền và thành tiền tự cập nhật; chiết khấu từ 0–100%. Mã demo GIAM10, GIAM20 áp dụng mức tương ứng.
- Mỗi dịch vụ chỉ được chọn một lần; dữ liệu giá là giả lập.

## Cấu trúc
- Program.cs: điểm khởi chạy.
- FormServiceBilling.cs: giao diện và xử lý sự kiện.
- Ui.cs: các hàm tạo giao diện chung.
