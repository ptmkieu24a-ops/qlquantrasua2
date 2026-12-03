# Phần mềm Quản lý Quán Trà Sữa (C# WinForms & MySQL)

Ứng dụng desktop hỗ trợ quản lý bán hàng, danh mục sản phẩm và thống kê doanh thu cho quán trà sữa, xây dựng trên nền tảng .NET Framework (WinForms) và cơ sở dữ liệu MySQL.

## Chức năng chính
- **Đăng nhập & phân phiên người dùng:** Quản lý đăng nhập và lưu phiên làm việc (`frmDangNhap`, `UserSession`).
- **Quản lý danh mục & thực đơn:** Thêm, sửa, xóa nhóm danh mục và món uống (`frmDanhMuc`, `frmMon`).
- **Bán hàng & lập hóa đơn:** Tạo đơn hàng, tự động tính thành tiền, lưu hóa đơn và chi tiết hóa đơn bằng **Transaction** để đảm bảo toàn vẹn dữ liệu (`frmBanHang`).
- **Quản lý vận hành:** Quản lý khách hàng, nhân viên và tài khoản hệ thống (`frmKhachHang`, `frmNhanVien`, `frmTaiKhoan`).
- **Thống kê:** Tổng hợp doanh thu và tình hình bán hàng (`frmThongKe`).

## Công nghệ & Cơ sở dữ liệu
- **Ngôn ngữ / Framework:** C# WinForms (.NET Framework), kế thừa giao diện chuẩn từ `FormCoSo`.
- **Cơ sở dữ liệu:** MySQL/MariaDB (`qlquantrasua.sql` – sử dụng InnoDB, ràng buộc `CHECK` và cột tính toán `GENERATED ALWAYS AS`), truy vấn an toàn với **Parameterized Queries**.
