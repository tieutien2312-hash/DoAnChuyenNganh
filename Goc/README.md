# Tương thích CSDL gốc
Nguồn nền: commit 419fec5 (master), schema dbo với sáu migrations gốc. Namespace và DbContext được tách để không ánh xạ nhầm sang các cột mới. Đây vẫn là ASP.NET Core MVC: Controllers → ViewModels/Entities → Razor Views; EF Core kết nối SQL Server.
Không chạy seed/migration/EnsureCreated hoặc tạo vai trò khi khởi động. CSDL gốc chỉ thay đổi khi người dùng chủ động thực hiện nghiệp vụ.

Phê duyệt yêu cầu xác nhận lại mật khẩu website, passkey hoặc OTP, có chặn tự duyệt và ghi lịch sử đúng phương thức. Nhập lại mật khẩu không phải xác thực hai lớp. Passkey gốc lưu khóa công khai trong AspNetUserTokens; chứng cứ giao bù lưu trong LichSuThaoTac. Không thêm bảng/cột vào database gốc.

Admin có thể mở **Quản lý tài khoản → Vô hiệu hóa/Kích hoạt lại** và xác nhận ở màn hình riêng. Tài khoản bị vô hiệu hóa không đăng nhập được, cookie cũ bị từ chối ở yêu cầu tiếp theo. Kích hoạt lại giữ mật khẩu/vai trò nhưng yêu cầu đăng nhập mới. Có kiểm tra quyền, CSRF, phiên bản tài khoản, chặn tự vô hiệu hóa, giữ ít nhất một Admin hoạt động và lưu nhật ký trong giao dịch SQL.
