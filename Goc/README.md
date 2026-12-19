# Tương thích CSDL gốc
Nguồn nền: commit 419fec5 (master), schema dbo với sáu migrations gốc. Namespace và DbContext được tách để không ánh xạ nhầm sang các cột mới. Đây vẫn là ASP.NET Core MVC: Controllers → ViewModels/Entities → Razor Views; EF Core kết nối SQL Server.
Không chạy seed/migration/EnsureCreated hoặc tạo vai trò khi khởi động. CSDL gốc chỉ thay đổi khi người dùng chủ động thực hiện nghiệp vụ. Phê duyệt vẫn yêu cầu OTP và chặn tự duyệt; không bỏ xác thực để tương thích. Passkey/giao bù có bảng mới chỉ thuộc bản mở rộng, không giả là đã có trong schema gốc.
